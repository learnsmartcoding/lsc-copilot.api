using LSC.Copilot.Application.Interfaces;
using LSC.Copilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LSC.Copilot.Infrastructure;

public sealed class VectorStoreRepository : IVectorStoreRepository
{
    private readonly LearnSmartCodingCopilotContext _db;

    public VectorStoreRepository(LearnSmartCodingCopilotContext db) => _db = db;

    public Task<Video?> FindVideoAsync(string videoId, CancellationToken ct)
        => _db.Videos.AsNoTracking().FirstOrDefaultAsync(v => v.VideoId == videoId, ct);

    public Task<ContentSource?> FindSourceByExternalIdAsync(byte sourceType, string externalId, CancellationToken ct)
        => _db.ContentSources.FirstOrDefaultAsync(s => s.SourceType == sourceType && s.ExternalId == externalId, ct);

    public async Task AddSourceAsync(ContentSource source, CancellationToken ct)
        => await _db.ContentSources.AddAsync(source, ct);

    public async Task<IReadOnlyList<ContentChunk>> GetChunksBySourceAsync(Guid sourceId, CancellationToken ct)
        => await _db.ContentChunks.Where(c => c.SourceId == sourceId).ToListAsync(ct);

    public async Task AddChunksAsync(IEnumerable<ContentChunk> chunks, CancellationToken ct)
        => await _db.ContentChunks.AddRangeAsync(chunks, ct);

    public async Task AddOrReplaceEmbeddingAsync(ChunkEmbedding embedding, CancellationToken ct)
    {
        var existing = await _db.ChunkEmbeddings.FirstOrDefaultAsync(e => e.ChunkId == embedding.ChunkId, ct);
        if (existing is null)
        {
            await _db.ChunkEmbeddings.AddAsync(embedding, ct);
        }
        else
        {
            existing.EmbeddingModel = embedding.EmbeddingModel;
            existing.Dimensions = embedding.Dimensions;
            existing.Vector = embedding.Vector;
            existing.CreatedAt = embedding.CreatedAt;
        }
    }

    public async Task<IReadOnlyList<(ContentChunk chunk, ChunkEmbedding emb, ContentSource source)>> GetAllEmbeddingsAsync(
    byte sourceType,
    CancellationToken ct)
    {
        var rows = await _db.ChunkEmbeddings
            .AsNoTracking()
            .Join(_db.ContentChunks.AsNoTracking(),
                e => e.ChunkId,
                c => c.ChunkId,
                (e, c) => new { e, c })
            .Join(_db.ContentSources.AsNoTracking().Where(s => s.SourceType == sourceType),
                ec => ec.c.SourceId,
                s => s.SourceId,
                (ec, s) => new EmbeddingRow
                {
                    Chunk = ec.c,
                    Emb = ec.e,
                    Source = s
                })
            .ToListAsync(ct);

        return rows.Select(r => (r.Chunk, r.Emb, r.Source)).ToList();
    }

    private sealed class EmbeddingRow
    {
        public ContentChunk Chunk { get; set; } = null!;
        public ChunkEmbedding Emb { get; set; } = null!;
        public ContentSource Source { get; set; } = null!;
    }


    public Task SaveChangesAsync(CancellationToken ct)
        => _db.SaveChangesAsync(ct);
}

