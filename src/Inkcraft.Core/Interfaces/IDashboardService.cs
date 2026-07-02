namespace Inkcraft.Core.Interfaces;

public interface IDashboardService
{
    Task<DashboardStats> GetStatsAsync();
}

public class DashboardStats
{
    public int TotalBookings { get; set; }
    public int PendingBookings { get; set; }
    public int PortfolioCount { get; set; }
    public int ReviewCount { get; set; }
    public double AverageRating { get; set; }
    public int UnreadInquiries { get; set; }
}
