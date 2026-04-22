using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.DTOs;
using WebApi.Enteties;
using WebApi.Interfaces;

namespace WebApi.Services;

public class AttendeeService(ApplicationDbContext dbContext, IMapper mapper) : IAttendeeService
{
    private readonly ApplicationDbContext _context = dbContext;
    private readonly IMapper _mapper = mapper;


    public async Task<ApiResponse<AttendeeDto>> CreateAttendeeAsync(AttendeeCreateDto dto)
    {
        var entity = new Attendee
        {
            FullName = dto.FullName,
            Email = dto.Email,
            RegisteredAt = DateTime.UtcNow
        };

        _context.Attendees.Add(entity);
        await _context.SaveChangesAsync();

        var result = _mapper.Map<AttendeeDto>(entity);
        return ApiResponse<AttendeeDto>.Ok(result, "Attendee created");
    }

    public async Task<ApiResponse<List<AttendeeDto>>> GetAllAttendeeAsync()
    {
        var attendees = await _context.Attendees
            .ProjectTo<AttendeeDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return ApiResponse<List<AttendeeDto>>.Ok(attendees);
    }
}
