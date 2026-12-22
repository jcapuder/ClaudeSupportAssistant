using ClaudeSupportAssistant.API.DTOs.Curves;
using ScottPlot;

namespace ClaudeSupportAssistant.API.Services;

public sealed class CurveGeneratorService : ICurveGeneratorService
{
    public byte[] GenerateCurveImage(CurveGeneratorRequest request)
    {
        using var plot = new Plot();

        // Indeks namesto prištevanja koraka, da se napaka zaokroževanja ne kopiči.
        var pointCount = (int)Math.Floor((request.EndX - request.StartX) / request.Step) + 1;
        var xs = Enumerable.Range(0, pointCount).Select(i => request.StartX + i * request.Step).ToArray();

        if (request.IncludeSine)
            AddCurve(plot, xs, Math.Sin, "sin(x)", Colors.Red);

        if (request.IncludeCosine)
            AddCurve(plot, xs, Math.Cos, "cos(x)", Colors.Blue);

        plot.Title("Sinusne in Kosinusne Krivulje");
        plot.XLabel("X");
        plot.YLabel("Y");
        plot.ShowLegend();

        return plot.GetImageBytes(request.Width, request.Height, ImageFormat.Png);
    }

    private static void AddCurve(Plot plot, double[] xs, Func<double, double> function, string label, Color color)
    {
        var line = plot.Add.ScatterLine(xs, xs.Select(function).ToArray());
        line.LegendText = label;
        line.Color = color;
        line.LineWidth = 2;
    }
}
