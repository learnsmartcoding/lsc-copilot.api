using LSC.Copilot.Application.Features.Copilot;
using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.Copilot.Application.Interfaces
{
    public interface IAiTextGenerator
    {
        Task<string> GenerateAnswerAsync(
            string question,
            string languageUsed,
            IReadOnlyList<AiVideoContext> videos,
            CancellationToken ct);

        Task<string> GenerateGroundedAnswerAsync(
       string question,
       string languageUsed,
       IReadOnlyList<CitationItem> citations,
       CancellationToken ct);
    }

    public sealed record AiVideoContext(
    string Title,
    string VideoUrl,
    DateTimeOffset PublishedAt,
    string Why,
    string Snippet
);
}
