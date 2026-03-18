using LSC.Copilot.Application.Interfaces;
using LSC.Copilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LSC.Copilot.Infrastructure.Repositories;

public sealed class CopilotActivityRepository : ICopilotActivityRepository
{
    private readonly LearnSmartCodingCopilotContext _db;

    public CopilotActivityRepository(LearnSmartCodingCopilotContext db) => _db = db;

    public async Task UpsertPreferenceAsync(string userId, string language, string responseMode, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;

        var pref = await _db.CopilotUserPreferences.FirstOrDefaultAsync(x => x.UserId == userId, ct);
        if (pref == null)
        {
            pref = new CopilotUserPreference
            {
                UserId = userId,
                Language = language,
                ResponseMode = responseMode,
                CreatedAt = now,
                UpdatedAt = now
            };
            _db.CopilotUserPreferences.Add(pref);
        }
        else
        {
            pref.Language = language;
            pref.ResponseMode = responseMode;
            pref.UpdatedAt = now;
        }

        await _db.SaveChangesAsync(ct);
    }

    public async Task LogQueryAsync(string? userId, string question, string language, string responseMode, CancellationToken ct)
    {
        var q = new CopilotQuery
        {
            QueryId = Guid.NewGuid(),
            UserId = userId,
            Question = question,
            Language = language,
            ResponseMode = responseMode,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _db.CopilotQueries.Add(q);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<CopilotQuery>> GetRecentQueriesAsync(string userId, int take, CancellationToken ct)
    {
        take = Math.Clamp(take, 1, 50);

        return await _db.CopilotQueries.AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .Take(take)
            .ToListAsync(ct);
    }

    public async Task<CopilotUserPreference?> GetPreferenceAsync(string userId, CancellationToken ct)
    {
        return await _db.CopilotUserPreferences.AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == userId, ct);
    }
}
