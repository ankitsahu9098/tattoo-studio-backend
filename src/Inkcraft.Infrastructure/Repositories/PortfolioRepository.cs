using Inkcraft.Core.Entities;
using Inkcraft.Core.Interfaces;
using Inkcraft.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inkcraft.Infrastructure.Repositories;

public class PortfolioRepository : Repository<PortfolioItem>, IPortfolioRepository
{
    public PortfolioRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<PortfolioItem>> GetByCategoryAsync(string category)
        => await _dbSet.Where(p => p.Category == category && p.IsPublished).ToListAsync();

    public async Task<IReadOnlyList<string>> GetCategoriesAsync()
        => await _dbSet.Where(p => p.IsPublished).Select(p => p.Category).Distinct().ToListAsync();
}
