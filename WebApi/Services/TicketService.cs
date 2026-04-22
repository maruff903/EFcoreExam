using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.DTOs;
using WebApi.Enteties;
using WebApi.Interfaces;

namespace WebApi.Services;

public class TicketService : ITicketService
{
    private readonly ApplicationDbContext _context;

    public TicketService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<string>> BuyTicketAsync(ByTicketDto dto)
    {
        var eventExists = await _context.Events.AnyAsync(e => e.Id == dto.EventId);
        if (!eventExists)
            return ApiResponse<string>.Fail("Event not found");

        var attendeeExists = await _context.Attendees.AnyAsync(a => a.Id == dto.AttendeeId);
        if (!attendeeExists)
            return ApiResponse<string>.Fail("Attendee not found");

        var alreadyExists = await _context.Tickets
            .AnyAsync(t => t.EventId == dto.EventId && t.AttendeeId == dto.AttendeeId);

        if (alreadyExists)
            return ApiResponse<string>.Fail("This attendee already bought a ticket for this event");

        var ticket = new Ticket
        {
            EventId = dto.EventId,
            AttendeeId = dto.AttendeeId,
            Price = dto.Price,
            PurchasedAt = DateTime.UtcNow
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        return ApiResponse<string>.Ok("Ticket purchased", "Success");
    }
}
