using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LSC.Copilot.Domain.Entities;

[Index("CreatedAt", Name = "IX_CopilotQueries_CreatedAt", AllDescending = true)]
public partial class CopilotQuery
{
    [Key]
    public Guid QueryId { get; set; }

    [StringLength(100)]
    public string? UserId { get; set; }

    [StringLength(2000)]
    public string Question { get; set; } = null!;

    [StringLength(10)]
    public string Language { get; set; } = null!;

    [StringLength(30)]
    public string ResponseMode { get; set; } = null!;

    [Precision(0)]
    public DateTimeOffset CreatedAt { get; set; }
}
