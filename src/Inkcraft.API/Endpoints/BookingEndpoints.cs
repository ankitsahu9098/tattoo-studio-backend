using Inkcraft.Core.Entities;
using Inkcraft.Core.Enums;
using Inkcraft.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace Inkcraft.API.Endpoints;

public static class BookingEndpoints
{
    public static void MapBookingEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/bookings");

        group.MapPost("/", async (IUnitOfWork uow, CreateBookingRequest request) =>
        {
            var booking = new Booking
            {
                FullName = request.FullName,
                Email = request.Email,
                Phone = request.Phone,
                Province = request.Province,
                Service = request.Service,
                Artist = request.Artist,
                PreferredDate = DateOnly.Parse(request.PreferredDate),
                PreferredTime = TimeOnly.Parse(request.PreferredTime),
                Placement = request.Placement,
                Message = request.Message,
                Status = BookingStatus.Pending
            };

            await uow.Bookings.AddAsync(booking);
            await uow.SaveChangesAsync();

            return Results.Ok(new { id = booking.Id, message = "Booking request submitted successfully" });
        });

        group.MapGet("/", [Authorize] async (IUnitOfWork uow) =>
        {
            var bookings = await uow.Bookings.GetAllAsync();
            return Results.Ok(bookings);
        });

        group.MapGet("/{id:int}", [Authorize] async (IUnitOfWork uow, int id) =>
        {
            var booking = await uow.Bookings.GetByIdAsync(id);
            return booking is null ? Results.NotFound() : Results.Ok(booking);
        });

        group.MapPut("/{id:int}/status", [Authorize] async (IUnitOfWork uow, int id, string status) =>
        {
            var booking = await uow.Bookings.GetByIdAsync(id);
            if (booking is null) return Results.NotFound();

            if (!Enum.TryParse<BookingStatus>(status, true, out var parsed))
                return Results.BadRequest(new { message = "Invalid status value" });

            booking.Status = parsed;
            booking.UpdatedAt = DateTime.UtcNow;
            await uow.Bookings.UpdateAsync(booking);
            await uow.SaveChangesAsync();

            return Results.Ok(booking);
        });

        group.MapDelete("/{id:int}", [Authorize] async (IUnitOfWork uow, int id) =>
        {
            var booking = await uow.Bookings.GetByIdAsync(id);
            if (booking is null) return Results.NotFound();

            await uow.Bookings.DeleteAsync(booking);
            await uow.SaveChangesAsync();

            return Results.NoContent();
        });
    }
}

public record CreateBookingRequest(
    string FullName, string Email, string Phone, string? Province,
    string Service, string Artist, string PreferredDate,
    string PreferredTime, string Placement, string? Message);
