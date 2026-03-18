
using LSC.Copilot.Application.Interfaces;
using LSC.Copilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LSC.Copilot.Infrastructure.Persistence.Repositories;

public sealed class VideoSearchRepository : IVideoSearchRepository
{
    private readonly LearnSmartCodingCopilotContext _db;

    public VideoSearchRepository(LearnSmartCodingCopilotContext db) => _db = db;

    public async Task<IReadOnlyList<Video>> GetAllActiveAsync(CancellationToken ct)
    {
        // 453 videos → fine to load all for MVP
        return await _db.Videos
            .AsNoTracking()
            .Where(v => v.IsActive)
            .ToListAsync(ct);
    }
}
