using System.Collections.ObjectModel;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace Millwork.Controls;

/// <summary>
/// A chart whose values are measured against axes: grid lines, value range, tick labels, reference
/// lines, zooming and region selection. Charts without axes, such as <see cref="PieChart"/> and
/// <see cref="HeatMap"/>, derive from <see cref="ChartBase"/> directly.
/// </summary>
public abstract partial class CartesianChartBase : ChartBase
{
    /// <summary>Defines the <see cref="ShowGridLines"/> property.</summary>
    public static readonly StyledProperty<bool> ShowGridLinesProperty = AvaloniaProperty.Register<CartesianChartBase, bool>(nameof(ShowGridLines), true);
    /// <summary>Whether grid lines are drawn behind the data.</summary>
    public bool ShowGridLines { get => GetValue(ShowGridLinesProperty); set => SetValue(ShowGridLinesProperty, value); }
    /// <summary>Defines the <see cref="GridLineCount"/> property.</summary>
    public static readonly StyledProperty<int> GridLineCountProperty = AvaloniaProperty.Register<CartesianChartBase, int>(nameof(GridLineCount), 5, coerce: (_, value) => Math.Clamp(value, 2, 12));
    /// <summary>Number of grid lines, from 2 to 12.</summary>
    public int GridLineCount { get => GetValue(GridLineCountProperty); set => SetValue(GridLineCountProperty, value); }
    /// <summary>Defines the <see cref="GridLineBrush"/> property.</summary>
    public static readonly StyledProperty<IBrush?> GridLineBrushProperty = AvaloniaProperty.Register<CartesianChartBase, IBrush?>(nameof(GridLineBrush));
    /// <summary>Color of the grid lines.</summary>
    public IBrush? GridLineBrush { get => GetValue(GridLineBrushProperty); set => SetValue(GridLineBrushProperty, value); }
    /// <summary>Defines the <see cref="GridLineThickness"/> property.</summary>
    public static readonly StyledProperty<double> GridLineThicknessProperty = AvaloniaProperty.Register<CartesianChartBase, double>(nameof(GridLineThickness), 1, coerce: (_, value) => Math.Max(0, value));
    /// <summary>Thickness of the grid lines.</summary>
    public double GridLineThickness { get => GetValue(GridLineThicknessProperty); set => SetValue(GridLineThicknessProperty, value); }
    /// <summary>Defines the <see cref="Minimum"/> property.</summary>
    public static readonly StyledProperty<double> MinimumProperty = AvaloniaProperty.Register<CartesianChartBase, double>(nameof(Minimum), double.NaN);
    /// <summary>Lower end of the value axis. <see cref="double.NaN"/> fits the data.</summary>
    public double Minimum { get => GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    /// <summary>Defines the <see cref="Maximum"/> property.</summary>
    public static readonly StyledProperty<double> MaximumProperty = AvaloniaProperty.Register<CartesianChartBase, double>(nameof(Maximum), double.NaN);
    /// <summary>Upper end of the value axis. <see cref="double.NaN"/> fits the data.</summary>
    public double Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    /// <summary>Defines the <see cref="ValueAxis"/> property.</summary>
    public static readonly StyledProperty<ChartAxis?> ValueAxisProperty = AvaloniaProperty.Register<CartesianChartBase, ChartAxis?>(nameof(ValueAxis));
    /// <summary>Ticks, formatting and scale of the value axis.</summary>
    public ChartAxis? ValueAxis { get => GetValue(ValueAxisProperty); set => SetValue(ValueAxisProperty, value); }
    /// <summary>Defines the <see cref="ShowAxisLabels"/> property.</summary>
    public static readonly StyledProperty<bool> ShowAxisLabelsProperty = AvaloniaProperty.Register<CartesianChartBase, bool>(nameof(ShowAxisLabels));
    /// <summary>Whether tick and category labels are drawn. Leave room for them with <see cref="ChartBase.PlotPadding"/>.</summary>
    public bool ShowAxisLabels { get => GetValue(ShowAxisLabelsProperty); set => SetValue(ShowAxisLabelsProperty, value); }
    /// <summary>Defines the <see cref="EnableZoom"/> property.</summary>
    public static readonly StyledProperty<bool> EnableZoomProperty = AvaloniaProperty.Register<CartesianChartBase, bool>(nameof(EnableZoom));
    /// <summary>Whether the wheel, keyboard and Ctrl+drag zoom and pan along the category axis.</summary>
    public bool EnableZoom { get => GetValue(EnableZoomProperty); set => SetValue(EnableZoomProperty, value); }
    /// <summary>Defines the <see cref="EnableBrushSelection"/> property.</summary>
    public static readonly StyledProperty<bool> EnableBrushSelectionProperty = AvaloniaProperty.Register<CartesianChartBase, bool>(nameof(EnableBrushSelection));
    /// <summary>Whether Shift+drag selects a region.</summary>
    public bool EnableBrushSelection { get => GetValue(EnableBrushSelectionProperty); set => SetValue(EnableBrushSelectionProperty, value); }
    /// <summary>Defines the <see cref="ReferenceLines"/> property.</summary>
    public static readonly DirectProperty<CartesianChartBase, IList<ChartReferenceLine>> ReferenceLinesProperty =
        AvaloniaProperty.RegisterDirect<CartesianChartBase, IList<ChartReferenceLine>>(nameof(ReferenceLines), owner => owner.ReferenceLines, (owner, value) => owner.ReferenceLines = value);
    private readonly OwnedList<ChartReferenceLine> _referenceLines;
    /// <summary>Horizontal lines marking values of interest. Edit this list, or bind one of your own.</summary>
    public IList<ChartReferenceLine> ReferenceLines
    {
        get => _referenceLines.Items;
        set { var old = _referenceLines.Items; if (_referenceLines.Use(value)) RaisePropertyChanged(ReferenceLinesProperty, old, _referenceLines.Items); }
    }
    /// <summary>Raised when the visible part of the category axis changes.</summary>
    public event EventHandler? ViewChanged;
    private double _viewStart, _viewEnd = 1;
    private Point? _panStart;
    private double _panViewStart, _panViewEnd;
    private ChartAxis? _observedAxis;

    static CartesianChartBase() => AffectsRender<CartesianChartBase>(ShowGridLinesProperty, GridLineCountProperty, GridLineBrushProperty, GridLineThicknessProperty,
        MinimumProperty, MaximumProperty, ValueAxisProperty, ShowAxisLabelsProperty, EnableZoomProperty);

    /// <summary>Creates a chart with axes.</summary>
    protected CartesianChartBase() => _referenceLines = new OwnedList<ChartReferenceLine>(InvalidateVisual).Start();

    /// <summary>Whether this chart can zoom, pan and select regions.</summary>
    protected virtual bool SupportsZoom => true;
    /// <summary>Whether a category label sits in the middle of its slot, as under a bar, instead of on its point.</summary>
    protected virtual bool CentersCategories => false;
    /// <summary>The range along the bottom when it measures numbers instead of naming categories.</summary>
    private protected virtual (double Minimum, double Maximum)? HorizontalRange => null;
    /// <summary>The whole plot, which is wider than the visible part while zoomed in.</summary>
    protected override Rect Plot
    {
        get
        {
            var plot = ViewportPlot; if (!SupportsZoom || !EnableZoom) return plot;
            var span = Math.Max(.01, _viewEnd - _viewStart);
            return new(plot.X - plot.Width * _viewStart / span, plot.Y, plot.Width / span, plot.Height);
        }
    }
    /// <summary>Lower end of the value axis after fitting it to the data.</summary>
    protected virtual double EffectiveMinimum => double.IsFinite(Minimum) ? Minimum : Math.Min(0, Values.Where(double.IsFinite).DefaultIfEmpty(0).Min());
    /// <summary>Upper end of the value axis after fitting it to the data.</summary>
    protected virtual double EffectiveMaximum { get { var v = double.IsFinite(Maximum) ? Maximum : Math.Max(0, Values.Where(double.IsFinite).DefaultIfEmpty(1).Max()); return v <= EffectiveMinimum ? EffectiveMinimum + 1 : v; } }
    /// <summary>The grid line color after falling back to the theme.</summary>
    protected IBrush DefaultGrid => GridLineBrush ?? ResourceBrush("MillworkBrushOutline", Brushes.LightGray);
    /// <summary>Maps a value to a fraction of the value axis.</summary>
    protected double Normalize(double value) => Math.Clamp(ValueAxis?.Normalize(value, EffectiveMinimum, EffectiveMaximum) ?? (value - EffectiveMinimum) / (EffectiveMaximum - EffectiveMinimum), 0, 1);
    /// <summary>The position of a value in the plot.</summary>
    protected Point PointAt(int i, double value) { var p = Plot; return new Point(Values.Count <= 1 ? p.Center.X : p.X + p.Width * i / (Values.Count - 1), p.Bottom - p.Height * Normalize(value)); }
    /// <summary>Draws the grid lines behind the data.</summary>
    protected void DrawGrid(DrawingContext c, bool vertical = false) { if (!ShowGridLines || GridLineThickness <= 0) return; var p = Plot; var pen = new Pen(DefaultGrid, GridLineThickness); for (var i = 0; i < GridLineCount; i++) { var r = i / (double)(GridLineCount - 1); if (vertical) { var x = p.X + p.Width * r; c.DrawLine(pen, new Point(x, p.Y), new Point(x, p.Bottom)); } else { var y = p.Y + p.Height * r; c.DrawLine(pen, new Point(p.X, y), new Point(p.Right, y)); } } }

    /// <inheritdoc />
    protected override IReadOnlyList<ChartDataItem> GetDataItems() => Provided(() =>
        Values.Select((value, index) => new ChartDataItem("values", index, CategoryLabel(index), value, PointAt(index, value))).Where(item => double.IsFinite(item.Value)).ToArray());
    /// <inheritdoc />
    protected override string FormatValue(double value) => ValueAxis?.Format(value) ?? base.FormatValue(value);

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ValueAxisProperty && this.IsAttachedToVisualTree()) ObserveAxis(ValueAxis);
    }
    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); ObserveAxis(ValueAxis); }
    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { ObserveAxis(null); base.OnDetachedFromVisualTree(e); }
    // Only while attached: an axis may be shared, and must not keep every chart that used it alive.
    private void ObserveAxis(ChartAxis? axis)
    {
        if (_observedAxis is not null) _observedAxis.PropertyChanged -= OnAxisChanged;
        _observedAxis = axis;
        if (_observedAxis is not null) _observedAxis.PropertyChanged += OnAxisChanged;
    }
    private void OnAxisChanged(object? sender, AvaloniaPropertyChangedEventArgs e) => InvalidateVisual();

    private protected override bool IsDragging => _panStart is not null;
    private protected override bool BeginDrag(PointerPressedEventArgs e)
    {
        if (BeginBrush(e)) return true;
        if (!EnableZoom || !SupportsZoom || !e.KeyModifiers.HasFlag(KeyModifiers.Control)) return false;
        _panStart = e.GetPosition(this); _panViewStart = _viewStart; _panViewEnd = _viewEnd; e.Pointer.Capture(this); e.Handled = true;
        return true;
    }
    private protected override bool ContinueDrag(PointerEventArgs e)
    {
        if (UpdateBrush(e)) return true;
        if (_panStart is not { } start) return false;
        var shift = (e.GetPosition(this).X - start.X) / Math.Max(1, ViewportPlot.Width) * (_panViewEnd - _panViewStart); SetView(_panViewStart - shift, _panViewEnd - shift);
        return true;
    }
    private protected override bool EndDrag(PointerReleasedEventArgs e)
    {
        if (EndBrush(e)) return true;
        if (_panStart is null) return false;
        _panStart = null; e.Pointer.Capture(null); e.Handled = true;
        return true;
    }
    private protected override void CancelDrag() { _panStart = null; _brushStart = _brushEnd = null; InvalidateVisual(); }
    private protected override bool HandleViewKey(KeyEventArgs e)
    {
        if (e.Key is Key.Add or Key.OemPlus) Zoom(.8);
        else if (e.Key is Key.Subtract or Key.OemMinus) Zoom(1.25);
        else if (e.Key == Key.Escape) ResetView();
        else return false;
        return true;
    }
    /// <inheritdoc />
    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e); if (!EnableZoom || !SupportsZoom || !IsEffectivelyEnabled) return;
        var fraction = Math.Clamp((e.GetPosition(this).X - ViewportPlot.X) / Math.Max(1, ViewportPlot.Width), 0, 1);
        Zoom(e.Delta.Y > 0 ? .8 : 1.25, fraction); e.Handled = true;
    }
    /// <summary>Zooms the view. A factor above 1 zooms in; the anchor, from 0 to 1, is the place along the plot that stays put.</summary>
    public void Zoom(double factor, double anchor = .5)
    {
        if (!EnableZoom || !SupportsZoom || !double.IsFinite(factor) || factor <= 0) return;
        var span = _viewEnd - _viewStart; var next = Math.Clamp(span * factor, .01, 1);
        var center = _viewStart + Math.Clamp(anchor, 0, 1) * span;
        SetView(center - anchor * next, center + (1 - anchor) * next);
    }
    /// <summary>Shows part of the data. Both ends are fractions of the whole, from 0 to 1.</summary>
    public void SetView(double start, double end)
    {
        if (!double.IsFinite(start) || !double.IsFinite(end) || end <= start) return;
        var span = Math.Clamp(end - start, .01, 1); _viewStart = Math.Clamp(start, 0, 1 - span); _viewEnd = _viewStart + span;
        SetHighlight(null); InvalidateVisual(); ViewChanged?.Invoke(this, EventArgs.Empty);
    }
    /// <summary>Shows all the data again.</summary>
    public void ResetView() => SetView(0, 1);
    /// <summary>Draws the axis labels and reference lines under the data.</summary>
    public override void Render(DrawingContext context)
    {
        base.Render(context);
        DrawAxes(context);
    }

    /// <summary>The values to label along an axis: its own ticks, or evenly spaced ones.</summary>
    private protected static IEnumerable<double> AxisTicks(ChartAxis axis, double min, double max) =>
        axis.Ticks ?? Enumerable.Range(0, Math.Clamp(axis.TickCount, 2, 20)).Select(i => axis.IsLogarithmic && min > 0 ? Math.Exp(Math.Log(min) + i / (double)(Math.Clamp(axis.TickCount, 2, 20) - 1) * (Math.Log(max) - Math.Log(min))) : min + i / (double)(Math.Clamp(axis.TickCount, 2, 20) - 1) * (max - min)).ToArray();

    /// <summary>Draws the axis labels and reference lines. The default is a vertical value axis beside the plot.</summary>
    protected virtual void DrawAxes(DrawingContext context)
    {
        var plot = ViewportPlot;
        if (ShowAxisLabels)
        {
            var (min, max) = (EffectiveMinimum, EffectiveMaximum);
            var axis = ValueAxis ?? new ChartAxis();
            var ticks = AxisTicks(axis, min, max);
            foreach (var tick in ticks)
            {
                var ratio = axis.Normalize(tick, min, max); if (!double.IsFinite(ratio) || ratio < 0 || ratio > 1) continue;
                var text = new FormattedText(axis.Format(tick), CultureInfo.CurrentCulture, FlowDirection.LeftToRight, Typeface.Default, 11, ResourceBrush("MillworkBrushForegroundMuted", Brushes.Gray));
                context.DrawText(text, new(Math.Max(0, plot.X - text.Width - 6), plot.Bottom - ratio * plot.Height - text.Height / 2));
            }
            if (!string.IsNullOrEmpty(axis.Label))
            {
                var caption = new FormattedText(axis.Label, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, Typeface.Default, 11, ResourceBrush("MillworkBrushForegroundMuted", Brushes.Gray));
                context.DrawText(caption, new(plot.X, Math.Max(0, plot.Y - caption.Height - 2)));
            }
            if (HorizontalRange is { } horizontal)
            {
                for (var i = 0; i < 5; i++)
                {
                    var value = horizontal.Minimum + (horizontal.Maximum - horizontal.Minimum) * i / 4; var x = Plot.X + Plot.Width * i / 4;
                    if (x < plot.X || x > plot.Right) continue;
                    var number = new FormattedText(base.FormatValue(value), CultureInfo.CurrentCulture, FlowDirection.LeftToRight, Typeface.Default, 11, ResourceBrush("MillworkBrushForegroundMuted", Brushes.Gray));
                    context.DrawText(number, new(x - number.Width / 2, plot.Bottom + 4));
                }
            }
            var names = (HorizontalRange is null ? CategoryLabels : []).Select(label => new FormattedText(label, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, Typeface.Default, 11, ResourceBrush("MillworkBrushForegroundMuted", Brushes.Gray))).ToArray();
            var step = LabelStep(names.Select(name => name.Width).DefaultIfEmpty().Max(), Plot.Width / Math.Max(1, CentersCategories ? names.Length : names.Length - 1));
            for (var i = 0; i < names.Length; i += step)
            {
                var x = Plot.X + Plot.Width * (CentersCategories ? (i + .5) / CategoryLabels.Count : CategoryLabels.Count <= 1 ? .5 : i / (double)(CategoryLabels.Count - 1)); if (x < plot.X || x > plot.Right) continue;
                context.DrawText(names[i], new(x - names[i].Width / 2, plot.Bottom + 4));
            }
        }
        var (minimum, maximum) = (EffectiveMinimum, EffectiveMaximum);
        foreach (var reference in ReferenceLines)
        {
            var ratio = ValueAxis?.Normalize(reference.Value, minimum, maximum) ?? (reference.Value - minimum) / (maximum - minimum);
            if (!double.IsFinite(ratio) || ratio < 0 || ratio > 1) continue;
            var y = plot.Bottom - plot.Height * ratio;
            context.DrawLine(new Pen(reference.Brush ?? ResourceBrush("MillworkBrushForegroundMuted", Brushes.Gray), 1, new DashStyle([4, 3], 0)), new(plot.X, y), new(plot.Right, y));
            if (!string.IsNullOrEmpty(reference.Label))
            {
                var label = new FormattedText(reference.Label, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, Typeface.Default, 11, reference.Brush ?? ResourceBrush("MillworkBrushForegroundMuted", Brushes.Gray));
                context.DrawText(label, new(Math.Max(plot.X, plot.Right - label.Width - 4), Math.Max(plot.Y, y - label.Height - 2)));
            }
        }
    }

    /// <summary>The plot with room for half a line above and below, so that a line along an edge keeps its thickness.</summary>
    internal Rect LineClip(double thickness) => ViewportPlot.Inflate(new Thickness(0, thickness / 2));

    /// <summary>Whether a mark is drawn. It is drawn whole or not at all, also when it stands on the edge of the plot.</summary>
    internal bool IsInView(Point point) => ViewportPlot.Inflate(.5).Contains(point);

    /// <summary>One label is drawn in this many, so that neighbors never run into each other.</summary>
    private static int LabelStep(double widest, double spacing) => spacing > 0 ? Math.Max(1, (int)Math.Ceiling((widest + 3) / spacing)) : 1;
}
