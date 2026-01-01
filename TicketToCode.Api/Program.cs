using TicketToCode.Api.Endpoints;
using TicketToCode.Core.Data;
using TicketToCode.Core.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// Default mapping is /openapi/v1.json
builder.Services.AddOpenApi();

// Add Entity Framework
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=(localdb)\\mssqllocaldb;Database=TicketToCodeDb;Trusted_Connection=True;MultipleActiveResultSets=true";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Legacy database adapter for backward compatibility
builder.Services.AddScoped<IDatabase, Database>();

// Add services
builder.Services.AddScoped<IAuthService, AuthService>();

// Add cookie authentication
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.Cookie.Name = "auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax; // Changed from Strict to allow cross-origin requests
    });

builder.Services.AddAuthorization();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorApp", policy =>
    {
        policy.WithOrigins("https://localhost:5001", "http://localhost:5000", "http://localhost:5116", "https://localhost:7116")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Todo: consider scalar? https://youtu.be/Tx49o-5tkis?feature=shared
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
        options.DefaultModelsExpandDepth(-1);
    });
}

app.UseHttpsRedirection();

// Use CORS
app.UseCors("AllowBlazorApp");

app.UseAuthentication();
app.UseAuthorization();

// Map all endpoints manually
TicketToCode.Api.Endpoints.Auth.Login.MapEndpoint(app);
TicketToCode.Api.Endpoints.Auth.Register.MapEndpoint(app);
GetAllEvents.MapEndpoint(app);
GetEvent.MapEndpoint(app);
CreateEvent.MapEndpoint(app);
UpdateEvent.MapEndpoint(app);
DeleteEvent.MapEndpoint(app);
TicketToCode.Api.Endpoints.Booking.Create.MapEndpoint(app);
TicketToCode.Api.Endpoints.Booking.GetUserBookings.MapEndpoint(app);
TicketToCode.Api.Endpoints.Booking.Cancel.MapEndpoint(app);
TicketToCode.Api.Endpoints.Booking.GetEventAvailability.MapEndpoint(app);
TicketToCode.Api.Endpoints.User.GetAllUsers.MapEndpoint(app);
TicketToCode.Api.Endpoints.User.UpdateUser.MapEndpoint(app);
TicketToCode.Api.Endpoints.User.DeleteUser.MapEndpoint(app);

app.Run();

