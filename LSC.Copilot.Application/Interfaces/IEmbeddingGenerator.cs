using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.Copilot.Application.Interfaces
{
    public interface IEmbeddingGenerator
    {
        Task<EmbeddingResult> EmbedAsync(string input, CancellationToken ct);
    }

    public sealed record EmbeddingResult(
        string Model,
        float[] Vector
    );
}
