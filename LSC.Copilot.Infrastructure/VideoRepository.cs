using LSC.Copilot.Application.Interfaces;
using LSC.Copilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LSC.Copilot.Infrastructure.Persistence.Repositories;

public sealed class VideoRepository : IVideoRepository
{
    private readonly LearnSmartCodingCopilotContext _db;

    public VideoRepository(LearnSmartCodingCopilotContext db) => _db = db;

    public Task<int> CountAsync(CancellationToken ct)
        => _db.Videos.CountAsync(ct);

    public async Task<(int inserted, int updated)> UpsertManyAsync(IReadOnlyList<Video> videos, CancellationToken ct)
    {
        // Load existing by IDs in one hit
        var ids = videos.Select(v => v.VideoId).Distinct().ToList();

        var existing = await _db.Videos
            .Where(v => ids.Contains(v.VideoId))
            .ToDictionaryAsync(v => v.VideoId, ct);

        int inserted = 0, updated = 0;

        foreach (var incoming in videos)
        {
            if (existing.TryGetValue(incoming.VideoId, out var current))
            {
                // Update fields
                current.Title = incoming.Title;
                current.Description = incoming.Description;
                current.VideoUrl = incoming.VideoUrl;
                current.ThumbnailUrl = incoming.ThumbnailUrl;
                current.PublishedAt = incoming.PublishedAt;
                current.ChannelId = incoming.ChannelId;
                current.ChannelName = incoming.ChannelName;
                current.IsActive = true;
                current.UpdatedAt = DateTimeOffset.UtcNow;

                updated++;
            }
            else
            {
                incoming.IsActive = true;
                incoming.CreatedAt = DateTimeOffset.UtcNow;
                incoming.UpdatedAt = DateTimeOffset.UtcNow;

                _db.Videos.Add(incoming);
                inserted++;
            }
        }

        await _db.SaveChangesAsync(ct);
        return (inserted, updated);
    }
}
