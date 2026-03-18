using System;
using System.Collections.Generic;
using System.Text;

namespace LSC.Copilot.Application.Features.Copilot;

public sealed record CitationItem(
    int Id,
    string VideoId,
    string Title,
    string Url,
    int ChunkIndex,
    string Snippet
);
