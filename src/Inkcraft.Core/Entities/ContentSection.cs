namespace Inkcraft.Core.Entities;

public class ContentSection
{
    public int Id { get; set; }
    public string Page { get; set; } = string.Empty;
    public string SectionKey { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
