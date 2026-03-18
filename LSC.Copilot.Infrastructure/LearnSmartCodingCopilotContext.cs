using System;
using System.Collections.Generic;
using LSC.Copilot.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LSC.Copilot.Infrastructure;

public partial class LearnSmartCodingCopilotContext : DbContext
{
    public LearnSmartCodingCopilotContext()
    {
    }

    public LearnSmartCodingCopilotContext(DbContextOptions<LearnSmartCodingCopilotContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ChunkEmbedding> ChunkEmbeddings { get; set; }

    public virtual DbSet<ContentChunk> ContentChunks { get; set; }

    public virtual DbSet<ContentSource> ContentSources { get; set; }

    public virtual DbSet<CopilotQuery> CopilotQueries { get; set; }

    public virtual DbSet<CopilotUserPreference> CopilotUserPreferences { get; set; }

    public virtual DbSet<Video> Videos { get; set; }

 
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ChunkEmbedding>(entity =>
        {
            entity.HasKey(e => e.ChunkId).HasName("PK__ChunkEmb__FBFF9D000C81AF90");

            entity.Property(e => e.ChunkId).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Chunk).WithOne(p => p.ChunkEmbedding).HasConstraintName("FK_ChunkEmbeddings_ContentChunks");
        });

        modelBuilder.Entity<ContentChunk>(entity =>
        {
            entity.HasKey(e => e.ChunkId).HasName("PK__ContentC__FBFF9D00E01FBBAC");

            entity.Property(e => e.ChunkId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Source).WithMany(p => p.ContentChunks).HasConstraintName("FK_ContentChunks_ContentSources");
        });

        modelBuilder.Entity<ContentSource>(entity =>
        {
            entity.HasKey(e => e.SourceId).HasName("PK__ContentS__16E01919445E78D4");

            entity.HasIndex(e => new { e.SourceType, e.ExternalId }, "UX_ContentSources_Type_ExternalId")
                .IsUnique()
                .HasFilter("([ExternalId] IS NOT NULL)");

            entity.Property(e => e.SourceId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
        });

        modelBuilder.Entity<CopilotQuery>(entity =>
        {
            entity.HasKey(e => e.QueryId).HasName("PK__CopilotQ__5967F7DBA59A857C");

            entity.Property(e => e.QueryId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
        });

        modelBuilder.Entity<CopilotUserPreference>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__CopilotU__1788CC4C69793931");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysutcdatetime())");
        });

        modelBuilder.Entity<Video>(entity =>
        {
            entity.HasKey(e => e.VideoId).HasName("PK__Videos__BAE5126AFDC9F0A0");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Videos_CreatedAt");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Videos_IsActive");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysutcdatetime())", "DF_Videos_UpdatedAt");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
