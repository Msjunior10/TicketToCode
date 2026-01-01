using TicketToCode.Core.Data;
using TicketToCode.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace TicketToCode.Api.Endpoints.User;

public class GetAllUsers : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app) => app
        .MapGet("/users", Handle)
        .WithSummary("Get all users")
        .RequireAuthorization();

    public record Response(int Id, string Username, string Role, DateTime CreatedAt);

    private static async Task<Results<Ok<List<Response>>, ForbidHttpResult>> Handle(
        ApplicationDbContext db,
        HttpContext context)
    {
        if (!context.User.IsInRole(UserRoles.Admin))
        {
            return TypedResults.Forbid();
        }

        var users = await db.Users
            .OrderBy(u => u.Username)
            .Select(u => new Response(u.Id, u.Username, u.Role, u.CreatedAt))
            .ToListAsync();

        return TypedResults.Ok(users);
    }
}
