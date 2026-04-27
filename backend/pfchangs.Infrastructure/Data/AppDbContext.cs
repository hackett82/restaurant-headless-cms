using Microsoft.EntityFrameworkCore;
using PFChangs.Core.Entities;

namespace PFChangs.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Page> Pages => Set<Page>();
    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<AuditLogEntry> AuditLog => Set<AuditLogEntry>();
    public DbSet<SearchConfig> SearchConfig => Set<SearchConfig>();
    public DbSet<CarouselSlide> CarouselSlides => Set<CarouselSlide>();
    public DbSet<LtoSection> LtoSections => Set<LtoSection>();
    public DbSet<LtoItem> LtoItems => Set<LtoItem>();
    public DbSet<FoodCategory> FoodCategories => Set<FoodCategory>();
    public DbSet<FoodItem> FoodItems => Set<FoodItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Page>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Slug).HasMaxLength(200).IsRequired();
            e.Property(p => p.Title).HasMaxLength(500).IsRequired();
            e.HasIndex(p => p.Slug).IsUnique();
        });

        modelBuilder.Entity<Promotion>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Title).HasMaxLength(500).IsRequired();
            e.Property(p => p.Domain).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<AuditLogEntry>(e =>
        {
            e.HasKey(a => a.Id);
            e.Property(a => a.Action).HasMaxLength(100).IsRequired();
            e.Property(a => a.EntityType).HasMaxLength(100).IsRequired();
            e.Property(a => a.EntityId).HasMaxLength(100);
            e.Property(a => a.PerformedBy).HasMaxLength(500);
            e.Property(a => a.Detail).HasMaxLength(1000);
            e.HasIndex(a => a.PerformedAt);
        });

        modelBuilder.Entity<SearchConfig>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.MaxResultsPerCategory).HasDefaultValue(10);
            e.Property(s => s.MinQueryLength).HasDefaultValue(2);
        });

        modelBuilder.Entity<CarouselSlide>(e =>
        {
            e.HasKey(s => s.Id);
            e.HasIndex(s => s.SlotIndex).IsUnique();
            e.Property(s => s.HeroHeadline).HasMaxLength(300);
            e.Property(s => s.HeroSubheading).HasMaxLength(1000);
            e.Property(s => s.PrimaryCTAText).HasMaxLength(100);
            e.Property(s => s.PrimaryCTAUrl).HasMaxLength(500);
            e.Property(s => s.SecondaryCTAText).HasMaxLength(100);
            e.Property(s => s.SecondaryCTAUrl).HasMaxLength(500);
            e.Property(s => s.BackgroundImageUrl).HasMaxLength(1000);
            e.Property(s => s.BackgroundVideoUrl).HasMaxLength(1000);
            e.Property(s => s.TextPlacement).HasMaxLength(20).HasDefaultValue("TopCenter");
            e.Property(s => s.ButtonPlacement).HasMaxLength(20).HasDefaultValue("Center");
        });

        modelBuilder.Entity<LtoSection>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.ImagePosition).HasMaxLength(20).HasDefaultValue("above");
            e.Property(s => s.Title).HasMaxLength(300).IsRequired();
            e.Property(s => s.SubheadLine1).HasMaxLength(500);
            e.Property(s => s.SubheadLine2).HasMaxLength(500);
        });

        modelBuilder.Entity<LtoItem>(e =>
        {
            e.HasKey(i => i.Id);
            e.HasIndex(i => i.SortOrder).IsUnique();
            e.Property(i => i.Name).HasMaxLength(300);
            e.Property(i => i.ImageUrl).HasMaxLength(1000);
            e.Property(i => i.OrderNowUrl).HasMaxLength(500);
            e.Property(i => i.SeeDetailsUrl).HasMaxLength(500);
        });

        modelBuilder.Entity<FoodCategory>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Name).HasMaxLength(300).IsRequired();
            e.Property(c => c.Slug).HasMaxLength(200).IsRequired();
            e.Property(c => c.Description).HasMaxLength(1000);
            e.HasIndex(c => c.Slug).IsUnique();
            e.HasMany(c => c.Items)
             .WithOne(i => i.Category)
             .HasForeignKey(i => i.FoodCategoryId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<FoodItem>(e =>
        {
            e.HasKey(i => i.Id);
            e.Property(i => i.Name).HasMaxLength(300).IsRequired();
            e.Property(i => i.Slug).HasMaxLength(200);
            e.Property(i => i.Description).HasMaxLength(500);
            e.Property(i => i.ImageUrl).HasMaxLength(1000);
            e.Property(i => i.OloUrl).HasMaxLength(500);
        });
    }
}
