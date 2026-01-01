using Microsoft.EntityFrameworkCore;
using TicketToCode.Core.Data;
using TicketToCode.Core.Models;

namespace TicketToCode.Api.Endpoints.User;

public class UpdateUser : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app) => app
        .MapPut("/users/{id}", Handle)
        .WithSummary("Update user (role, username, password)")
        .RequireAuthorization();

    public record Request(string Username, string Role, string? Password);

    private static async Task<Results<Ok, NotFound, BadRequest<string>, ForbidHttpResult>> Handle(
        int id,
        Request request,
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

        if (request.Role != UserRoles.Admin && request.Role != UserRoles.User)
        {
            return TypedResults.BadRequest("Invalid role");
        }

        if (!string.Equals(user.Username, request.Username, StringComparison.OrdinalIgnoreCase))
        {
            var exists = await db.Users.AnyAsync(u => u.Username == request.Username && u.Id != id);
            if (exists)
            {
                return TypedResults.BadRequest("Username already exists");
            }
            user.Username = request.Username;
        }

        user.Role = request.Role;

        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        }

        await db.SaveChangesAsync();
        return TypedResults.Ok();
    }
}
