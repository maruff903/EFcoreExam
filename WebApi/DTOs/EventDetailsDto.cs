namespace WebApi.DTOs;

public class EventDetailsDto
{
    public int EventId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public List<AttendeeShortDto> Attendees { get; set; } = new();
}
