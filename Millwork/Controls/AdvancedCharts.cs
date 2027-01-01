using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Media;

namespace Millwork.Controls;

/// <summary>The five numbers a <see cref="BoxPlot"/> draws for one group.</summary>
/// <param name="Minimum">The lowest value, where the lower whisker ends.</param>
/// <param name="FirstQuartile">The value a quarter of the group falls below: the lower edge of the box.</param>
/// <param name="Median">The middle value, drawn as a line across the box.</param>
/// <param name="ThirdQuartile">The value three quarters of the group fall below: the upper edge of the box.</param>
/// <param name="Maximum">The highest value, where the upper whisker ends.</param>
public readonly record struct BoxPlotItem(double Minimum, double FirstQuartile, double Median, double ThirdQuartile, double Maximum);
/// <summary>One cell of a <see cref="HeatMap"/>.</summary>
/// <param name="Row">The cell's row, starting at 0.</param>
/// <param name="Column">The cell's column, starting at 0.</param>
/// <param name="Value">The number that sets the cell's color.</param>
public readonly record struct HeatMapCell(int Row, int Column, double Value);
/// <summary>One bubble of a <see cref="BubbleMap"/>: where it is and how much it stands for.</summary>
/// <param name="X">Where the bubble is along the horizontal axis.</param>
/// <param name="Y">Where the bubble is along the vertical axis.</param>
/// <param name="Value">How much the bubble stands for, which sets its size.</param>
public readonly record struct BubbleMapPoint(double X, double Y, double Value);

/// <summary>The spread of several groups of values: the middle half as a box, the median as a line, the extremes as whiskers.</summary>
public sealed class BoxPlot : CartesianChartBase
{
    /// <summary>Defines the <see cref="Boxes"/> property.</summary>
    public static readonly StyledProperty<IReadOnlyList<BoxPlotItem>> BoxesProperty = AvaloniaProperty.Register<BoxPlot, IReadOnlyList<BoxPlotItem>>(nameof(Boxes), Array.Empty<BoxPlotItem>());
    /// <summary>Defines the <see cref="BoxWidthRatio"/> property.</summary>
    public static readonly StyledProperty<double> BoxWidthRatioProperty = AvaloniaProperty.Register<BoxPlot, double>(nameof(BoxWidthRatio), .48, coerce: (_, v) => Math.Clamp(v, .05, .95));
    /// <summary>Defines the <see cref="StrokeThickness"/> property.</summary>
    public static readonly StyledProperty<double> StrokeThicknessProperty = AvaloniaProperty.Register<BoxPlot, double>(nameof(StrokeThickness), 2, coerce: (_, v) => Math.Max(0, v));
    /// <summary>Defines the <see cref="BoxFill"/> property.</summary>
    public static readonly StyledProperty<IBrush?> BoxFillProperty = AvaloniaProperty.Register<BoxPlot, IBrush?>(nameof(BoxFill));
    /// <inheritdoc/>
    protected override bool SupportsZoom => false;
    /// <inheritdoc/>
    protected override bool CentersCategories => true;
    static BoxPlot() => AffectsRender<BoxPlot>(BoxesProperty, BoxWidthRatioProperty, StrokeThicknessProperty, BoxFillProperty);
    /// <summary>The summaries to draw, one box each. Replace the list to change them.</summary>
    public IReadOnlyList<BoxPlotItem> Boxes { get => GetValue(BoxesProperty); set => SetValue(BoxesProperty, value); }
    /// <summary>How much of its slot each box fills.</summary>
    public double BoxWidthRatio { get => GetValue(BoxWidthRatioProperty); set => SetValue(BoxWidthRatioProperty, value); }
    /// <summary>The width of the outlines, whiskers and median lines.</summary>
    public double StrokeThickness { get => GetValue(StrokeThicknessProperty); set => SetValue(StrokeThicknessProperty, value); }
    /// <summary>What fills the boxes.</summary>
    public IBrush? BoxFill { get => GetValue(BoxFillProperty); set => SetValue(BoxFillProperty, value); }
    /// <summary>Replaces the summaries.</summary>
    public void SetBoxes(IEnumerable<BoxPlotItem>? boxes) { SetCurrentValue(BoxesProperty, boxes?.ToList() ?? []); OnDataChanged(); }
    /// <summary>Removes every summary.</summary>
    public void ClearBoxes() => SetBoxes(null);
    private static bool IsValid(BoxPlotItem b) => double.IsFinite(b.Minimum) && double.IsFinite(b.FirstQuartile) && double.IsFinite(b.Median) && double.IsFinite(b.ThirdQuartile) && double.IsFinite(b.Maximum) && b.Minimum <= b.FirstQuartile && b.FirstQuartile <= b.Median && b.Median <= b.ThirdQuartile && b.ThirdQuartile <= b.Maximum;
    /// <inheritdoc/>
    protected override double EffectiveMinimum => double.IsFinite(Minimum) ? Minimum : Boxes.Where(IsValid).Select(b => b.Minimum).DefaultIfEmpty(0).Min();
    /// <inheritdoc/>
    protected override double EffectiveMaximum { get { var high = double.IsFinite(Maximum) ? Maximum : Boxes.Where(IsValid).Select(b => b.Maximum).DefaultIfEmpty(1).Max(); var low = EffectiveMinimum; return high <= low ? low + 1 : high; } }
    /// <summary>One item per box, at its median.</summary>
    protected override IReadOnlyList<ChartDataItem> GetDataItems() => Provided(OwnItems);
    private IReadOnlyList<ChartDataItem> OwnItems()
    {
        var p = Plot;
        return Boxes.Select((b, i) => (b, i)).Where(v => IsValid(v.b)).Select(v => new ChartDataItem("boxes", v.i, CategoryLabel(v.i), v.b.Median,
            new(p.X + p.Width / Boxes.Count * (v.i + .5), p.Bottom - p.Height * Normalize(v.b.Median)))).ToArray();
    }
    /// <inheritdoc/>
    public override void Render(DrawingContext c)
    {
        base.Render(c); DrawGrid(c);
        if (Boxes.Count == 0) return;
        var valid = Boxes.Where(IsValid).ToArray();
        if (valid.Length == 0) return;
        var p = Plot; var slot = p.Width / Boxes.Count; var width = slot * BoxWidthRatio;
        var pen = new Pen(Primary, StrokeThickness);
        double Y(double v) => p.Bottom - p.Height * Normalize(v);
        for (var i = 0; i < Boxes.Count; i++)
        {
            var b = Boxes[i]; if (!valid.Contains(b)) continue;
            var x = p.X + slot * (i + .5); var cap = width * .45;
            c.DrawLine(pen, new Point(x, Y(b.Maximum)), new Point(x, Y(b.Minimum)));
            c.DrawLine(pen, new Point(x - cap, Y(b.Maximum)), new Point(x + cap, Y(b.Maximum)));
            c.DrawLine(pen, new Point(x - cap, Y(b.Minimum)), new Point(x + cap, Y(b.Minimum)));
            c.DrawRectangle(BoxFill ?? DefaultFill, pen, new Rect(x - width / 2, Y(b.ThirdQuartile), width, Math.Max(1, Y(b.FirstQuartile) - Y(b.ThirdQuartile))), 3, 3);
            c.DrawLine(pen, new Point(x - width / 2, Y(b.Median)), new Point(x + width / 2, Y(b.Median)));
        }
        DrawInteractionOverlay(c);
    }
}

/// <summary>A grid of cells colored by value.</summary>
public sealed class HeatMap : ChartBase
{
    /// <summary>Defines the <see cref="Cells"/> property.</summary>
    public static readonly StyledProperty<IReadOnlyList<HeatMapCell>> CellsProperty = AvaloniaProperty.Register<HeatMap, IReadOnlyList<HeatMapCell>>(nameof(Cells), Array.Empty<HeatMapCell>());
    /// <summary>Defines the <see cref="Rows"/> property.</summary>
    public static readonly StyledProperty<int> RowsProperty = AvaloniaProperty.Register<HeatMap, int>(nameof(Rows), 0, coerce: (_, v) => Math.Max(0, v));
    /// <summary>Defines the <see cref="Columns"/> property.</summary>
    public static readonly StyledProperty<int> ColumnsProperty = AvaloniaProperty.Register<HeatMap, int>(nameof(Columns), 0, coerce: (_, v) => Math.Max(0, v));
    /// <summary>Defines the <see cref="CellGap"/> property.</summary>
    public static readonly StyledProperty<double> CellGapProperty = AvaloniaProperty.Register<HeatMap, double>(nameof(CellGap), 3, coerce: (_, v) => Math.Max(0, v));
    /// <summary>Defines the <see cref="LowBrush"/> property.</summary>
    public static readonly StyledProperty<IBrush?> LowBrushProperty = AvaloniaProperty.Register<HeatMap, IBrush?>(nameof(LowBrush));
    /// <summary>Defines the <see cref="HighBrush"/> property.</summary>
    public static readonly StyledProperty<IBrush?> HighBrushProperty = AvaloniaProperty.Register<HeatMap, IBrush?>(nameof(HighBrush));
    /// <summary>Defines the <see cref="Minimum"/> property.</summary>
    public static readonly StyledProperty<double> MinimumProperty = CartesianChartBase.MinimumProperty.AddOwner<HeatMap>();
    /// <summary>Defines the <see cref="Maximum"/> property.</summary>
    public static readonly StyledProperty<double> MaximumProperty = CartesianChartBase.MaximumProperty.AddOwner<HeatMap>();
    /// <summary>The value drawn in <see cref="LowBrush"/>. <see cref="double.NaN"/> uses the smallest cell.</summary>
    public double Minimum { get => GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    /// <summary>The value drawn in <see cref="HighBrush"/>. <see cref="double.NaN"/> uses the largest cell.</summary>
    public double Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    static HeatMap() => AffectsRender<HeatMap>(MinimumProperty, MaximumProperty, CellsProperty, RowsProperty, ColumnsProperty, CellGapProperty, LowBrushProperty, HighBrushProperty);
    /// <summary>The cells to color. Replace the list to change them.</summary>
    public IReadOnlyList<HeatMapCell> Cells { get => GetValue(CellsProperty); set => SetValue(CellsProperty, value); }
    /// <summary>How many rows there are. Zero works it out from the cells.</summary>
    public int Rows { get => GetValue(RowsProperty); set => SetValue(RowsProperty, value); }
    /// <summary>How many columns there are. Zero works it out from the cells.</summary>
    public int Columns { get => GetValue(ColumnsProperty); set => SetValue(ColumnsProperty, value); }
    /// <summary>The space between cells, in device-independent pixels.</summary>
    public double CellGap { get => GetValue(CellGapProperty); set => SetValue(CellGapProperty, value); }
    /// <summary>The color of the lowest value.</summary>
    public IBrush? LowBrush { get => GetValue(LowBrushProperty); set => SetValue(LowBrushProperty, value); }
    /// <summary>The color of the highest value.</summary>
    public IBrush? HighBrush { get => GetValue(HighBrushProperty); set => SetValue(HighBrushProperty, value); }
    /// <summary>Replaces the cells.</summary>
    public void SetCells(IEnumerable<HeatMapCell>? cells) { SetCurrentValue(CellsProperty, cells?.ToList() ?? []); OnDataChanged(); }
    /// <summary>Removes every cell.</summary>
    public void ClearCells() => SetCells(null);
    private (HeatMapCell[] Cells, int Rows, int Columns) GetGrid()
    {
        var cells = Cells.Where(v => v.Row >= 0 && v.Column >= 0 && double.IsFinite(v.Value)).ToArray();
        return (cells, Rows > 0 ? Rows : cells.Select(v => v.Row).DefaultIfEmpty(-1).Max() + 1, Columns > 0 ? Columns : cells.Select(v => v.Column).DefaultIfEmpty(-1).Max() + 1);
    }
    /// <summary>One item per cell, at its center. The column names it when <see cref="ChartBase.CategoryLabels"/> are set.</summary>
    protected override IReadOnlyList<ChartDataItem> GetDataItems() => Provided(OwnItems);
    private IReadOnlyList<ChartDataItem> OwnItems()
    {
        var (cells, rows, columns) = GetGrid(); var p = Plot;
        return cells.Where(v => v.Row < rows && v.Column < columns).Select(v => new ChartDataItem("row " + (v.Row + 1), v.Column, $"{v.Row + 1} · {CategoryLabel(v.Column)}", v.Value,
            new(p.X + p.Width / columns * (v.Column + .5), p.Y + p.Height / rows * (v.Row + .5)))).ToArray();
    }
    /// <inheritdoc/>
    protected override ChartDataItem? HitTestItem(Point position, IReadOnlyList<ChartDataItem> points)
    {
        var (_, rows, columns) = GetGrid(); var p = Plot; if (rows == 0 || columns == 0) return null;
        return points.FirstOrDefault(v => Math.Abs(v.Position.X - position.X) <= p.Width / columns / 2 && Math.Abs(v.Position.Y - position.Y) <= p.Height / rows / 2);
    }
    /// <inheritdoc/>
    public override void Render(DrawingContext c)
    {
        base.Render(c);
        var (cells, rows, columns) = GetGrid();
        if (cells.Length == 0) return;
        var low = double.IsFinite(Minimum) ? Minimum : cells.Min(v => v.Value);
        var high = double.IsFinite(Maximum) ? Maximum : cells.Max(v => v.Value);
        if (high <= low) high = low + 1;
        var start = ((LowBrush ?? ResourceBrush("MillworkBrushPrimarySubtle", Brushes.LightBlue)) as ISolidColorBrush)?.Color ?? Colors.LightBlue;
        var end = ((HighBrush ?? Primary) as ISolidColorBrush)?.Color ?? Colors.RoyalBlue;
        var p = Plot; var width = p.Width / columns; var height = p.Height / rows;
        foreach (var cell in cells)
        {
            if (cell.Row >= rows || cell.Column >= columns) continue;
            var t = Math.Clamp((cell.Value - low) / (high - low), 0, 1);
            var color = Color.FromArgb(255, (byte)(start.R + (end.R - start.R) * t), (byte)(start.G + (end.G - start.G) * t), (byte)(start.B + (end.B - start.B) * t));
            var rect = new Rect(p.X + cell.Column * width + CellGap / 2, p.Y + cell.Row * height + CellGap / 2, Math.Max(0, width - CellGap), Math.Max(0, height - CellGap));
            c.DrawRectangle(new SolidColorBrush(color), null, rect, 3, 3);
        }
        DrawInteractionOverlay(c);
    }
}

/// <summary>An X/Y bubble plot where the third value controls marker size.</summary>
public sealed class BubbleMap : CartesianChartBase
{
    /// <summary>Defines the <see cref="Points"/> property.</summary>
    public static readonly StyledProperty<IReadOnlyList<BubbleMapPoint>> PointsProperty = AvaloniaProperty.Register<BubbleMap, IReadOnlyList<BubbleMapPoint>>(nameof(Points), Array.Empty<BubbleMapPoint>());
    /// <summary>Defines the <see cref="MinimumBubbleSize"/> property.</summary>
    public static readonly StyledProperty<double> MinimumBubbleSizeProperty = AvaloniaProperty.Register<BubbleMap, double>(nameof(MinimumBubbleSize), 8, coerce: (_, v) => Math.Max(0, v));
    /// <summary>Defines the <see cref="MaximumBubbleSize"/> property.</summary>
    public static readonly StyledProperty<double> MaximumBubbleSizeProperty = AvaloniaProperty.Register<BubbleMap, double>(nameof(MaximumBubbleSize), 34, coerce: (_, v) => Math.Max(0, v));
    /// <summary>Defines the <see cref="MinimumX"/> property.</summary>
    public static readonly StyledProperty<double> MinimumXProperty = AvaloniaProperty.Register<BubbleMap, double>(nameof(MinimumX), double.NaN);
    /// <summary>Defines the <see cref="MaximumX"/> property.</summary>
    public static readonly StyledProperty<double> MaximumXProperty = AvaloniaProperty.Register<BubbleMap, double>(nameof(MaximumX), double.NaN);
    /// <summary>Defines the <see cref="BubbleFill"/> property.</summary>
    public static readonly StyledProperty<IBrush?> BubbleFillProperty = AvaloniaProperty.Register<BubbleMap, IBrush?>(nameof(BubbleFill));
    /// <summary>Defines the <see cref="BubbleOutline"/> property.</summary>
    public static readonly StyledProperty<IBrush?> BubbleOutlineProperty = AvaloniaProperty.Register<BubbleMap, IBrush?>(nameof(BubbleOutline));
    /// <inheritdoc/>
    protected override bool SupportsZoom => false;
    static BubbleMap() => AffectsRender<BubbleMap>(PointsProperty, MinimumBubbleSizeProperty, MaximumBubbleSizeProperty, MinimumXProperty, MaximumXProperty, BubbleFillProperty, BubbleOutlineProperty);
    /// <summary>The bubbles to draw. Replace the list to change them.</summary>
    public IReadOnlyList<BubbleMapPoint> Points { get => GetValue(PointsProperty); set => SetValue(PointsProperty, value); }
    /// <summary>The diameter of the bubble with the smallest value.</summary>
    public double MinimumBubbleSize { get => GetValue(MinimumBubbleSizeProperty); set => SetValue(MinimumBubbleSizeProperty, value); }
    /// <summary>The diameter of the bubble with the largest value.</summary>
    public double MaximumBubbleSize { get => GetValue(MaximumBubbleSizeProperty); set => SetValue(MaximumBubbleSizeProperty, value); }
    /// <summary>The lowest value on the horizontal axis. <c>NaN</c> takes it from the points.</summary>
    public double MinimumX { get => GetValue(MinimumXProperty); set => SetValue(MinimumXProperty, value); }
    /// <summary>The highest value on the horizontal axis. <c>NaN</c> takes it from the points.</summary>
    public double MaximumX { get => GetValue(MaximumXProperty); set => SetValue(MaximumXProperty, value); }
    /// <summary>What fills the bubbles.</summary>
    public IBrush? BubbleFill { get => GetValue(BubbleFillProperty); set => SetValue(BubbleFillProperty, value); }
    /// <summary>The color of the line around each bubble.</summary>
    public IBrush? BubbleOutline { get => GetValue(BubbleOutlineProperty); set => SetValue(BubbleOutlineProperty, value); }
    /// <summary>Replaces the bubbles.</summary>
    public void SetPoints(IEnumerable<BubbleMapPoint>? points) { SetCurrentValue(PointsProperty, points?.ToList() ?? []); OnDataChanged(); }
    /// <summary>Removes every bubble.</summary>
    public void ClearPoints() => SetPoints(null);
    private static bool IsValid(BubbleMapPoint v) => double.IsFinite(v.X) && double.IsFinite(v.Y) && double.IsFinite(v.Value) && v.Value >= 0;
    /// <inheritdoc/>
    protected override double EffectiveMinimum => double.IsFinite(Minimum) ? Minimum : Points.Where(IsValid).Select(v => v.Y).DefaultIfEmpty(0).Min();
    /// <inheritdoc/>
    protected override double EffectiveMaximum { get { var high = double.IsFinite(Maximum) ? Maximum : Points.Where(IsValid).Select(v => v.Y).DefaultIfEmpty(1).Max(); var low = EffectiveMinimum; return high <= low ? low + 1 : high; } }
    private protected override (double Minimum, double Maximum)? HorizontalRange => GetXRange();
    private (double Minimum, double Maximum) GetXRange()
    {
        var low = double.IsFinite(MinimumX) ? MinimumX : Points.Where(IsValid).Select(v => v.X).DefaultIfEmpty(0).Min();
        var high = double.IsFinite(MaximumX) ? MaximumX : Points.Where(IsValid).Select(v => v.X).DefaultIfEmpty(1).Max();
        return (low, high <= low ? low + 1 : high);
    }
    private Point PositionOf(BubbleMapPoint point)
    {
        var p = Plot; var (minX, maxX) = GetXRange();
        return new(p.X + p.Width * Math.Clamp((point.X - minX) / (maxX - minX), 0, 1), p.Bottom - p.Height * Normalize(point.Y));
    }
    /// <summary>One item per bubble, at its center.</summary>
    protected override IReadOnlyList<ChartDataItem> GetDataItems() => Provided(() =>
        Points.Select((v, i) => (v, i)).Where(item => IsValid(item.v)).Select(item => new ChartDataItem("points", item.i, item.i < CategoryLabels.Count ? CategoryLabels[item.i] : $"{item.v.X:0.##}, {item.v.Y:0.##}", item.v.Value, PositionOf(item.v))).ToArray());
    /// <summary>Finds the bubble under the pointer. Where bubbles overlap, the one drawn last is on top.</summary>
    protected override ChartDataItem? HitTestItem(Point position, IReadOnlyList<ChartDataItem> points)
    {
        for (var i = Points.Count - 1; i >= 0; i--)
        {
            if (!IsValid(Points[i])) continue;
            var away = PositionOf(Points[i]) - position; var radius = DiameterOf(Points[i], Points.Where(IsValid).Max(v => v.Value)) / 2;
            if (away.X * away.X + away.Y * away.Y <= radius * radius && points.FirstOrDefault(item => item.Index == i) is { } hit) return hit;
        }
        return base.HitTestItem(position, points);
    }
    private double DiameterOf(BubbleMapPoint point, double largest) => Math.Max(0, MinimumBubbleSize + (Math.Max(MinimumBubbleSize, MaximumBubbleSize) - MinimumBubbleSize) * (largest <= 0 ? 0 : Math.Sqrt(point.Value / largest)));
    /// <inheritdoc/>
    public override void Render(DrawingContext c)
    {
        base.Render(c);
        DrawGrid(c);
        DrawGrid(c, vertical: true);
        var valid = Points.Where(IsValid).ToArray();
        if (valid.Length == 0) return;
        var maxValue = valid.Max(v => v.Value);
        var penBubble = new Pen(BubbleOutline ?? ResourceBrush("MillworkBrushSurface", Brushes.White), 2);
        foreach (var point in valid)
        {
            var diameter = DiameterOf(point, maxValue);
            var center = PositionOf(point);
            c.DrawEllipse(BubbleFill ?? Primary, penBubble, center, diameter / 2, diameter / 2);
        }
        DrawInteractionOverlay(c);
    }
}
