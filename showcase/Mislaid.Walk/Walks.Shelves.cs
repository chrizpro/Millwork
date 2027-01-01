using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.VisualTree;
using Millwork.Controls;
using Mislaid.Data;
using Mislaid.ViewModels;
using Carousel = Millwork.Controls.Carousel;
using Calendar = Millwork.Controls.Calendar;
using Button = Millwork.Controls.Button;
using CheckBox = Millwork.Controls.CheckBox;
using MenuItem = Millwork.Controls.MenuItem;

namespace Mislaid.Walk;

public static partial class Walks
{
    private static DataGridRow Row(Visitor v, int at) => v.All<DataGridRow>().Select(r => (Row: r, At: r.TranslatePoint(default, v.Get<DataGrid>("Register"))?.Y ?? -1)).Where(r => r.At > 40 && r.Row.DataContext is LostItem).OrderBy(r => r.At).ElementAt(at).Row;
    private static Control Cell(Visitor v, int row, string key) => Inside<DataGridCell>(Row(v, row), c => c.Column?.Key == key);
    private static Control Heading(Visitor v, string key) => v.All<DataGridColumnHeader>().First(h => h.Column?.Key == key);
    private static DataGrid Register(Visitor v) { var grid = v.Get<DataGrid>("Register"); v.Until(() => grid.ItemCount > 0 && !grid.IsLoading); v.Wait(100); return grid; }
    private static LostItem Thing(Visitor v, int row) => (LostItem)Row(v, row).DataContext!;

    [Walk("shelves")]
    private static void The_register_is_searched(Visitor v)
    {
        var grid = Register(v); var all = grid.ItemCount; v.Click(v.Get<SearchBar>("Search")); v.Type("umbrella plat"); Expect(v.Until(() => grid.ItemCount < all && !grid.IsLoading), "fewer things"); v.Wait(100); Expect(Thing(v, 0).What.Contains("umbrella", StringComparison.OrdinalIgnoreCase), $"an umbrella on top, it is {Thing(v, 0).What}");
        v.Key("Ctrl+A"); v.Type("zeppelin"); Expect(v.Until(() => v.Says("Nobody has lost one of those")), "nothing found"); v.Until(() => !grid.IsLoading); v.Wait(150); v.Click("Clear the search"); Expect(v.Until(() => grid.ItemCount == all), "everything back"); Same("", v.Get<SearchBar>("Search").Text ?? "", "the search field");
        v.Click(v.Get<SearchBar>("Search")); v.Type("tuba"); v.Until(() => grid.ItemCount < all); v.Click(Inside<Avalonia.Controls.Button>(v.Get<SearchBar>("Search"), b => b.Name == "PART_ClearButton")); Noted("Search bar", "Cleared"); Expect(v.Until(() => grid.ItemCount == all), "everything back after the cross");
    }

    [Walk("shelves")]
    private static void The_register_is_sorted_and_turned(Visitor v)
    {
        var grid = Register(v); v.Click(Heading(v, "worth")); Noted("Sorted by", "Worth Ascending"); Expect(v.Until(() => !grid.IsLoading), "an answer"); v.Wait(100); var low = Thing(v, 0).Worth; v.Click(Heading(v, "worth")); v.Wait(400); Expect(Thing(v, 0).Worth > low, "the dearest first");
        var (root, at) = v.Middle(Heading(v, "kind")); v.ClickAt(root, at, RawInputModifiers.Control); Noted("Sorted by", "Worth Descending, then Kind Ascending"); v.Wait(400);
        var first = Thing(v, 0).Tag; var next = v.All<Avalonia.Controls.Button>().First(b => Equals(b.Content, "Next") && b.FindAncestorOfType<DataGrid>() is not null); v.Click(next); Expect(v.Until(() => grid.PageIndex == 1 && !grid.IsLoading), "the second page"); v.Wait(100); Expect(Thing(v, 0).Tag != first, "other things on it");
    }

    [Walk("shelves")]
    private static void Only_what_is_worth_something(Visitor v)
    {
        var grid = Register(v); var all = grid.ItemCount; v.Click(v.Get<Button>("WorthFilter")); v.Wait(200); var editor = v.All<ColumnFilterEditor>().First(); var box = Inside<TextField>(editor); v.Click(box); v.Key("Ctrl+A"); v.Type("100"); var how = editor.GetVisualDescendants().OfType<ComboBox>().Last(c => c.IsEffectivelyVisible); v.Click(how); v.Wait(100); v.Click(v.All<TextBlock>().First(t => t.Text == "Greater")); v.Wait(100);
        v.Click(Inside<Avalonia.Controls.Button>(editor, b => b.Content is "Apply")); Noted("Filter editor", "Put on"); Expect(v.Until(() => grid.ItemCount < all && !grid.IsLoading), "fewer things"); v.Wait(100); v.Key("Escape"); v.Wait(150); Expect(Enumerable.Range(0, 5).All(i => Thing(v, i).Worth > 100), "only dear things");
        v.Click(Inside<Avalonia.Controls.Button>(v.Get<Millwork.Controls.SplitButton>("Export"), b => b.Name == "PART_SecondaryButton")); v.Wait(150); v.Click("Clear every filter and sort"); Expect(v.Until(() => grid.ItemCount == all), "everything back");
    }

    [Walk("shelves")]
    private static void Columns_are_put_away_kept_and_brought_back(Visitor v)
    {
        var grid = Register(v); v.Click(v.Get<Button>("Columns")); v.Wait(200); v.Click("Shelf"); v.Wait(80); Noted("Columns", "showing"); Expect(!grid.Columns.First(c => c.Key == "shelf").IsVisible, "the shelf put away"); v.Key("Escape"); v.Wait(100);
        v.Click(Heading(v, "worth")); v.Wait(400); v.Click("Keep this view"); Noted("View", "Kept"); var edge = Inside<Control>(Heading(v, "where"), c => c.Name == "PART_Resize"); var was = Heading(v, "where").Bounds.Width; v.Drag(edge, 60, 0); Expect(Math.Abs(Heading(v, "where").Bounds.Width - was - 60) < 4, $"a wider column, {was} became {Heading(v, "where").Bounds.Width}");
        v.Click(v.Get<Button>("Columns")); v.Wait(200); v.Click("Shelf"); v.Key("Escape"); v.Wait(100); Expect(grid.Columns.First(c => c.Key == "shelf").IsVisible, "the shelf back"); v.Click("Bring it back"); v.Wait(400); Expect(!grid.Columns.First(c => c.Key == "shelf").IsVisible, "the kept view without the shelf"); Expect(Math.Abs(Heading(v, "where").Bounds.Width - was) < 4, "the width that was kept"); Expect(grid.SortDescriptions.Any(s => s.Column.Key == "worth"), "the order that was kept");
    }

    [Walk("shelves")]
    private static void A_thing_is_described_again(Visitor v)
    {
        var grid = Register(v); var row = Enumerable.Range(0, 12).First(i => Thing(v, i).Fate != Fate.Returned); var item = Thing(v, row); var was = item.What; v.DoubleClick(Cell(v, row, "what")); v.Wait(100); v.Key("Ctrl+A"); v.Type("  "); v.Key("Enter"); v.Wait(100); Expect(v.Says("It has to be something"), "a reason"); Same(was, item.What, "the thing");
        v.Key("Ctrl+A"); v.Type("A different thing"); v.Key("Enter"); Expect(v.Until(() => item.What == "A different thing"), "the new words"); Noted("Cell saved", "A different thing"); v.Wait(150);
        v.DoubleClick(Cell(v, row, "what")); v.Key("Ctrl+A"); v.Type("Nonsense"); v.Key("Escape"); v.Wait(80); Same("A different thing", item.What, "the thing after Escape"); Noted("Edit", "Left as it was");
        v.Click(v.Get<Millwork.Controls.Switch>("Cut")); v.DoubleClick(Cell(v, row, "worth")); v.Key("Ctrl+A"); v.Type("12"); v.Key("Enter"); v.Wait(500); Expect(v.Says("the line is down"), "why it is not saved"); v.Key("Escape"); v.Click(v.Get<Millwork.Controls.Switch>("Cut")); item.What = was;
        v.Click(v.Get<SearchBar>("Search")); v.Type("home"); v.Wait(600); if (grid.ItemCount == 0) { v.Key("Ctrl+A"); v.Type("return"); v.Wait(600); } if (grid.ItemCount > 0) { v.DoubleClick(Cell(v, 0, "what")); Noted("Edit refused", "has gone home"); }
    }

    [Walk("shelves")]
    private static void Things_are_chosen_across_pages(Visitor v)
    {
        var grid = Register(v); v.Click(Inside<Avalonia.Controls.CheckBox>(Cell(v, 0, "pick"))); v.Wait(60); Expect(v.Says("1 thing chosen"), "one thing"); v.Click(Inside<Avalonia.Controls.CheckBox>(Cell(v, 2, "pick"))); v.Wait(60); Expect(v.Says("2 things chosen"), "two things");
        v.Click("Choose everything that matches"); v.Wait(100); Expect(v.Says($"{grid.ItemCount} things chosen"), "everything"); v.Click(Inside<Avalonia.Controls.CheckBox>(Cell(v, 1, "pick"))); v.Wait(60); Expect(v.Says($"{grid.ItemCount - 1} things chosen"), "everything but one"); v.Click("Choose nothing"); v.Wait(60); Expect(v.Says("Nothing chosen"), "nothing chosen");
    }

    [Walk("shelves")]
    private static void A_row_is_opened(Visitor v)
    {
        Register(v); var item = Thing(v, 1); v.Click(Inside<Avalonia.Controls.Button>(Cell(v, 1, "open"))); v.Wait(150); Noted("Row details", $"Opened {item.Tag}"); Expect(v.Says("handed in by"), "who found it"); v.Click(Inside<Avalonia.Controls.Button>(Cell(v, 1, "open"))); v.Wait(150); Noted("Row details", $"Closed {item.Tag}"); Expect(!v.Says("handed in by"), "it shut");
        v.Click("Copy as CSV"); v.Wait(60); Noted("Export", "lines");
    }

    [Walk("shelves")]
    private static void The_line_goes_down(Visitor v)
    {
        var grid = Register(v); v.Click("Cut the line"); v.Click(v.Get<SearchBar>("Search")); v.Type("umbrella"); Expect(v.Until(() => v.Says("The line to the register is down")), "what went wrong"); v.Click("Try again"); Expect(v.Until(() => grid.LoadError is null && !grid.IsLoading), "an answer the second time"); v.Wait(300); Expect(!v.All<Alert>().Any(a => a.Name == "Broken" && a.IsOpen), "the message gone"); Expect(grid.ItemCount > 0, "umbrellas");
    }

    [Walk("shelves", 390, 844)]
    private static void The_shelves_fit_a_phone(Visitor v) { Register(v); Expect(v.Window.GetVisualDescendants().OfType<Millwork.Controls.Button>().Where(b => b.IsEffectivelyVisible && b.FindAncestorOfType<DataGrid>() is null && b.TranslatePoint(default, v.Window)!.Value.X < 390).All(b => b.TranslatePoint(new(b.Bounds.Width, 0), v.Window)!.Value.X <= 391), "every button on the screen"); }
}
