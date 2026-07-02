using Inkcraft.Core.Enums;

namespace Inkcraft.Core.Entities;

public class Booking
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Province { get; set; }
    public string Service { get; set; } = string.Empty;
    public string Artist { get; set; } = string.Empty;
    public DateOnly PreferredDate { get; set; }
    public TimeOnly PreferredTime { get; set; }
    public string Placement { get; set; } = string.Empty;
    public string? Message { get; set; }
    public string? ReferenceImageUrl { get; set; }
    public bool DepositPaid { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
