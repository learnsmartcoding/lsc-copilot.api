using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LSC.Copilot.Domain.Entities;

public partial class ContentSource
{
    [Key]
    public Guid SourceId { get; set; }

    public byte SourceType { get; set; }

    [StringLength(64)]
    public string? ExternalId { get; set; }

    [StringLength(300)]
    public string? Title { get; set; }

    [StringLength(700)]
    public string? Url { get; set; }

    [Precision(0)]
    public DateTimeOffset CreatedAt { get; set; }

    [InverseProperty("Source")]
    public virtual ICollection<ContentChunk> ContentChunks { get; set; } = new List<ContentChunk>();
}
