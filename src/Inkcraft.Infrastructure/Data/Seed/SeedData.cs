using Inkcraft.Core.Entities;

namespace Inkcraft.Infrastructure.Data.Seed;

public static class SeedData
{
    public static readonly PriceTier[] PriceTiers =
    [
        new() { Id = 1, Key = "small", Label = "Small Tattoo", Price = "₹500+", Size = "Up to 2 inches", Features = "Simple Outlines,Black & Grey shading,Fine Line details", EstimatedTime = "30 - 60 MIN", IsPopular = false, DisplayOrder = 1 },
        new() { Id = 2, Key = "medium", Label = "Medium Tattoo", Price = "₹2,000+", Size = "2 - 6 inches", Features = "Detailed Design Sketching,Black & Grey / Realism,Custom shading", EstimatedTime = "1 - 3 HRS", IsPopular = true, DisplayOrder = 2 },
        new() { Id = 3, Key = "portrait", Label = "Portrait Tattoo", Price = "₹5,000+", Size = "Custom Face / Realism", Features = "Hyper-realistic Portraits,Detailed expression capture,Black & Grey shading", EstimatedTime = "3 - 6 HRS", IsPopular = false, DisplayOrder = 3 },
        new() { Id = 4, Key = "sleeve", Label = "Sleeve Tattoo", Price = "₹10,000+", Size = "Full Sleeve / Leg Piece", Features = "Multi-Session Coverage,Highly Detailed Composition,Seamless sleeve integration", EstimatedTime = "10+ HRS", IsPopular = false, DisplayOrder = 4 },
        new() { Id = 5, Key = "coverup", Label = "Cover-up Tattoo", Price = "Consultation", Size = "Required", Features = "Before/After analysis,Custom overlap layout,Old ink masking expertise", EstimatedTime = "Custom session plans", IsPopular = false, DisplayOrder = 5 }
    ];

    public static readonly Artist[] Artists =
    [
        new() { Id = 1, Name = "Alex Inkcraft", Slug = "alex", Bio = "Master Artist with over 10 years of experience.", DisplayOrder = 1, IsActive = true },
        new() { Id = 2, Name = "Marcus Vane", Slug = "marcus", Bio = "Fine Line specialist with a passion for delicate work.", DisplayOrder = 2, IsActive = true },
        new() { Id = 3, Name = "Elena Rostova", Slug = "elena", Bio = "Realism specialist capturing lifelike portraits.", DisplayOrder = 3, IsActive = true }
    ];

    public static readonly Faq[] Faqs =
    [
        new() { Id = 1, Question = "Does it hurt?", Answer = "Tattoo pain varies depending on placement and your personal tolerance. Generally, areas with more muscle or fat hurt less, while bony areas are more sensitive.", DisplayOrder = 1 },
        new() { Id = 2, Question = "Is it safe?", Answer = "Yes, your safety is our priority. We use single-use pre-sterilized needles and hospital-grade sterilization.", DisplayOrder = 2 },
        new() { Id = 3, Question = "How do I book an appointment?", Answer = "Click 'Book Appointment' in the navigation or fill out the reservation form on our Order page.", DisplayOrder = 3 },
        new() { Id = 4, Question = "How much will my tattoo cost?", Answer = "Pricing depends on size and complexity. Small starts at ₹500, medium at ₹2,000, and custom sleeves are session-based.", DisplayOrder = 4 },
        new() { Id = 5, Question = "How long does it take to heal?", Answer = "Outer skin heals in 2-3 weeks, deeper layers take a few months. Follow our aftercare guide.", DisplayOrder = 5 }
    ];
}
