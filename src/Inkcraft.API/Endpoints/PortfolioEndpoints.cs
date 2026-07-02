using Inkcraft.Core.Entities;
using Inkcraft.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace Inkcraft.API.Endpoints;

public static class PortfolioEndpoints
{
    public static void MapPortfolioEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/portfolio");

        group.MapGet("/", async (IUnitOfWork uow, string? category) =>
        {
            IReadOnlyList<PortfolioItem> items;
            if (!string.IsNullOrEmpty(category) && category != "all")
                items = await uow.PortfolioItems.GetByCategoryAsync(category);
            else
                items = await uow.PortfolioItems.FindAsync(p => p.IsPublished);

            return Results.Ok(items);
        });

        group.MapGet("/{id:int}", async (IUnitOfWork uow, int id) =>
        {
            var item = await uow.PortfolioItems.GetByIdAsync(id);
            return item is null ? Results.NotFound() : Results.Ok(item);
        });

        group.MapGet("/categories", async (IUnitOfWork uow) =>
        {
            var categories = await uow.PortfolioItems.GetCategoriesAsync();
            return Results.Ok(categories);
        });

        group.MapPost("/", [Authorize] async (IUnitOfWork uow, CreatePortfolioRequest request) =>
        {
            var item = new PortfolioItem
            {
                Title = request.Title,
                Category = request.Category,
                Tags = request.Tags ?? string.Empty,
                ImageUrl = request.ImageUrl,
                Description = request.Description,
                Size = request.Size,
                Duration = request.Duration,
                CompletedDate = request.CompletedDate is not null ? DateOnly.Parse(request.CompletedDate) : null,
                DisplayOrder = request.DisplayOrder
            };

            await uow.PortfolioItems.AddAsync(item);
            await uow.SaveChangesAsync();

            return Results.Ok(item);
        });

        group.MapPut("/{id:int}", [Authorize] async (IUnitOfWork uow, int id, CreatePortfolioRequest request) =>
        {
            var item = await uow.PortfolioItems.GetByIdAsync(id);
            if (item is null) return Results.NotFound();

            item.Title = request.Title;
            item.Category = request.Category;
            item.Tags = request.Tags ?? string.Empty;
            item.ImageUrl = request.ImageUrl;
            item.Description = request.Description;
            item.Size = request.Size;
            item.Duration = request.Duration;
            item.CompletedDate = request.CompletedDate is not null ? DateOnly.Parse(request.CompletedDate) : null;
            item.DisplayOrder = request.DisplayOrder;

            await uow.PortfolioItems.UpdateAsync(item);
            await uow.SaveChangesAsync();

            return Results.Ok(item);
        });

        group.MapDelete("/{id:int}", [Authorize] async (IUnitOfWork uow, int id) =>
        {
            var item = await uow.PortfolioItems.GetByIdAsync(id);
            if (item is null) return Results.NotFound();

            await uow.PortfolioItems.DeleteAsync(item);
            await uow.SaveChangesAsync();

            return Results.NoContent();
        });
    }
}

public record CreatePortfolioRequest(
    string Title, string Category, string? Tags, string ImageUrl,
    string? Description, string? Size, string? Duration,
    string? CompletedDate, int DisplayOrder = 0);
