using TicketToCode.Core.Data;
using TicketToCode.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace TicketToCode.Api.Endpoints;

public class DeleteEvent : IEndpoint
{
    // Mapping
    public static void MapEndpoint(IEndpointRouteBuilder app) => app
        .MapDelete("/events/{id}", Handle)
        .WithSummary("Delete event")
        .RequireAuthorization();

    //Logic
    private static async Task<Results<Ok, NotFound, ForbidHttpResult>> Handle(
        int id,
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

        db.Events.Remove(ev);
        await db.SaveChangesAsync();

        return TypedResults.Ok();
    }
}
