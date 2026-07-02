namespace Inkcraft.Core.Entities;

public class PriceTier
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Price { get; set; } = string.Empty;
    public string? Size { get; set; }
    public string? Features { get; set; }
    public string? EstimatedTime { get; set; }
    public bool IsPopular { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
