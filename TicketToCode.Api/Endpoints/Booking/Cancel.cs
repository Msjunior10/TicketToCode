using Microsoft.EntityFrameworkCore;
using TicketToCode.Core.Data;
using TicketToCode.Core.Models;

namespace TicketToCode.Api.Endpoints.Booking;

public class Cancel : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app) => app
        .MapDelete("/bookings/{id}", Handle)
        .WithSummary("Cancel a booking");

    private static async Task<Results<Ok<string>, NotFound<string>, BadRequest<string>>> Handle(
        int id,
        ApplicationDbContext db)
    {
        var booking = await db.Bookings
            .Include(b => b.Event)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null)
        {
            return TypedResults.NotFound("Booking not found");
        }

        if (booking.Status == BookingStatus.Cancelled)
        {
            return TypedResults.BadRequest("Booking is already cancelled");
        }

        // Check if event has already started
        if (booking.Event != null && booking.Event.StartTime < DateTime.Now)
        {
            return TypedResults.BadRequest("Cannot cancel booking for an event that has already started");
        }

        booking.Status = BookingStatus.Cancelled;
        await db.SaveChangesAsync();

        return TypedResults.Ok("Booking cancelled successfully");
    }
}
