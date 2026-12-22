using System.ComponentModel.DataAnnotations;

namespace ClaudeSupportAssistant.API.DTOs.Curves;

public record CurveGeneratorRequest : IValidatableObject
{
    private const int MaxPoints = 100_000;

    [Range(-1e6, 1e6)]
    public double StartX { get; init; } = 0;

    [Range(-1e6, 1e6)]
    public double EndX { get; init; } = 2 * Math.PI;

    [Range(1e-6, 1e6)]
    public double Step { get; init; } = 0.1;

    [Range(100, 4000)]
    public int Width { get; init; } = 800;

    [Range(100, 4000)]
    public int Height { get; init; } = 600;

    public bool IncludeSine { get; init; } = true;
    public bool IncludeCosine { get; init; } = true;

    // Pravila, ki so odvisna od več polj. Izvedejo se šele, ko so posamezna polja veljavna.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndX <= StartX)
            yield return new ValidationResult("EndX mora biti večji od StartX.", [nameof(EndX)]);
        else if ((EndX - StartX) / Step >= MaxPoints) // točk je ena več kot korakov
            yield return new ValidationResult(
                $"Preveč točk (največ {MaxPoints}). Povečaj Step ali zmanjšaj območje.", [nameof(Step)]);

        if (!IncludeSine && !IncludeCosine)
            yield return new ValidationResult(
                "Izbrati moraš vsaj eno krivuljo (sine ali cosine).", [nameof(IncludeSine), nameof(IncludeCosine)]);
    }
}
