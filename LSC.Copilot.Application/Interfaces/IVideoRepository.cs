using LSC.Copilot.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.Copilot.Application.Interfaces
{
    public interface IVideoRepository
    {
        Task<int> CountAsync(CancellationToken ct);
        Task<(int inserted, int updated)> UpsertManyAsync(IReadOnlyList<Video> videos, CancellationToken ct);
    }
}
