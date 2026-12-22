using ClaudeSupportAssistant.API.DTOs.Tickets;
using ClaudeSupportAssistant.API.Exceptions;
using ClaudeSupportAssistant.API.Models;
using ClaudeSupportAssistant.API.Repositories;
using ClaudeSupportAssistant.API.Services;
using ClaudeSupportAssistant.Tests.ObjectExamples;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace ClaudeSupportAssistant.Tests.Services;

public sealed class TicketServiceTests : IDisposable
{
    private readonly Mock<ITicketRepository> _repositoryMock = new();
    private readonly CancellationTokenSource _cancellation = new();
    private readonly TicketService _service;

    public TicketServiceTests()
    {
        var timeProviderMock = new Mock<TimeProvider>();
        timeProviderMock.Setup(t => t.GetUtcNow()).Returns(TicketExamples.Now);

        _service = new TicketService(
            _repositoryMock.Object, timeProviderMock.Object, NullLogger<TicketService>.Instance);
    }

    // Pravi žeton namesto None, da testi zaznajo, če ga servis ne posreduje repozitoriju.
    private CancellationToken Token => _cancellation.Token;

    public void Dispose() => _cancellation.Dispose();

    [Fact]
    public async Task GetPagedAsync_ShouldReturnPage_WhenTicketsExist()
    {
        var ticket = TicketExamples.OpenTicket();
        var request = new GetTicketsRequest { Page = 2, PageSize = 10, Status = TicketStatus.Open };
        _repositoryMock.Setup(r => r.GetPagedAsync(TicketStatus.Open, 2, 10, Token)).ReturnsAsync(([ticket], 11));

        var result = await _service.GetPagedAsync(request, Token);

        Assert.Equal(TicketResponse.FromModel(ticket), Assert.Single(result.Items));
        Assert.Equal(2, result.Page);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(11, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnTicket_WhenFound()
    {
        var ticket = SetupExisting(TicketExamples.OpenTicket());

        var result = await _service.GetByIdAsync(ticket.Id, Token);

        Assert.Equal(TicketResponse.FromModel(ticket), result);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrow_WhenNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(Guid.NewGuid(), Token));
    }

    [Fact]
    public async Task CreateAsync_ShouldSaveTicket_WhenValid()
    {
        var request = TicketExamples.CreateRequest();

        var result = await _service.CreateAsync(request, Token);

        Assert.Equal(request.Title, result.Title);
        Assert.Equal(request.Description, result.Description);
        Assert.Equal(request.Priority, result.Priority);
        Assert.Equal(TicketStatus.Open, result.Status);
        Assert.Equal(TicketExamples.Now, result.CreatedAt);
        _repositoryMock.Verify(r => r.AddAsync(It.Is<Ticket>(t => t.Id == result.Id), Token), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldSaveChanges_WhenOpen()
    {
        var ticket = SetupExisting(TicketExamples.OpenTicket());
        var request = TicketExamples.UpdateRequest();

        var result = await _service.UpdateAsync(ticket.Id, request, Token);

        Assert.Equal(request.Title, result.Title);
        Assert.Equal(request.Description, result.Description);
        Assert.Equal(request.Priority, result.Priority);
        Assert.Equal(TicketExamples.Now, result.UpdatedAt);
        _repositoryMock.Verify(r => r.UpdateAsync(ticket, Token), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrow_WhenNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _service.UpdateAsync(Guid.NewGuid(), TicketExamples.UpdateRequest(), Token));

        VerifyNothingUpdated();
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrow_WhenClosed()
    {
        var ticket = SetupExisting(TicketExamples.ClosedTicket());

        await Assert.ThrowsAsync<ConflictException>(() =>
            _service.UpdateAsync(ticket.Id, TicketExamples.UpdateRequest(), Token));

        VerifyNothingUpdated();
    }

    [Fact]
    public async Task CloseAsync_ShouldSaveClosedTicket_WhenOpen()
    {
        var ticket = SetupExisting(TicketExamples.OpenTicket());

        var result = await _service.CloseAsync(ticket.Id, Token);

        Assert.Equal(TicketStatus.Closed, result.Status);
        Assert.Equal(TicketExamples.Now, result.UpdatedAt);
        _repositoryMock.Verify(r => r.UpdateAsync(ticket, Token), Times.Once);
    }

    [Fact]
    public async Task CloseAsync_ShouldThrow_WhenNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.CloseAsync(Guid.NewGuid(), Token));

        VerifyNothingUpdated();
    }

    [Fact]
    public async Task CloseAsync_ShouldThrow_WhenAlreadyClosed()
    {
        var ticket = SetupExisting(TicketExamples.ClosedTicket());

        await Assert.ThrowsAsync<ConflictException>(() => _service.CloseAsync(ticket.Id, Token));

        VerifyNothingUpdated();
    }

    [Fact]
    public async Task DeleteAsync_ShouldDelete_WhenFound()
    {
        var id = Guid.NewGuid();
        _repositoryMock.Setup(r => r.DeleteAsync(id, Token)).ReturnsAsync(true);

        await _service.DeleteAsync(id, Token);

        _repositoryMock.Verify(r => r.DeleteAsync(id, Token), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldThrow_WhenNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync(Guid.NewGuid(), Token));
    }

    private Ticket SetupExisting(Ticket ticket)
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(ticket.Id, Token)).ReturnsAsync(ticket);
        return ticket;
    }

    private void VerifyNothingUpdated() =>
        _repositoryMock.Verify(
            r => r.UpdateAsync(It.IsAny<Ticket>(), It.IsAny<CancellationToken>()), Times.Never);
}
