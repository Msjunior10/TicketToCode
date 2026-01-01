using TicketToCode.Core.Data;
using TicketToCode.Core.Models;

namespace TicketToCode.Api.Endpoints.User;

public class DeleteUser : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app) => app
        .MapDelete("/users/{id}", Handle)
        .WithSummary("Delete user")
        .RequireAuthorization();

    private static async Task<Results<Ok, NotFound, BadRequest<string>, ForbidHttpResult>> Handle(
        int id,
        ApplicationDbContext db,
        HttpContext context)
    {
        if (!context.User.IsInRole(UserRoles.Admin))
        {
            return TypedResults.Forbid();
        }

        var user = await db.Users.FindAsync(id);
        if (user == null)
        {
            return TypedResults.NotFound();
        }

        var currentUsername = context.User.Identity?.Name;
        if (string.Equals(user.Username, currentUsername, StringComparison.OrdinalIgnoreCase))
        {
            return TypedResults.BadRequest("You cannot delete your own account while logged in.");
        }

        db.Users.Remove(user);
        await db.SaveChangesAsync();

        return TypedResults.Ok();
    }
}
