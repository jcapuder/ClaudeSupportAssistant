using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ClaudeSupportAssistant.Tests.Api;

/// <summary>Preverja celoten cevovod: usmerjanje, validacijo, JSON in pretvorbo izjem v ProblemDetails.</summary>
public sealed class ApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient(
        new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

    [Fact]
    public async Task CreateTicket_ShouldReturnCreatedWithLocation_WhenValid()
    {
        var response = await CreateTicketAsync();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await ReadJsonAsync(response);
        Assert.Equal("High", created.GetProperty("priority").GetString());

        var fetched = await ReadJsonAsync(await _client.GetAsync(response.Headers.Location));
        Assert.Equal(created.GetProperty("id").GetGuid(), fetched.GetProperty("id").GetGuid());
    }

    [Theory]
    [InlineData("""{ "title": "", "description": "Opis" }""")]
    [InlineData("""{ "title": "Naslov", "description": "Opis", "priority": 1 }""")]
    public async Task CreateTicket_ShouldReturnBadRequest_WhenInvalid(string json)
    {
        using var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        await AssertProblemAsync(HttpStatusCode.BadRequest, await _client.PostAsync("/api/tickets", content));
    }

    [Fact]
    public async Task GetTicket_ShouldReturnNotFound_WhenMissing() =>
        await AssertProblemAsync(HttpStatusCode.NotFound, await _client.GetAsync($"/api/tickets/{Guid.NewGuid()}"));

    [Fact]
    public async Task CloseTicket_ShouldReturnConflict_WhenAlreadyClosed()
    {
        var closeUrl = $"{(await CreateTicketAsync()).Headers.Location}/close";

        Assert.Equal(HttpStatusCode.OK, (await _client.PostAsync(closeUrl, null)).StatusCode);
        await AssertProblemAsync(HttpStatusCode.Conflict, await _client.PostAsync(closeUrl, null));
    }

    [Fact]
    public async Task DeleteTicket_ShouldReturnNoContentThenNotFound_WhenRepeated()
    {
        var url = (await CreateTicketAsync()).Headers.Location;

        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync(url)).StatusCode);
        await AssertProblemAsync(HttpStatusCode.NotFound, await _client.DeleteAsync(url));
    }

    [Fact]
    public async Task GenerateCurve_ShouldReturnPng_WhenValid()
    {
        var response = await _client.PostAsJsonAsync("/api/CurveGenerator/generate", new { endX = 10, step = 0.05 });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("image/png", response.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData(5, 1, 0.1)]
    [InlineData(0, 100_000, 1)] // 100.001 točka, ena nad mejo
    public async Task GenerateCurve_ShouldReturnBadRequest_WhenRangeInvalid(double startX, double endX, double step) =>
        await AssertProblemAsync(HttpStatusCode.BadRequest,
            await _client.PostAsJsonAsync("/api/CurveGenerator/generate", new { startX, endX, step }));

    private Task<HttpResponseMessage> CreateTicketAsync() =>
        _client.PostAsJsonAsync("/api/tickets",
            new { title = "Prijava ne deluje", description = "Po vnosu gesla dobim napako.", priority = "High" });

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<JsonElement>();

    private static async Task AssertProblemAsync(HttpStatusCode expected, HttpResponseMessage response)
    {
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal((int)expected, (await ReadJsonAsync(response)).GetProperty("status").GetInt32());
    }
}
