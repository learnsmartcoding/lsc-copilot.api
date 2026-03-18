using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.Copilot.Application.Features.Videos.Import;

public sealed record YoutubeVideoDto(
    string title,
    string description,
    string videoId,
    string videoUrl,
    string thumbnailUrl,
    DateTimeOffset publishedAt
);

public sealed class ImportVideosFileRequest
{
    public IFormFile File { get; set; } = default!;
}
