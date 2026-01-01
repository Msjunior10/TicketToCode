using TicketToCode.Core.Models;

namespace TicketToCode.Core.Data;

// Legacy interface - kept for backward compatibility during migration
// Will be removed once all endpoints are updated to use ApplicationDbContext directly
public interface IDatabase
{
    List<Event> Events { get; set; }
    List<User> Users { get; set; }
}

// Legacy implementation - now uses ApplicationDbContext
// This is a temporary adapter to maintain compatibility
public class Database : IDatabase
{
    private readonly ApplicationDbContext _context;

    public Database(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Event> Events
    {
        get => _context.Events.ToList();
        set { /* Not supported - use _context.Events directly */ }
    }

    public List<User> Users
    {
        get => _context.Users.ToList();
        set { /* Not supported - use _context.Users directly */ }
    }
}
