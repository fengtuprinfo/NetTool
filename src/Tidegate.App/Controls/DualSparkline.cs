using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Tidegate.Core;

namespace Tidegate.App.Controls;

public class DualSparkline : Control
{
    public static readonly StyledProperty<double[]?> DownloadProperty =
        AvaloniaProperty.Register<DualSparkline, double[]?>(nameof(Download));

    public static readonly StyledProperty<double[]?> UploadProperty =
        AvaloniaProperty.Register<DualSparkline, double[]?>(nameof(Upload));

    public static readonly StyledProperty<double> DownloadCapProperty =
        AvaloniaProperty.Register<DualSparkline, double>(nameof(DownloadCap), double.NaN);

    public static readonly StyledProperty<double> UploadCapProperty =
        AvaloniaProperty.Register<DualSparkline, double>(nameof(UploadCap), double.NaN);

    static DualSparkline()
    {
        AffectsRender<DualSparkline>(DownloadProperty, UploadProperty, DownloadCapProperty, UploadCapProperty);
    }

    public DualSparkline()
    {
        ClipToBounds = true;
    }

    public double[]? Download
    {
        get => GetValue(DownloadProperty);
        set => SetValue(DownloadProperty, value);
    }

    public double[]? Upload
    {
        get => GetValue(UploadProperty);
        set => SetValue(UploadProperty, value);
    }

    public double DownloadCap
    {
        get => GetValue(DownloadCapProperty);
        set => SetValue(DownloadCapProperty, value);
    }

    public double UploadCap
    {
        get => GetValue(UploadCapProperty);
        set => SetValue(UploadCapProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        var bounds = new Rect(Bounds.Size);
        if (bounds.Width < 2 || bounds.Height < 2)
            return;

        var gridPen = ChartPen("ChartGridPen");
        for (var row = 0; row <= 2; row++)
        {
            var y = 1 + row * (bounds.Height - 2) / 2;
            context.DrawLine(gridPen, new Point(0, y), new Point(bounds.Width, y));
        }
        for (var column = 0; column <= 6; column++)
        {
            var x = 1 + column * (bounds.Width - 2) / 6;
            context.DrawLine(gridPen, new Point(x, 0), new Point(x, bounds.Height));
        }
        var download = Download ?? [];
        var upload = Upload ?? [];
        var max = 1d;
        foreach (var value in download)
            max = Math.Max(max, value);
        foreach (var value in upload)
            max = Math.Max(max, value);
        if (DownloadCap > 0)
            max = Math.Max(max, DownloadCap);
        if (UploadCap > 0)
            max = Math.Max(max, UploadCap);

        DrawCap(context, bounds, DownloadCap, max, ChartPen("DownloadCapPen"));
        DrawCap(context, bounds, UploadCap, max, ChartPen("UploadCapPen"));
        DrawSeries(context, bounds, download, max, ChartPen("DownloadPen"));
        DrawSeries(context, bounds, upload, max, ChartPen("UploadPen"));
    }

    private IPen ChartPen(string name) => (IPen)this.FindResource(name)!;

    private static void DrawCap(DrawingContext context, Rect bounds, double cap, double max, IPen pen)
    {
        if (double.IsNaN(cap) || cap <= 0)
            return;
        var y = Y(bounds, cap, max);
        context.DrawLine(pen, new Point(0, y), new Point(bounds.Width, y));
    }

    private static void DrawSeries(DrawingContext context, Rect bounds, double[] series, double max, IPen pen)
    {
        if (series.Length < 2)
            return;

        var geometry = new StreamGeometry();
        using (var figure = geometry.Open())
        {
            for (var index = 0; index < series.Length; index++)
            {
                var x = bounds.Right - (series.Length - 1 - index) * bounds.Width / (TrafficBoard.HistoryLength - 1);
                var point = new Point(x, Y(bounds, series[index], max));
                if (index == 0)
                    figure.BeginFigure(point, false);
                else
                    figure.LineTo(point);
            }

            figure.EndFigure(false);
        }

        context.DrawGeometry(null, pen, geometry);
    }

    private static double Y(Rect bounds, double value, double max)
    {
        var usable = Math.Max(1, bounds.Height - 6);
        var y = bounds.Height - 3 - Math.Clamp(value, 0, max) / max * usable;
        return double.IsFinite(y) ? y : bounds.Height - 3;
    }
}
