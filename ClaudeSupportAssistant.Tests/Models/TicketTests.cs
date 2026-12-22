using ClaudeSupportAssistant.API.Exceptions;
using ClaudeSupportAssistant.API.Models;
using ClaudeSupportAssistant.Tests.ObjectExamples;

namespace ClaudeSupportAssistant.Tests.Models;

public class TicketTests
{
    [Fact]
    public void Constructor_ShouldCreateOpenTicket_WhenValid()
    {
        var ticket = new Ticket("Naslov", "Opis", TicketPriority.Medium, TicketExamples.CreatedAt);

        Assert.NotEqual(Guid.Empty, ticket.Id);
        Assert.Equal("Naslov", ticket.Title);
        Assert.Equal("Opis", ticket.Description);
        Assert.Equal(TicketPriority.Medium, ticket.Priority);
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Equal(TicketExamples.CreatedAt, ticket.CreatedAt);
        Assert.Null(ticket.UpdatedAt);
    }

    [Fact]
    public void Update_ShouldChangeFields_WhenOpen()
    {
        var ticket = TicketExamples.OpenTicket();

        ticket.Update("Nov naslov", "Nov opis", TicketPriority.Low, TicketExamples.Now);

        Assert.Equal("Nov naslov", ticket.Title);
        Assert.Equal("Nov opis", ticket.Description);
        Assert.Equal(TicketPriority.Low, ticket.Priority);
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Equal(TicketExamples.CreatedAt, ticket.CreatedAt);
        Assert.Equal(TicketExamples.Now, ticket.UpdatedAt);
    }

    [Fact]
    public void Update_ShouldThrowAndKeepFields_WhenClosed()
    {
        var ticket = TicketExamples.ClosedTicket();
        var (title, description, priority, updatedAt) =
            (ticket.Title, ticket.Description, ticket.Priority, ticket.UpdatedAt);

        Assert.Throws<ConflictException>(() =>
            ticket.Update("Nov naslov", "Nov opis", TicketPriority.Low, TicketExamples.Now));

        Assert.Equal((title, description, priority, updatedAt),
            (ticket.Title, ticket.Description, ticket.Priority, ticket.UpdatedAt));
    }

    [Fact]
    public void Close_ShouldCloseTicket_WhenOpen()
    {
        var ticket = TicketExamples.OpenTicket();

        ticket.Close(TicketExamples.Now);

        Assert.Equal(TicketStatus.Closed, ticket.Status);
        Assert.Equal(TicketExamples.Now, ticket.UpdatedAt);
    }

    [Fact]
    public void Close_ShouldThrowAndKeepUpdatedAt_WhenAlreadyClosed()
    {
        var ticket = TicketExamples.ClosedTicket();
        var updatedAt = ticket.UpdatedAt;

        Assert.Throws<ConflictException>(() => ticket.Close(TicketExamples.Now));

        Assert.Equal(updatedAt, ticket.UpdatedAt);
    }
}
