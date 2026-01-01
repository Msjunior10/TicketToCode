using TicketToCode.Core.Models;

namespace TicketToCode.Blazor.Services;

public interface IApiService
{
    Task<List<EventDto>> GetEventsAsync();
    Task<EventDto?> GetEventAsync(int id);
    Task<int?> CreateEventAsync(CreateEventRequest request);
    Task<bool> UpdateEventAsync(int id, CreateEventRequest request);
    Task<bool> DeleteEventAsync(int id);
    Task<AuthResponse?> LoginAsync(string username, string password);
    Task<AuthResponse?> RegisterAsync(string username, string password);
    Task LogoutAsync();
    Task<bool> IsAuthenticatedAsync();

    // Booking methods
    Task<BookingResponse?> CreateBookingAsync(int eventId, int numberOfTickets, string username);
    Task<List<BookingDto>> GetUserBookingsAsync(string username);
    Task<bool> CancelBookingAsync(int bookingId);
    Task<AvailabilityDto?> GetEventAvailabilityAsync(int eventId);

    // Admin user management
    Task<List<UserDto>> GetUsersAsync();
    Task<bool> UpdateUserAsync(int id, UpdateUserRequest request);
    Task<bool> DeleteUserAsync(int id);
}

public record EventDto(
    int Id,
    string Name,
    string Description,
    EventType Type,
    DateTime Start,
    DateTime End,
    int MaxAttendees
);

public record CreateEventRequest(
    string Name,
    string Description,
    EventType Type,
    DateTime Start,
    DateTime End,
    int MaxAttendees
);

public record AuthResponse(string Username, string Role);

public record BookingResponse(int Id, int EventId, string EventName, int NumberOfTickets, DateTime BookingDate, string Status);

public record BookingDto(int Id, int EventId, string EventName, string EventType, DateTime EventDate, int NumberOfTickets, DateTime BookingDate, string Status);

public record AvailabilityDto(int EventId, int MaxAttendees, int BookedTickets, int AvailableTickets);

public record UserDto(int Id, string Username, string Role, DateTime CreatedAt);
public record UpdateUserRequest(string Username, string Role, string? Password);
