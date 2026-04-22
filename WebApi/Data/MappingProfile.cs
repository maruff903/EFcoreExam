using AutoMapper;
using WebApi.DTOs;
using WebApi.Enteties;

namespace WebApi.Data;

public class MappingProfile: Profile
{
     public MappingProfile()
    {
        CreateMap<Event, EventDto>();
        CreateMap<Attendee, AttendeeDto>();
    }
}
