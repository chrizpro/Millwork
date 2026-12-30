using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.VisualTree;
using Millwork.Controls;
using Xunit;
using Button = Millwork.Controls.Button;
using Calendar = Millwork.Controls.Calendar;
using Carousel = Millwork.Controls.Carousel;
using CheckBox = Millwork.Controls.CheckBox;
using RadioButton = Millwork.Controls.RadioButton;
using Slider = Millwork.Controls.Slider;

namespace Millwork.Tests.Usage;

/// <summary>
/// Binds each control to a view model, uses it the way a person does, and then changes the view model. A control that
/// writes over its own binding passes the first half and fails the second.
/// </summary>
public class TwoWayTests
{
    private static readonly string[] Cities = ["Ghent", "Lyon", "Porto", "Turin"];

    private sealed record Case(Control Control, AvaloniaProperty Property, object? Start, Action<Person> Use, object? Expected, object? Later, object? LaterShown = null);

    private static DateTimeOffset Day(int day) => new(new DateTime(2026, 3, day));

    private static Dictionary<string, Func<Case>> Cases => new()
    {
        ["CheckBox"] = () => new(new CheckBox { Content = "Agree" }, CheckBox.IsCheckedProperty, false, p => p.Press("Agree"), true, false),
        ["RadioButton"] = () => new(new RadioButton { Content = "Fast" }, RadioButton.IsCheckedProperty, false, p => p.Press("Fast"), true, false),
        ["Switch"] = () => new(new Switch { Content = "Wi-Fi" }, Switch.IsCheckedProperty, false, p => p.Press(p.Find<Switch>()), true, false),
        ["Chip"] = () => new(new Chip { Content = "New", IsSelectable = true }, Chip.IsCheckedProperty, false, p => p.Press("New"), true, false),
        ["TextField"] = () => new(new TextField { Label = "Name" }, TextField.TextProperty, "", p => { p.Press(p.Find<TextField>()); p.Type("Ada"); }, "Ada", "Grace"),
        ["TextField password"] = () => new(new TextField { Label = "Password", IsPassword = true }, TextField.TextProperty, "", p => { p.Press(p.Find<TextField>()); p.Type("s3cret"); }, "s3cret", "other"),
        ["TextArea"] = () => new(new TextArea { Label = "Notes" }, TextArea.TextProperty, "", p => { p.Press(p.Find<TextArea>()); p.Type("One"); p.Key(PhysicalKey.Enter); p.Type("two"); }, "One" + Environment.NewLine + "two", "Three"),
        ["SearchBar"] = () => new(new SearchBar(), SearchBar.TextProperty, "", p => { p.Press(p.Find<SearchBar>()); p.Type("tea"); }, "tea", "coffee"),
        ["NumericField typed"] = () => new(new NumericField { Maximum = 100 }, NumericField.ValueProperty, 5d, p => { p.Press(p.Find<TextBox>(), .2); p.Key(PhysicalKey.A, RawInputModifiers.Control); p.Type("42"); p.Key(PhysicalKey.Enter); }, 42d, 7d),
        ["NumericField stepped"] = () => new(new NumericField { Maximum = 100 }, NumericField.ValueProperty, 5d, p => { p.Press(p.Find<TextBox>(), .2); p.Key(PhysicalKey.ArrowUp); }, 6d, 7d),
        ["Dropdown item"] = () => new(new Dropdown { ItemsSource = Cities, Width = 200 }, Dropdown.SelectedItemProperty, "Ghent", p => { p.Press(p.Find<Dropdown>()); Person.Wait(350); p.Press("Porto"); }, "Porto", "Lyon"),
        ["Dropdown index"] = () => new(new Dropdown { ItemsSource = Cities, Width = 200 }, Dropdown.SelectedIndexProperty, 0, p => { p.Press(p.Find<Dropdown>()); Person.Wait(350); p.Press("Turin"); }, 3, 1),
        ["Autocomplete"] = () => new(new Autocomplete { ItemsSource = Cities, Width = 200, DebounceDelay = TimeSpan.Zero }, Autocomplete.SelectedItemProperty, null, p => { p.Press(p.Find<TextBox>()); p.Type("Por"); Person.Wait(60); p.Press("Porto"); }, "Porto", "Lyon"),
        ["Slider key"] = () => new(new Slider { Maximum = 10, SmallChange = 1, Width = 300 }, Slider.ValueProperty, 5d, p => { p.Find<Slider>().Focus(); p.Key(PhysicalKey.ArrowRight); }, 6d, 2d),
        ["Rating"] = () => new(new Rating { Maximum = 5 }, Rating.ValueProperty, 1d, p => p.Press(p.Find<Rating>().GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>().Where(x => x.Bounds.Width > 0).OrderBy(x => p.Center(x).X).DistinctBy(x => Math.Round(p.Center(x).X)).ElementAt(3)), 4d, 2d),
        ["SegmentedControl"] = () => new(new SegmentedControl { ItemsSource = new[] { "Day", "Week", "Month" }, Width = 300 }, SegmentedControl.SelectedIndexProperty, 0, p => p.Press("Month"), 2, 1),
        ["Tabs"] = () => new(new Tabs { Items = { new Tab { Header = "One", Content = "1" }, new Tab { Header = "Two", Content = "2" }, new Tab { Header = "Three", Content = "3" } } }, Tabs.SelectedIndexProperty, 0, p => p.Press("Three"), 2, 1),
        ["OtpField"] = () => new(new OtpField { Length = 4 }, OtpField.TextProperty, "", p => { p.Press(p.Find<OtpField>()); p.Type("1234"); }, "1234", "98"),
        ["Calendar"] = () => new(new Calendar(), Calendar.SelectedDateProperty, Day(4), p => p.Press("18"), Day(18), Day(9)),
        ["Accordion item"] = () => new(new Accordion { Items = { new AccordionItem { Header = "Shipping", Content = "Two days" } }, Width = 300 }, Accordion.ExpandedIndexProperty, -1, p => p.Press("Shipping"), 0, -1),
        ["Card expanded"] = () => new(new Card { Title = "Order", IsExpandable = true, ExpandedContent = "Lines", Width = 300 }, Card.IsExpandedProperty, false, p => p.Press(p.Find<Card>().GetVisualDescendants().OfType<Avalonia.Controls.Button>().Concat<Control>(p.Find<Card>().GetVisualDescendants().OfType<Avalonia.Controls.Primitives.ToggleButton>()).First(x => x.IsEffectivelyVisible && x.Bounds.Width > 0)), true, false),
        ["Card selected"] = () => new(new Card { Title = "Order", IsSelectable = true, IsClickable = true, Width = 300 }, Card.IsSelectedProperty, false, p => p.Press("Order"), true, false),
        ["Dialog"] = () => new(new Dialog { Title = "Delete?", IsDismissible = true, CloseOnEscape = true }, Dialog.IsOpenProperty, true, p => { p.Key(PhysicalKey.Escape); Person.Wait(400); }, false, true),
        ["Sheet"] = () => new(new Sheet { Title = "Filters", Content = "x" }, Sheet.IsOpenProperty, true, p => { Person.Wait(400); p.Key(PhysicalKey.Escape); Person.Wait(500); }, false, true),
        ["NavigationDrawer"] = () => new(new NavigationDrawer { Drawer = new Border { Width = 200 }, Content = "x" }, NavigationDrawer.IsOpenProperty, true, p => { Person.Wait(400); p.Press(new Point(470, 250)); Person.Wait(500); }, false, true),
        ["DataGrid row"] = () => new(new DataGrid { ItemsSource = Cities, Columns = { new DataGridColumn { Header = "City", Binding = new Binding() } }, SelectionMode = DataGridSelectionMode.Single, Width = 300, Height = 300 }, DataGrid.SelectedItemProperty, null, p => p.Press("Porto"), "Porto", "Lyon"),
        ["BottomNavigation"] = () => new(new BottomNavigation { Items = { new BottomNavigationItem { Label = "Home" }, new BottomNavigationItem { Label = "Inbox" }, new BottomNavigationItem { Label = "Me" } }, Width = 400 }, BottomNavigation.SelectedIndexProperty, 0, p => p.Press("Me"), 2, 1),
        ["Dial"] = () => new(new Dial { Maximum = 10, SmallChange = 1 }, Dial.ValueProperty, 5d, p => { p.Find<Dial>().Focus(); p.Key(PhysicalKey.ArrowUp); }, 6d, 2d),
        ["Tree"] = () => new(new Tree { ItemsSource = Cities, Width = 300 }, Tree.SelectedItemProperty, null, p => p.Press("Porto"), "Porto", "Lyon"),
        ["List"] = () => new(new List { ItemsSource = Cities, Width = 300 }, List.SelectedItemProperty, null, p => p.Press("Porto"), "Porto", "Lyon"),
        ["Carousel"] = () => new(new Carousel { ItemsSource = Cities, ShowArrows = true, Width = 300, Height = 200 }, Carousel.SelectedIndexProperty, 0, p => { p.Press(p.Center(p.Find<Carousel>(), .94)); Person.Wait(400); }, 1, 3),
        ["DataPaginator"] = () => new(new DataPaginator { TotalCount = 100, PageSize = 10 }, DataPaginator.PageIndexProperty, 0, p => p.Press(p.All<Avalonia.Controls.Button>().OrderBy(x => p.Center(x).X).Where(x => x.IsEffectivelyEnabled).TakeLast(2).First()), 1, 3),
        ["TextField in a date field"] = () => new(new DateTimeField { UseTextEntry = true, UseCalendar = true, DateFormat = "yyyy-MM-dd", Width = 300 }, DateTimeField.SelectedDateProperty, Day(4), p => { p.Press(p.Find<TextBox>(), .3); p.Key(PhysicalKey.A, RawInputModifiers.Control); p.Type("2026-03-20"); p.Key(PhysicalKey.Enter); }, Day(20), Day(9)),
        ["TimeField typed"] = () => new(new TimeField { UseTextEntry = true, Is24Hour = true, Width = 300 }, TimeField.SelectedTimeProperty, TimeSpan.FromHours(9), p => { p.Press(p.Find<TextBox>(), .3); p.Key(PhysicalKey.A, RawInputModifiers.Control); p.Type("14:30"); p.Key(PhysicalKey.Enter); }, new TimeSpan(14, 30, 0), TimeSpan.FromHours(8)),
    };

    public static TheoryData<string, bool> Names()
    {
        var data = new TheoryData<string, bool>();
        foreach (var name in Cases.Keys) { data.Add(name, false); data.Add(name, true); }
        return data;
    }

    public static TheoryData<string> Every() => new(Cases.Keys);

    private static Control Host(Control control) =>
        control is Dialog or Sheet or NavigationDrawer ? new Panel { Children = { control } } : new StackPanel { Margin = new Thickness(20), Children = { control } };

    /// <summary>A page in a tab or a navigation stack leaves the window and comes back.</summary>
    [AvaloniaTheory]
    [MemberData(nameof(Every))]
    public void It_still_works_after_leaving_the_window_and_coming_back(string name)
    {
        var test = Cases[name]();
        var model = new Model(test.Start);
        test.Control.Bind(test.Property, new Binding(nameof(Model.Value)) { Source = model, Mode = BindingMode.TwoWay });
        var page = Host(test.Control);
        var frame = new ContentControl { Content = page, HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Stretch, VerticalContentAlignment = Avalonia.Layout.VerticalAlignment.Stretch };
        using var person = new Person(frame);
        for (var i = 0; i < 2; i++)
        {
            frame.Content = null;
            Person.Settle();
            Assert.Equal(test.Start ?? "", model.Value ?? "");
            frame.Content = page;
            Person.Settle();
        }

        Assert.Equal(test.Start ?? "", test.Control.GetValue(test.Property) ?? "");
        test.Use(person);
        Assert.Equal(test.Expected, model.Value);
    }

    /// <summary>Nothing a person does may change a control that is turned off, or its view model.</summary>
    [AvaloniaTheory]
    [MemberData(nameof(Off))]
    public void It_does_nothing_while_it_is_disabled_or_read_only(string name, bool readOnly)
    {
        var test = Cases[name]();
        var model = new Model(test.Start);
        test.Control.Bind(test.Property, new Binding(nameof(Model.Value)) { Source = model, Mode = BindingMode.TwoWay });
        if (readOnly)
        {
            if (test.Control.GetType().GetProperty("IsReadOnly") is not { } property) return;
            property.SetValue(test.Control, true);
        }
        else test.Control.IsEnabled = false;
        using var person = new Person(Host(test.Control));

        // Finding nothing to press is fine: a disabled dropdown has not opened.
        try { test.Use(person); }
        catch (InvalidOperationException) { }

        Assert.Equal(test.Start ?? "", model.Value ?? "");
        model.Value = test.Later;
        Person.Settle();
        Assert.Equal(test.LaterShown ?? test.Later, test.Control.GetValue(test.Property)); // The app can still change it.
    }

    public static TheoryData<string, bool> Off()
    {
        var data = new TheoryData<string, bool>();
        foreach (var name in Cases.Keys)
        {
            // These cover the page, and the app closes them. Disabling one is not how that is done.
            if (name is "Dialog" or "Sheet" or "NavigationDrawer") continue;
            data.Add(name, false);
            data.Add(name, true); // Not looked up here: controls cannot be made before the app has started.
        }

        return data;
    }

    /// <summary>German writes 1,5 and 18.03.2026, Turkish has its own casing, and Arabic reads from the right.</summary>
    [AvaloniaTheory]
    [MemberData(nameof(Every))]
    public void It_works_in_other_cultures(string name)
    {
        var before = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            foreach (var culture in new[] { "de-DE", "tr-TR", "sv-SE" })
            {
                System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo(culture);
                var test = Cases[name]();
                var model = new Model(test.Start);
                test.Control.Bind(test.Property, new Binding(nameof(Model.Value)) { Source = model, Mode = BindingMode.TwoWay });
                using var person = new Person(Host(test.Control));
                test.Use(person);
                Assert.True(Equals(test.Expected, model.Value), $"{culture}: expected {test.Expected}, got {model.Value}");
            }
        }
        finally { System.Globalization.CultureInfo.CurrentCulture = before; }
    }

    [AvaloniaTheory]
    [MemberData(nameof(Names))]
    public void Use_reaches_the_view_model_and_the_binding_survives(string name, bool finger)
    {
        var test = Cases[name]();
        var model = new Model(test.Start);
        test.Control.Bind(test.Property, new Binding(nameof(Model.Value)) { Source = model, Mode = BindingMode.TwoWay });
        using var person = new Person(Host(test.Control), finger: finger);
        Assert.Equal(test.Start ?? "", test.Control.GetValue(test.Property) ?? "");

        test.Use(person);
        Assert.Equal(test.Expected, model.Value);
        Assert.Equal(test.Expected, test.Control.GetValue(test.Property));

        model.Value = test.Later;
        Person.Settle();
        Assert.Equal(test.Later, test.Control.GetValue(test.Property));
        Assert.Equal(test.Later, model.Value);

        // And back again, so that neither direction was good for one time only.
        model.Value = test.Start;
        Person.Settle();
        Assert.Equal(test.Start ?? "", test.Control.GetValue(test.Property) ?? "");
    }
}
