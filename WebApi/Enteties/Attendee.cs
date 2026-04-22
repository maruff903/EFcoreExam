using System.ComponentModel.DataAnnotations;

namespace WebApi.Enteties;

public class Attendee
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = null!;

    [Required, MaxLength(150)]
    public string Email { get; set; }="";

    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    public ICollection<Ticket>? Tickets { get; set; }
}
