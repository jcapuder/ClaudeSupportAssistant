using ClaudeSupportAssistant.API.Models;

namespace ClaudeSupportAssistant.API.Repositories;

public interface ITicketRepository
{
    Task<(IReadOnlyList<Ticket> Items, int TotalCount)> GetPagedAsync(
        TicketStatus? status, int page, int pageSize, CancellationToken cancellationToken);

    Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(Ticket ticket, CancellationToken cancellationToken);
    Task UpdateAsync(Ticket ticket, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
