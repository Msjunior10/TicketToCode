using TicketToCode.Core.Data;
using TicketToCode.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace TicketToCode.Api.Endpoints;
public class CreateEvent : IEndpoint
{
    // Mapping
    public static void MapEndpoint(IEndpointRouteBuilder app) => app
        .MapPost("/events", Handle)
        .WithSummary("Create event")
        .RequireAuthorization();

    // Request and Response types
    public record Request(
        string Name,
        string Description,
        EventType Type,
        DateTime Start,
        DateTime End,
        int MaxAttendees
        );
    public record Response(int Id);

    //Logic
    private static async Task<Ok<Response>> Handle(Request request, ApplicationDbContext db, HttpContext context)
    {
        var ev = new Event
        {
            Name = request.Name,
            Description = request.Description,
            Type = request.Type,
            StartTime = request.Start,
            EndTime = request.End,
            MaxAttendees = request.MaxAttendees,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = context.User.Identity?.Name
        };

        db.Events.Add(ev);
        await db.SaveChangesAsync();

        return TypedResults.Ok(new Response(ev.Id));
    }
}

