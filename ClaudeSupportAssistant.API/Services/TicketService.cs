using ClaudeSupportAssistant.API.DTOs.Common;
using ClaudeSupportAssistant.API.DTOs.Tickets;
using ClaudeSupportAssistant.API.Exceptions;
using ClaudeSupportAssistant.API.Models;
using ClaudeSupportAssistant.API.Repositories;

namespace ClaudeSupportAssistant.API.Services;

public sealed class TicketService(
    ITicketRepository repository,
    TimeProvider timeProvider,
    ILogger<TicketService> logger) : ITicketService
{
    public async Task<PagedResponse<TicketResponse>> GetPagedAsync(
        GetTicketsRequest request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await repository.GetPagedAsync(
            request.Status, request.Page, request.PageSize, cancellationToken);

        return new PagedResponse<TicketResponse>(
            items.Select(TicketResponse.FromModel).ToList(), request.Page, request.PageSize, totalCount);
    }

    public async Task<TicketResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        TicketResponse.FromModel(await GetRequiredAsync(id, cancellationToken));

    public async Task<TicketResponse> CreateAsync(CreateTicketRequest request, CancellationToken cancellationToken)
    {
        var ticket = new Ticket(request.Title, request.Description, request.Priority, timeProvider.GetUtcNow());
        await repository.AddAsync(ticket, cancellationToken);

        logger.LogInformation("Ustvarjen zahtevek {TicketId}", ticket.Id);
        return TicketResponse.FromModel(ticket);
    }

    public async Task<TicketResponse> UpdateAsync(
        Guid id, UpdateTicketRequest request, CancellationToken cancellationToken)
    {
        var ticket = await GetRequiredAsync(id, cancellationToken);
        ticket.Update(request.Title, request.Description, request.Priority!.Value, timeProvider.GetUtcNow());
        await repository.UpdateAsync(ticket, cancellationToken);

        return TicketResponse.FromModel(ticket);
    }

    public async Task<TicketResponse> CloseAsync(Guid id, CancellationToken cancellationToken)
    {
        var ticket = await GetRequiredAsync(id, cancellationToken);
        ticket.Close(timeProvider.GetUtcNow());
        await repository.UpdateAsync(ticket, cancellationToken);

        logger.LogInformation("Zaprt zahtevek {TicketId}", ticket.Id);
        return TicketResponse.FromModel(ticket);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        if (!await repository.DeleteAsync(id, cancellationToken))
            throw new NotFoundException("Zahtevek", id);

        logger.LogInformation("Izbrisan zahtevek {TicketId}", id);
    }

    private async Task<Ticket> GetRequiredAsync(Guid id, CancellationToken cancellationToken) =>
        await repository.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Zahtevek", id);
}
