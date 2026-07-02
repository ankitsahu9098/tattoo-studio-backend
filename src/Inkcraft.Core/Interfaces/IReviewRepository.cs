using Inkcraft.Core.Entities;

namespace Inkcraft.Core.Interfaces;

public interface IReviewRepository : IRepository<Review>
{
    Task<IReadOnlyList<Review>> GetPublishedAsync();
    Task<double> GetAverageRatingAsync();
}
