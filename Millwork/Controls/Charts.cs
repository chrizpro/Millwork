using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using System.Globalization;

namespace Millwork.Controls;

/// <summary>One point of a <see cref="ScatterPlot"/>.</summary>
/// <param name="X">Where the point is along the horizontal axis.</param>
/// <param name="Y">Where the point is along the vertical axis.</param>
public readonly record struct ChartPoint(double X, double Y);
/// <summary>Which way a chart's bars run.</summary>
public enum ChartOrientation
{
    /// <summary>The bars stand up.</summary>
    Vertical,
    /// <summary>The bars run across.</summary>
    Horizontal,
}

public abstract partial class ChartBase : Control
{
    /// <summary>Defines the <see cref="Values"/> property.</summary>
    public static readonly StyledProperty<IReadOnlyList<double>> ValuesProperty = AvaloniaProperty.Register<ChartBase, IReadOnlyList<double>>(nameof(Values), Array.Empty<double>());
    /// <summary>Defines the <see cref="Accent"/> property.</summary>
    public static readonly StyledProperty<IBrush?> AccentProperty = AvaloniaProperty.Register<ChartBase, IBrush?>(nameof(Accent));
    /// <summary>Defines the <see cref="PlotPadding"/> property.</summary>
    public static readonly StyledProperty<Thickness> PlotPaddingProperty = AvaloniaProperty.Register<ChartBase, Thickness>(nameof(PlotPadding), new Thickness(12));
    static ChartBase() => AffectsRender<ChartBase>(ValuesProperty, AccentProperty, PlotPaddingProperty, CategoryLabelsProperty);
    /// <summary>Creates a <see cref="ChartBase"/>.</summary>
    protected ChartBase() => InitializeChartDepth();

    /// <summary>Asks for 180 pixels in height where the layout leaves it open. A <c>Height</c> of your own can be smaller.</summary>
    protected override Size MeasureOverride(Size availableSize) => new(0, Math.Min(180, availableSize.Height));
    /// <summary>The numbers to draw. Replace the list to change them.</summary>
    public IReadOnlyList<double> Values { get => GetValue(ValuesProperty); set => SetValue(ValuesProperty, value); }
    /// <summary>The main color of the chart. When null, the theme's primary color.</summary>
    public IBrush? Accent { get => GetValue(AccentProperty); set => SetValue(AccentProperty, value); }
    /// <summary>The room kept around the plot for labels and captions.</summary>
    public Thickness PlotPadding { get => GetValue(PlotPaddingProperty); set => SetValue(PlotPaddingProperty, value); }
    /// <summary>Raised after the data the chart draws changes.</summary>
    public event EventHandler? DataChanged;
    /// <summary>Replaces the values.</summary>
    public void SetValues(IEnumerable<double>? values) { IReadOnlyList<double> collected = values?.ToList() ?? []; SetCurrentValue(ValuesProperty, collected); }
    /// <summary>Removes every value.</summary>
    public void ClearValues() => SetValues(null);
    /// <summary>Reads a value by index. Returns false when the index is out of range.</summary>
    public bool TryGetValue(int index, out double value) { if (index >= 0 && index < Values.Count) { value = Values[index]; return true; } value = default; return false; }
    /// <summary>Called after the data changes. Raises <see cref="DataChanged"/>.</summary>
    protected virtual void OnDataChanged() => DataChanged?.Invoke(this, EventArgs.Empty);
    /// <summary>The rectangle the data is drawn in, in the chart's coordinates.</summary>
    protected virtual Rect Plot => ViewportPlot;
    /// <summary>The brush the chart draws with: <see cref="Accent"/>, or the theme's primary color.</summary>
    protected IBrush Primary => Accent ?? ResourceBrush("MillworkBrushPrimary", Brushes.RoyalBlue);
    /// <summary>The soft fill used under lines and behind boxes when no fill is set.</summary>
    protected IBrush DefaultFill => ResourceBrush("MillworkBrushPrimarySubtle", new SolidColorBrush(Color.FromArgb(48, 65, 105, 225)));
    // TryFindResource, not TryGetResource: the latter looks only at this control's own resources, so
    // the theme tokens were never found and every chart drew in the fallback colors.
    /// <summary>Finds a theme brush by its resource key, or returns the fallback.</summary>
    protected IBrush ResourceBrush(string key, IBrush fallback) => this.TryFindResource(key, ActualThemeVariant, out var value) && value is IBrush brush ? brush : fallback;
}

/// <summary>How a <see cref="BarChart"/> arranges several series in one category.</summary>
public enum BarChartLayout
{
    /// <summary>The bars stand side by side.</summary>
    Grouped,
    /// <summary>The bars sit on top of each other. Positive and negative values stack away from zero separately.</summary>
    Stacked,
}

/// <summary>Values as bars, for one series or several, upright or lying down.</summary>
public sealed class BarChart : CategoryChartBase
{
    /// <summary>Defines the <see cref="Orientation"/> property.</summary>
    public static readonly StyledProperty<ChartOrientation> OrientationProperty = AvaloniaProperty.Register<BarChart, ChartOrientation>(nameof(Orientation));
    /// <summary>Defines the <see cref="BarWidthRatio"/> property.</summary>
    public static readonly StyledProperty<double> BarWidthRatioProperty = AvaloniaProperty.Register<BarChart, double>(nameof(BarWidthRatio), .62, coerce: (_, v) => Math.Clamp(v, .05, 1));
    /// <summary>Defines the <see cref="BarCornerRadius"/> property.</summary>
    public static readonly StyledProperty<double> BarCornerRadiusProperty = AvaloniaProperty.Register<BarChart, double>(nameof(BarCornerRadius), 4, coerce: (_, v) => Math.Max(0, v));
    /// <inheritdoc />
    protected override bool CentersCategories => true;
    static BarChart() => AffectsRender<BarChart>(LayoutProperty, OrientationProperty, BarWidthRatioProperty, BarCornerRadiusProperty);
    /// <summary>Whether the bars stand up or run across.</summary>
    public ChartOrientation Orientation { get => GetValue(OrientationProperty); set => SetValue(OrientationProperty, value); }
    /// <summary>How much of its slot each bar fills, from 0.05 to 1.</summary>
    public double BarWidthRatio { get => GetValue(BarWidthRatioProperty); set => SetValue(BarWidthRatioProperty, value); }
    /// <summary>How rounded the ends of the bars are.</summary>
    public double BarCornerRadius { get => GetValue(BarCornerRadiusProperty); set => SetValue(BarCornerRadiusProperty, value); }
    /// <summary>Defines the <see cref="Layout"/> property.</summary>
    public static readonly StyledProperty<BarChartLayout> LayoutProperty = AvaloniaProperty.Register<BarChart, BarChartLayout>(nameof(Layout));
    /// <summary>Whether several series stand side by side or on top of each other.</summary>
    public BarChartLayout Layout { get => GetValue(LayoutProperty); set => SetValue(LayoutProperty, value); }
    /// <inheritdoc />
    protected override ChartDataItem? HitTestItem(Point position, IReadOnlyList<ChartDataItem> points)
    {
        foreach (var point in points)
        {
            var index = Series.ToList().FindIndex(series => (series.Id ?? Series.IndexOf(series).ToString(CultureInfo.InvariantCulture)) == point.SeriesId);
            if (TryGetBarBounds(Math.Max(0, index), point.Index, out var bounds) && bounds.Contains(position)) return point;
        }
        return base.HitTestItem(position, points);
    }
    /// <inheritdoc/>
    protected override IEnumerable<double> GetScaleValues(IReadOnlyList<RenderedSeries> series)
    {
        if (Layout != BarChartLayout.Stacked) return base.GetScaleValues(series);
        var count = series.Select(s => s.Values.Count).DefaultIfEmpty(0).Max();
        var totals = new List<double>();
        for (var i = 0; i < count; i++)
        {
            double positive = 0, negative = 0;
            foreach (var s in series)
                if (i < s.Values.Count && double.IsFinite(s.Values[i]))
                { if (s.Values[i] >= 0) positive = Add(positive, s.Values[i]); else negative = Add(negative, s.Values[i]); }
            totals.Add(positive); totals.Add(negative);
        }
        return totals;
    }
    private static double Add(double a, double b) => Math.Clamp(a + b, -double.MaxValue, double.MaxValue);
    private IEnumerable<(int Series, int Category, Rect Bounds, IBrush Brush)> Bars()
    {
        var series = GetRenderedSeries();
        var count = series.Select(s => s.Values.Count).DefaultIfEmpty(0).Max();
        if (count == 0) yield break;
        var (min, max) = GetRange(series);
        var p = Plot;
        var vertical = Orientation == ChartOrientation.Vertical;
        var slot = (vertical ? p.Width : p.Height) / count;
        var group = slot * BarWidthRatio;
        var width = Layout == BarChartLayout.Stacked ? group : group / series.Count;
        for (var i = 0; i < count; i++)
        {
            double positive = 0, negative = 0;
            for (var j = 0; j < series.Count; j++)
            {
                var s = series[j];
                if (i >= s.Values.Count || !double.IsFinite(s.Values[i])) continue;
                var value = s.Values[i];
                double start = 0, end = value;
                if (Layout == BarChartLayout.Stacked)
                {
                    start = value >= 0 ? positive : negative; end = Add(start, value);
                    if (value >= 0) positive = end; else negative = end;
                }
                var a = NormalizeValue(ValueAxis?.IsLogarithmic == true && start <= 0 ? min : start, min, max); var b = NormalizeValue(end, min, max);
                if (!double.IsFinite(a) || !double.IsFinite(b)) continue;
                var offset = i * slot + (slot - group) / 2 + (Layout == BarChartLayout.Grouped ? j * width : 0);
                var rect = vertical
                    ? new Rect(p.X + offset, p.Bottom - p.Height * Math.Max(a, b), width, p.Height * Math.Abs(b - a))
                    : new Rect(p.X + p.Width * Math.Min(a, b), p.Y + offset, p.Width * Math.Abs(b - a), width);
                yield return (s.Index, i, rect, s.Brush);
            }
        }
    }
    /// <summary>Finds where a bar is drawn, in the chart's coordinates. Returns false when the series is hidden or has no value there.</summary>
    public bool TryGetBarBounds(int seriesIndex, int categoryIndex, out Rect bounds)
    {
        foreach (var bar in Bars())
            if (bar.Series == seriesIndex && bar.Category == categoryIndex) { bounds = bar.Bounds; return true; }
        bounds = default; return false;
    }
    /// <inheritdoc/>
    public override void Render(DrawingContext c)
    {
        base.Render(c); using var plotClip = c.PushClip(ViewportPlot); DrawGrid(c, Orientation == ChartOrientation.Horizontal);
        var radius = Layout == BarChartLayout.Stacked ? 0 : BarCornerRadius;
        foreach (var bar in Bars()) c.DrawRectangle(bar.Brush, null, bar.Bounds, radius, radius);
     DrawInteractionOverlay(c); }
}

/// <summary>How often values fall in each range, as bars that touch.</summary>
public sealed class Histogram : CartesianChartBase
{
    /// <summary>Defines the <see cref="BinGap"/> property.</summary>
    public static readonly StyledProperty<double> BinGapProperty = AvaloniaProperty.Register<Histogram, double>(nameof(BinGap), 0, coerce: (_, v) => Math.Clamp(v, 0, .8));
    /// <summary>Defines the <see cref="Outline"/> property.</summary>
    public static readonly StyledProperty<IBrush?> OutlineProperty = AvaloniaProperty.Register<Histogram, IBrush?>(nameof(Outline));
    /// <summary>Defines the <see cref="OutlineThickness"/> property.</summary>
    public static readonly StyledProperty<double> OutlineThicknessProperty = AvaloniaProperty.Register<Histogram, double>(nameof(OutlineThickness), 1, coerce: (_, v) => Math.Max(0, v));
    /// <inheritdoc/>
    protected override bool CentersCategories => true;
    static Histogram() => AffectsRender<Histogram>(BinGapProperty, OutlineProperty, OutlineThicknessProperty);
    /// <summary>How much of each bar's slot is left empty, from 0 to 0.8.</summary>
    public double BinGap { get => GetValue(BinGapProperty); set => SetValue(BinGapProperty, value); }
    /// <summary>The color of the line around each bar.</summary>
    public IBrush? Outline { get => GetValue(OutlineProperty); set => SetValue(OutlineProperty, value); }
    /// <summary>The width of the line around each bar.</summary>
    public double OutlineThickness { get => GetValue(OutlineThicknessProperty); set => SetValue(OutlineThicknessProperty, value); }
    private Rect BarAt(int index)
    {
        var p = Plot; var slot = p.Width / Values.Count; var gap = slot * BinGap; var height = p.Height * Normalize(Values[index]);
        return new Rect(p.X + index * slot + gap / 2, p.Bottom - height, Math.Max(1, slot - gap), height);
    }
    /// <summary>One item per bin, in the middle of its bar.</summary>
    protected override IReadOnlyList<ChartDataItem> GetDataItems() => Provided(() =>
        Enumerable.Range(0, Values.Count).Where(index => double.IsFinite(Values[index])).Select(index => new ChartDataItem("values", index, CategoryLabel(index), Values[index], BarAt(index).Center)).ToArray());
    /// <summary>Finds the bin whose bar is under the pointer.</summary>
    protected override ChartDataItem? HitTestItem(Point position, IReadOnlyList<ChartDataItem> points) =>
        (DataItemsProvider is null ? points.FirstOrDefault(point => BarAt(point.Index).Contains(position)) : null) ?? base.HitTestItem(position, points);
    /// <inheritdoc/>
    public override void Render(DrawingContext c)
    {
        base.Render(c); using var plotClip = c.PushClip(ViewportPlot.Inflate(OutlineThickness / 2)); DrawGrid(c);
        var pen = OutlineThickness > 0 ? new Pen(Outline ?? DefaultGrid, OutlineThickness) : null;
        for (var i = 0; i < Values.Count; i++) if (double.IsFinite(Values[i])) c.DrawRectangle(Primary, pen, BarAt(i));
        DrawInteractionOverlay(c);
    }
}

/// <summary>Values joined by a line, for one series or several.</summary>
public sealed class LineChart : TrendChartBase
{
    /// <summary>Defines the <see cref="StrokeThickness"/> property.</summary>
    public static readonly StyledProperty<double> StrokeThicknessProperty = AvaloniaProperty.Register<LineChart, double>(nameof(StrokeThickness), 3, coerce: (_, v) => Math.Max(0, v));
    /// <summary>Defines the <see cref="ShowMarkers"/> property.</summary>
    public static readonly StyledProperty<bool> ShowMarkersProperty = AvaloniaProperty.Register<LineChart, bool>(nameof(ShowMarkers), true);
    /// <summary>Defines the <see cref="MarkerSize"/> property.</summary>
    public static readonly StyledProperty<double> MarkerSizeProperty = AvaloniaProperty.Register<LineChart, double>(nameof(MarkerSize), 8, coerce: (_, v) => Math.Max(0, v));
    /// <summary>Defines the <see cref="MarkerFill"/> property.</summary>
    public static readonly StyledProperty<IBrush?> MarkerFillProperty = AvaloniaProperty.Register<LineChart, IBrush?>(nameof(MarkerFill));
    /// <summary>Defines the <see cref="MarkerOutline"/> property.</summary>
    public static readonly StyledProperty<IBrush?> MarkerOutlineProperty = AvaloniaProperty.Register<LineChart, IBrush?>(nameof(MarkerOutline));
    /// <summary>Defines the <see cref="MarkerOutlineThickness"/> property.</summary>
    public static readonly StyledProperty<double> MarkerOutlineThicknessProperty = AvaloniaProperty.Register<LineChart, double>(nameof(MarkerOutlineThickness), 0, coerce: (_, v) => double.IsFinite(v) ? Math.Max(0, v) : 0);
    /// <summary>Defines the <see cref="MarkerShape"/> property.</summary>
    public static readonly StyledProperty<ChartMarkerShape> MarkerShapeProperty = AvaloniaProperty.Register<LineChart, ChartMarkerShape>(nameof(MarkerShape));
    static LineChart() => AffectsRender<LineChart>(StrokeThicknessProperty, ShowMarkersProperty, MarkerSizeProperty, MarkerFillProperty, MarkerOutlineProperty, MarkerOutlineThicknessProperty, MarkerShapeProperty);
    /// <summary>The width of the lines.</summary>
    public double StrokeThickness { get => GetValue(StrokeThicknessProperty); set => SetValue(StrokeThicknessProperty, value); }
    /// <summary>Draws a mark at each value.</summary>
    public bool ShowMarkers { get => GetValue(ShowMarkersProperty); set => SetValue(ShowMarkersProperty, value); }
    /// <summary>The size of the marks, in device-independent pixels.</summary>
    public double MarkerSize { get => GetValue(MarkerSizeProperty); set => SetValue(MarkerSizeProperty, value); }
    /// <summary>What fills the marks. When null, the color of the series.</summary>
    public IBrush? MarkerFill { get => GetValue(MarkerFillProperty); set => SetValue(MarkerFillProperty, value); }
    /// <summary>The color of the line around each mark. When null, the color of the series.</summary>
    public IBrush? MarkerOutline { get => GetValue(MarkerOutlineProperty); set => SetValue(MarkerOutlineProperty, value); }
    /// <summary>The width of the line around each mark. Zero draws none.</summary>
    public double MarkerOutlineThickness { get => GetValue(MarkerOutlineThicknessProperty); set => SetValue(MarkerOutlineThicknessProperty, value); }
    /// <summary>The shape of the marks.</summary>
    public ChartMarkerShape MarkerShape { get => GetValue(MarkerShapeProperty); set => SetValue(MarkerShapeProperty, value); }
    /// <inheritdoc/>
    public override void Render(DrawingContext c)
    {
        base.Render(c);
        DrawGrid(c);
        var series = GetRenderedSeries();
        var count = series.Select(s => s.Values.Count).DefaultIfEmpty(0).Max();
        var (min, max) = GetRange(series);
        foreach (var s in series)
        {
            var pen = CreateStroke(StrokeThickness, s.Brush);
            foreach (var segment in GetSegments(s.Values, count, min, max))
            {
                if (segment.Count > 1 && pen is not null)
                    using (c.PushClip(LineClip(StrokeThickness))) c.DrawGeometry(null, pen, CreatePath(segment));
                if (!ShowMarkers || MarkerSize <= 0) continue;
                var outline = MarkerOutlineThickness > 0 ? new Pen(MarkerOutline ?? s.Brush, MarkerOutlineThickness) : null;
                foreach (var point in segment) if (IsInView(point)) DrawMarker(c, point, MarkerFill ?? s.Brush, outline);
            }
        }
        DrawInteractionOverlay(c);
    }

    private void DrawMarker(DrawingContext c, Point point, IBrush fill, Pen? outline)
    {
        var radius = MarkerSize / 2;
        if (MarkerShape == ChartMarkerShape.Square)
            c.DrawRectangle(fill, outline, new Rect(point.X - radius, point.Y - radius, MarkerSize, MarkerSize));
        else if (MarkerShape == ChartMarkerShape.Diamond)
        {
            var geometry = new StreamGeometry();
            using (var path = geometry.Open())
            {
                path.BeginFigure(new Point(point.X, point.Y - radius), true);
                path.LineTo(new Point(point.X + radius, point.Y));
                path.LineTo(new Point(point.X, point.Y + radius));
                path.LineTo(new Point(point.X - radius, point.Y));
                path.EndFigure(true);
            }
            c.DrawGeometry(fill, outline, geometry);
        }
        else c.DrawEllipse(fill, outline, point, radius, radius);
    }
}

/// <summary>Shares of a whole as slices, or as a ring.</summary>
public sealed class PieChart : ChartBase
{
    /// <summary>Defines the <see cref="StartAngle"/> property.</summary>
    public static readonly StyledProperty<double> StartAngleProperty = AvaloniaProperty.Register<PieChart, double>(nameof(StartAngle), -90);
    /// <summary>Defines the <see cref="InnerRadiusRatio"/> property.</summary>
    public static readonly StyledProperty<double> InnerRadiusRatioProperty = AvaloniaProperty.Register<PieChart, double>(nameof(InnerRadiusRatio), 0, coerce: (_, v) => Math.Clamp(v, 0, .9));
    /// <summary>Defines the <see cref="Palette"/> property.</summary>
    public static readonly StyledProperty<IReadOnlyList<IBrush>> PaletteProperty = AvaloniaProperty.Register<PieChart, IReadOnlyList<IBrush>>(nameof(Palette), Array.Empty<IBrush>());
    /// <summary>Defines the <see cref="SliceOutline"/> property.</summary>
    public static readonly StyledProperty<IBrush?> SliceOutlineProperty = AvaloniaProperty.Register<PieChart, IBrush?>(nameof(SliceOutline));
    /// <summary>Defines the <see cref="SliceOutlineThickness"/> property.</summary>
    public static readonly StyledProperty<double> SliceOutlineThicknessProperty = AvaloniaProperty.Register<PieChart, double>(nameof(SliceOutlineThickness), 0, coerce: (_, v) => Math.Max(0, v));
    static PieChart() => AffectsRender<PieChart>(StartAngleProperty, InnerRadiusRatioProperty, PaletteProperty, SliceOutlineProperty, SliceOutlineThicknessProperty);
    /// <summary>Where the first slice begins, in degrees. -90, the default, is the top.</summary>
    public double StartAngle { get => GetValue(StartAngleProperty); set => SetValue(StartAngleProperty, value); }
    /// <summary>How large the hole is, as a fraction of the radius. Zero draws a full pie.</summary>
    public double InnerRadiusRatio { get => GetValue(InnerRadiusRatioProperty); set => SetValue(InnerRadiusRatioProperty, value); }
    /// <summary>The colors of the slices, used again from the start when there are more slices. Empty uses theme colors.</summary>
    public IReadOnlyList<IBrush> Palette { get => GetValue(PaletteProperty); set => SetValue(PaletteProperty, value); }
    /// <summary>The color of the lines between slices. When null, the background color of the theme.</summary>
    public IBrush? SliceOutline { get => GetValue(SliceOutlineProperty); set => SetValue(SliceOutlineProperty, value); }
    /// <summary>The width of the lines between slices. Zero draws none.</summary>
    public double SliceOutlineThickness { get => GetValue(SliceOutlineThicknessProperty); set => SetValue(SliceOutlineThicknessProperty, value); }
    /// <inheritdoc/>
    protected override IReadOnlyList<ChartDataItem> GetDataItems() => Provided(OwnItems);
    private IReadOnlyList<ChartDataItem> OwnItems()
    {
        var total = Values.Where(double.IsFinite).Sum(value => Math.Max(0, value)); var angle = StartAngle;
        var items = new List<ChartDataItem>();
        for (var i = 0; i < Values.Count; i++)
        {
            if (!double.IsFinite(Values[i]) || Values[i] <= 0 || total <= 0) continue;
            var sweep = Values[i] / total * 360; var middle = (angle + sweep / 2) * Math.PI / 180;
            var radius = Math.Min(Plot.Width, Plot.Height) * (1 + InnerRadiusRatio) / 4;
            items.Add(new("values", i, CategoryLabel(i), Values[i], Plot.Center + new Vector(Math.Cos(middle) * radius, Math.Sin(middle) * radius))); angle += sweep;
        }
        return items;
    }
    /// <inheritdoc/>
    protected override ChartDataItem? HitTestItem(Point position, IReadOnlyList<ChartDataItem> points)
    {
        var delta = position - Plot.Center; var radius = Math.Min(Plot.Width, Plot.Height) / 2;
        if (Math.Sqrt(delta.X * delta.X + delta.Y * delta.Y) > radius || Math.Sqrt(delta.X * delta.X + delta.Y * delta.Y) < radius * InnerRadiusRatio) return null;
        var angle = ((Math.Atan2(delta.Y, delta.X) * 180 / Math.PI - StartAngle) % 360 + 360) % 360;
        var total = points.Sum(point => point.Value); double sum = 0;
        foreach (var point in points) { sum += point.Value / total * 360; if (angle < sum) return point; }
        return base.HitTestItem(position, points);
    }
    /// <inheritdoc/>
    public override void Render(DrawingContext c) { base.Render(c); var total = Values.Sum(v => Math.Max(0, v)); if (total <= 0) return; var p = Plot; var center = p.Center; var radius = Math.Min(p.Width, p.Height) / 2; var start = StartAngle; IReadOnlyList<IBrush> defaults = [Primary, ResourceBrush("MillworkBrushSuccess", Brushes.SeaGreen), ResourceBrush("MillworkBrushWarning", Brushes.Goldenrod), ResourceBrush("MillworkBrushDanger", Brushes.IndianRed), ResourceBrush("MillworkBrushInfo", Brushes.DeepSkyBlue)]; var colors = Palette.Count > 0 ? Palette : defaults; var pen = SliceOutlineThickness > 0 ? new Pen(SliceOutline ?? ResourceBrush("MillworkBrushSurface", Brushes.White), SliceOutlineThickness) : null; for (var i = 0; i < Values.Count; i++) { var sweep = Math.Max(0, Values[i]) / total * 360; if (sweep <= 0) continue; c.DrawGeometry(colors[i % colors.Count], pen, Slice(center, radius, radius * InnerRadiusRatio, start, sweep)); start += sweep; }  DrawInteractionOverlay(c); }
    /// <summary>One slice. With an inner radius it is a piece of a ring, so what is behind the chart shows through the hole.</summary>
    private static StreamGeometry Slice(Point center, double radius, double inner, double start, double sweep)
    {
        var geometry = new StreamGeometry(); using var path = geometry.Open();
        // An arc that ends where it began draws nothing, so a slice that is the whole chart is drawn in two halves.
        if (sweep >= 359.999)
        {
            path.SetFillRule(FillRule.EvenOdd);
            foreach (var r in inner > 0 ? new[] { radius, inner } : [radius])
            {
                path.BeginFigure(Polar(center, r, start), true);
                path.ArcTo(Polar(center, r, start + 180), new Size(r, r), 0, false, SweepDirection.Clockwise);
                path.ArcTo(Polar(center, r, start), new Size(r, r), 0, false, SweepDirection.Clockwise); path.EndFigure(true);
            }
            return geometry;
        }
        path.BeginFigure(inner > 0 ? Polar(center, inner, start) : center, true); path.LineTo(Polar(center, radius, start));
        path.ArcTo(Polar(center, radius, start + sweep), new Size(radius, radius), 0, sweep > 180, SweepDirection.Clockwise);
        if (inner > 0) { path.LineTo(Polar(center, inner, start + sweep)); path.ArcTo(Polar(center, inner, start), new Size(inner, inner), 0, sweep > 180, SweepDirection.CounterClockwise); }
        path.EndFigure(true); return geometry;
    }
    private static Point Polar(Point c, double r, double d) { var a = d * Math.PI / 180; return new Point(c.X + r * Math.Cos(a), c.Y + r * Math.Sin(a)); }
}

/// <summary>Values joined by a line, with the space under it filled.</summary>
public sealed class AreaChart : TrendChartBase
{
    /// <summary>Defines the <see cref="StrokeThickness"/> property.</summary>
    public static readonly StyledProperty<double> StrokeThicknessProperty = AvaloniaProperty.Register<AreaChart, double>(nameof(StrokeThickness), 3, coerce: (_, v) => Math.Max(0, v));
    /// <summary>Defines the <see cref="AreaFill"/> property.</summary>
    public static readonly StyledProperty<IBrush?> AreaFillProperty = AvaloniaProperty.Register<AreaChart, IBrush?>(nameof(AreaFill));
    /// <summary>Defines the <see cref="Baseline"/> property.</summary>
    public static readonly StyledProperty<double> BaselineProperty = AvaloniaProperty.Register<AreaChart, double>(nameof(Baseline), double.NaN);
    static AreaChart() => AffectsRender<AreaChart>(StrokeThicknessProperty, AreaFillProperty, BaselineProperty);
    /// <summary>The width of the line along the top of the area.</summary>
    public double StrokeThickness { get => GetValue(StrokeThicknessProperty); set => SetValue(StrokeThicknessProperty, value); }
    /// <summary>What fills the area. When null, the theme's soft primary color.</summary>
    public IBrush? AreaFill { get => GetValue(AreaFillProperty); set => SetValue(AreaFillProperty, value); }
    /// <summary>The value the area fills toward. <c>NaN</c>, the default, fills to the bottom of the plot.</summary>
    public double Baseline { get => GetValue(BaselineProperty); set => SetValue(BaselineProperty, value); }
    /// <inheritdoc/>
    public override void Render(DrawingContext c)
    {
        base.Render(c); using var plotClip = c.PushClip(LineClip(StrokeThickness));
        DrawGrid(c);
        var series = GetRenderedSeries();
        var count = series.Select(s => s.Values.Count).DefaultIfEmpty(0).Max();
        var (min, max) = GetRange(series);
        var baseline = double.IsFinite(Baseline) ? Plot.Bottom - Plot.Height * NormalizeValue(Baseline, min, max) : Plot.Bottom;
        foreach (var s in series)
        {
        var pen = CreateStroke(StrokeThickness, s.Brush);
        foreach (var segment in GetSegments(s.Values, count, min, max))
        {
            if (segment.Count < 2) continue;
            c.DrawGeometry(AreaFill ?? s.Fill, null, CreatePath(segment, baseline));
            if (pen is not null) c.DrawGeometry(null, pen, CreatePath(segment));
        }
        }
     DrawInteractionOverlay(c); }
}

/// <summary>Points placed by two values, to show how the two relate.</summary>
public sealed class ScatterPlot : CartesianChartBase
{
    /// <summary>Defines the <see cref="Points"/> property.</summary>
    public static readonly StyledProperty<IReadOnlyList<ChartPoint>> PointsProperty = AvaloniaProperty.Register<ScatterPlot, IReadOnlyList<ChartPoint>>(nameof(Points), Array.Empty<ChartPoint>());
    /// <summary>Defines the <see cref="MinimumX"/> property.</summary>
    public static readonly StyledProperty<double> MinimumXProperty = AvaloniaProperty.Register<ScatterPlot, double>(nameof(MinimumX), double.NaN);
    /// <summary>Defines the <see cref="MaximumX"/> property.</summary>
    public static readonly StyledProperty<double> MaximumXProperty = AvaloniaProperty.Register<ScatterPlot, double>(nameof(MaximumX), double.NaN);
    /// <summary>Defines the <see cref="MarkerSize"/> property.</summary>
    public static readonly StyledProperty<double> MarkerSizeProperty = AvaloniaProperty.Register<ScatterPlot, double>(nameof(MarkerSize), 10, coerce: (_, v) => Math.Max(0, v));
    /// <summary>Defines the <see cref="MarkerFill"/> property.</summary>
    public static readonly StyledProperty<IBrush?> MarkerFillProperty = AvaloniaProperty.Register<ScatterPlot, IBrush?>(nameof(MarkerFill));
    /// <summary>Defines the <see cref="MarkerOutline"/> property.</summary>
    public static readonly StyledProperty<IBrush?> MarkerOutlineProperty = AvaloniaProperty.Register<ScatterPlot, IBrush?>(nameof(MarkerOutline));
    /// <summary>Defines the <see cref="MarkerOutlineThickness"/> property.</summary>
    public static readonly StyledProperty<double> MarkerOutlineThicknessProperty = AvaloniaProperty.Register<ScatterPlot, double>(nameof(MarkerOutlineThickness), 3, coerce: (_, v) => Math.Max(0, v));
    static ScatterPlot() => AffectsRender<ScatterPlot>(PointsProperty, MinimumXProperty, MaximumXProperty, MarkerSizeProperty, MarkerFillProperty, MarkerOutlineProperty, MarkerOutlineThicknessProperty);
    /// <summary>The points to draw. Replace the list to change them.</summary>
    public IReadOnlyList<ChartPoint> Points { get => GetValue(PointsProperty); set => SetValue(PointsProperty, value); }
    /// <summary>The lowest value on the horizontal axis. <c>NaN</c> takes it from the points.</summary>
    public double MinimumX { get => GetValue(MinimumXProperty); set => SetValue(MinimumXProperty, value); }
    /// <summary>The highest value on the horizontal axis. <c>NaN</c> takes it from the points.</summary>
    public double MaximumX { get => GetValue(MaximumXProperty); set => SetValue(MaximumXProperty, value); }
    /// <summary>The size of the points, in device-independent pixels.</summary>
    public double MarkerSize { get => GetValue(MarkerSizeProperty); set => SetValue(MarkerSizeProperty, value); }
    /// <summary>What fills the points. When null, the chart's main color.</summary>
    public IBrush? MarkerFill { get => GetValue(MarkerFillProperty); set => SetValue(MarkerFillProperty, value); }
    /// <summary>The color of the line around each point.</summary>
    public IBrush? MarkerOutline { get => GetValue(MarkerOutlineProperty); set => SetValue(MarkerOutlineProperty, value); }
    /// <summary>The width of the line around each point. Zero draws none.</summary>
    public double MarkerOutlineThickness { get => GetValue(MarkerOutlineThicknessProperty); set => SetValue(MarkerOutlineThicknessProperty, value); }
    private IEnumerable<ChartPoint> Finite => Points.Where(point => double.IsFinite(point.X) && double.IsFinite(point.Y));
    /// <inheritdoc />
    protected override double EffectiveMinimum => double.IsFinite(Minimum) ? Minimum : Math.Min(0, Finite.Select(point => point.Y).DefaultIfEmpty(0).Min());
    /// <inheritdoc />
    protected override double EffectiveMaximum { get { var high = double.IsFinite(Maximum) ? Maximum : Math.Max(0, Finite.Select(point => point.Y).DefaultIfEmpty(1).Max()); var low = EffectiveMinimum; return high <= low ? low + 1 : high; } }
    private protected override (double Minimum, double Maximum)? HorizontalRange
    {
        get
        {
            var low = double.IsFinite(MinimumX) ? MinimumX : Math.Min(0, Finite.Select(point => point.X).DefaultIfEmpty(0).Min());
            var high = double.IsFinite(MaximumX) ? MaximumX : Math.Max(0, Finite.Select(point => point.X).DefaultIfEmpty(1).Max());
            return (low, high <= low ? low + 1 : high);
        }
    }
    private Point PositionOf(ChartPoint point)
    {
        var p = Plot; var (low, high) = HorizontalRange!.Value;
        return new(p.X + p.Width * Math.Clamp((point.X - low) / (high - low), 0, 1), p.Bottom - p.Height * Normalize(point.Y));
    }
    /// <summary>One item per point, named by <see cref="ChartBase.CategoryLabels"/> when they are set.</summary>
    protected override IReadOnlyList<ChartDataItem> GetDataItems() => Provided(() =>
        Points.Select((v, i) => (v, i)).Where(item => double.IsFinite(item.v.X) && double.IsFinite(item.v.Y)).Select(item => new ChartDataItem("points", item.i, item.i < CategoryLabels.Count ? CategoryLabels[item.i] : $"{item.v.X:0.##}, {item.v.Y:0.##}", item.v.Y, PositionOf(item.v))).ToArray());
    /// <inheritdoc/>
    public override void Render(DrawingContext c)
    {
        base.Render(c); DrawGrid(c);
        var pen = MarkerOutlineThickness > 0 ? new Pen(MarkerOutline ?? DefaultFill, MarkerOutlineThickness) : null;
        foreach (var point in Finite) if (IsInView(PositionOf(point))) c.DrawEllipse(MarkerFill ?? Primary, pen, PositionOf(point), MarkerSize / 2, MarkerSize / 2);
        DrawInteractionOverlay(c);
    }
}
