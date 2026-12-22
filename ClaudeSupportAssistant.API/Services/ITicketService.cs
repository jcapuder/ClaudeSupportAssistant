using ClaudeSupportAssistant.API.DTOs.Common;
using ClaudeSupportAssistant.API.DTOs.Tickets;

namespace ClaudeSupportAssistant.API.Services;

public interface ITicketService
{
    Task<PagedResponse<TicketResponse>> GetPagedAsync(GetTicketsRequest request, CancellationToken cancellationToken);
    Task<TicketResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<TicketResponse> CreateAsync(CreateTicketRequest request, CancellationToken cancellationToken);
    Task<TicketResponse> UpdateAsync(Guid id, UpdateTicketRequest request, CancellationToken cancellationToken);
    Task<TicketResponse> CloseAsync(Guid id, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
