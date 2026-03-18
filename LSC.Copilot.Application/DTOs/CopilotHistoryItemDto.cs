namespace LSC.Copilot.Api.Contracts.Copilot;

public sealed class CopilotHistoryItemDto
{
    public Guid QueryId { get; set; }
    public string Question { get; set; } = "";
    public string Language { get; set; } = "auto";
    public string ResponseMode { get; set; } = "recommend_only";
    public DateTimeOffset CreatedAt { get; set; }
}

public sealed class CopilotPreferenceDto
{
    public string Language { get; set; } = "auto";
    public string ResponseMode { get; set; } = "recommend_only";
}