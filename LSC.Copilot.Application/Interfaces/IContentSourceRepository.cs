using LSC.Copilot.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.Copilot.Application.Interfaces
{
    public interface IContentSourceRepository
    {
        Task UpsertYouTubeSourcesAsync(IReadOnlyList<Video> videos, CancellationToken ct);
    }
}
