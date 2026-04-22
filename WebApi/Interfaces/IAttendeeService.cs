using WebApi.DTOs;

namespace WebApi.Interfaces;

public interface IAttendeeService
{
    Task<ApiResponse<AttendeeDto>> CreateAttendeeAsync(AttendeeCreateDto dto);
    Task<ApiResponse<List<AttendeeDto>>> GetAllAttendeeAsync();
}
