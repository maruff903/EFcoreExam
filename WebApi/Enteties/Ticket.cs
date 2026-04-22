namespace WebApi.Enteties;

public class Ticket
{
    public int Id { get; set; }

    public int EventId { get; set; }
    public int AttendeeId { get; set; }

    public DateTime PurchasedAt { get; set; } = DateTime.UtcNow;
    public decimal Price { get; set; }

    public Event? Event { get; set; }
    public Attendee? Attendee { get; set; }
}
