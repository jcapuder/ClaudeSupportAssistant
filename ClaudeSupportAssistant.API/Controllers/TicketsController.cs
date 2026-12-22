using ClaudeSupportAssistant.API.DTOs.Common;
using ClaudeSupportAssistant.API.DTOs.Tickets;
using ClaudeSupportAssistant.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClaudeSupportAssistant.API.Controllers;

[ApiController]
[Route("api/tickets")]
public class TicketsController(ITicketService ticketService) : ControllerBase
{
    /// <summary>Vrne ostranjen seznam zahtevkov, najnovejši najprej.</summary>
    [HttpGet]
    [ProducesResponseType<PagedResponse<TicketResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<TicketResponse>>> GetAll(
        [FromQuery] GetTicketsRequest request, CancellationToken cancellationToken) =>
        Ok(await ticketService.GetPagedAsync(request, cancellationToken));

    /// <summary>Vrne posamezen zahtevek.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<TicketResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TicketResponse>> GetById(Guid id, CancellationToken cancellationToken) =>
        Ok(await ticketService.GetByIdAsync(id, cancellationToken));

    /// <summary>Ustvari nov zahtevek.</summary>
    [HttpPost]
    [ProducesResponseType<TicketResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TicketResponse>> Create(
        CreateTicketRequest request, CancellationToken cancellationToken)
    {
        var ticket = await ticketService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket);
    }

    /// <summary>Posodobi odprt zahtevek.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType<TicketResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TicketResponse>> Update(
        Guid id, UpdateTicketRequest request, CancellationToken cancellationToken) =>
        Ok(await ticketService.UpdateAsync(id, request, cancellationToken));

    /// <summary>Zapre zahtevek.</summary>
    [HttpPost("{id:guid}/close")]
    [ProducesResponseType<TicketResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TicketResponse>> Close(Guid id, CancellationToken cancellationToken) =>
        Ok(await ticketService.CloseAsync(id, cancellationToken));

    /// <summary>Izbriše zahtevek.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await ticketService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
