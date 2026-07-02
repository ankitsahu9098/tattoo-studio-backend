using Inkcraft.Core.Entities;
using Inkcraft.Core.Enums;
using Inkcraft.Core.Interfaces;
using Inkcraft.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inkcraft.Infrastructure.Repositories;

public class BookingRepository : Repository<Booking>, IBookingRepository
{
    public BookingRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Booking>> GetByStatusAsync(BookingStatus status)
        => await _dbSet.Where(b => b.Status == status).ToListAsync();

    public async Task<int> GetPendingCountAsync()
        => await _dbSet.CountAsync(b => b.Status == BookingStatus.Pending);
}
