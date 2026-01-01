using Microsoft.EntityFrameworkCore;
using TicketToCode.Core.Data;
using TicketToCode.Core.Models;

namespace TicketToCode.Api.Endpoints.Booking;

public class GetUserBookings : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app) => app
        .MapGet("/bookings/user/{username}", Handle)
        .WithSummary("Get all bookings for a user");

    public record BookingDto(int Id, int EventId, string EventName, string EventType, DateTime EventDate, int NumberOfTickets, DateTime BookingDate, string Status);

    private static async Task<Results<Ok<List<BookingDto>>, NotFound<string>>> Handle(
        string username,
        ApplicationDbContext db)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == username);
        if (user == null)
        {
            return TypedResults.NotFound("User not found");
        }

        var bookings = await db.Bookings
            .Where(b => b.UserId == user.Id)
            .Include(b => b.Event)
            .OrderByDescending(b => b.BookingDate)
            .Select(b => new BookingDto(
                b.Id,
                b.EventId,
                b.Event!.Name,
                b.Event.Type.ToString(),
                b.Event.StartTime,
                b.NumberOfTickets,
                b.BookingDate,
                b.Status.ToString()
            ))
            .ToListAsync();

        return TypedResults.Ok(bookings);
    }
}
