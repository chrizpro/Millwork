using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using AvaloniaControls.Kit.Controls;
using ToolTip = Avalonia.Controls.ToolTip;

namespace AvaloniaControls.Verification.Effects;

public static partial class Proofs
{
    private static ChartDataItem First(ChartBase chart) => chart.GetAccessibleData()[0];
    private static Point Over<T>(Scene<T> scene, Point inside) where T : ChartBase => scene.BoundsOf(scene.Control).Position + inside;

    private static IEnumerable<Proof> Charts() =>
    [
        P<ChartBase>("Values", c => c.Values = [9, 1, 4, 4, 6, 3]),
        P<ChartBase>("CategoryLabels", c => c.CategoryLabels = ["One", "Two", "Three", "Four", "Five"], see: s => s.Control.GetAccessibleData().Select(i => i.Label)),
        P<ChartBase>("PlotPadding", c => c.PlotPadding = new Thickness(70)),
        P<ChartBase>("Accent", c => c.Accent = Brushes.Magenta),
        P<ChartBase>("TooltipFormatter", c => c.TooltipFormatter = i => "about " + i.Value, when: s => s.HoverAt(Over(s, First(s.Control).Position)), see: s => ToolTip.GetTip(s.Control)),
        P<ChartBase>("TooltipMode", c => c.TooltipMode = ChartTooltipMode.Axis,
            when: s => { var p = First(s.Control).Position; s.HoverAt(Over(s, new Point(p.X + 1, p.Y + (p.Y > 120 ? -50 : 50)))); }, see: s => ToolTip.GetTip(s.Control)),
        P<ChartBase>("DataItemsProvider", c => c.DataItemsProvider = () => [new("own", 0, "Own item", 7, new Point(120, 90))],
            when: s => s.HoverAt(Over(s, new Point(120, 90))), see: s => $"{s.Control.HighlightedItem?.Label} {s.Control.GetAccessibleData().Count}"),
        P<ChartBase>("IsInteractive", c => c.IsInteractive = false, when: s => s.HoverAt(Over(s, First(s.Control).Position)), see: s => s.Control.HighlightedItem),
        R<ChartBase>("HighlightedItem", c => c.HighlightedItem?.Label, s => s.HoverAt(Over(s, First(s.Control).Position))),

        P<CartesianChartBase>("EnableZoom", c => c.EnableZoom = !c.EnableZoom, when: s => { s.Focus(); s.Wheel(s.Control, 3); }),
        P<CartesianChartBase>("EnableBrushSelection", c => c.EnableBrushSelection = !c.EnableBrushSelection,
            when: s =>
            {
                s.Control.RegionSelected += (_, e) => s.Note($"{e.StartFraction:0.0}–{e.EndFraction:0.0}");
                s.Drag(s.At(s.Control, .3, .3), s.At(s.Control, .7, .7), modifiers: RawInputModifiers.Shift);
            }, see: s => s.Notes),
        P<CartesianChartBase>("GridLineCount", c => c.GridLineCount = 9, c => c.ShowGridLines = true),
        P<CartesianChartBase>("ShowGridLines", c => c.ShowGridLines = !c.ShowGridLines),
        P<CartesianChartBase>("Minimum", c => c.Minimum = -20),
        P<CartesianChartBase>("Maximum", c => c.Maximum = 60),
        P<CartesianChartBase>("ReferenceLines", c => c.ReferenceLines.Add(new ChartReferenceLine(6, "Goal", Brushes.Magenta))),
        P<CartesianChartBase>("ValueAxis", c => c.ValueAxis = new ChartAxis { TickCount = 4, LabelFormatter = v => v + " kg" }, c => { c.PlotPadding = new Thickness(60); c.ShowAxisLabels = true; }),

        P<BubbleMap>("ReferenceLines", c => c.ReferenceLines.Add(new ChartReferenceLine(6, "Goal", Brushes.Magenta)), c => { c.Minimum = 0; c.Maximum = 20; }),
        P<BarChart>("BarCornerRadius", c => c.BarCornerRadius = 20),
        P<LineChart>("MarkerOutline", c => c.MarkerOutline = Brushes.Magenta, c => { c.ShowMarkers = true; c.MarkerSize = 18; c.MarkerOutlineThickness = 4; }),
        P<AreaChart>("Baseline", c => c.Baseline = 8),
        P<TrendChartBase>("SpanGaps", c => c.SpanGaps = !c.SpanGaps, c => c.Values = [2, 8, double.NaN, 11, 7]),
        P<ScatterPlot>("MinimumX", c => c.MinimumX = -4),
        P<PieChart>("InnerRadiusRatio", c => c.InnerRadiusRatio = .6),
        P<PieChart>("Palette", c => c.Palette = [Brushes.Red, Brushes.Lime, Brushes.Blue]),
        P<PieChart>("SliceOutline", c => c.SliceOutline = Brushes.Black, c => c.SliceOutlineThickness = 5),
        P<PieChart>("SliceOutlineThickness", c => c.SliceOutlineThickness = 9),
        P<PieChart>("StartAngle", c => c.StartAngle = 40),
        P<HeatMap>("Minimum", c => c.Minimum = -20),
        P<RadarChart>("Labels", c => c.Labels = ["Speed", "Range", "Cost", "Comfort", "Safety"]),
        P<RadarChart>("FillOpacity", c => c.FillOpacity = .2, c => { c.ShowFill = true; c.Fill = Brushes.Magenta; }),
        P<Sparkline>("Values", c => c.Values = [9, 1, 4]),
        P<Sparkline>("Fill", c => c.Fill = Brushes.Magenta, c => c.Kind = SparklineKind.Area),
    ];
}
