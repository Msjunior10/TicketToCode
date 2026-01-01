using Microsoft.EntityFrameworkCore;
using TicketToCode.Core.Data;
using TicketToCode.Core.Models;

namespace TicketToCode.Api.Endpoints.Booking;

public class Create : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app) => app
        .MapPost("/bookings", Handle)
        .WithSummary("Create a new booking");

    public record Request(int EventId, int NumberOfTickets, string Username);
    public record Response(int Id, int EventId, string EventName, int NumberOfTickets, DateTime BookingDate, string Status);

    private static async Task<Results<Ok<Response>, BadRequest<string>, NotFound<string>>> Handle(
        Request request,
        ApplicationDbContext db)
    {
        // Validate
        if (request.NumberOfTickets <= 0)
        {
            return TypedResults.BadRequest("Number of tickets must be at least 1");
        }

        // Find user
        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
        if (user == null)
        {
            return TypedResults.NotFound("User not found");
        }

        // Find event
        var evt = await db.Events.FindAsync(request.EventId);
        if (evt == null)
        {
            return TypedResults.NotFound("Event not found");
        }

        // Check if event is in the past
        if (evt.StartTime < DateTime.Now)
        {
            return TypedResults.BadRequest("Cannot book tickets for past events");
        }

        // Check available spots
        var bookedTickets = await db.Bookings
            .Where(b => b.EventId == request.EventId && b.Status == BookingStatus.Confirmed)
            .SumAsync(b => b.NumberOfTickets);

        var availableSpots = evt.MaxAttendees - bookedTickets;
        if (request.NumberOfTickets > availableSpots)
        {
            return TypedResults.BadRequest($"Only {availableSpots} tickets available");
        }

        // Create booking
        var booking = new Core.Models.Booking
        {
            UserId = user.Id,
            EventId = request.EventId,
            NumberOfTickets = request.NumberOfTickets,
            BookingDate = DateTime.UtcNow,
            Status = BookingStatus.Confirmed
        };

        db.Bookings.Add(booking);
        await db.SaveChangesAsync();

        var response = new Response(
            booking.Id,
            evt.Id,
            evt.Name,
            booking.NumberOfTickets,
            booking.BookingDate,
            booking.Status.ToString()
        );

        return TypedResults.Ok(response);
    }
}
