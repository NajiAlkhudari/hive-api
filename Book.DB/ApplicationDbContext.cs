using System.Linq.Expressions;
using Book.DB.Models;
using Book.DB.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Book.DB;

public class ApplicationDbContext : DbContext
{
    private readonly ICurrentTenantService? _currentTenantService;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ICurrentTenantService? currentTenantService = null) : base(options)
    {
        _currentTenantService = currentTenantService;
    }

    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<VendorProfile> VendorProfiles { get; set; }
    public DbSet<Boook> Boooks { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<ServiceAvailability> ServiceAvailabilities { get; set; }
    public DbSet<BlockedSlots> BlockedSlots { get; set; }
    public DbSet<Rating> Ratings { get; set; }
    public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }

    private Guid? CurrentTenantId => _currentTenantService?.TenantId;
    private bool HasTenantContext => _currentTenantService?.HasTenant == true;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Tenant>(builder =>
        {
            builder.Property(t => t.Name)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(t => t.Slug)
                .HasMaxLength(128)
                .IsRequired();

            builder.HasIndex(t => t.Slug)
                .IsUnique();
        });

        ConfigureTenantEntity(modelBuilder.Entity<User>());
        ConfigureTenantEntity(modelBuilder.Entity<Client>());
        ConfigureTenantEntity(modelBuilder.Entity<VendorProfile>());
        ConfigureTenantEntity(modelBuilder.Entity<Service>());
        ConfigureTenantEntity(modelBuilder.Entity<ServiceAvailability>());
        ConfigureTenantEntity(modelBuilder.Entity<BlockedSlots>());
        ConfigureTenantEntity(modelBuilder.Entity<Boook>());
        ConfigureTenantEntity(modelBuilder.Entity<Rating>());
        ConfigureTenantEntity(modelBuilder.Entity<PasswordResetToken>());

        modelBuilder.Entity<User>()
            .HasOne(u => u.Client)
            .WithMany()
            .HasForeignKey(u => new { u.TenantId, u.ClientId })
            .HasPrincipalKey(c => new { c.TenantId, c.Id })
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<VendorProfile>()
            .HasOne(v => v.User)
            .WithOne(u => u.VendorProfile)
            .HasForeignKey<VendorProfile>(v => new { v.TenantId, v.UserId })
            .HasPrincipalKey<User>(u => new { u.TenantId, u.Id })
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Service>()
            .HasOne(s => s.User)
            .WithMany(u => u.ApprovedServices)
            .HasForeignKey(s => new { s.TenantId, s.UserId })
            .HasPrincipalKey(u => new { u.TenantId, u.Id })
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Service>()
            .HasOne(s => s.VendorProfile)
            .WithMany(v => v.Services)
            .HasForeignKey(s => new { s.TenantId, s.VendorProfileId })
            .HasPrincipalKey(v => new { v.TenantId, v.Id })
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ServiceAvailability>()
            .HasOne(sa => sa.Service)
            .WithMany(s => s.ServiceAvailabilities)
            .HasForeignKey(sa => new { sa.TenantId, sa.ServiceId })
            .HasPrincipalKey(s => new { s.TenantId, s.Id })
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<BlockedSlots>()
            .HasOne(bs => bs.VendorProfile)
            .WithMany(v => v.BlockedSlots)
            .HasForeignKey(bs => new { bs.TenantId, bs.VendorProfileId })
            .HasPrincipalKey(v => new { v.TenantId, v.Id })
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Boook>()
            .HasOne(b => b.Client)
            .WithMany(c => c.Bookings)
            .HasForeignKey(b => new { b.TenantId, b.ClientId })
            .HasPrincipalKey(c => new { c.TenantId, c.Id })
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Boook>()
            .HasOne(b => b.Service)
            .WithMany(s => s.Bookings)
            .HasForeignKey(b => new { b.TenantId, b.ServiceId })
            .HasPrincipalKey(s => new { s.TenantId, s.Id })
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Rating>()
            .HasOne(r => r.VendorProfile)
            .WithMany(v => v.Ratings)
            .HasForeignKey(r => new { r.TenantId, r.VendorProfileId })
            .HasPrincipalKey(v => new { v.TenantId, v.Id })
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Rating>()
            .HasOne(r => r.Client)
            .WithMany(c => c.Ratings)
            .HasForeignKey(r => new { r.TenantId, r.ClientId })
            .HasPrincipalKey(c => new { c.TenantId, c.Id })
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Rating>()
            .HasOne(r => r.Service)
            .WithMany(s => s.Ratings)
            .HasForeignKey(r => new { r.TenantId, r.ServiceId })
            .HasPrincipalKey(s => new { s.TenantId, s.Id })
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PasswordResetToken>()
            .HasOne(p => p.User)
            .WithMany()
            .HasForeignKey(p => new { p.TenantId, p.UserId })
            .HasPrincipalKey(u => new { u.TenantId, u.Id })
            .OnDelete(DeleteBehavior.Cascade);
    }

    public override int SaveChanges()
    {
        ApplyTenantMetadata();
        return base.SaveChanges();
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyTenantMetadata();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyTenantMetadata();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ApplyTenantMetadata();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void ConfigureTenantEntity<TEntity>(EntityTypeBuilder<TEntity> builder)
        where TEntity : class, ITenantScopedEntity
    {
        builder.HasAlternateKey(e => new { e.TenantId, e.Id });

        builder.Property(e => e.TenantId)
            .IsRequired();

        builder.Property(e => e.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(e => e.UpdatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        builder.HasIndex(e => e.TenantId);

        builder.HasOne<Tenant>()
            .WithMany()
            .HasForeignKey(e => e.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(BuildTenantFilter<TEntity>());
    }

    private Expression<Func<TEntity, bool>> BuildTenantFilter<TEntity>()
        where TEntity : class, ITenantScopedEntity
    {
        return entity => !HasTenantContext || entity.TenantId == CurrentTenantId;
    }

    private void ApplyTenantMetadata()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<ITenantScopedEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity.CreatedAt == default)
                {
                    entry.Entity.CreatedAt = now;
                }

                entry.Entity.UpdatedAt = now;

                if (HasTenantContext && entry.Entity.TenantId == Guid.Empty && CurrentTenantId.HasValue)
                {
                    entry.Entity.TenantId = CurrentTenantId.Value;
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(entity => entity.CreatedAt).IsModified = false;
                entry.Entity.UpdatedAt = now;

                if (HasTenantContext && entry.Entity.TenantId == Guid.Empty && CurrentTenantId.HasValue)
                {
                    entry.Entity.TenantId = CurrentTenantId.Value;
                }
            }
        }
    }
}
