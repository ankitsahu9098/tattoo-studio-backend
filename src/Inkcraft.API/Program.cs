using Inkcraft.API.Endpoints;
using Inkcraft.Infrastructure;
using Inkcraft.Infrastructure.Data;
using Inkcraft.Infrastructure.Data.Seed;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Auto-migrate and seed
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await context.Database.MigrateAsync();

    if (!await context.PriceTiers.AnyAsync())
    {
        context.PriceTiers.AddRange(SeedData.PriceTiers);
        context.Artists.AddRange(SeedData.Artists);
        context.Faqs.AddRange(SeedData.Faqs);
        await context.SaveChangesAsync();
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();

// Map Minimal API endpoints
app.MapAuthEndpoints();
app.MapBookingEndpoints();
app.MapPortfolioEndpoints();
app.MapReviewEndpoints();
app.MapPricingEndpoints();
app.MapBlogEndpoints();
app.MapContactEndpoints();
app.MapContentEndpoints();
app.MapFaqEndpoints();
app.MapArtistEndpoints();
app.MapMediaEndpoints();
app.MapDashboardEndpoints();

app.Run();
