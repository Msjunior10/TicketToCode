using Microsoft.EntityFrameworkCore;
using TicketToCode.Core.Data;

namespace TicketToCode.Api.Endpoints.Booking;

public class GetEventAvailability : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app) => app
        .MapGet("/events/{eventId}/availability", Handle)
        .WithSummary("Get ticket availability for an event");

    public record AvailabilityDto(int EventId, int MaxAttendees, int BookedTickets, int AvailableTickets);

    private static async Task<Results<Ok<AvailabilityDto>, NotFound<string>>> Handle(
        int eventId,
        ApplicationDbContext db)
    {
        var evt = await db.Events.FindAsync(eventId);
        if (evt == null)
        {
            return TypedResults.NotFound("Event not found");
        }

        var bookedTickets = await db.Bookings
            .Where(b => b.EventId == eventId && b.Status == Core.Models.BookingStatus.Confirmed)
            .SumAsync(b => b.NumberOfTickets);

        var availability = new AvailabilityDto(
            eventId,
            evt.MaxAttendees,
            bookedTickets,
            evt.MaxAttendees - bookedTickets
        );

        return TypedResults.Ok(availability);
    }
}
