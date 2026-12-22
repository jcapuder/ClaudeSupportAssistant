using ClaudeSupportAssistant.API.DTOs.Tickets;
using ClaudeSupportAssistant.API.Models;

namespace ClaudeSupportAssistant.Tests.ObjectExamples;

public static class TicketExamples
{
    public static readonly DateTimeOffset CreatedAt = new(2026, 1, 15, 10, 0, 0, TimeSpan.Zero);
    public static readonly DateTimeOffset Now = CreatedAt.AddHours(1);

    public static Ticket OpenTicket() =>
        new("Prijava ne deluje", "Po vnosu gesla dobim napako.", TicketPriority.High, CreatedAt);

    public static Ticket ClosedTicket()
    {
        var ticket = OpenTicket();
        ticket.Close(CreatedAt.AddMinutes(30));
        return ticket;
    }

    public static CreateTicketRequest CreateRequest() => new()
    {
        Title = "Prijava ne deluje",
        Description = "Po vnosu gesla dobim napako.",
        Priority = TicketPriority.High
    };

    public static UpdateTicketRequest UpdateRequest() => new()
    {
        Title = "Prijava še vedno ne deluje",
        Description = "Dopolnjen opis.",
        Priority = TicketPriority.Low
    };
}
