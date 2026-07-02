using Inkcraft.Core.Entities;
using Inkcraft.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace Inkcraft.API.Endpoints;

public static class BlogEndpoints
{
    public static void MapBlogEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/blog");

        group.MapGet("/", async (IUnitOfWork uow) =>
        {
            var posts = await uow.BlogPosts.FindAsync(p => p.IsPublished);
            return Results.Ok(posts.OrderByDescending(p => p.PublishedDate));
        });

        group.MapGet("/{slug}", async (IUnitOfWork uow, string slug) =>
        {
            var posts = await uow.BlogPosts.FindAsync(p => p.Slug == slug);
            var post = posts.FirstOrDefault();
            return post is null ? Results.NotFound() : Results.Ok(post);
        });

        group.MapPost("/", [Authorize] async (IUnitOfWork uow, BlogPost request) =>
        {
            request.Slug = request.Slug.ToLower().Replace(" ", "-");
            request.CreatedAt = DateTime.UtcNow;
            request.PublishedDate = request.PublishedDate == default ? DateTime.UtcNow : request.PublishedDate;

            await uow.BlogPosts.AddAsync(request);
            await uow.SaveChangesAsync();

            return Results.Ok(request);
        });

        group.MapPut("/{id:int}", [Authorize] async (IUnitOfWork uow, int id, BlogPost request) =>
        {
            var post = await uow.BlogPosts.GetByIdAsync(id);
            if (post is null) return Results.NotFound();

            post.Title = request.Title;
            post.Slug = request.Slug.ToLower().Replace(" ", "-");
            post.Description = request.Description;
            post.Content = request.Content;
            post.ImageUrl = request.ImageUrl;
            post.PublishedDate = request.PublishedDate;
            post.IsPublished = request.IsPublished;

            await uow.BlogPosts.UpdateAsync(post);
            await uow.SaveChangesAsync();

            return Results.Ok(post);
        });

        group.MapDelete("/{id:int}", [Authorize] async (IUnitOfWork uow, int id) =>
        {
            var post = await uow.BlogPosts.GetByIdAsync(id);
            if (post is null) return Results.NotFound();

            await uow.BlogPosts.DeleteAsync(post);
            await uow.SaveChangesAsync();

            return Results.NoContent();
        });
    }
}
