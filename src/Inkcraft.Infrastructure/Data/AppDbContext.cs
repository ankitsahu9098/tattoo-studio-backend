using Inkcraft.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inkcraft.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<PortfolioItem> PortfolioItems => Set<PortfolioItem>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<PriceTier> PriceTiers => Set<PriceTier>();
    public DbSet<BlogPost> BlogPosts => Set<BlogPost>();
    public DbSet<ContactInquiry> ContactInquiries => Set<ContactInquiry>();
    public DbSet<ContentSection> ContentSections => Set<ContentSection>();
    public DbSet<Faq> Faqs => Set<Faq>();
    public DbSet<Artist> Artists => Set<Artist>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
