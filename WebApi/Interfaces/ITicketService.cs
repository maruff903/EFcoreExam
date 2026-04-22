using WebApi.DTOs;

namespace WebApi.Interfaces;

public interface ITicketService
{
    Task<ApiResponse<string>> BuyTicketAsync(ByTicketDto dto);
}
