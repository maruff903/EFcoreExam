using WebApi.DTOs;

namespace WebApi.Interfaces;

public interface IEventService
{
    Task<ApiResponse<EventDto>> CreateEventAsync(EventCreatDto dto);
    Task<ApiResponse<List<EventDto>>> GetAllEventAsync();
    Task<ApiResponse<EventDetailsDto>> GetEventByIdAsync(int id);
}
