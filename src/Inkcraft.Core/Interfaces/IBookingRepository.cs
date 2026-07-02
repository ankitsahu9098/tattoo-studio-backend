using Inkcraft.Core.Entities;
using Inkcraft.Core.Enums;

namespace Inkcraft.Core.Interfaces;

public interface IBookingRepository : IRepository<Booking>
{
    Task<IReadOnlyList<Booking>> GetByStatusAsync(BookingStatus status);
    Task<int> GetPendingCountAsync();
}
