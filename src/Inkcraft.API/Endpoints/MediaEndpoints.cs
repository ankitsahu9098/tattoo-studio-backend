using Inkcraft.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace Inkcraft.API.Endpoints;

public static class MediaEndpoints
{
    public static void MapMediaEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/media").RequireAuthorization();

        group.MapPost("/upload", [Authorize] async (IMediaService media, IFormFile file) =>
        {
            if (file is null || file.Length == 0)
                return Results.BadRequest(new { message = "No file provided" });

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                return Results.BadRequest(new { message = "Invalid file type. Allowed: jpg, jpeg, png, webp" });

            await using var stream = file.OpenReadStream();
            var url = await media.UploadAsync(stream, file.FileName, file.ContentType);

            return Results.Ok(new { url });
        }).DisableAntiforgery();

        group.MapDelete("/{fileName}", [Authorize] async (IMediaService media, string fileName) =>
        {
            await media.DeleteAsync(fileName);
            return Results.NoContent();
        });
    }
}
