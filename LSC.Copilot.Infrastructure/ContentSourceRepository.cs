using LSC.Copilot.Application.Interfaces;
using LSC.Copilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LSC.Copilot.Infrastructure.Persistence.Repositories;

public sealed class ContentSourceRepository : IContentSourceRepository
{
    private const byte YouTubeVideoSourceType = 1;
    private readonly LearnSmartCodingCopilotContext _db;

    public ContentSourceRepository(LearnSmartCodingCopilotContext db) => _db = db;

    public async Task UpsertYouTubeSourcesAsync(IReadOnlyList<Video> videos, CancellationToken ct)
    {
        var externalIds = videos.Select(v => v.VideoId).Distinct().ToList();

        var existing = await _db.ContentSources
            .Where(s => s.SourceType == YouTubeVideoSourceType && s.ExternalId != null && externalIds.Contains(s.ExternalId))
            .ToDictionaryAsync(s => s.ExternalId!, ct);

        foreach (var v in videos)
        {
            if (existing.TryGetValue(v.VideoId, out var src))
            {
                src.Title = v.Title;
                src.Url = v.VideoUrl;
                // keep CreatedAt as-is
            }
            else
            {
                _db.ContentSources.Add(new ContentSource
                {
                    SourceId = Guid.NewGuid(),
                    SourceType = YouTubeVideoSourceType,
                    ExternalId = v.VideoId,
                    Title = v.Title,
                    Url = v.VideoUrl,
                    CreatedAt = DateTimeOffset.UtcNow
                });
            }
        }

        await _db.SaveChangesAsync(ct);
    }
}
