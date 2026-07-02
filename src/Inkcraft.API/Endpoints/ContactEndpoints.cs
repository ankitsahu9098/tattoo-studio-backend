using Inkcraft.Core.Entities;
using Inkcraft.Core.Enums;
using Inkcraft.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace Inkcraft.API.Endpoints;

public static class ContactEndpoints
{
    public static void MapContactEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/contact");

        group.MapPost("/", async (IUnitOfWork uow, CreateContactRequest request) =>
        {
            if (!Enum.TryParse<ContactSubject>(request.Subject, true, out var subject))
                subject = ContactSubject.General;

            var inquiry = new ContactInquiry
            {
                FullName = request.FullName,
                Email = request.Email,
                Phone = request.Phone,
                Subject = subject,
                Message = request.Message
            };

            await uow.ContactInquiries.AddAsync(inquiry);
            await uow.SaveChangesAsync();

            return Results.Ok(new { message = "Message sent successfully" });
        });

        group.MapGet("/", [Authorize] async (IUnitOfWork uow) =>
        {
            var inquiries = await uow.ContactInquiries.GetAllAsync();
            return Results.Ok(inquiries.OrderByDescending(i => i.CreatedAt));
        });

        group.MapGet("/{id:int}", [Authorize] async (IUnitOfWork uow, int id) =>
        {
            var inquiry = await uow.ContactInquiries.GetByIdAsync(id);
            return inquiry is null ? Results.NotFound() : Results.Ok(inquiry);
        });

        group.MapPut("/{id:int}/read", [Authorize] async (IUnitOfWork uow, int id) =>
        {
            var inquiry = await uow.ContactInquiries.GetByIdAsync(id);
            if (inquiry is null) return Results.NotFound();

            inquiry.IsRead = true;
            await uow.ContactInquiries.UpdateAsync(inquiry);
            await uow.SaveChangesAsync();

            return Results.Ok(inquiry);
        });

        group.MapDelete("/{id:int}", [Authorize] async (IUnitOfWork uow, int id) =>
        {
            var inquiry = await uow.ContactInquiries.GetByIdAsync(id);
            if (inquiry is null) return Results.NotFound();

            await uow.ContactInquiries.DeleteAsync(inquiry);
            await uow.SaveChangesAsync();

            return Results.NoContent();
        });
    }
}

public record CreateContactRequest(
    string FullName, string Email, string? Phone,
    string Subject, string Message);
