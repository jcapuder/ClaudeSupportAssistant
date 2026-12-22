using System.ComponentModel.DataAnnotations;

namespace ClaudeSupportAssistant.API.DTOs.Common;

public record PagedRequest
{
    [Range(1, 1_000_000)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 20;
}
