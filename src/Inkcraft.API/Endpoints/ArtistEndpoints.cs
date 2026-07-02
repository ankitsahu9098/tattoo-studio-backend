using Inkcraft.Core.Entities;
using Inkcraft.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace Inkcraft.API.Endpoints;

public static class ArtistEndpoints
{
    public static void MapArtistEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/artists");

        group.MapGet("/", async (IUnitOfWork uow) =>
        {
            var artists = await uow.Artists.FindAsync(a => a.IsActive);
            return Results.Ok(artists.OrderBy(a => a.DisplayOrder));
        });

        group.MapPost("/", [Authorize] async (IUnitOfWork uow, Artist request) =>
        {
            request.Slug = request.Slug.ToLower().Replace(" ", "-");
            await uow.Artists.AddAsync(request);
            await uow.SaveChangesAsync();
            return Results.Ok(request);
        });

        group.MapPut("/{id:int}", [Authorize] async (IUnitOfWork uow, int id, Artist request) =>
        {
            var artist = await uow.Artists.GetByIdAsync(id);
            if (artist is null) return Results.NotFound();

            artist.Name = request.Name;
            artist.Slug = request.Slug.ToLower().Replace(" ", "-");
            artist.Bio = request.Bio;
            artist.ImageUrl = request.ImageUrl;
            artist.DisplayOrder = request.DisplayOrder;
            artist.IsActive = request.IsActive;

            await uow.Artists.UpdateAsync(artist);
            await uow.SaveChangesAsync();

            return Results.Ok(artist);
        });

        group.MapDelete("/{id:int}", [Authorize] async (IUnitOfWork uow, int id) =>
        {
            var artist = await uow.Artists.GetByIdAsync(id);
            if (artist is null) return Results.NotFound();

            await uow.Artists.DeleteAsync(artist);
            await uow.SaveChangesAsync();

            return Results.NoContent();
        });
    }
}
