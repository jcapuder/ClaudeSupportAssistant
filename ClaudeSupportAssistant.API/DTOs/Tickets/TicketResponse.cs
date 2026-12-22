using ClaudeSupportAssistant.API.Models;

namespace ClaudeSupportAssistant.API.DTOs.Tickets;

public record TicketResponse(
    Guid Id,
    string Title,
    string Description,
    TicketPriority Priority,
    TicketStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt)
{
    public static TicketResponse FromModel(Ticket ticket) => new(
        ticket.Id, ticket.Title, ticket.Description, ticket.Priority,
        ticket.Status, ticket.CreatedAt, ticket.UpdatedAt);
}
