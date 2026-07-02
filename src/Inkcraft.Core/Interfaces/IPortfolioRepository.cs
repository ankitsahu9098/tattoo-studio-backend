using Inkcraft.Core.Entities;

namespace Inkcraft.Core.Interfaces;

public interface IPortfolioRepository : IRepository<PortfolioItem>
{
    Task<IReadOnlyList<PortfolioItem>> GetByCategoryAsync(string category);
    Task<IReadOnlyList<string>> GetCategoriesAsync();
}
