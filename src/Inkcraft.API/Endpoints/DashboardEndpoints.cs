using Inkcraft.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace Inkcraft.API.Endpoints;

public static class DashboardEndpoints
{
    public static void MapDashboardEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/dashboard").RequireAuthorization();

        group.MapGet("/stats", async (IDashboardService dashboard) =>
        {
            var stats = await dashboard.GetStatsAsync();
            return Results.Ok(stats);
        });
    }
}
