using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LSC.Copilot.Domain.Entities;

[Index("SourceId", Name = "IX_ContentChunks_SourceId")]
[Index("SourceId", "ChunkIndex", Name = "UX_ContentChunks_Source_ChunkIndex", IsUnique = true)]
public partial class ContentChunk
{
    [Key]
    public Guid ChunkId { get; set; }

    public Guid SourceId { get; set; }

    public int ChunkIndex { get; set; }

    public string ChunkText { get; set; } = null!;

    [MaxLength(32)]
    public byte[] ChunkHash { get; set; } = null!;

    public int? TokenEstimate { get; set; }

    public int? StartOffset { get; set; }

    public int? EndOffset { get; set; }

    public int? PageNumber { get; set; }

    public int? SlideNumber { get; set; }

    [Precision(0)]
    public DateTimeOffset CreatedAt { get; set; }

    [InverseProperty("Chunk")]
    public virtual ChunkEmbedding? ChunkEmbedding { get; set; }

    [ForeignKey("SourceId")]
    [InverseProperty("ContentChunks")]
    public virtual ContentSource Source { get; set; } = null!;
}
