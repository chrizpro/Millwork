using Avalonia.VisualTree;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using System.Collections.ObjectModel;
using System.Globalization;

namespace Millwork.Controls;

/// <summary>Shared numeric axis formatting and explicit bounds.</summary>
public sealed class ChartAxis : AvaloniaObject
{
    /// <summary>Defines the <see cref="Label"/> property.</summary>
    public static readonly StyledProperty<string?> LabelProperty = AvaloniaProperty.Register<ChartAxis, string?>(nameof(Label));
    /// <summary>Caption drawn beside the axis.</summary>
    public string? Label { get => GetValue(LabelProperty); set => SetValue(LabelProperty, value); }
    /// <summary>Defines the <see cref="LabelFormatter"/> property.</summary>
    public static readonly StyledProperty<Func<double, string>?> LabelFormatterProperty = AvaloniaProperty.Register<ChartAxis, Func<double, string>?>(nameof(LabelFormatter));
    /// <summary>Formats tick labels and tooltip values.</summary>
    public Func<double, string>? LabelFormatter { get => GetValue(LabelFormatterProperty); set => SetValue(LabelFormatterProperty, value); }
    /// <summary>Defines the <see cref="TickCount"/> property.</summary>
    public static readonly StyledProperty<int> TickCountProperty = AvaloniaProperty.Register<ChartAxis, int>(nameof(TickCount), 5);
    /// <summary>Number of evenly spaced ticks when <see cref="Ticks"/> is not set.</summary>
    public int TickCount { get => GetValue(TickCountProperty); set => SetValue(TickCountProperty, value); }
    /// <summary>Defines the <see cref="Ticks"/> property.</summary>
    public static readonly StyledProperty<IReadOnlyList<double>?> TicksProperty = AvaloniaProperty.Register<ChartAxis, IReadOnlyList<double>?>(nameof(Ticks));
    /// <summary>Explicit tick values.</summary>
    public IReadOnlyList<double>? Ticks { get => GetValue(TicksProperty); set => SetValue(TicksProperty, value); }
    /// <summary>Defines the <see cref="IsLogarithmic"/> property.</summary>
    public static readonly StyledProperty<bool> IsLogarithmicProperty = AvaloniaProperty.Register<ChartAxis, bool>(nameof(IsLogarithmic));
    /// <summary>Whether the scale is logarithmic.</summary>
    public bool IsLogarithmic { get => GetValue(IsLogarithmicProperty); set => SetValue(IsLogarithmicProperty, value); }
    /// <summary>Turns a value into its place along the axis, from 0 to 1, on a linear or a logarithmic scale.</summary>
    public double Normalize(double value, double minimum, double maximum)
    {
        if (!IsLogarithmic) return maximum <= minimum ? 0 : (value - minimum) / (maximum - minimum);
        if (minimum <= 0 || maximum <= minimum || value <= 0) return double.NaN;
        return (Math.Log(value) - Math.Log(minimum)) / (Math.Log(maximum) - Math.Log(minimum));
    }
    /// <summary>Writes a value the way the axis labels do.</summary>
    public string Format(double value) => LabelFormatter?.Invoke(value) ?? value.ToString("0.##", CultureInfo.CurrentCulture);
}
/// <summary>What a chart's tooltip describes.</summary>
public enum ChartTooltipMode
{
    /// <summary>The one item nearest the pointer.</summary>
    Item,
    /// <summary>Every series at the category nearest the pointer.</summary>
    Axis,
}
/// <summary>One thing a chart shows: a bar, a slice, a point. Tooltips, highlights and events use it.</summary>
/// <param name="SeriesId">Which series the item belongs to.</param>
/// <param name="Index">The item's position in its series.</param>
/// <param name="Label">The name of the item, usually its category.</param>
/// <param name="Value">The item's number.</param>
/// <param name="Position">Where the item is drawn, in the chart's coordinates. An item from <see cref="ChartBase.DataItemsProvider"/> can leave it out.</param>
public sealed record ChartDataItem(string SeriesId, int Index, string Label, double Value, Point Position = default);
/// <summary>Which item a chart event is about.</summary>
public sealed class ChartItemEventArgs(ChartDataItem? item) : EventArgs
{
    /// <summary>The data item, or null when the highlight is cleared.</summary>
    public ChartDataItem? Item { get; } = item;
}
/// <summary>A line across the plot at a fixed value, such as a target or a limit.</summary>
/// <param name="Value">The value the line marks.</param>
/// <param name="Label">Text at the end of the line.</param>
/// <param name="Brush">The color of the line. When null, a muted theme color.</param>
public sealed record ChartReferenceLine(double Value, string? Label = null, IBrush? Brush = null)
{
    /// <summary>Creates a line at zero, for XAML, where the properties are set next.</summary>
    public ChartReferenceLine() : this(0) { }
}

/// <summary>Data, highlighting, tooltips and keyboard access shared by every chart.</summary>
public abstract partial class ChartBase
{
    /// <summary>Identifies the IsInteractive property.</summary>
    public static readonly StyledProperty<bool> IsInteractiveProperty = AvaloniaProperty.Register<ChartBase, bool>(nameof(IsInteractive), true);
    /// <summary>Whether pointer and keyboard input can highlight and activate values.</summary>
    public bool IsInteractive { get => GetValue(IsInteractiveProperty); set => SetValue(IsInteractiveProperty, value); }
    /// <summary>Identifies the CategoryLabels property.</summary>
    public static readonly StyledProperty<IReadOnlyList<string>> CategoryLabelsProperty = AvaloniaProperty.Register<ChartBase, IReadOnlyList<string>>(nameof(CategoryLabels), Array.Empty<string>());
    /// <summary>Names of the values, by index. Used in tooltips, by assistive technology and along the category axis.</summary>
    public IReadOnlyList<string> CategoryLabels { get => GetValue(CategoryLabelsProperty); set => SetValue(CategoryLabelsProperty, value); }
    /// <summary>Identifies the TooltipMode property.</summary>
    public static readonly StyledProperty<ChartTooltipMode> TooltipModeProperty = AvaloniaProperty.Register<ChartBase, ChartTooltipMode>(nameof(TooltipMode));
    /// <summary>Whether a tooltip describes one value or every value at the same index.</summary>
    public ChartTooltipMode TooltipMode { get => GetValue(TooltipModeProperty); set => SetValue(TooltipModeProperty, value); }
    /// <summary>Defines the <see cref="TooltipFormatter"/> property.</summary>
    public static readonly StyledProperty<Func<ChartDataItem, string>?> TooltipFormatterProperty =
        AvaloniaProperty.Register<ChartBase, Func<ChartDataItem, string>?>(nameof(TooltipFormatter));
    /// <summary>Writes the tooltip for a value. Unset, the tooltip reads <c>Label: value</c>.</summary>
    public Func<ChartDataItem, string>? TooltipFormatter { get => GetValue(TooltipFormatterProperty); set => SetValue(TooltipFormatterProperty, value); }
    /// <summary>Defines the <see cref="DataItemsProvider"/> property.</summary>
    public static readonly StyledProperty<Func<IReadOnlyList<ChartDataItem>>?> DataItemsProviderProperty =
        AvaloniaProperty.Register<ChartBase, Func<IReadOnlyList<ChartDataItem>>?>(nameof(DataItemsProvider));
    /// <summary>Supplies the items that tooltips, highlighting and assistive technology describe, in place of the ones the chart works out from its data. An item without a position stands where the chart draws the item with the same index.</summary>
    public Func<IReadOnlyList<ChartDataItem>>? DataItemsProvider { get => GetValue(DataItemsProviderProperty); set => SetValue(DataItemsProviderProperty, value); }
    /// <summary>Defines the <see cref="HighlightedItem"/> property.</summary>
    public static readonly DirectProperty<ChartBase, ChartDataItem?> HighlightedItemProperty =
        AvaloniaProperty.RegisterDirect<ChartBase, ChartDataItem?>(nameof(HighlightedItem), owner => owner.HighlightedItem);
    private ChartDataItem? _highlightedItem;
    /// <summary>The value the pointer, the keyboard or <see cref="Highlight"/> is on, or null.</summary>
    public ChartDataItem? HighlightedItem => _highlightedItem;
    private void WriteHighlightedItem(ChartDataItem? value) => SetAndRaise(HighlightedItemProperty, ref _highlightedItem, value);
    /// <summary>Raised when another item is highlighted by the pointer, a key or <see cref="Highlight"/>.</summary>
    public event EventHandler<ChartItemEventArgs>? HighlightChanged;
    /// <summary>Raised when an item is clicked, tapped, or chosen with Enter.</summary>
    public event EventHandler<ChartItemEventArgs>? ItemActivated;
    /// <summary>The visible plot area, inside <see cref="PlotPadding"/>.</summary>
    protected Rect ViewportPlot => new(PlotPadding.Left, PlotPadding.Top, Math.Max(0, Bounds.Width - PlotPadding.Left - PlotPadding.Right), Math.Max(0, Bounds.Height - PlotPadding.Top - PlotPadding.Bottom));
    private void InitializeChartDepth()
    {
        Focusable = true;
        // The theme's brushes are looked up while drawing.
        ActualThemeVariantChanged += (_, _) => InvalidateVisual();
        DataChanged += (_, _) => { SetHighlight(null); UpdateAccessibleData(); };
    }
    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ValuesProperty || change.Property == CategoryLabelsProperty || change.Property == DataItemsProviderProperty) OnDataChanged();
        else if (change.Property == TooltipFormatterProperty || change.Property == TooltipModeProperty) { var item = HighlightedItem; SetHighlight(null); UpdateAccessibleData(); SetHighlight(item); }
        else if (change.Property == IsInteractiveProperty && !IsInteractive) SetHighlight(null);
    }
    /// <summary>The values a person can point at, with their positions.</summary>
    protected virtual IReadOnlyList<ChartDataItem> GetDataItems() => DataItemsProvider?.Invoke() ?? [];
    // Whoever writes a provider knows the names and the numbers, but not where on the screen the chart put them.
    private protected IReadOnlyList<ChartDataItem> Provided(Func<IReadOnlyList<ChartDataItem>> own)
    {
        if (DataItemsProvider is not { } provider) return own();
        var items = provider();
        if (items.All(item => item.Position != default)) return items;
        var drawn = own(); var one = drawn.Select(item => item.SeriesId).Distinct().Count() == 1;
        return items.Select(item => item.Position == default && drawn.FirstOrDefault(place => place.Index == item.Index && (one || place.SeriesId == item.SeriesId)) is { } place ? item with { Position = place.Position } : item).ToArray();
    }
    /// <summary>Finds the value under a position: by default the nearest one, within reach.</summary>
    protected virtual ChartDataItem? HitTestItem(Point position, IReadOnlyList<ChartDataItem> points)
    {
        var nearest = points.Where(point => ViewportPlot.Contains(point.Position)).MinBy(point => TooltipMode == ChartTooltipMode.Axis ? Math.Abs(point.Position.X - position.X) : Distance(point.Position, position));
        return nearest is not null && (TooltipMode == ChartTooltipMode.Axis || Distance(nearest.Position, position) <= 16) ? nearest : null;
    }
    /// <summary>Formats a value for tooltips and assistive technology.</summary>
    protected virtual string FormatValue(double value) => value.ToString("0.##", CultureInfo.CurrentCulture);
    /// <summary>Whether a drag, such as a pan or a region selection, is in progress.</summary>
    private protected virtual bool IsDragging => false;
    private protected virtual bool BeginDrag(PointerPressedEventArgs e) => false;
    private protected virtual bool ContinueDrag(PointerEventArgs e) => false;
    private protected virtual bool EndDrag(PointerReleasedEventArgs e) => false;
    private protected virtual void CancelDrag() { }
    private protected virtual bool HandleViewKey(KeyEventArgs e) => false;
    /// <summary>The label of a category, or its number when it has none.</summary>
    protected string CategoryLabel(int index) => index < CategoryLabels.Count ? CategoryLabels[index] : (index + 1).ToString(CultureInfo.CurrentCulture);
    /// <summary>Every item the chart shows, as data. Use it to offer the same figures as a table.</summary>
    public IReadOnlyList<ChartDataItem> GetAccessibleData() => GetDataItems();
    private string Describe(ChartDataItem item) => TooltipFormatter?.Invoke(item) ?? $"{item.Label}: {FormatItem(item)}";
    private protected virtual string FormatItem(ChartDataItem item) => FormatValue(item.Value);
    private protected void UpdateAccessibleData() => Avalonia.Automation.AutomationProperties.SetHelpText(this, string.Join("; ", GetDataItems().Take(100).Select(Describe)));
    /// <summary>Highlights an item as if the pointer were over it. Pass a null series to clear it.</summary>
    public void Highlight(string? seriesId, int index = -1) => SetHighlight(GetDataItems().FirstOrDefault(item => item.SeriesId == seriesId && item.Index == index));
    private protected void SetHighlight(ChartDataItem? item)
    {
        if (HighlightedItem == item) return;
        WriteHighlightedItem(item);
        var content = item is null ? null : TooltipMode == ChartTooltipMode.Axis ? string.Join(Environment.NewLine, GetDataItems().Where(point => point.Index == item.Index).Select(Describe)) : Describe(item);
        ToolTip.SetTip(this, content);
        ToolTip.SetIsOpen(this, content is not null && this.IsAttachedToVisualTree());
        Avalonia.Automation.AutomationProperties.SetHelpText(this, content ?? "Use arrow keys to explore values; Enter activates a value.");
        HighlightChanged?.Invoke(this, new(item)); InvalidateVisual();
    }
    private static double Distance(Point a, Point b) => Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));
    /// <summary>Finds the item at a position in the chart's coordinates.</summary>
    public bool TryHitTest(Point position, out ChartDataItem? item)
    {
        item = ViewportPlot.Contains(position) ? HitTestItem(position, GetDataItems()) : null;
        return item is not null;
    }
    /// <inheritdoc/>
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (ContinueDrag(e)) { e.Handled = true; return; }
        if (IsInteractive) { TryHitTest(e.GetPosition(this), out var point); SetHighlight(point); }
    }
    /// <inheritdoc/>
    protected override void OnPointerExited(PointerEventArgs e) { base.OnPointerExited(e); if (!IsDragging) SetHighlight(null); }
    /// <inheritdoc/>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e); if (!IsInteractive || !IsEffectivelyEnabled) return;
        Focus();
        if (BeginDrag(e)) return;
        if (TryHitTest(e.GetPosition(this), out var point)) { SetHighlight(point); ItemActivated?.Invoke(this, new(point)); }
    }
    /// <inheritdoc/>
    protected override void OnPointerReleased(PointerReleasedEventArgs e) { base.OnPointerReleased(e); EndDrag(e); }
    /// <inheritdoc/>
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e) { CancelDrag(); base.OnPointerCaptureLost(e); }
    /// <inheritdoc/>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e); if (!IsInteractive || !IsEffectivelyEnabled) return;
        var points = GetDataItems(); var index = HighlightedItem is null ? -1 : points.ToList().FindIndex(point => point.SeriesId == HighlightedItem.SeriesId && point.Index == HighlightedItem.Index);
        if (e.Key is Key.Left or Key.Right or Key.Up or Key.Down or Key.Home or Key.End)
        {
            var next = e.Key == Key.Home ? 0 : e.Key == Key.End ? points.Count - 1 : Math.Clamp(index + (e.Key is Key.Left or Key.Up ? -1 : 1), 0, Math.Max(0, points.Count - 1));
            if (points.Count > 0) SetHighlight(points[next]); e.Handled = true;
        }
        else if (e.Key == Key.Enter && HighlightedItem is not null) { ItemActivated?.Invoke(this, new(HighlightedItem)); e.Handled = true; }
        else if (HandleViewKey(e)) e.Handled = true;
        else if (e.Key == Key.Escape) { SetHighlight(null); e.Handled = true; }
    }
    /// <summary>Makes the whole chart answer the pointer, not only the lines and shapes drawn on it.</summary>
    public override void Render(DrawingContext context)
    {
        base.Render(context);
        context.DrawRectangle(Brushes.Transparent, null, new Rect(Bounds.Size));
    }
    /// <summary>Draws the ring around the highlighted value.</summary>
    protected virtual void DrawInteractionOverlay(DrawingContext context)
    {
        if (HighlightedItem is { } item && ViewportPlot.Contains(item.Position)) context.DrawEllipse(null, new Pen(Primary, 2), item.Position, 7, 7);
    }
}

public sealed partial class ChartSeries
{
    /// <summary>Defines the <see cref="Id"/> property.</summary>
    public static readonly StyledProperty<string?> IdProperty = AvaloniaProperty.Register<ChartSeries, string?>(nameof(Id));
    /// <summary>Stable identity used for linked chart highlights and legends. Unset, the series is known by its position.</summary>
    public string? Id { get => GetValue(IdProperty); set => SetValue(IdProperty, value); }
}
public abstract partial class CategoryChartBase
{
    /// <summary>The name of a category in tooltips and for assistive technology.</summary>
    private protected virtual string CategoryName(int index) => CategoryLabel(index);
    /// <inheritdoc/>
    protected override IReadOnlyList<ChartDataItem> GetDataItems() => Provided(OwnItems);
    private IReadOnlyList<ChartDataItem> OwnItems()
    {
        var series = GetRenderedSeries(); var (min, max) = GetRange(series); var count = series.Select(series => series.Values.Count).DefaultIfEmpty(0).Max();
        var items = new List<ChartDataItem>();
        foreach (var data in series)
            for (var i = 0; i < data.Values.Count; i++)
            {
                if (!double.IsFinite(data.Values[i]) || !double.IsFinite(NormalizeValue(data.Values[i], min, max))) continue;
                var position = new Point(count <= 1 ? Plot.Center.X : Plot.X + Plot.Width * i / (count - 1), Plot.Bottom - Plot.Height * NormalizeValue(data.Values[i], min, max));
                if (this is ComposedChart composed) position = new Point(Plot.X + Plot.Width * (i + .5) / count, Plot.Bottom - Plot.Height * composed.Position(data.Index, data.Values[i], data.Values, min, max));
                if (this is BarChart bar && bar.TryGetBarBounds(data.Index, i, out var bounds)) position = bounds.Center;
                if (this is RadarChart radar && radar.TryGetPoint(data.Index, i, out var spoke)) position = spoke;
                items.Add(new(Series.Count > data.Index ? Series[data.Index].Id ?? data.Index.ToString(CultureInfo.InvariantCulture) : "0", i, (Series.Count > data.Index ? Series[data.Index].Label + " · " : "") + CategoryName(i), data.Values[i], position));
            }
        return items;
    }
}

/// <summary>Legend buttons toggle series visibility and expose their labels to keyboard users.</summary>
public class ChartLegend : UserControl
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(ChartLegend);

    /// <summary>Identifies the Chart property.</summary>
    public static readonly StyledProperty<CategoryChartBase?> ChartProperty = AvaloniaProperty.Register<ChartLegend, CategoryChartBase?>(nameof(Chart));
    /// <summary>The chart whose series the legend lists. Choosing an entry shows or hides that series.</summary>
    public CategoryChartBase? Chart { get => GetValue(ChartProperty); set => SetValue(ChartProperty, value); }
    private readonly WrapPanel _items = new();
    private CategoryChartBase? _observedChart;
    /// <summary>Creates a legend.</summary>
    public ChartLegend() { Content = _items; ActualThemeVariantChanged += (_, _) => Rebuild(); }
    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ChartProperty) { ObserveChart(this.IsAttachedToVisualTree() ? Chart : null); Rebuild(); }
    }
    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); ObserveChart(Chart); Rebuild(); }
    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { ObserveChart(null); base.OnDetachedFromVisualTree(e); }
    private void ObserveChart(CategoryChartBase? chart)
    {
        if (_observedChart is not null) _observedChart.DataChanged -= OnDataChanged;
        _observedChart = chart;
        if (_observedChart is not null) _observedChart.DataChanged += OnDataChanged;
    }
    private void OnDataChanged(object? sender, EventArgs e) => Rebuild();
    private void Rebuild()
    {
        _items.Children.Clear(); if (Chart is not { } chart) return;
        for (var i = 0; i < chart.Series.Count; i++)
        {
            var series = chart.Series[i];
            var swatch = new Avalonia.Controls.Shapes.Rectangle { Width = 12, Height = 12, RadiusX = 3, RadiusY = 3, Fill = chart.LegendBrush(i), VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center };
            var label = new TextBlock { Text = series.Label, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center };
            var button = new Button
            {
                Variant = ButtonVariant.Text, Size = ControlSize.Small, Margin = new Thickness(0, 0, 4, 4), Opacity = series.IsVisible ? 1 : .5,
                Content = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 8, Children = { swatch, label } },
            };
            button[!!ForegroundProperty] = this[!!ForegroundProperty];
            Avalonia.Automation.AutomationProperties.SetName(button, series.IsVisible ? $"Hide {series.Label}" : $"Show {series.Label}");
            if (!series.IsVisible) label.TextDecorations = TextDecorations.Strikethrough;
            button.Click += (_, _) => { series.IsVisible = !series.IsVisible; chart.Refresh(); };
            _items.Children.Add(button);
        }
    }
}

