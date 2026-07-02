using Inkcraft.Core.Entities;
using Inkcraft.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace Inkcraft.API.Endpoints;

public static class FaqEndpoints
{
    public static void MapFaqEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/faqs");

        group.MapGet("/", async (IUnitOfWork uow) =>
        {
            var faqs = await uow.Faqs.FindAsync(f => f.IsPublished);
            return Results.Ok(faqs.OrderBy(f => f.DisplayOrder));
        });

        group.MapPost("/", [Authorize] async (IUnitOfWork uow, Faq request) =>
        {
            await uow.Faqs.AddAsync(request);
            await uow.SaveChangesAsync();
            return Results.Ok(request);
        });

        group.MapPut("/{id:int}", [Authorize] async (IUnitOfWork uow, int id, Faq request) =>
        {
            var faq = await uow.Faqs.GetByIdAsync(id);
            if (faq is null) return Results.NotFound();

            faq.Question = request.Question;
            faq.Answer = request.Answer;
            faq.DisplayOrder = request.DisplayOrder;
            faq.IsPublished = request.IsPublished;

            await uow.Faqs.UpdateAsync(faq);
            await uow.SaveChangesAsync();

            return Results.Ok(faq);
        });

        group.MapDelete("/{id:int}", [Authorize] async (IUnitOfWork uow, int id) =>
        {
            var faq = await uow.Faqs.GetByIdAsync(id);
            if (faq is null) return Results.NotFound();

            await uow.Faqs.DeleteAsync(faq);
            await uow.SaveChangesAsync();

            return Results.NoContent();
        });
    }
}
