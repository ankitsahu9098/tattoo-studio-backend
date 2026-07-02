using Inkcraft.Core.Enums;
using Inkcraft.Core.Interfaces;
using Inkcraft.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Inkcraft.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardStats> GetStatsAsync()
    {
        var totalBookings = await _context.Bookings.CountAsync();
        var pendingBookings = await _context.Bookings.CountAsync(b => b.Status == BookingStatus.Pending);
        var portfolioCount = await _context.PortfolioItems.CountAsync();
        var reviewCount = await _context.Reviews.CountAsync(r => r.IsPublished);
        var averageRating = await _context.Reviews
            .Where(r => r.IsPublished)
            .AverageAsync(r => (double)r.Rating);
        var unreadInquiries = await _context.ContactInquiries.CountAsync(c => !c.IsRead);

        return new DashboardStats
        {
            TotalBookings = totalBookings,
            PendingBookings = pendingBookings,
            PortfolioCount = portfolioCount,
            ReviewCount = reviewCount,
            AverageRating = Math.Round(averageRating, 1),
            UnreadInquiries = unreadInquiries
        };
    }
}
