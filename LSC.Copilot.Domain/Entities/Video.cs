using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LSC.Copilot.Domain.Entities;

[Index("PublishedAt", Name = "IX_Videos_PublishedAt", AllDescending = true)]
[Index("Title", Name = "IX_Videos_Title")]
public partial class Video
{
    [Key]
    [StringLength(32)]
    public string VideoId { get; set; } = null!;

    [StringLength(300)]
    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    [StringLength(500)]
    public string VideoUrl { get; set; } = null!;

    [StringLength(500)]
    public string ThumbnailUrl { get; set; } = null!;

    [Precision(0)]
    public DateTimeOffset PublishedAt { get; set; }

    [StringLength(64)]
    public string? ChannelId { get; set; }

    [StringLength(200)]
    public string? ChannelName { get; set; }

    public bool IsActive { get; set; }

    [Precision(0)]
    public DateTimeOffset CreatedAt { get; set; }

    [Precision(0)]
    public DateTimeOffset UpdatedAt { get; set; }
}
