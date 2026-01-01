namespace TicketToCode.Blazor.Services;

public class AuthStateService
{
    public string? Username { get; set; }
    public string? Role { get; set; }
    public bool IsAuthenticated => !string.IsNullOrEmpty(Username);

    public event Action? OnAuthStateChanged;

    public void SetAuthState(string username, string role)
    {
        Username = username;
        Role = role;
        OnAuthStateChanged?.Invoke();
    }

    public void ClearAuthState()
    {
        Username = null;
        Role = null;
        OnAuthStateChanged?.Invoke();
    }

    public bool IsAdmin => Role == "Admin";
}
