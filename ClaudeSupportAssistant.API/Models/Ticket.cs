using ClaudeSupportAssistant.API.Exceptions;

namespace ClaudeSupportAssistant.API.Models;

/// <summary>
/// Domenski model. Poslovna pravila so tukaj, zato jih noben servis ne more zaobiti.
/// </summary>
public class Ticket
{
    public Guid Id { get; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public TicketPriority Priority { get; private set; }
    public TicketStatus Status { get; private set; } = TicketStatus.Open;
    public DateTimeOffset CreatedAt { get; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    public Ticket(string title, string description, TicketPriority priority, DateTimeOffset createdAt)
    {
        Id = Guid.CreateVersion7(createdAt);
        Title = title;
        Description = description;
        Priority = priority;
        CreatedAt = createdAt;
    }

    public void Update(string title, string description, TicketPriority priority, DateTimeOffset now)
    {
        EnsureOpen();
        Title = title;
        Description = description;
        Priority = priority;
        UpdatedAt = now;
    }

    public void Close(DateTimeOffset now)
    {
        EnsureOpen();
        Status = TicketStatus.Closed;
        UpdatedAt = now;
    }

    private void EnsureOpen()
    {
        if (Status == TicketStatus.Closed)
            throw new ConflictException("Zaprtega zahtevka ni mogoče spreminjati.");
    }
}

public enum TicketStatus { Open, Closed }

public enum TicketPriority { Low, Medium, High }
