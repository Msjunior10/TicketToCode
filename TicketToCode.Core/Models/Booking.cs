namespace TicketToCode.Core.Models;

public class Booking
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int EventId { get; set; }
    public int NumberOfTickets { get; set; }
    public DateTime BookingDate { get; set; } = DateTime.UtcNow;
    public BookingStatus Status { get; set; } = BookingStatus.Confirmed;

    // Navigation properties
    public User? User { get; set; }
    public Event? Event { get; set; }
}

public enum BookingStatus
{
    Confirmed = 0,
    Cancelled = 1,
    Pending = 2
}
