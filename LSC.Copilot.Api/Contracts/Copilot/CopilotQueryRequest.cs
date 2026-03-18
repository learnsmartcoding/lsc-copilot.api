using LSC.Copilot.Application.DTOs;

namespace LSC.Copilot.Api.Contracts.Copilot;

public sealed class CopilotQueryRequest
{
    public string Question { get; set; } = string.Empty;

    // "recommend_only" | "answer_plus_recommend"
    public string Mode { get; set; } = "recommend_only";

    // "auto" | "en" | "ta"
    public string Language { get; set; } = "auto";

    public int TopK { get; set; } = 8;
}


public sealed class CopilotQueryResponse
{
    public string LanguageUsed { get; set; } = "en";
    public string ModeUsed { get; set; } = "recommend_only";
    public string? Answer { get; set; } // MVP: null
    public List<VideoRecommendationDto> Recommendations { get; set; } = new();
    public List<CitationDto> Citations { get; set; } = new();
}

public sealed class VideoRecommendationDto
{
    public string VideoId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string VideoUrl { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    public DateTimeOffset PublishedAt { get; set; }
    public string Why { get; set; } = string.Empty;
    public double Score { get; set; }
}