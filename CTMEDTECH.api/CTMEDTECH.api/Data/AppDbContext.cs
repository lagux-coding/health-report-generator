using CTMEDTECH.api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CTMEDTECH.api.Data;

/// <summary>
/// Entity Framework Core database context for lab batch imports and assessments.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ImportBatch> ImportBatches => Set<ImportBatch>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<LabRecord> LabRecords => Set<LabRecord>();
    public DbSet<LabMeasurement> LabMeasurements => Set<LabMeasurement>();
    public DbSet<LabRecordIssue> LabRecordIssues => Set<LabRecordIssue>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ImportBatch>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FileName).IsRequired();
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ClientCode).IsRequired();
            entity.HasIndex(x => x.ClientCode).IsUnique();
        });

        modelBuilder.Entity<LabRecord>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Status).HasConversion<string>().IsRequired();
            entity.HasIndex(x => new { x.ImportBatchId, x.ClientId });

            entity.HasOne(x => x.ImportBatch)
                .WithMany(b => b.Records)
                .HasForeignKey(x => x.ImportBatchId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Client)
                .WithMany(c => c.Records)
                .HasForeignKey(x => x.ClientId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LabMeasurement>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.BiomarkerCode).IsRequired();
            entity.HasIndex(x => new { x.LabRecordId, x.BiomarkerCode }).IsUnique();

            entity.HasOne(x => x.LabRecord)
                .WithMany(r => r.Measurements)
                .HasForeignKey(x => x.LabRecordId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LabRecordIssue>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.IssueType).HasConversion<string>().IsRequired();
            entity.Property(x => x.FieldName).IsRequired();
            entity.Property(x => x.Message).IsRequired();

            entity.HasOne(x => x.LabRecord)
                .WithMany(r => r.Issues)
                .HasForeignKey(x => x.LabRecordId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
