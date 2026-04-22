using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Interfaces;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketController : ControllerBase
{
    private readonly ITicketService _service;

    public TicketController(ITicketService service)
    {
        _service = service;
    }

    [HttpPost("buy")]
    public async Task<IActionResult> Buy(ByTicketDto dto)
    {
        var result = await _service.BuyTicketAsync(dto);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }
}
