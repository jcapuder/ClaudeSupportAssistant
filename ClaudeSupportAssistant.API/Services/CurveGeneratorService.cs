using ClaudeSupportAssistant.API.DTOs.Curves;
using ScottPlot;

namespace ClaudeSupportAssistant.API.Services;

public sealed class CurveGeneratorService : ICurveGeneratorService
{
    public byte[] GenerateCurveImage(CurveGeneratorRequest request)
    {
        using var plot = new Plot();

        var xs = CalculateXValues(request.StartX, request.EndX, request.Step);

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

    public static double[] CalculateXValues(double startX, double endX, double step)
    {
        // Toleranca, ker je npr. 0.3 / 0.1 malo manj kot 3 in bi sicer izgubili zadnjo točko.
        var pointCount = (int)Math.Floor((endX - startX) / step + 1e-6) + 1;

        // Indeks namesto prištevanja koraka, da se napaka zaokroževanja ne kopiči.
        return Enumerable.Range(0, pointCount).Select(i => Math.Min(startX + i * step, endX)).ToArray();
    }

    private static void AddCurve(Plot plot, double[] xs, Func<double, double> function, string label, Color color)
    {
        var line = plot.Add.ScatterLine(xs, xs.Select(function).ToArray());
        line.LegendText = label;
        line.Color = color;
        line.LineWidth = 2;
    }
}
