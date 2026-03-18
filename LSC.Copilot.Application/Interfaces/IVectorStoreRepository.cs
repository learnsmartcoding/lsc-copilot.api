using LSC.Copilot.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.Copilot.Application.Interfaces
{
    public interface IVectorStoreRepository
    {
        Task<Video?> FindVideoAsync(string videoId, CancellationToken ct);

        Task<ContentSource?> FindSourceByExternalIdAsync(byte sourceType, string externalId, CancellationToken ct);
        Task AddSourceAsync(ContentSource source, CancellationToken ct);

        Task<IReadOnlyList<ContentChunk>> GetChunksBySourceAsync(Guid sourceId, CancellationToken ct);
        Task AddChunksAsync(IEnumerable<ContentChunk> chunks, CancellationToken ct);
        Task AddOrReplaceEmbeddingAsync(ChunkEmbedding embedding, CancellationToken ct);

        Task<IReadOnlyList<(ContentChunk chunk, ChunkEmbedding emb, ContentSource source)>> GetAllEmbeddingsAsync(byte sourceType, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);
    }
}
