using LSC.Copilot.Application.Interfaces;
using LSC.Copilot.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.Copilot.Application.Features.Indexing
{
    public sealed class IndexYoutubeVideosService
    {
        public const byte SourceTypeYouTube = 1;

        private readonly IVectorStoreRepository _repo;
        private readonly IEmbeddingGenerator _emb;

        public IndexYoutubeVideosService(IVectorStoreRepository repo, IEmbeddingGenerator emb)
        {
            _repo = repo;
            _emb = emb;
        }

        public async Task<IndexResult> RebuildAsync(int? limit, CancellationToken ct)
        {
            // MVP: index all videos by scanning Videos table and upserting Sources/Chunks/Embeddings.
            // (If you want “truncate & rebuild”, do that in SQL or add repo methods later.)
            int indexed = 0, embedded = 0;

            // You already have videos in DB. Fetch in your own repo method if you prefer.
            // For now, assume we index from ContentSource creation based on external ids.
            // Easiest: write another repository method: GetAllActiveVideosAsync().
            throw new NotImplementedException("Implement GetAllActiveVideosAsync() in repo, then loop and call IndexOneAsync.");
        }

        public async Task<(int chunksAdded, int embeddingsUpserted)> IndexOneAsync(
            string videoId,
            string title,
            string url,
            string textToIndex,
            CancellationToken ct)
        {
            var source = await _repo.FindSourceByExternalIdAsync(SourceTypeYouTube, videoId, ct);
            if (source is null)
            {
                source = new ContentSource
                {
                    SourceId = Guid.NewGuid(),
                    SourceType = SourceTypeYouTube,
                    ExternalId = videoId,
                    Title = title,
                    Url = url,
                    CreatedAt = DateTimeOffset.UtcNow
                };
                await _repo.AddSourceAsync(source, ct);
            }
            else
            {
                source.Title = title;
                source.Url = url;
            }

            var existing = await _repo.GetChunksBySourceAsync(source.SourceId, ct);
            var existingByIndex = existing.ToDictionary(c => c.ChunkIndex, c => c);

            var chunks = TextChunker.Chunk(textToIndex);
            int chunksAdded = 0, embeddingsUpserted = 0;

            foreach (var c in chunks)
            {
                if (!existingByIndex.TryGetValue(c.Index, out var dbChunk) || !dbChunk.ChunkHash.SequenceEqual(c.Hash32))
                {
                    dbChunk ??= new ContentChunk
                    {
                        ChunkId = Guid.NewGuid(),
                        SourceId = source.SourceId,
                        ChunkIndex = c.Index,
                        CreatedAt = DateTimeOffset.UtcNow
                    };

                    dbChunk.ChunkText = c.Text;
                    dbChunk.ChunkHash = c.Hash32;
                    dbChunk.StartOffset = c.StartOffset;
                    dbChunk.EndOffset = c.EndOffset;

                    if (dbChunk.ChunkId == Guid.Empty) dbChunk.ChunkId = Guid.NewGuid();

                    if (!existingByIndex.ContainsKey(c.Index))
                    {
                        chunksAdded++;
                        await _repo.AddChunksAsync(new[] { dbChunk }, ct);
                    }

                    // embed this chunk
                    var emb = await _emb.EmbedAsync(dbChunk.ChunkText, ct);
                    var bytes = VectorCodec.ToBytes(emb.Vector);

                    await _repo.AddOrReplaceEmbeddingAsync(new ChunkEmbedding
                    {
                        ChunkId = dbChunk.ChunkId,
                        EmbeddingModel = emb.Model,
                        Dimensions = emb.Vector.Length,
                        Vector = bytes,
                        CreatedAt = DateTimeOffset.UtcNow
                    }, ct);

                    embeddingsUpserted++;
                }
            }

            await _repo.SaveChangesAsync(ct);
            return (chunksAdded, embeddingsUpserted);
        }

        public sealed record IndexResult(int SourcesTouched, int ChunksAdded, int EmbeddingsUpserted);
    }
}
