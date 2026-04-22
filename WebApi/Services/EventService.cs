using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.DTOs;
using WebApi.Enteties;
using WebApi.Interfaces;

namespace WebApi.Services;

public class EventService(ApplicationDbContext dbContext, IMapper mapper) : IEventService
{
    private readonly ApplicationDbContext _context = dbContext;
    private readonly IMapper _mapper = mapper;

    public async Task<ApiResponse<EventDto>> CreateEventAsync(EventCreatDto dto)
    {
        var entity = new Event
        {
            Title = dto.Title,
            Location = dto.Location,
            EventDate = dto.EventDate,
            CreatedAt = DateTime.UtcNow
        };

        _context.Events.Add(entity);
        await _context.SaveChangesAsync();

        var result = _mapper.Map<EventDto>(entity);
        return ApiResponse<EventDto>.Ok(result, "Event created");
    }

    public async Task<ApiResponse<List<EventDto>>> GetAllEventAsync()
    {
        var events = await _context.Events
            .ProjectTo<EventDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return ApiResponse<List<EventDto>>.Ok(events);
    }

    public async Task<ApiResponse<EventDetailsDto>> GetEventByIdAsync(int id)
    {
        var ev = await _context.Events
            .Include(e => e.Tickets)
            .ThenInclude(t => t.Attendee)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (ev == null)
            return ApiResponse<EventDetailsDto>.Fail("Event not found");

        var dto = new EventDetailsDto
        {
            EventId = ev.Id,
            Title = ev.Title,
            Location = ev.Location,
            EventDate = ev.EventDate,
            Attendees = ev.Tickets
                .Where(t => t.Attendee != null)
                .Select(t => new AttendeeShortDto
                {
                    Id = t.Attendee!.Id,
                    FullName = t.Attendee.FullName,
                    Email = t.Attendee.Email
                })
                .ToList()
        };

        return ApiResponse<EventDetailsDto>.Ok(dto);
    }
}
