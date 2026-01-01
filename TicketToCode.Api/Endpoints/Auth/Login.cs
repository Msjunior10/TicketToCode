using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using TicketToCode.Core.Services;

namespace TicketToCode.Api.Endpoints.Auth;

public class Login : IEndpoint
{
    // Mapping
    public static void MapEndpoint(IEndpointRouteBuilder app) => app
        .MapPost("/auth/login", Handle)
        .WithSummary("Login with username and password")
        .AllowAnonymous();

    // Models
    public record Request(string Username, string Password);
    public record Response(string Username, string Role);

    // Logic
    private static async Task<Results<Ok<Response>, NotFound<string>>> Handle(
        Request request,
        IAuthService authService,
        HttpContext context)
    {
        var result = await authService.LoginAsync(request.Username, request.Password);
        if (result == null)
        {
            return TypedResults.NotFound("Invalid username or password");
        }

        // Issue an auth cookie using the configured cookie scheme
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, result.Username),
            new Claim(ClaimTypes.Role, result.Role)
        };

        var identity = new ClaimsIdentity(claims, "Cookies");
        var principal = new ClaimsPrincipal(identity);

        await context.SignInAsync("Cookies", principal, new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
        });

        var response = new Response(result.Username, result.Role);
        return TypedResults.Ok(response);
    }
}