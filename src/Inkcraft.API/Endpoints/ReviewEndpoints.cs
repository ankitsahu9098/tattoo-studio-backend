using Inkcraft.Core.Entities;
using Inkcraft.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace Inkcraft.API.Endpoints;

public static class ReviewEndpoints
{
    public static void MapReviewEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/reviews");

        group.MapGet("/", async (IUnitOfWork uow) =>
        {
            var reviews = await uow.Reviews.GetPublishedAsync();
            return Results.Ok(reviews);
        });

        group.MapPost("/", async (IUnitOfWork uow, CreateReviewRequest request) =>
        {
            var review = new Review
            {
                Name = request.Name,
                Rating = Math.Clamp(request.Rating, 1, 5),
                Comment = request.Comment,
                IsPublished = true
            };

            await uow.Reviews.AddAsync(review);
            await uow.SaveChangesAsync();

            return Results.Ok(review);
        });

        group.MapPut("/{id:int}/reply", [Authorize] async (IUnitOfWork uow, int id, string replyText) =>
        {
            var review = await uow.Reviews.GetByIdAsync(id);
            if (review is null) return Results.NotFound();

            review.ReplyText = replyText;
            await uow.Reviews.UpdateAsync(review);
            await uow.SaveChangesAsync();

            return Results.Ok(review);
        });

        group.MapPut("/{id:int}/publish", [Authorize] async (IUnitOfWork uow, int id) =>
        {
            var review = await uow.Reviews.GetByIdAsync(id);
            if (review is null) return Results.NotFound();

            review.IsPublished = !review.IsPublished;
            await uow.Reviews.UpdateAsync(review);
            await uow.SaveChangesAsync();

            return Results.Ok(review);
        });

        group.MapDelete("/{id:int}", [Authorize] async (IUnitOfWork uow, int id) =>
        {
            var review = await uow.Reviews.GetByIdAsync(id);
            if (review is null) return Results.NotFound();

            await uow.Reviews.DeleteAsync(review);
            await uow.SaveChangesAsync();

            return Results.NoContent();
        });
    }
}

public record CreateReviewRequest(string Name, int Rating, string Comment);
