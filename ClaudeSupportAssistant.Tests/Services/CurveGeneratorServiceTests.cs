using ClaudeSupportAssistant.API.DTOs.Curves;
using ClaudeSupportAssistant.API.Services;

namespace ClaudeSupportAssistant.Tests.Services;

public class CurveGeneratorServiceTests
{
    [Theory]
    [InlineData(0, 0.3, 0.1, 4)]
    [InlineData(0, 0.7, 0.1, 8)]
    [InlineData(0, 1, 0.1, 11)]
    [InlineData(-1, 1, 0.5, 5)]
    public void CalculateXValues_ShouldIncludeEndX_WhenStepDividesRange(
        double startX, double endX, double step, int expectedCount)
    {
        var xs = CurveGeneratorService.CalculateXValues(startX, endX, step);

        Assert.Equal(expectedCount, xs.Length);
        Assert.Equal(startX, xs[0]);
        Assert.Equal(endX, xs[^1], precision: 9);
        Assert.All(xs, x => Assert.InRange(x, startX, endX));
    }

    [Fact]
    public void CalculateXValues_ShouldStopBeforeEndX_WhenStepDoesNotDivideRange()
    {
        var xs = CurveGeneratorService.CalculateXValues(0, 1, 0.4);

        Assert.Equal(3, xs.Length);
        Assert.Equal(0.8, xs[^1], precision: 9);
    }

    [Fact]
    public void GenerateCurveImage_ShouldReturnPngWithRequestedSize_WhenValid()
    {
        var image = new CurveGeneratorService().GenerateCurveImage(
            new CurveGeneratorRequest { Width = 320, Height = 240 });

        // PNG podpis, nato širina in višina (big-endian) v glavi IHDR.
        Assert.Equal([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A], image[..8]);
        Assert.Equal(320, System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(image.AsSpan(16)));
        Assert.Equal(240, System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(image.AsSpan(20)));
    }
}
