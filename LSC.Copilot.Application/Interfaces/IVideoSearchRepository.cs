using LSC.Copilot.Domain.Entities;

namespace LSC.Copilot.Application.Interfaces;

public interface IVideoSearchRepository
{
    Task<IReadOnlyList<Video>> GetAllActiveAsync(CancellationToken ct);
}