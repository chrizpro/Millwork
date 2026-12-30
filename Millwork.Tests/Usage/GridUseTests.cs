using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.VisualTree;
using Millwork.Controls;
using Xunit;

namespace Millwork.Tests.Usage;

/// <summary>A day with a table of orders: sort it, search it, page it, select in it, edit it, and let it change underneath.</summary>
public class GridUseTests
{
    private sealed class Order(int id, string customer, decimal total) : INotifyPropertyChanged
    {
        private string _customer = customer;
        public int Id { get; } = id;
        public string Customer { get => _customer; set { _customer = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Customer))); } }
        public decimal Total { get; } = total;
        public event PropertyChangedEventHandler? PropertyChanged;
        public override string ToString() => Customer;
    }

    private static ObservableCollection<Order> Orders() => [new(1, "Birch", 30), new(2, "Alder", 9), new(3, "Cedar", 200), new(4, "Elm", 45), new(5, "Dogwood", 7)];

    private static DataGrid Grid(ObservableCollection<Order> orders) => new()
    {
        ItemsSource = orders,
        Height = 320,
        Columns =
        {
            new DataGridColumn { Header = "Id", Binding = new Binding("Id"), Width = 60 },
            new DataGridColumn { Header = "Customer", Binding = new Binding("Customer") },
            new DataGridColumn { Header = "Total", Binding = new Binding("Total"), Format = "0.00", Width = 100 },
        },
    };

    /// <summary>The customers on the screen, from top to bottom.</summary>
    private static string[] Shown(Person person) => person.All<DataGridCell>()
        .Where(x => x.Column?.Header as string == "Customer").OrderBy(x => person.Center(x).Y).Select(x => x.Value?.ToString() ?? "").ToArray();

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Pressing_a_header_sorts_turns_around_and_stops(bool finger)
    {
        using var person = new Person(Grid(Orders()), finger: finger);
        Assert.Equal(["Birch", "Alder", "Cedar", "Elm", "Dogwood"], Shown(person));
        person.Press("Customer");
        Assert.Equal(["Alder", "Birch", "Cedar", "Dogwood", "Elm"], Shown(person));
        person.Press("Customer");
        Assert.Equal(["Elm", "Dogwood", "Cedar", "Birch", "Alder"], Shown(person));
        person.Press("Customer");
        Assert.Equal(["Birch", "Alder", "Cedar", "Elm", "Dogwood"], Shown(person));
        person.Press("Total"); // By number: 9 comes before 30 and 200.
        Assert.Equal(["Dogwood", "Alder", "Birch", "Elm", "Cedar"], Shown(person));
    }

    [AvaloniaFact]
    public void Rows_come_go_and_change_while_it_is_sorted_and_searched()
    {
        var orders = Orders();
        var grid = Grid(orders);
        using var person = new Person(grid);
        person.Press("Customer");
        orders.Add(new Order(6, "Beech", 12));
        Person.Settle();
        Assert.Equal(["Alder", "Beech", "Birch", "Cedar", "Dogwood", "Elm"], Shown(person));
        orders.RemoveAt(0);
        Person.Settle();
        Assert.DoesNotContain("Birch", Shown(person));
        orders[0].Customer = "Aspen";
        Person.Settle();
        Assert.Contains("Aspen", Shown(person));

        grid.FilterText = "e";
        Person.Settle();
        Assert.Equal(["Aspen", "Beech", "Cedar", "Elm"], Shown(person));
        orders.Add(new Order(7, "Hazel", 3));
        orders.Add(new Order(8, "Oak", 3));
        Person.Settle();
        Assert.Equal(["Aspen", "Beech", "Cedar", "Elm", "Hazel"], Shown(person));
        grid.Filter = item => ((Order)item).Total > 10;
        Person.Settle();
        Assert.Equal(["Beech", "Cedar", "Elm"], Shown(person));
        grid.FilterText = null;
        grid.Filter = null;
        Person.Settle();
        Assert.Equal(orders.Count, Shown(person).Length);
        orders.Clear();
        Person.Settle();
        Assert.Empty(Shown(person));
        grid.ItemsSource = Orders();
        Person.Settle();
        Assert.Equal(5, Shown(person).Length);
    }

    [AvaloniaFact]
    public void Pages_turn_and_go_back_to_the_start_when_people_search()
    {
        var orders = Orders();
        var grid = Grid(orders);
        grid.PageSize = 2;
        using var person = new Person(grid);
        Assert.Equal((3, 5), (grid.PageCount, grid.ItemCount));
        Assert.Equal(["Birch", "Alder"], Shown(person));
        grid.NextPage();
        grid.NextPage();
        grid.NextPage();
        Person.Settle();
        Assert.Equal(2, grid.PageIndex);
        Assert.Equal(["Dogwood"], Shown(person));

        orders.RemoveAt(4); // The last page has gone.
        Person.Settle();
        Assert.Equal((2, 1), (grid.PageCount, grid.PageIndex));
        Assert.Equal(["Cedar", "Elm"], Shown(person));
        person.Press("Customer");
        Assert.Equal(0, grid.PageIndex);
        grid.NextPage();
        grid.FilterText = "alder";
        Person.Settle();
        Assert.Equal((1, 0), (grid.PageCount, grid.PageIndex));
        Assert.Equal(["Alder"], Shown(person));
    }

    [AvaloniaFact]
    public void The_footer_buttons_turn_the_page()
    {
        var grid = Grid(Orders());
        grid.PageSize = 2;
        using var person = new Person(grid);
        var next = person.All<Avalonia.Controls.Button>().Where(x => x is not null && person.Center(x).Y > 280 && x.IsEffectivelyEnabled).OrderBy(x => person.Center(x).X).Last();
        person.Press(next);
        Assert.Equal(1, grid.PageIndex);
        Assert.Equal(["Cedar", "Elm"], Shown(person));
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void The_selection_stays_with_its_row(bool finger)
    {
        var orders = Orders();
        var grid = Grid(orders);
        var changes = 0;
        grid.SelectionChanged += (_, _) => changes++;
        using var person = new Person(grid, finger: finger);
        person.Press("Cedar");
        Assert.Same(orders[2], grid.SelectedItem);
        Assert.Equal(1, changes);
        person.Press("Customer");
        person.Press("Customer");
        Assert.Same(orders[2], grid.SelectedItem);
        Assert.Equal(1, changes);
        orders.Remove(orders[2]);
        Person.Settle();
        Assert.Null(grid.SelectedItem);
    }

    [AvaloniaFact]
    public void Several_rows_are_selected_with_ctrl_shift_and_the_keyboard()
    {
        var grid = Grid(Orders());
        grid.SelectionMode = DataGridSelectionMode.Multiple;
        using var person = new Person(grid);
        person.Press("Birch");
        Click(person, "Cedar", RawInputModifiers.Control);
        Assert.Equal(["Birch", "Cedar"], grid.SelectedItems.Cast<Order>().Select(x => x.Customer).Order());
        Click(person, "Elm", RawInputModifiers.Shift);
        Assert.Contains(grid.SelectedItems.Cast<Order>(), x => x.Customer == "Elm");
        person.Press("Alder");
        Assert.Equal("Alder", Assert.Single(grid.SelectedItems.Cast<Order>()).Customer);
        person.Key(PhysicalKey.ArrowDown);
        Assert.Equal("Cedar", Assert.Single(grid.SelectedItems.Cast<Order>()).Customer);
        person.Key(PhysicalKey.ArrowRight);
        Assert.Equal("Cedar", Assert.Single(grid.SelectedItems.Cast<Order>()).Customer);
        person.Key(PhysicalKey.ArrowDown, RawInputModifiers.Shift);
        person.Key(PhysicalKey.ArrowDown, RawInputModifiers.Shift);
        Assert.Equal(["Cedar", "Dogwood", "Elm"], grid.SelectedItems.Cast<Order>().Select(x => x.Customer).Order());
        person.Key(PhysicalKey.ArrowUp, RawInputModifiers.Shift);
        Assert.Equal(["Cedar", "Elm"], grid.SelectedItems.Cast<Order>().Select(x => x.Customer).Order());
        person.Key(PhysicalKey.ArrowUp, RawInputModifiers.Control);
        Assert.Equal(["Cedar", "Elm"], grid.SelectedItems.Cast<Order>().Select(x => x.Customer).Order());
        Assert.True(grid.SelectAllRows());
        Assert.Equal(5, grid.SelectedItems.Count);
        grid.ClearRowSelection();
        Assert.Empty(grid.SelectedItems);
    }

    private static void Click(Person person, string text, RawInputModifiers modifiers)
    {
        var at = person.Center(person.All<TextBlock>().Last(x => x.Text == text));
        Avalonia.Headless.HeadlessWindowExtensions.MouseDown(person.Window, at, MouseButton.Left, modifiers);
        Avalonia.Headless.HeadlessWindowExtensions.MouseUp(person.Window, at, MouseButton.Left, modifiers);
        Person.Settle();
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Checkboxes_select_with_a_finger_or_a_mouse(bool finger)
    {
        var grid = Grid(Orders());
        grid.SelectionMode = DataGridSelectionMode.Toggle;
        grid.Columns.Insert(0, new DataGridColumn { Header = "", Width = 58, SelectionControl = DataGridSelectionControl.CheckBox, IsSortable = false });
        using var person = new Person(grid, finger: finger);
        var boxes = person.All<Avalonia.Controls.CheckBox>().OrderBy(x => person.Center(x).Y).ToList();
        Assert.Equal(6, boxes.Count);
        person.Press(boxes[1]);
        person.Press(boxes[3]);
        Assert.Equal(["Birch", "Cedar"], grid.SelectedItems.Cast<Order>().Select(x => x.Customer).Order());
        person.Press(boxes[1]);
        Assert.Equal("Cedar", Assert.Single(grid.SelectedItems.Cast<Order>()).Customer);
        person.Press(boxes[0]);
        Assert.Equal(5, grid.SelectedItems.Count);
        person.Press(boxes[0]);
        Assert.Empty(grid.SelectedItems);
    }

    [AvaloniaFact]
    public void Select_all_skips_the_rows_that_cannot_be_selected_and_still_clears()
    {
        var grid = Grid(Orders());
        grid.SelectionMode = DataGridSelectionMode.Multiple;
        grid.CanSelectRow = row => ((Order)row).Total > 8;
        grid.Columns.Insert(0, new DataGridColumn { Header = "", Width = 58, SelectionControl = DataGridSelectionControl.CheckBox, IsSortable = false });
        using var person = new Person(grid);
        var all = person.All<Avalonia.Controls.CheckBox>().MinBy(x => person.Center(x).Y)!;
        person.Press(all);
        Assert.Equal(4, grid.SelectedItems.Count);
        Assert.True(all.IsChecked);
        person.Press(all);
        Assert.Empty(grid.SelectedItems);
    }

    [AvaloniaFact]
    public void Enter_and_a_double_click_open_a_row_once()
    {
        var grid = Grid(Orders());
        var opened = new List<object>();
        grid.RowActivated += (_, e) => opened.Add(((Order)e.Item).Customer);
        using var person = new Person(grid);
        person.Press("Cedar");
        Assert.Empty(opened);
        person.Key(PhysicalKey.Enter);
        Assert.Equal(["Cedar"], opened);
        person.Key(PhysicalKey.ArrowUp);
        person.Key(PhysicalKey.Enter);
        Assert.Equal(["Cedar", "Alder"], opened);
        opened.RemoveAt(1);
        var at = person.Center(person.All<TextBlock>().Last(x => x.Text == "Elm"));
        person.Press(at);
        person.Press(at);
        Assert.Equal(["Cedar", "Elm"], opened);
    }

    [AvaloniaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void A_cell_is_edited_checked_saved_and_canceled(bool f2)
    {
        var orders = Orders();
        var grid = Grid(orders);
        var column = grid.Columns[1];
        grid.CanUserEdit = true;
        column.IsReadOnly = false;
        column.ValueSetter = (row, draft) => ((Order)row).Customer = (string)draft!;
        column.EditValidator = (_, draft) => string.IsNullOrWhiteSpace(draft as string) ? "Customer is required" : null;
        var log = new List<string>();
        grid.CellEditStarting += (_, _) => log.Add("starting");
        grid.CellEditCommitted += (_, _) => log.Add("committed");
        grid.CellEditCanceled += (_, _) => log.Add("canceled");
        using var person = new Person(grid);

        Begin("Alder");
        person.Key(PhysicalKey.A, RawInputModifiers.Control);
        person.Type("Willow");
        person.Key(PhysicalKey.Enter);
        Person.Wait(50);
        Assert.Equal("Willow", orders[1].Customer);
        Assert.Null(grid.EditContext);
        Assert.Equal(["starting", "committed"], log);
        Assert.Contains("Willow", Shown(person));

        log.Clear();
        Begin("Cedar");
        person.Key(PhysicalKey.A, RawInputModifiers.Control);
        person.Key(PhysicalKey.Backspace);
        person.Key(PhysicalKey.Enter);
        Person.Wait(50);
        Assert.Equal("Cedar", orders[2].Customer);
        Assert.Equal("Customer is required", grid.EditContext?.ErrorText);
        person.Key(PhysicalKey.Escape);
        Person.Wait(50);
        Assert.Null(grid.EditContext);
        Assert.Equal("Cedar", orders[2].Customer);
        Assert.Equal(["starting", "canceled"], log);

        void Begin(string text)
        {
            var cell = person.All<DataGridCell>().First(x => text.Equals(x.Value));
            var at = person.Center(cell);
            person.Press(at);
            if (f2) person.Key(PhysicalKey.F2);
            else person.Press(at);
            Person.Wait(30);
            Assert.NotNull(grid.EditContext);
        }
    }

    [AvaloniaFact]
    public void Columns_change_while_it_is_open()
    {
        var grid = Grid(Orders());
        using var person = new Person(grid);
        grid.Columns[1].IsVisible = false;
        Person.Settle();
        Assert.Empty(Shown(person));
        grid.Columns[1].IsVisible = true;
        grid.Columns.Add(new DataGridColumn { Header = "Twice", ValueSelector = item => ((Order)item).Total * 2, Format = "0" });
        Person.Settle();
        Assert.Contains(person.All<TextBlock>(), x => x.Text == "400");
        grid.Columns.RemoveAt(3);
        Person.Settle();
        Assert.DoesNotContain(person.All<TextBlock>(), x => x.Text == "400");
        Assert.Equal(5, Shown(person).Length);
        Assert.Equal(6, grid.ExportCsv().Trim().Split('\n').Length);
    }

    [AvaloniaFact]
    public void Dragging_the_edge_of_a_header_resizes_its_column()
    {
        var grid = Grid(Orders());
        using var person = new Person(grid);
        var header = person.All<DataGridColumnHeader>().First(x => x.Column == grid.Columns[0]);
        var edge = person.Center(header, 1) - new Vector(2, 0);
        person.Drag(edge, edge + new Vector(50, 0));
        Assert.InRange(grid.Columns[0].ActualWidth, 100, 115);
        Assert.Equal(["Birch", "Alder", "Cedar", "Elm", "Dogwood"], Shown(person)); // It did not sort.
    }
}
