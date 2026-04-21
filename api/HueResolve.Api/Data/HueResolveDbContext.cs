using HueResolve.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace HueResolve.Api.Data;

public sealed class HueResolveDbContext(DbContextOptions<HueResolveDbContext> options) : DbContext(options)
{
    public DbSet<Role> Roles => Set<Role>();

    public DbSet<User> Users => Set<User>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<AdministrativeArea> AdministrativeAreas => Set<AdministrativeArea>();

    public DbSet<Report> Reports => Set<Report>();

    public DbSet<ReportAttachment> ReportAttachments => Set<ReportAttachment>();

    public DbSet<ReportStatusHistory> ReportStatusHistories => Set<ReportStatusHistory>();

    public DbSet<Assignment> Assignments => Set<Assignment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(x => x.Name).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(x => x.Username).IsUnique();
            entity.Property(x => x.FullName).HasMaxLength(150);
            entity.Property(x => x.Username).HasMaxLength(50);
            entity.Property(x => x.PasswordHash).HasMaxLength(500);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasIndex(x => x.Code).IsUnique();
            entity.Property(x => x.Code).HasMaxLength(32);
            entity.Property(x => x.Name).HasMaxLength(120);
        });

        modelBuilder.Entity<AdministrativeArea>(entity =>
        {
            entity.HasIndex(x => new { x.DistrictName, x.WardName }).IsUnique();
            entity.Property(x => x.DistrictName).HasMaxLength(150);
            entity.Property(x => x.WardName).HasMaxLength(150);
        });

        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasIndex(x => x.TrackingCode).IsUnique();
            entity.Property(x => x.TrackingCode).HasMaxLength(32);
            entity.Property(x => x.Title).HasMaxLength(160);
            entity.Property(x => x.Description).HasMaxLength(4000);
            entity.Property(x => x.ReporterName).HasMaxLength(150);
            entity.Property(x => x.ReporterPhone).HasMaxLength(32);
            entity.Property(x => x.AddressText).HasMaxLength(255);
            entity.Property(x => x.WardName).HasMaxLength(150);
            entity.Property(x => x.DistrictName).HasMaxLength(150);
            entity.Property(x => x.ResolutionNote).HasMaxLength(1000);
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
            entity.Property(x => x.ClassificationState).HasConversion<string>().HasMaxLength(32);
        });

        modelBuilder.Entity<ReportAttachment>(entity =>
        {
            entity.Property(x => x.OriginalFileName).HasMaxLength(260);
            entity.Property(x => x.StoredFileName).HasMaxLength(260);
            entity.Property(x => x.RelativePath).HasMaxLength(500);
            entity.Property(x => x.ContentType).HasMaxLength(120);
        });

        modelBuilder.Entity<ReportStatusHistory>(entity =>
        {
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
            entity.Property(x => x.Note).HasMaxLength(1000);
            entity.Property(x => x.UpdatedByName).HasMaxLength(150);
        });

        modelBuilder.Entity<Assignment>(entity =>
        {
            entity.Property(x => x.Note).HasMaxLength(500);
        });
    }
}
