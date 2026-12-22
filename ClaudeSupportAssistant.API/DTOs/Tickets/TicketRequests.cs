using System.ComponentModel.DataAnnotations;
using ClaudeSupportAssistant.API.DTOs.Common;
using ClaudeSupportAssistant.API.Models;

namespace ClaudeSupportAssistant.API.DTOs.Tickets;

public record GetTicketsRequest : PagedRequest
{
    public TicketStatus? Status { get; init; }
}

public record CreateTicketRequest
{
    [Required, StringLength(200, MinimumLength = 3)]
    public string Title { get; init; } = string.Empty;

    [Required, StringLength(5000)]
    public string Description { get; init; } = string.Empty;

    public TicketPriority Priority { get; init; } = TicketPriority.Medium;
}

public record UpdateTicketRequest
{
    [Required, StringLength(200, MinimumLength = 3)]
    public string Title { get; init; } = string.Empty;

    [Required, StringLength(5000)]
    public string Description { get; init; } = string.Empty;

    // PUT zamenja celoten vir, zato je prioriteta obvezna (null = manjka v zahtevku).
    [Required]
    public TicketPriority? Priority { get; init; }
}
