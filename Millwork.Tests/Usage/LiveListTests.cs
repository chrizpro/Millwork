using System.Collections;
using System.Collections.ObjectModel;
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using Millwork.Controls;
using Xunit;
using Carousel = Millwork.Controls.Carousel;

namespace Millwork.Tests.Usage;

/// <summary>Lists that change while they are on the screen, the way they do when data arrives.</summary>
public class LiveListTests
{
    private static Dictionary<string, Func<SelectingItemsControl>> Selectors => new()
    {
        ["Dropdown"] = () => new Dropdown { Width = 200 },
        ["List"] = () => new List { Width = 200 },
        ["SegmentedControl"] = () => new SegmentedControl { Width = 300 },
        ["Tabs"] = () => new Tabs { Width = 300 },
        ["Carousel"] = () => new Carousel { Width = 300, Height = 200 },
        ["BottomNavigation"] = () => new BottomNavigation { Width = 400 },
    };

    public static TheoryData<string> Names() => new(Selectors.Keys);

    // Tabs and Carousel always have something selected, so like Avalonia's own they take the first item that arrives.
    public static TheoryData<string> MayBeEmpty() => new(Selectors.Keys.Except(["Tabs", "Carousel"]));

    /// <summary>The page is bound before its data has loaded, so the selected value arrives first.</summary>
    [AvaloniaTheory]
    [MemberData(nameof(MayBeEmpty))]
    public void A_value_chosen_before_the_items_arrive_is_selected_when_they_do(string name)
    {
        var control = Selectors[name]();
        var chosen = new Model("Porto");
        var items = new Model();
        control.Bind(SelectingItemsControl.SelectedItemProperty, new Binding("Value") { Source = chosen, Mode = BindingMode.TwoWay });
        control.Bind(ItemsControl.ItemsSourceProperty, new Binding("Value") { Source = items });
        using var person = new Person(new StackPanel { Children = { control } });

        items.Value = new ObservableCollection<string> { "Ghent", "Lyon", "Porto" };
        Person.Settle();
        Assert.Equal("Porto", chosen.Value);
        Assert.Equal(2, control.SelectedIndex);
    }

    [AvaloniaTheory]
    [MemberData(nameof(Names))]
    public void The_selection_follows_its_item_and_ends_with_it(string name)
    {
        var control = Selectors[name]();
        var items = new ObservableCollection<string> { "Ghent", "Lyon", "Porto" };
        control.ItemsSource = items;
        control.SelectedItem = "Lyon";
        using var person = new Person(new StackPanel { Children = { control } });

        items.Insert(0, "Aarhus");
        Person.Settle();
        Assert.Equal("Lyon", control.SelectedItem);
        Assert.Equal(2, control.SelectedIndex);

        items.Remove("Lyon");
        Person.Settle();
        Assert.NotEqual("Lyon", control.SelectedItem);

        items.Clear();
        Person.Settle();
        Assert.Null(control.SelectedItem);
        items.Add("Turin");
        Person.Settle();
        Assert.Equal(1, control.ItemCount);
        control.SelectedItem = "Turin";
        Assert.Equal(0, control.SelectedIndex);
        control.ItemsSource = null;
        Person.Settle();
        Assert.Equal(0, control.ItemCount);
    }

    private sealed record Row(int Id, string Name, double Total);

    private static List<Row> Rows(int count) => Enumerable.Range(0, count).Select(i => new Row(i, $"Customer {(i * 7919) % count}", i * 1.5)).ToList();

    private static HierarchyModel Hierarchy(List<Row> rows)
    {
        var model = new HierarchyModel();
        foreach (var group in rows.Chunk(1000))
        {
            var root = new HierarchyNode($"group {group[0].Id}", $"Group {group[0].Id}");
            foreach (var row in group) root.Children.Add(new HierarchyNode(row.Id, row.Name));
            model.Roots.Add(root);
            model.ExpandedKeys.Add(root.Key);
        }

        return model;
    }

    public static TheoryData<string> Large => ["List", "DataGrid", "HierarchicalTree", "TreeGrid", "Dropdown", "Autocomplete"];

    /// <summary>Only what is on the screen may be built, or a long list takes seconds to open.</summary>
    [AvaloniaTheory]
    [MemberData(nameof(Large))]
    public void Ten_thousand_items_open_quickly(string name)
    {
        var rows = Rows(10_000);
        IEnumerable names = rows.Select(row => row.Name).ToList();
        Control control = name switch
        {
            "List" => new List { ItemsSource = names, Height = 300 },
            // Tree itself builds every node, as Avalonia's TreeView does. These two are for long lists.
            "HierarchicalTree" => new HierarchicalTree { Model = Hierarchy(rows), Height = 300 },
            "TreeGrid" => new TreeGrid { Model = Hierarchy(rows), Height = 300 },
            "Dropdown" => new Dropdown { ItemsSource = names, Width = 200 },
            "Autocomplete" => new Autocomplete { ItemsSource = names, Width = 200, DebounceDelay = TimeSpan.Zero },
            _ => new DataGrid { ItemsSource = rows, Height = 300, Columns = { new DataGridColumn { Header = "Id", Binding = new Binding("Id") }, new DataGridColumn { Header = "Name", Binding = new Binding("Name") }, new DataGridColumn { Header = "Total", Binding = new Binding("Total") } } },
        };

        var clock = Stopwatch.StartNew();
        using var person = new Person(new StackPanel { Children = { control } });
        if (control is Dropdown) person.Press(control);
        if (control is Autocomplete) { person.Press(person.Find<Avalonia.Controls.TextBox>()); person.Type("Customer 1"); Person.Wait(50); }
        if (control is DataGrid) person.Press("Name"); // Sorts.
        clock.Stop();

        var built = person.Window.GetVisualDescendants().Count();
        Assert.True(built < 3000, $"{built} elements were built.");
        Assert.True(clock.ElapsedMilliseconds < 3000, $"It took {clock.ElapsedMilliseconds} ms.");
    }
}
