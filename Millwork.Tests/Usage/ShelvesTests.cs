using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Styling;
using Avalonia.VisualTree;
using Millwork.Controls;
using Xunit;
using Calendar = Millwork.Controls.Calendar;

namespace Millwork.Tests.Usage;

/// <summary>A grid that asks a service for its rows, opened and resized with the pointer.</summary>
public class ShelvesTests
{
    private sealed class Thing(string name) { public string Name { get; set; } = name; }

    private static DataGrid Make(int rows = 5, bool remote = true)
    {
        var things = Enumerable.Range(0, rows).Select(i => new Thing($"Thing {i}")).ToArray();
        var grid = new DataGrid { Height = 400, RowDetailsTemplate = new FuncDataTemplate<Thing>((thing, _) => new TextBlock { Text = $"More about {thing?.Name}" }) };
        grid.Columns.Add(new DataGridColumn { Key = "open", Width = 44, IsRowExpander = true, FrozenPosition = DataGridFrozenPosition.Left });
        grid.Columns.Add(new DataGridColumn { Key = "a", Header = "A", Flex = 2, Binding = new Binding("Name") });
        grid.Columns.Add(new DataGridColumn { Key = "b", Header = "B", MinWidth = 120, Binding = new Binding("Name") });
        grid.Columns.Add(new DataGridColumn { Key = "c", Header = "C", MinWidth = 100, Binding = new Binding("Name") });
        if (remote) grid.DataSource = async (_, cancel) => { await Task.Delay(5, cancel); return new DataGridPage(things, things.Length); };
        else grid.ItemsSource = things;
        return grid;
    }

    private static Control Opener(Person person, int row) => person.All<Avalonia.Controls.Button>().Where(b => b.FindAncestorOfType<DataGridCell>() is not null).OrderBy(b => person.Center(b).Y).ElementAt(row);

    private static DataGridColumnHeader Header(Person person, string key) => person.Find<DataGridColumnHeader>(h => h.Column?.Key == key);

    [AvaloniaTheory, InlineData(true), InlineData(false)]
    public void A_row_opens_and_shuts(bool remote)
    {
        var grid = Make(remote: remote); using var person = new Person(grid, 800); if (remote) _ = grid.ReloadAsync(); Person.Wait(100);
        person.Press(Opener(person, 1)); Person.Wait(50);
        Assert.Contains(person.All<TextBlock>(), t => t.Text == "More about Thing 1");
        person.Press(Opener(person, 1)); Person.Wait(50);
        Assert.Empty(grid.ExpandedItems);
    }

    [AvaloniaFact]
    public void A_row_that_leaves_the_page_is_shut()
    {
        var grid = Make(); using var person = new Person(grid, 800); _ = grid.ReloadAsync(); Person.Wait(100);
        person.Press(Opener(person, 0)); Assert.Single(grid.ExpandedItems);
        grid.DataSource = (_, _) => Task.FromResult(new DataGridPage([new Thing("Another")], 1)); _ = grid.ReloadAsync(); Person.Wait(100);
        Assert.Empty(grid.ExpandedItems);
    }

    [AvaloniaTheory, InlineData("a", 60), InlineData("b", 60), InlineData("b", -40), InlineData("c", -50)]
    public void A_column_grows_by_as_much_as_its_edge_is_dragged(string key, double by)
    {
        var grid = Make(remote: false); using var person = new Person(grid, 800); Person.Wait(50);
        var header = Header(person, key); var was = header.Bounds; var grip = header.GetVisualDescendants().OfType<Thumb>().First(t => t.Name == "PART_Resize");
        var at = person.Center(grip); person.Drag(at, at + new Point(by, 0), 12);
        Assert.Equal(was.Width + by, header.Bounds.Width, 1.5);
        Assert.Equal(was.X, header.Bounds.X, 1.5);
    }

    [AvaloniaFact]
    public void A_column_held_at_the_right_is_dragged_by_its_left_edge()
    {
        var grid = Make(remote: false); grid.Columns[3].FrozenPosition = DataGridFrozenPosition.Right; using var person = new Person(grid, 800); Person.Wait(50);
        var header = Header(person, "c"); var was = header.Bounds; var grip = header.GetVisualDescendants().OfType<Thumb>().First(t => t.Name == "PART_Resize");
        var at = person.Center(grip); Assert.True(at.X < person.Center(header).X);
        person.Drag(at, at - new Point(50, 0), 12);
        Assert.Equal(was.Width + 50, header.Bounds.Width, 1.5);
        Assert.Equal(was.Right, header.Bounds.Right, 1.5);
    }

    [AvaloniaTheory, InlineData(true), InlineData(false)]
    public void A_refused_cell_is_corrected_and_saved(bool remote)
    {
        var grid = Make(remote: false); grid.CanUserEdit = true; var column = grid.Columns[1]; column.IsReadOnly = false;
        column.ValueSetter = (row, value) => ((Thing)row).Name = (string)value!; column.EditValidator = (_, value) => string.IsNullOrWhiteSpace((string?)value) ? "It needs a name" : null;
        var refuse = remote;
        if (remote) grid.SaveEditAsync = async (edit, cancel) => { await Task.Delay(5, cancel); if (refuse) return "The line is down"; column.ValueSetter(edit.Item, edit.Value); return null; };
        using var person = new Person(grid, 800); Person.Wait(50); var thing = (Thing)grid.ItemsSource!.Cast<object>().First();
        var cell = person.All<DataGridCell>().First(c => c.Column == column && c.DataContext == thing);
        person.Press(cell); person.Press(cell); Person.Wait(50); person.Key(PhysicalKey.A, RawInputModifiers.Control); person.Type(" "); person.Key(PhysicalKey.Enter); Person.Wait(50);
        Assert.Contains(person.All<TextBlock>(), t => t.Text == "It needs a name");
        person.Key(PhysicalKey.A, RawInputModifiers.Control); person.Type("Lamp"); person.Key(PhysicalKey.Enter); Person.Wait(50);
        if (remote) { Assert.Contains(person.All<TextBlock>(), t => t.Text == "The line is down"); refuse = false; person.Key(PhysicalKey.Enter); Person.Wait(50); }
        Assert.Equal("Lamp", thing.Name); Assert.Null(grid.EditContext);
    }

    [AvaloniaFact]
    public void A_button_in_the_empty_message_can_be_pressed()
    {
        var pressed = 0; var button = new Millwork.Controls.Button { Content = "Show everything" }; button.Click += (_, _) => pressed++;
        var grid = Make(0, remote: false); grid.EmptyContent = new EmptyState { Title = "Nothing", Content = button };
        using var person = new Person(grid, 800); person.Press(button);
        Assert.Equal(1, pressed);
    }

    [AvaloniaFact]
    public void A_filter_is_chosen_in_words()
    {
        var column = new DataGridColumn { Key = "worth", Header = "Worth", FilterValueKind = FilterValueKind.Number }; using var person = new Person(new ColumnFilterEditor { Column = column }, 900);
        person.Press(person.All<ComboBox>().Last()); Person.Wait(200); person.Press("Greater or equal"); Person.Wait(100);
        person.Press(person.All<TextField>().First(f => f.Watermark == "Number (decimal point: .)")); person.Type("5"); person.Press("Apply"); Person.Wait(50);
        Assert.Equal(FilterOperator.GreaterOrEqual, column.FilterCriteria!.Rules[0].Operator);
    }

    [AvaloniaFact]
    public void The_menu_of_a_row_is_used_with_the_keyboard()
    {
        var said = ""; Millwork.Controls.MenuItem Item(string name) { var item = new Millwork.Controls.MenuItem { Header = name }; item.Click += (_, _) => said += name; return item; }
        var list = new List { ItemsSource = new[] { "One", "Two" }, SelectionMode = SelectionMode.Multiple | SelectionMode.Toggle }; list.ContainerPrepared += (_, e) => e.Container.ContextMenu = new Millwork.Controls.ContextMenu { Items = { Item("Ring"), Item("Send") } };
        using var person = new Person(list); var at = person.Center(person.All<ListItem>().Last());
        person.Window.MouseMove(at); person.Window.MouseDown(at, MouseButton.Right); person.Window.MouseUp(at, MouseButton.Right); Person.Wait(200);
        person.Key(PhysicalKey.ArrowDown); person.Key(PhysicalKey.ArrowDown); person.Key(PhysicalKey.Enter); Person.Wait(50);
        Assert.Equal("Send", said);
    }

    [AvaloniaFact]
    public void The_arrow_of_a_row_survives_an_icon_template_for_every_button()
    {
        var grid = Make(remote: false); var panel = new Panel { Children = { grid } };
        panel.Styles.Add(new Style(s => s.OfType<Millwork.Controls.Button>()) { Setters = { new Setter(Millwork.Controls.Button.IconTemplateProperty, new FuncDataTemplate<object>((_, _) => new Border())) } });
        using var person = new Person(panel, 800); Person.Wait(50);
        Assert.Contains(Opener(person, 0).GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "›" && t.IsEffectivelyVisible);
    }

    [AvaloniaFact]
    public void A_week_without_days_has_no_number()
    {
        // February 2027 starts on a Monday and fills exactly four rows.
        var calendar = new Calendar { DisplayDate = new DateTime(2027, 2, 1), FirstDayOfWeek = DayOfWeek.Monday, ShowWeekNumbers = true, ShowOutsideDays = false };
        using var person = new Person(calendar);
        var texts = person.All<TextBlock>().Select(t => t.Text).ToArray();
        Assert.Contains("8", texts); Assert.DoesNotContain("9 ", texts);
        Assert.Equal(1, texts.Count(t => t == "10")); // the tenth of February, and no week ten
    }
}
