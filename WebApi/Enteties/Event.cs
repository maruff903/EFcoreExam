using System.ComponentModel.DataAnnotations;

namespace WebApi.Enteties;

public class Event
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Title { get; set; } = "";

    [Required]
    public string Location { get; set; }="";

    public DateTime EventDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
