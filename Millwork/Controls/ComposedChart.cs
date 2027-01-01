using System.Globalization;
using Avalonia;
using Avalonia.Media;

namespace Millwork.Controls;

/// <summary>How a series is drawn in a <see cref="ComposedChart"/>.</summary>
public enum ChartSeriesKind
{
    /// <summary>As a line.</summary>
    Line,
    /// <summary>As bars.</summary>
    Bar,
    /// <summary>As a line with the space under it filled.</summary>
    Area,
}
public sealed partial class ChartSeries
{
    /// <summary>Defines the <see cref="Kind"/> property.</summary>
    public static readonly StyledProperty<ChartSeriesKind> KindProperty = AvaloniaProperty.Register<ChartSeries, ChartSeriesKind>(nameof(Kind));
    /// <summary>How a <see cref="ComposedChart"/> draws this series.</summary>
    public ChartSeriesKind Kind { get => GetValue(KindProperty); set => SetValue(KindProperty, value); }
    /// <summary>Defines the <see cref="Axis"/> property.</summary>
    public static readonly StyledProperty<ChartAxis?> AxisProperty = AvaloniaProperty.Register<ChartSeries, ChartAxis?>(nameof(Axis));
    /// <summary>A value axis of its own, instead of the shared one, in a <see cref="ComposedChart"/>. Its scale fits this
    /// series alone, and with <c>ShowAxisLabels</c> its labels stand to the right of the plot in the color of the series.</summary>
    public ChartAxis? Axis { get => GetValue(AxisProperty); set => SetValue(AxisProperty, value); }
}
/// <summary>Bar, line, and area series share category coordinates while optionally using separate value axes.</summary>
public sealed class ComposedChart : CategoryChartBase
{
    /// <summary>Defines the <see cref="StrokeThickness"/> property.</summary>
    public static readonly StyledProperty<double> StrokeThicknessProperty = AvaloniaProperty.Register<ComposedChart, double>(nameof(StrokeThickness), 2, coerce: (_, value) => Math.Max(0, value));
    /// <summary>Thickness of the line and area strokes.</summary>
    public double StrokeThickness { get => GetValue(StrokeThicknessProperty); set => SetValue(StrokeThicknessProperty, value); }
    static ComposedChart() => AffectsRender<ComposedChart>(StrokeThicknessProperty);
    /// <inheritdoc />
    protected override bool CentersCategories => true;
    /// <inheritdoc/>
    public override void Render(DrawingContext context)
    {
        base.Render(context); using var clip = context.PushClip(LineClip(StrokeThickness)); DrawGrid(context);
        var series = GetRenderedSeries(); var shared = GetRange(series);
        var count = series.Select(series => series.Values.Count).DefaultIfEmpty(0).Max(); if (count == 0) return;
        var bars = series.Where(series => Series.Count > series.Index && Series[series.Index].Kind == ChartSeriesKind.Bar).ToArray();
        foreach (var data in series)
        {
            var definition = Series.Count > data.Index ? Series[data.Index] : null;
            var axis = definition?.Axis ?? ValueAxis;
            var (min, max) = definition?.Axis is null ? shared : OwnRange(definition.Axis, data);
            double Y(double value) => Plot.Bottom - Plot.Height * Math.Clamp(axis?.Normalize(value, min, max) ?? (value - min) / (max - min), 0, 1);
            var baseline = Y(axis?.IsLogarithmic == true ? min : 0);
            if (definition?.Kind == ChartSeriesKind.Bar)
            {
                var slot = Plot.Width / count; var width = slot * .7 / Math.Max(1, bars.Length); var barIndex = Array.FindIndex(bars, bar => bar.Index == data.Index);
                for (var i = 0; i < data.Values.Count; i++)
                {
                    if (!double.IsFinite(data.Values[i])) continue;
                    var y = Y(data.Values[i]); if (!double.IsFinite(y)) continue;
                    context.DrawRectangle(data.Brush, null, new(Plot.X + slot * i + slot * .15 + width * barIndex, Math.Min(y, baseline), width, Math.Abs(y - baseline)));
                }
            }
            else
            {
                var run = new List<Point>();
                void DrawRun()
                {
                    if (run.Count == 0) return;
                    var geometry = new StreamGeometry(); using (var path = geometry.Open())
                    {
                        var area = definition?.Kind == ChartSeriesKind.Area;
                        path.BeginFigure(area ? new(run[0].X, baseline) : run[0], area);
                        if (area) path.LineTo(run[0]);
                        foreach (var point in run.Skip(1)) path.LineTo(point);
                        if (area) path.LineTo(new(run[^1].X, baseline)); path.EndFigure(area);
                    }
                    context.DrawGeometry(definition?.Kind == ChartSeriesKind.Area ? data.Fill : null, new Pen(data.Brush, Math.Max(0, StrokeThickness)), geometry); run.Clear();
                }
                for (var i = 0; i < data.Values.Count; i++)
                {
                    var y = Y(data.Values[i]); if (!double.IsFinite(data.Values[i]) || !double.IsFinite(y)) { DrawRun(); continue; }
                    run.Add(new(Plot.X + Plot.Width * (i + .5) / count, y));
                }
                DrawRun();
            }
        }
        DrawInteractionOverlay(context);
    }

    /// <summary>The shared scale fits the series that use it. One with an axis of its own must not flatten the others.</summary>
    protected override IEnumerable<double> GetScaleValues(IReadOnlyList<RenderedSeries> series) =>
        base.GetScaleValues(series.Where(data => OwnAxis(data.Index) is null).ToArray());

    /// <inheritdoc />
    protected override void DrawAxes(DrawingContext context)
    {
        base.DrawAxes(context);
        if (!ShowAxisLabels) return;
        var plot = ViewportPlot; var x = plot.Right + 6;
        foreach (var data in GetRenderedSeries())
        {
            if (OwnAxis(data.Index) is not { } axis) continue;
            var (min, max) = OwnRange(axis, data); var widest = 0d;
            FormattedText Text(string text) => new(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, Typeface.Default, 11, data.Brush);
            foreach (var tick in AxisTicks(axis, min, max))
            {
                var ratio = axis.Normalize(tick, min, max); if (!double.IsFinite(ratio) || ratio < 0 || ratio > 1) continue;
                var text = Text(axis.Format(tick)); widest = Math.Max(widest, text.Width);
                context.DrawText(text, new(x, plot.Bottom - ratio * plot.Height - text.Height / 2));
            }
            if (!string.IsNullOrEmpty(axis.Label))
            {
                var caption = Text(axis.Label);
                context.DrawText(caption, new(Math.Max(plot.X, Math.Min(x, Bounds.Width - caption.Width)), Math.Max(0, plot.Y - caption.Height - 8)));
            }
            x += widest + 10;
        }
    }

    internal double Position(int series, double value, IReadOnlyList<double> values, double minimum, double maximum)
    {
        if (OwnAxis(series) is not { } axis) return NormalizeValue(value, minimum, maximum);
        var (min, max) = OwnRange(axis, values);
        return Math.Clamp(axis.Normalize(value, min, max), 0, 1);
    }

    private protected override string FormatItem(ChartDataItem item) =>
        Series.Select((series, index) => (series, index)).FirstOrDefault(entry => (entry.series.Id ?? entry.index.ToString(CultureInfo.InvariantCulture)) == item.SeriesId).series?.Axis is { } axis
            ? axis.Format(item.Value) : base.FormatItem(item);

    private ChartAxis? OwnAxis(int index) => index < Series.Count ? Series[index].Axis : null;
    private static (double Minimum, double Maximum) OwnRange(ChartAxis axis, RenderedSeries data) => OwnRange(axis, data.Values);
    private static (double Minimum, double Maximum) OwnRange(ChartAxis axis, IReadOnlyList<double> values)
    {
        var finite = values.Where(double.IsFinite).ToArray();
        var min = axis.IsLogarithmic ? finite.Where(value => value > 0).DefaultIfEmpty(1).Min() : Math.Min(0, finite.DefaultIfEmpty(0).Min());
        var max = Math.Max(axis.IsLogarithmic ? min : 0, finite.DefaultIfEmpty(min).Max());
        return (min, max > min ? max : min + 1);
    }
}
