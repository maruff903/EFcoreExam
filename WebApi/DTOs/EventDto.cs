namespace WebApi.DTOs;

public class EventDto
{
    public int Id { get; set; }
    public string Title { get; set; }=string.Empty;
    public string Location { get; set; }=string.Empty;
    public DateTime EventDate { get; set; }
}
