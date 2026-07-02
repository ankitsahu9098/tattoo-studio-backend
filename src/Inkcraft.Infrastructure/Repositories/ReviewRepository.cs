using Inkcraft.Core.Entities;
using Inkcraft.Core.Interfaces;
using Inkcraft.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inkcraft.Infrastructure.Repositories;

public class ReviewRepository : Repository<Review>, IReviewRepository
{
    public ReviewRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Review>> GetPublishedAsync()
        => await _dbSet.Where(r => r.IsPublished).ToListAsync();

    public async Task<double> GetAverageRatingAsync()
        => await _dbSet.Where(r => r.IsPublished).AverageAsync(r => (double)r.Rating);
}
