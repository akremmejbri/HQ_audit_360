using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using HQAudit.Domain.Entities;
using HQAudit.Domain.ValueObjects;

namespace HQAudit.Infrastructure.Data;

/// <summary>
/// Main database context for HQ-Audit application
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    /// <summary>
    /// Initializes a new instance of the ApplicationDbContext class
    /// </summary>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    #region DbSets

    public DbSet<ApplicationUser> ApplicationUsers => Set<ApplicationUser>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Establishment> Establishments => Set<Establishment>();
    public DbSet<Diagnostic> Diagnostics => Set<Diagnostic>();
    public DbSet<DiagnosticItem> DiagnosticItems => Set<DiagnosticItem>();
    public DbSet<CriterionCategory> CriterionCategories => Set<CriterionCategory>();
    public DbSet<Criterion> Criteria => Set<Criterion>();
    public DbSet<Alert> Alerts => Set<Alert>();

    #endregion

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure ApplicationUser
        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("AspNetUsers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.Role).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValue(DateTime.UtcNow);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            // Global query filter for soft delete
            entity.HasQueryFilter(e => !e.IsDeleted);

            // Indexes
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.EstablishmentId);

            // Relationships
            entity.HasMany(e => e.RefreshTokens)
                .WithOne(rt => rt.User)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.CreatedDiagnostics)
                .WithOne(d => d.Inspector)
                .HasForeignKey(d => d.InspectorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ManagedEstablishment)
                .WithOne(est => est.Manager)
                .HasForeignKey<Establishment>(est => est.ManagerId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Configure RefreshToken
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("RefreshTokens");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Token).IsRequired();
            entity.Property(e => e.CreatedAt).HasDefaultValue(DateTime.UtcNow);

            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.Token).IsUnique();
        });

        // Configure Establishment
        modelBuilder.Entity<Establishment>(entity =>
        {
            entity.ToTable("Establishments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Type).HasConversion<string>();
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.LicenseNumber).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValue(DateTime.UtcNow);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.HasIndex(e => e.Name).IsUnique();
            entity.HasIndex(e => e.ManagerId);

            entity.HasOne(e => e.Manager)
                .WithOne(u => u.ManagedEstablishment)
                .HasForeignKey<Establishment>(e => e.ManagerId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasMany(e => e.Diagnostics)
                .WithOne(d => d.Establishment)
                .HasForeignKey(d => d.EstablishmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure Diagnostic
        modelBuilder.Entity<Diagnostic>(entity =>
        {
            entity.ToTable("Diagnostics");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DiagnosticDate).HasDefaultValue(DateTime.UtcNow);
            entity.Property(e => e.Status).HasConversion<string>();
            entity.Property(e => e.PhotosJson).HasColumnType("TEXT");
            entity.Property(e => e.CreatedAt).HasDefaultValue(DateTime.UtcNow);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.HasIndex(e => e.EstablishmentId);
            entity.HasIndex(e => e.InspectorId);
            entity.HasIndex(e => e.Status);

            entity.HasOne(e => e.Establishment)
                .WithMany(est => est.Diagnostics)
                .HasForeignKey(e => e.EstablishmentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Inspector)
                .WithMany(u => u.CreatedDiagnostics)
                .HasForeignKey(e => e.InspectorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.Items)
                .WithOne(di => di.Diagnostic)
                .HasForeignKey(di => di.DiagnosticId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Alerts)
                .WithOne(a => a.Diagnostic)
                .HasForeignKey(a => a.DiagnosticId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure DiagnosticItem
        modelBuilder.Entity<DiagnosticItem>(entity =>
        {
            entity.ToTable("DiagnosticItems");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PhotosJson).HasColumnType("TEXT");
            entity.Property(e => e.CreatedAt).HasDefaultValue(DateTime.UtcNow);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.HasIndex(e => e.DiagnosticId);
            entity.HasIndex(e => e.CriterionId);

            entity.HasOne(e => e.Diagnostic)
                .WithMany(d => d.Items)
                .HasForeignKey(e => e.DiagnosticId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Criterion)
                .WithMany(c => c.DiagnosticItems)
                .HasForeignKey(e => e.CriterionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure CriterionCategory
        modelBuilder.Entity<CriterionCategory>(entity =>
        {
            entity.ToTable("CriterionCategories");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Weight).IsRequired();
            entity.Property(e => e.Order).IsRequired();
            entity.Property(e => e.CreatedAt).HasDefaultValue(DateTime.UtcNow);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.HasIndex(e => e.Order);

            entity.HasMany(e => e.Criteria)
                .WithOne(c => c.Category)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure Criterion
        modelBuilder.Entity<Criterion>(entity =>
        {
            entity.ToTable("Criteria");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Description).IsRequired();
            entity.Property(e => e.MaxScore).HasDefaultValue(10);
            entity.Property(e => e.CreatedAt).HasDefaultValue(DateTime.UtcNow);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.HasIndex(e => e.Code).IsUnique();
            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.Order);

            entity.HasOne(e => e.Category)
                .WithMany(cat => cat.Criteria)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(e => e.DiagnosticItems)
                .WithOne(di => di.Criterion)
                .HasForeignKey(di => di.CriterionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure Alert
        modelBuilder.Entity<Alert>(entity =>
        {
            entity.ToTable("Alerts");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Severity).HasConversion<string>();
            entity.Property(e => e.Message).IsRequired();
            entity.Property(e => e.IsResolved).HasDefaultValue(false);
            entity.Property(e => e.CreatedAt).HasDefaultValue(DateTime.UtcNow);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.HasIndex(e => e.DiagnosticId);
            entity.HasIndex(e => e.CriterionId);
            entity.HasIndex(e => e.Severity);
            entity.HasIndex(e => e.IsResolved);

            entity.HasOne(e => e.Diagnostic)
                .WithMany(d => d.Alerts)
                .HasForeignKey(e => e.DiagnosticId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Criterion)
                .WithMany()
                .HasForeignKey(e => e.CriterionId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ResolvedByUser)
                .WithMany()
                .HasForeignKey(e => e.ResolvedBy)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Configure ApplicationRole (from Identity)
        modelBuilder.Entity<ApplicationRole>(entity =>
        {
            entity.ToTable("AspNetRoles");
        });
    }
}

/// <summary>
/// Custom ApplicationRole extending IdentityRole
/// </summary>
public class ApplicationRole : Microsoft.AspNetCore.Identity.IdentityRole<Guid>
{
    /// <summary>
    /// Role description
    /// </summary>
    public string? Description { get; set; }
}
