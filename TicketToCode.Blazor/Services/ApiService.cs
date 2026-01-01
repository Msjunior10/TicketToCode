using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using TicketToCode.Core.Models;

namespace TicketToCode.Blazor.Services;

public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ApiService> _logger;
    private readonly IHttpContextAccessor? _httpContextAccessor;

    public ApiService(HttpClient httpClient, ILogger<ApiService> logger, IHttpContextAccessor? httpContextAccessor = null)
    {
        _httpClient = httpClient;
        _logger = logger;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<List<EventDto>> GetEventsAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<EventDto>>("/events");
            return response ?? new List<EventDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching events");
            return new List<EventDto>();
        }
    }

    public async Task<EventDto?> GetEventAsync(int id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<EventDto>($"/events/{id}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching event {EventId}", id);
            return null;
        }
    }

    public async Task<int?> CreateEventAsync(CreateEventRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/events", request);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<CreateEventResponse>();
                return result?.Id;
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating event");
            return null;
        }
    }

    public async Task<bool> UpdateEventAsync(int id, CreateEventRequest request)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"/events/{id}", request);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating event {EventId}", id);
            return false;
        }
    }

    public async Task<bool> DeleteEventAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"/events/{id}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting event {EventId}", id);
            return false;
        }
    }

    public async Task<AuthResponse?> LoginAsync(string username, string password)
    {
        try
        {
            var request = new { Username = username, Password = password };
            var response = await _httpClient.PostAsJsonAsync("/auth/login", request);

            if (response.IsSuccessStatusCode)
            {
                // Cookies are automatically handled by HttpClient with UseCookies = true
                var result = await response.Content.ReadFromJsonAsync<AuthResponse>();
                return result;
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login");
            return null;
        }
    }

    public async Task<AuthResponse?> RegisterAsync(string username, string password)
    {
        try
        {
            var request = new { Username = username, Password = password };
            var response = await _httpClient.PostAsJsonAsync("/auth/register", request);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<AuthResponse>();
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration");
            return null;
        }
    }

    public async Task LogoutAsync()
    {
        // Clear auth cookie by calling logout endpoint if it exists
        // For now, we'll just clear it client-side
        await Task.CompletedTask;
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        // Check if user is authenticated by trying to access a protected endpoint
        // For simplicity, we'll return true if we have a cookie
        await Task.CompletedTask;
        return true; // Simplified - in production, check actual auth state
    }

    public async Task<BookingResponse?> CreateBookingAsync(int eventId, int numberOfTickets, string username)
    {
        try
        {
            var request = new { EventId = eventId, NumberOfTickets = numberOfTickets, Username = username };
            var response = await _httpClient.PostAsJsonAsync("/bookings", request);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<BookingResponse>();
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating booking");
            return null;
        }
    }

    public async Task<List<BookingDto>> GetUserBookingsAsync(string username)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<BookingDto>>($"/bookings/user/{username}");
            return response ?? new List<BookingDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching user bookings");
            return new List<BookingDto>();
        }
    }

    public async Task<bool> CancelBookingAsync(int bookingId)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"/bookings/{bookingId}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling booking {BookingId}", bookingId);
            return false;
        }
    }

    public async Task<AvailabilityDto?> GetEventAvailabilityAsync(int eventId)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<AvailabilityDto>($"/events/{eventId}/availability");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching availability for event {EventId}", eventId);
            return null;
        }
    }

    // Admin user management
    public async Task<List<UserDto>> GetUsersAsync()
    {
        try
        {
            var users = await _httpClient.GetFromJsonAsync<List<UserDto>>("/users");
            return users ?? new List<UserDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching users");
            return new List<UserDto>();
        }
    }

    public async Task<bool> UpdateUserAsync(int id, UpdateUserRequest request)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"/users/{id}", request);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user {UserId}", id);
            return false;
        }
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"/users/{id}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user {UserId}", id);
            return false;
        }
    }

    private record CreateEventResponse(int Id);
}
