using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LSC.Copilot.Domain.Entities;

public partial class ChunkEmbedding
{
    [Key]
    public Guid ChunkId { get; set; }

    [StringLength(100)]
    public string EmbeddingModel { get; set; } = null!;

    public int Dimensions { get; set; }

    public byte[] Vector { get; set; } = null!;

    [Precision(0)]
    public DateTimeOffset CreatedAt { get; set; }

    [ForeignKey("ChunkId")]
    [InverseProperty("ChunkEmbedding")]
    public virtual ContentChunk Chunk { get; set; } = null!;
}
