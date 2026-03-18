using LSC.Copilot.Domain.Entities;

namespace LSC.Copilot.Application.Interfaces;

public interface ICopilotActivityRepository
{
    Task UpsertPreferenceAsync(string userId, string language, string responseMode, CancellationToken ct);
    Task LogQueryAsync(string? userId, string question, string language, string responseMode, CancellationToken ct);

    Task<IReadOnlyList<CopilotQuery>> GetRecentQueriesAsync(string userId, int take, CancellationToken ct);
    Task<CopilotUserPreference?> GetPreferenceAsync(string userId, CancellationToken ct);
}
