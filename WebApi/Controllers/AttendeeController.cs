using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Interfaces;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttendeeController : ControllerBase
{
     private readonly IAttendeeService _service;

    public AttendeeController(IAttendeeService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(AttendeeCreateDto dto)
    {
        var result = await _service.CreateAttendeeAsync(dto);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAttendeeAsync();
        return Ok(result);
    }
}
