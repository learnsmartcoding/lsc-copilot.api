using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LSC.Copilot.Domain.Entities;

public partial class CopilotUserPreference
{
    [Key]
    [StringLength(100)]
    public string UserId { get; set; } = null!;

    [StringLength(10)]
    public string Language { get; set; } = null!;

    [StringLength(30)]
    public string ResponseMode { get; set; } = null!;

    [Precision(0)]
    public DateTimeOffset CreatedAt { get; set; }

    [Precision(0)]
    public DateTimeOffset UpdatedAt { get; set; }
}
