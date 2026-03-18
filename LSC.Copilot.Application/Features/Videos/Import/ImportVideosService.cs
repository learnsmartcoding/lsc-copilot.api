using LSC.Copilot.Application.Interfaces;
using LSC.Copilot.Domain.Entities;

namespace LSC.Copilot.Application.Features.Videos.Import;

public sealed class ImportVideosService
{
    private readonly IVideoRepository _videos;
    private readonly IContentSourceRepository _sources;

    public ImportVideosService(IVideoRepository videos, IContentSourceRepository sources)
    {
        _videos = videos;
        _sources = sources;
    }

    public async Task<ImportVideosResult> ImportAsync(
        IReadOnlyList<YoutubeVideoDto> items,
        string? channelId,
        string? channelName,
        CancellationToken ct)
    {
        // Basic validation + normalize
        var videos = items
            .Where(x => !string.IsNullOrWhiteSpace(x.videoId))
            .Select(x => new Video
            {
                VideoId = x.videoId.Trim(),
                Title = (x.title ?? string.Empty).Trim(),
                Description = x.description ?? string.Empty,
                VideoUrl = (x.videoUrl ?? string.Empty).Trim(),
                ThumbnailUrl = (x.thumbnailUrl ?? string.Empty).Trim(),
                PublishedAt = x.publishedAt,
                ChannelId = channelId,
                ChannelName = channelName,
                IsActive = true,
                // If DB defaults exist, these can be ignored; but scaffolded entity requires values.
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            })
            .ToList();

        if (videos.Count == 0)
            return new ImportVideosResult(0, 0, 0, ["No valid items found."]);

        var (inserted, updated) = await _videos.UpsertManyAsync(videos, ct);

        // Keep ContentSources in sync (SourceType=1 YouTubeVideo)
        await _sources.UpsertYouTubeSourcesAsync(videos, ct);

        return new ImportVideosResult(inserted, updated, videos.Count - inserted - updated, []);
    }
}

public sealed record ImportVideosResult(
    int inserted,
    int updated,
    int skipped,
    IReadOnlyList<string> errors
);
