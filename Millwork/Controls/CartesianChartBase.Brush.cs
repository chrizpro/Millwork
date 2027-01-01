using Avalonia;
using Avalonia.Input;
using Avalonia.Media;

namespace Millwork.Controls;

/// <summary>The part of a plot someone dragged out.</summary>
public sealed class ChartRegionEventArgs(double start, double end, double minimum, double maximum) : EventArgs
{
    /// <summary>Where the region starts along the plot, from 0 to 1.</summary>
    public double StartFraction { get; } = start;
    /// <summary>Where the region ends along the plot, from 0 to 1.</summary>
    public double EndFraction { get; } = end;
    /// <summary>The lowest value inside the region.</summary>
    public double Minimum { get; } = minimum;
    /// <summary>The highest value inside the region.</summary>
    public double Maximum { get; } = maximum;
}
/// <summary>Region selection.</summary>
public abstract partial class CartesianChartBase
{
    /// <summary>Raised when someone drags out a region of the plot. A drag straight along one direction takes all of the other.</summary>
    public event EventHandler<ChartRegionEventArgs>? RegionSelected;
    private Point? _brushStart, _brushEnd;
    private bool BeginBrush(PointerPressedEventArgs args)
    {
        if (!EnableBrushSelection || !SupportsZoom || !args.KeyModifiers.HasFlag(KeyModifiers.Shift) || !args.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return false;
        _brushStart = _brushEnd = args.GetPosition(this); args.Pointer.Capture(this); args.Handled = true; InvalidateVisual(); return true;
    }
    private bool UpdateBrush(PointerEventArgs args)
    { if (_brushStart is null) return false; _brushEnd = args.GetPosition(this); InvalidateVisual(); return true; }
    private const double Slip = 3;
    // Dragging sideways along a line picks a stretch of it, however straight the hand is.
    private Rect Region(Point start, Point end)
    {
        var plot = ViewportPlot;
        var flat = Math.Abs(end.Y - start.Y) < Slip; var narrow = Math.Abs(end.X - start.X) < Slip;
        if (flat && !narrow) { start = start.WithY(plot.Y); end = end.WithY(plot.Bottom); }
        if (narrow && !flat) { start = start.WithX(plot.X); end = end.WithX(plot.Right); }
        return new Rect(start, end).Normalize().Intersect(plot);
    }
    private bool EndBrush(PointerReleasedEventArgs args)
    {
        if (_brushStart is not { } start || _brushEnd is not { } end) return false;
        var plot = Plot; var rectangle = Region(start, end);
        _brushStart = _brushEnd = null; args.Pointer.Capture(null); InvalidateVisual(); args.Handled = true;
        if (rectangle.Width < Slip || rectangle.Height < Slip) return true;
        var min = EffectiveMinimum; var max = EffectiveMaximum;
        var low = Math.Clamp((plot.Bottom - rectangle.Bottom) / Math.Max(1, plot.Height), 0, 1);
        var high = Math.Clamp((plot.Bottom - rectangle.Top) / Math.Max(1, plot.Height), 0, 1);
        double Domain(double fraction) => ValueAxis?.IsLogarithmic == true && min > 0 ? Math.Exp(Math.Log(min) + fraction * (Math.Log(max) - Math.Log(min))) : min + fraction * (max - min);
        RegionSelected?.Invoke(this, new(Math.Clamp((rectangle.Left - plot.Left) / Math.Max(1, plot.Width), 0, 1), Math.Clamp((rectangle.Right - plot.Left) / Math.Max(1, plot.Width), 0, 1), Domain(low), Domain(high))); return true;
    }
    /// <inheritdoc />
    protected override void DrawInteractionOverlay(DrawingContext context)
    {
        if (_brushStart is { } start && _brushEnd is { } end)
        {
            var rectangle = Region(start, end);
            context.DrawRectangle(new SolidColorBrush(Color.FromArgb(35, 50, 120, 220)), new Pen(Primary, 1), rectangle);
        }
        base.DrawInteractionOverlay(context);
    }
}
