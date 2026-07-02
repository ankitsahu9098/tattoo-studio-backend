using Inkcraft.Core.Entities;
using Inkcraft.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace Inkcraft.API.Endpoints;

public static class ContentEndpoints
{
    public static void MapContentEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/content");

        group.MapGet("/{page}", async (IUnitOfWork uow, string page) =>
        {
            var sections = await uow.ContentSections.FindAsync(s => s.Page == page);
            return Results.Ok(sections.ToDictionary(s => s.SectionKey, s => s.Content));
        });

        group.MapPut("/{page}/{sectionKey}", [Authorize] async (IUnitOfWork uow, string page, string sectionKey, string content) =>
        {
            var sections = await uow.ContentSections.FindAsync(s => s.Page == page && s.SectionKey == sectionKey);
            var section = sections.FirstOrDefault();

            if (section is null)
            {
                section = new ContentSection
                {
                    Page = page,
                    SectionKey = sectionKey,
                    Content = content
                };
                await uow.ContentSections.AddAsync(section);
            }
            else
            {
                section.Content = content;
                section.UpdatedAt = DateTime.UtcNow;
                await uow.ContentSections.UpdateAsync(section);
            }

            await uow.SaveChangesAsync();
            return Results.Ok(section);
        });
    }
}
