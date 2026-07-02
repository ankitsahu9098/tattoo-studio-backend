using Inkcraft.Core.Entities;

namespace Inkcraft.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IBookingRepository Bookings { get; }
    IPortfolioRepository PortfolioItems { get; }
    IReviewRepository Reviews { get; }
    IRepository<PriceTier> PriceTiers { get; }
    IRepository<BlogPost> BlogPosts { get; }
    IRepository<ContactInquiry> ContactInquiries { get; }
    IRepository<ContentSection> ContentSections { get; }
    IRepository<Faq> Faqs { get; }
    IRepository<Artist> Artists { get; }
    IRepository<Admin> Admins { get; }
    Task<int> SaveChangesAsync();
}
