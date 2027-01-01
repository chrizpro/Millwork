using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.VisualTree;
using Millwork.Controls;
using SkiaSharp;
using Xunit;

namespace Millwork.Tests.Usage;

/// <summary>What the ledger of the Mislaid sample ran into.</summary>
public class LedgerTests
{
    private static SKBitmap Picture(Control chart, Person person)
    {
        Person.Settle(); using var stream = new MemoryStream(); using (var captured = person.Window.CaptureRenderedFrame()!) captured.Save(stream); stream.Position = 0; return SKBitmap.Decode(stream);
    }

    private static bool IsRed(SKBitmap picture, Control on, double x, double y, Person person)
    {
        var at = on.TranslatePoint(new Point(x, y), person.Window)!.Value; var pixel = picture.GetPixel((int)at.X, (int)at.Y);
        return pixel.Red > 200 && pixel.Green < 90 && pixel.Blue < 90;
    }

    private static readonly Thickness Room = new(40, 20, 20, 30);

    [AvaloniaFact]
    public void Marks_on_the_edge_of_the_plot_are_drawn_whole()
    {
        var scatter = new ScatterPlot { Width = 300, Height = 200, PlotPadding = Room, MinimumX = 0, MaximumX = 10, Minimum = 0, Maximum = 10, MarkerSize = 16, MarkerOutlineThickness = 0, MarkerFill = Brushes.Red, Points = [new(0, 0), new(10, 10)] };
        using (var person = new Person(scatter))
        {
            var picture = Picture(scatter, person);
            Assert.True(IsRed(picture, scatter, 40, 170 + 6, person), "below the axis"); Assert.True(IsRed(picture, scatter, 34, 170, person), "beside the axis");
            Assert.True(IsRed(picture, scatter, 280 + 5, 20, person), "past the end"); Assert.True(IsRed(picture, scatter, 280, 14, person), "above the top");
        }
        var line = new LineChart { Width = 300, Height = 200, PlotPadding = Room, Values = [0, 10], Minimum = 0, Maximum = 10, MarkerSize = 16, MarkerFill = Brushes.Red, MarkerOutlineThickness = 0 };
        using (var person = new Person(line)) { var picture = Picture(line, person); Assert.True(IsRed(picture, line, 34, 170, person)); Assert.True(IsRed(picture, line, 280, 14, person)); }
    }

    [AvaloniaFact]
    public void Marks_that_are_zoomed_out_of_sight_are_not_drawn_beside_the_plot()
    {
        var line = new LineChart { Width = 300, Height = 200, PlotPadding = Room, EnableZoom = true, Values = [5, 5, 5, 5, 5], Minimum = 0, Maximum = 10, MarkerSize = 16, MarkerFill = Brushes.Red, MarkerOutlineThickness = 0, Accent = Brushes.Blue };
        using var person = new Person(line);
        line.SetView(.27, .9); var picture = Picture(line, person);
        for (var x = 20; x < 39; x++) Assert.False(IsRed(picture, line, x, 95, person), $"{x}");
    }

    [AvaloniaFact]
    public void The_hole_of_a_doughnut_shows_what_is_behind_it()
    {
        var pie = new PieChart { Width = 200, Height = 200, InnerRadiusRatio = .5, Values = [1, 2, 3], Palette = [Brushes.Blue] };
        using var person = new Person(new Border { Background = Brushes.Red, Child = pie, Width = 200, Height = 200 });
        var picture = Picture(pie, person); Assert.True(IsRed(picture, pie, 100, 100, person));
        Assert.False(IsRed(picture, pie, 100, 30, person));
    }

    [AvaloniaTheory]
    [InlineData(0)]
    [InlineData(.5)]
    public void A_pie_with_one_value_is_a_whole_pie(double hole)
    {
        var pie = new PieChart { Width = 200, Height = 200, InnerRadiusRatio = hole, Values = [7], Palette = [Brushes.Red] };
        using var person = new Person(pie); var picture = Picture(pie, person);
        Assert.True(IsRed(picture, pie, 100, 30, person)); Assert.True(IsRed(picture, pie, 170, 100, person)); Assert.True(IsRed(picture, pie, 30, 100, person)); Assert.Equal(hole == 0, IsRed(picture, pie, 90, 90, person));
    }

    [AvaloniaTheory]
    [InlineData(MeterLegendPlacement.Start)]
    [InlineData(MeterLegendPlacement.End)]
    public void The_legend_stands_next_to_a_vertical_meter(MeterLegendPlacement placement)
    {
        var meter = new MeterGroup { Orientation = Avalonia.Layout.Orientation.Vertical, Height = 200, Thickness = 40, Items = [new("Bags", 3)], LegendPlacement = MeterLegendPlacement.Bottom };
        using var person = new Person(meter); meter.LegendPlacement = placement; Person.Settle();
        var bar = meter.GetVisualDescendants().OfType<Control>().Single(c => c.Name == "PART_Bar"); var legend = meter.GetVisualDescendants().OfType<TextBlock>().First();
        double Left(Control c) => c.TranslatePoint(default, meter)!.Value.X;
        if (placement == MeterLegendPlacement.End) Assert.InRange(Left(legend) - (Left(bar) + bar.Bounds.Width), 10, 60);
        else Assert.InRange(Left(bar) - Left(legend), 20, 120);
        Assert.Equal(200, bar.Bounds.Height);
    }

    private sealed record Thing(string Kind, string Name);

    [AvaloniaTheory]
    [InlineData(ControlSize.Small, null)]
    [InlineData(ControlSize.Medium, null)]
    [InlineData(ControlSize.Medium, 64d)]
    public void Rows_under_a_group_header_or_over_open_details_are_as_high_as_the_others(ControlSize size, double? height)
    {
        Thing[] things = [new("Bag", "Rucksack"), new("Bag", "Briefcase"), new("Hat", "Crown"), new("Hat", "Bowler")];
        var grid = new DataGrid { ItemsSource = things, Size = size, ShowGroupFooters = true, RowDetailsTemplate = new Avalonia.Controls.Templates.FuncDataTemplate<Thing>((_, _) => new TextBlock { Text = "More" }) };
        grid.Columns.Add(new DataGridColumn { Header = "Name", ValueSelector = item => ((Thing)item).Name });
        grid.GroupDescriptions.Add(new DataGridGroupDescriptor { Header = "Kind", KeySelector = item => ((Thing)item).Kind });
        if (height is { } fixedHeight) grid.RowHeightSelector = _ => fixedHeight;
        using var person = new Person(grid, 500, 700); grid.ExpandedItems.Add(things[1]); Person.Settle();
        var heights = grid.GetVisualDescendants().OfType<DataGridCellsPresenter>().Where(c => c.Name == "PART_Cells").Select(c => c.Bounds.Height).ToArray();
        Assert.Equal(4, heights.Length); Assert.Single(heights.Distinct());
        if (height is not null) Assert.InRange(heights[0], 62, 64);
    }

    [AvaloniaFact]
    public void Reference_lines_come_from_a_view_model()
    {
        var lines = new System.Collections.ObjectModel.ObservableCollection<ChartReferenceLine>();
        var chart = new BarChart { Width = 300, Height = 200, PlotPadding = Room, Values = [10], Accent = Brushes.Blue, Maximum = 10, Minimum = 0, ReferenceLines = lines };
        using var person = new Person(chart); var before = Picture(chart, person).Bytes; lines.Add(new ChartReferenceLine(5, null, Brushes.Red));
        Assert.NotEqual(before, Picture(chart, person).Bytes);
    }
}
