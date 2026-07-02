using Inkcraft.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace Inkcraft.API.Endpoints;

public static class PricingEndpoints
{
    public static void MapPricingEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/pricing");

        group.MapGet("/", async (IUnitOfWork uow) =>
        {
            var prices = await uow.PriceTiers.GetAllAsync();
            return Results.Ok(prices.OrderBy(p => p.DisplayOrder));
        });

        group.MapPut("/", [Authorize] async (IUnitOfWork uow, UpdatePricesRequest request) =>
        {
            var existing = await uow.PriceTiers.GetAllAsync();

            foreach (var entry in request.Prices)
            {
                var tier = existing.FirstOrDefault(p => p.Key == entry.Key);
                if (tier is not null)
                {
                    tier.Price = entry.Price;
                    tier.Label = entry.Label ?? tier.Label;
                    tier.Size = entry.Size ?? tier.Size;
                    tier.Features = entry.Features ?? tier.Features;
                    tier.EstimatedTime = entry.EstimatedTime ?? tier.EstimatedTime;
                    tier.IsPopular = entry.IsPopular;
                    tier.UpdatedAt = DateTime.UtcNow;
                    await uow.PriceTiers.UpdateAsync(tier);
                }
            }

            await uow.SaveChangesAsync();
            return Results.Ok(new { message = "Prices updated successfully" });
        });
    }
}

public record UpdatePricesRequest(List<PriceEntry> Prices);
public record PriceEntry(string Key, string Price, string? Label, string? Size, string? Features, string? EstimatedTime, bool IsPopular = false);
