using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Millwork.Controls;
using Mislaid.Data;
using Carousel = Millwork.Controls.Carousel;
using Slider = Millwork.Controls.Slider;
using Mislaid.ViewModels;

namespace Mislaid.Walk;

public static partial class Walks
{
    [Walk("ledger")]
    private static void The_daily_chart_is_zoomed_moved_and_measured(Visitor v)
    {
        var chart = v.Get<LineChart>("Daily"); v.Click("Closer"); Noted("Daily chart", "Moved"); v.Click("All of it"); DayBook.Entries.Clear();
        var (root, at) = v.Middle(chart); v.DragFrom(root, at, new(200, 0), RawInputModifiers.Shift); Noted("Daily chart", "Measured"); Expect(v.Says("You measured"), "what was measured");
        v.Click("Last fortnight"); (root, at) = v.Middle(chart); v.Hover(chart); var last = chart.HighlightedItem; Expect(last is { Index: > 74 }, $"a day from the last fortnight, it is {last?.Index} {last?.Label}");
        v.DragFrom(root, at, new(300, 0), RawInputModifiers.Control); v.Hover(chart); Expect(chart.HighlightedItem is { } moved && moved.Index < last!.Index, $"earlier days after the drag, it is {chart.HighlightedItem?.Index}");
        v.Click("All of it"); v.ClickAt(root, at); Noted("Daily chart", "Pressed");
    }

    [Walk("ledger")]
    private static void The_daily_chart_tells_one_line_or_both(Visitor v)
    {
        var chart = v.Get<LineChart>("Daily"); v.Hover(chart); v.Wait(200); string Tip() => string.Join(" / ", v.All<TextBlock>().Select(t => t.Text).Where(t => t?.Contains("found") == true || t?.Contains("given back") == true));
        Expect(Tip().Contains("found") && Tip().Contains("given back"), $"both lines in the tooltip, it says “{Tip()}”");
        v.Click("Tell both lines at once"); v.Hover(chart); v.Wait(200); Expect(Tip().Contains("found") != Tip().Contains("given back"), $"one line in the tooltip, it says “{Tip()}”");
        chart.Focus(NavigationMethod.Tab); var at = chart.HighlightedItem?.Index; v.Key("Right"); Expect(chart.HighlightedItem?.Index != at, "the next day with an arrow key");
    }

    [Walk("ledger")]
    private static void The_daily_chart_changes_its_line(Visitor v)
    {
        var chart = v.Get<LineChart>("Daily"); foreach (var (words, way) in new[] { ("Step before", ChartInterpolation.StepBefore), ("Step after", ChartInterpolation.StepAfter), ("Step between", ChartInterpolation.StepCenter), ("Straight", ChartInterpolation.Linear) }) { v.Click(words); Same(way, chart.Interpolation, words); }
        v.Click("Bridge the strike"); Expect(chart.SpanGaps, "a bridge"); v.Click("Dashes"); Same(2, chart.StrokeDashArray.Count, "dashes");
        v.Click(v.Get<ChartLegend>("Legend").GetVisualDescendants().OfType<TextBlock>().First(t => t.Text == "Found")); v.Wait(60); Expect(!chart.Series[0].IsVisible && chart.Series[1].IsVisible, "the first line hidden from the legend");
        Expect(chart.GetAccessibleData().All(d => d.SeriesId == "given"), "nothing said about a line that is hidden");
    }

    [Walk("ledger")]
    private static void The_other_charts_answer(Visitor v)
    {
        var pie = v.Get<PieChart>("Wheel"); v.Click("Turn the wheel"); Same(-45d, pie.StartAngle, "the wheel"); var (root, middle) = v.Middle(pie); v.ClickAt(root, middle); Expect(!DayBook.Has("Wheel", "Pressed"), "nothing in the hole"); v.ClickAt(root, middle + new Point(0, -95)); Noted("Wheel", "Pressed");
        var radar = v.Get<RadarChart>("Traits"); radar.TryGetPoint(0, 1, out var clockwise); v.Click("Clockwise"); radar.TryGetPoint(0, 1, out var counter); Expect(clockwise != counter, "the traits the other way round"); v.Click("Spokes"); v.Click("Names"); v.Click("Filled"); Expect(!radar.ShowAxisLines && !radar.ShowLabels && !radar.ShowFill, "a bare radar");
        var heat = v.Get<HeatMap>("Hours"); v.Hover(heat); Expect(v.Get<TextBlock>("Hour").Text!.EndsWith("things"), $"what an hour holds, it says “{v.Get<TextBlock>("Hour").Text}”");
        var level = v.Get<Slider>("Level"); level.Focus(NavigationMethod.Tab); v.Key("Right"); Expect(v.Get<AreaChart>("Balance").Baseline > 0, "another base for the area");
        var meter = v.Get<MeterGroup>("Room"); v.Page<LedgerViewModel>().SpaceUsed[3].Value = 5; v.Wait(40); Expect(v.Says("74 of 100"), "a smaller total when the tuba goes");
    }

    [Walk("ledger")]
    private static void Places_on_the_map_have_names(Visitor v)
    {
        var map = v.Get<BubbleMap>("Station"); var platform = map.GetAccessibleData().First(d => d.Label == "Platform 9"); Same(72d, platform.Value, "Platform 9");
        var root = v.Window; var at = map.TranslatePoint(new(platform.Position.X, platform.Position.Y), root); v.Hover(map); at = map.TranslatePoint(map.GetAccessibleData().First(d => d.Label == "Platform 9").Position, root);
        v.ClickAt(root, at!.Value); Expect(v.Get<TextBlock>("Place").Text!.StartsWith("Platform 9"), $"the name of the place, it says “{v.Get<TextBlock>("Place").Text}”");
    }

    [Walk("ledger")]
    private static void The_books_are_grouped_and_added_up(Visitor v)
    {
        var books = v.Get<DataGrid>("Books"); var rows = v.Page<LedgerViewModel>().Rows; v.Middle(books); v.Wait(100);
        Expect(v.Says($"Everything: {rows.Count} things worth {rows.Sum(r => r.Worth):N0}"), "the total in words"); Expect(v.Says("Chosen: nothing yet"), "nothing chosen");
        v.Click(v.Get<DataGrid>("Books").GetVisualDescendants().OfType<TextBlock>().First(t => t.Text == rows.First(r => r.Kind == "Bag").What)); v.Wait(100); Expect(v.Says("Chosen: 1 things"), "one chosen");
        v.Click("Totals in our own words"); v.Wait(150); Expect(!v.Says("on average") && v.Says($"{rows.Count} things") && v.Says($"{rows.Count(r => r.IsFragile)} fragile"), "the totals under the columns"); Expect(v.Says("since"), "the oldest day");
        v.Click("By fate as well"); v.Wait(200); Expect(books.RowGroups.All(g => g.Groups.Count > 0) && v.Says("On the shelf"), "groups inside groups");
        v.Click(books.GetVisualDescendants().OfType<TextBlock>().First(t => t.Text == "Worth")); v.Wait(150); var worth = books.RowGroups[0].Groups[0].Items.Cast<LostItem>().Select(i => i.Worth).ToArray(); Expect(worth.SequenceEqual(worth.Order()), "each group sorted by worth");
    }

    [Walk("ledger", 390, 844)]
    private static void The_ledger_fits_a_phone(Visitor v) => Fits(v);
}
