using Inkcraft.Core.Entities;
using Inkcraft.Core.Interfaces;
using Inkcraft.Infrastructure.Data;

namespace Inkcraft.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    private IBookingRepository? _bookings;
    private IPortfolioRepository? _portfolioItems;
    private IReviewRepository? _reviews;
    private IRepository<PriceTier>? _priceTiers;
    private IRepository<BlogPost>? _blogPosts;
    private IRepository<ContactInquiry>? _contactInquiries;
    private IRepository<ContentSection>? _contentSections;
    private IRepository<Faq>? _faqs;
    private IRepository<Artist>? _artists;
    private IRepository<Admin>? _admins;

    public IBookingRepository Bookings =>
        _bookings ??= new BookingRepository(_context);

    public IPortfolioRepository PortfolioItems =>
        _portfolioItems ??= new PortfolioRepository(_context);

    public IReviewRepository Reviews =>
        _reviews ??= new ReviewRepository(_context);

    public IRepository<PriceTier> PriceTiers =>
        _priceTiers ??= new Repository<PriceTier>(_context);

    public IRepository<BlogPost> BlogPosts =>
        _blogPosts ??= new Repository<BlogPost>(_context);

    public IRepository<ContactInquiry> ContactInquiries =>
        _contactInquiries ??= new Repository<ContactInquiry>(_context);

    public IRepository<ContentSection> ContentSections =>
        _contentSections ??= new Repository<ContentSection>(_context);

    public IRepository<Faq> Faqs =>
        _faqs ??= new Repository<Faq>(_context);

    public IRepository<Artist> Artists =>
        _artists ??= new Repository<Artist>(_context);

    public IRepository<Admin> Admins =>
        _admins ??= new Repository<Admin>(_context);

    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

    public void Dispose() => _context.Dispose();
}
