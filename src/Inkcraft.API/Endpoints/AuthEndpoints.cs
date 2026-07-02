using System.Security.Claims;
using Inkcraft.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace Inkcraft.API.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auth");

        group.MapPost("/login", async (IAuthService auth, LoginRequest request) =>
        {
            try
            {
                var token = await auth.LoginAsync(request.Email, request.Password);
                return Results.Ok(new { token });
            }
            catch (UnauthorizedAccessException)
            {
                return Results.Unauthorized();
            }
        });

        group.MapGet("/me", [Authorize] (HttpContext ctx) =>
        {
            var id = ctx.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = ctx.User.FindFirst(ClaimTypes.Email)?.Value;
            var name = ctx.User.FindFirst(ClaimTypes.Name)?.Value;
            return Results.Ok(new { id, email, name });
        });
    }
}

public record LoginRequest(string Email, string Password);
