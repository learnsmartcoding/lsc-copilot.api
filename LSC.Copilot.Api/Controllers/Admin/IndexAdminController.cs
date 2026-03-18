using LSC.Copilot.Application.Features.Indexing;
using LSC.Copilot.Domain.Entities;
using LSC.Copilot.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LSC.Copilot.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/index")]
public sealed class IndexAdminController : ControllerBase
{
    private readonly LearnSmartCodingCopilotContext _db;
    private readonly IndexYoutubeVideosService _indexer;

    public IndexAdminController(LearnSmartCodingCopilotContext db, IndexYoutubeVideosService indexer)
    {
        _db = db;
        _indexer = indexer;
    }

    // POST /api/admin/index/youtube/sync?limit=50
    [HttpPost("youtube/sync")]
    public async Task<ActionResult<IndexSyncResponse>> SyncYoutube([FromQuery] int? limit, CancellationToken ct)
    {
        var query = _db.Videos.AsNoTracking().Where(v => v.IsActive).OrderByDescending(v => v.PublishedAt);

        if (limit is > 0)
            query = (IOrderedQueryable<Video>)query.Take(limit.Value);

        var videos = await query.ToListAsync(ct);

        int sourcesTouched = 0;
        int chunksAdded = 0;
        int embeddingsUpserted = 0;
        int videosProcessed = 0;
        var errors = new List<string>();

        foreach (var v in videos)
        {
            try
            {
                // Index description (you can change to $"{v.Title}\n\n{v.Description}" if you want)
                var (cAdded, eUpserted) = await _indexer.IndexOneAsync(
                    videoId: v.VideoId,
                    title: v.Title,
                    url: v.VideoUrl,
                    textToIndex: v.Description,
                    ct);

                sourcesTouched++; // 1 per video touched (MVP metric)
                chunksAdded += cAdded;
                embeddingsUpserted += eUpserted;
                videosProcessed++;
            }
            catch (Exception ex)
            {
                errors.Add($"{v.VideoId}: {ex.Message}");
            }
        }

        return Ok(new IndexSyncResponse
        {
            VideosProcessed = videosProcessed,
            SourcesTouched = sourcesTouched,
            ChunksAdded = chunksAdded,
            EmbeddingsUpserted = embeddingsUpserted,
            Errors = errors
        });
    }

    // GET /api/admin/index/status
    [HttpGet("status")]
    public async Task<ActionResult<IndexStatusResponse>> Status(CancellationToken ct)
    {
        var sources = await _db.ContentSources.CountAsync(ct);
        var chunks = await _db.ContentChunks.CountAsync(ct);
        var embeddings = await _db.ChunkEmbeddings.CountAsync(ct);

        return Ok(new IndexStatusResponse
        {
            Sources = sources,
            Chunks = chunks,
            Embeddings = embeddings
        });
    }

    public sealed class IndexSyncResponse
    {
        public int VideosProcessed { get; set; }
        public int SourcesTouched { get; set; }
        public int ChunksAdded { get; set; }
        public int EmbeddingsUpserted { get; set; }
        public List<string> Errors { get; set; } = new();
    }

    public sealed class IndexStatusResponse
    {
        public int Sources { get; set; }
        public int Chunks { get; set; }
        public int Embeddings { get; set; }
    }
}
