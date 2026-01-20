using Microsoft.EntityFrameworkCore;
using KayraExportTask3.LogService.Domain.Entities;

namespace KayraExportTask3.LogService.Infrastructure.Data;

public class LogDbContext : DbContext
{
    public LogDbContext(DbContextOptions<LogDbContext> options) : base(options)
    {
    }

    public DbSet<LogEntry> LogEntries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<LogEntry>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Timestamp);
            entity.HasIndex(e => e.Level);
            entity.HasIndex(e => e.Source);
            entity.HasIndex(e => e.EventType);
            
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Level).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Message).IsRequired();
            entity.Property(e => e.Source).HasMaxLength(200);
            entity.Property(e => e.EventType).HasMaxLength(200);
            entity.Property(e => e.Timestamp).IsRequired();
            entity.Property(e => e.Properties).HasColumnType("text");
            entity.Property(e => e.Exception).HasColumnType("text");
        });
    }
}
