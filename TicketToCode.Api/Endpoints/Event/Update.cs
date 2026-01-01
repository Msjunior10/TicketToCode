using TicketToCode.Core.Data;
using TicketToCode.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace TicketToCode.Api.Endpoints;

public class UpdateEvent : IEndpoint
{
    // Mapping
    public static void MapEndpoint(IEndpointRouteBuilder app) => app
        .MapPut("/events/{id}", Handle)
        .WithSummary("Update event")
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

    //Logic
    private static async Task<Results<Ok, NotFound, ForbidHttpResult>> Handle(
        int id,
        Request request,
        ApplicationDbContext db,
        HttpContext context)
    {
        if (!context.User.IsInRole(UserRoles.Admin))
        {
            return TypedResults.Forbid();
        }

        var ev = await db.Events.FindAsync(id);
        if (ev == null)
        {
            return TypedResults.NotFound();
        }

        ev.Name = request.Name;
        ev.Description = request.Description;
        ev.Type = request.Type;
        ev.StartTime = request.Start;
        ev.EndTime = request.End;
        ev.MaxAttendees = request.MaxAttendees;

        await db.SaveChangesAsync();

        return TypedResults.Ok();
    }
}
