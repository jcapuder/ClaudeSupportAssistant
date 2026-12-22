using System.Collections.Concurrent;
using ClaudeSupportAssistant.API.Models;

namespace ClaudeSupportAssistant.API.Repositories;

/// <summary>
/// Samo za primer: podatki se ob ponovnem zagonu izgubijo. Za produkcijo zamenjaj z EF Core implementacijo.
/// </summary>
public sealed class InMemoryTicketRepository : ITicketRepository
{
    private readonly ConcurrentDictionary<Guid, Ticket> _tickets = new();

    public Task<(IReadOnlyList<Ticket> Items, int TotalCount)> GetPagedAsync(
        TicketStatus? status, int page, int pageSize, CancellationToken cancellationToken)
    {
        var filtered = _tickets.Values
            .Where(t => status is null || t.Status == status)
            .OrderByDescending(t => t.CreatedAt)
            .ThenBy(t => t.Id)
            .ToList();

        IReadOnlyList<Ticket> items = filtered.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return Task.FromResult((items, filtered.Count));
    }

    public Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_tickets.GetValueOrDefault(id));

    public Task AddAsync(Ticket ticket, CancellationToken cancellationToken)
    {
        _tickets[ticket.Id] = ticket;
        return Task.CompletedTask;
    }

    // Objekt v slovarju je že spremenjen; pri EF Core bi bil tukaj SaveChangesAsync.
    public Task UpdateAsync(Ticket ticket, CancellationToken cancellationToken) => Task.CompletedTask;

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(_tickets.TryRemove(id, out _));
}
