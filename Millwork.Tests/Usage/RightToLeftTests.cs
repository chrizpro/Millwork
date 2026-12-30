using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using Millwork.Controls;
using Xunit;
using Slider = Millwork.Controls.Slider;

namespace Millwork.Tests.Usage;

/// <summary>In Arabic and Hebrew a page reads from the right: the first tab is on the right, and a slider grows to the left.</summary>
public class RightToLeftTests
{
    private static Person Open(Control control, bool finger = false) =>
        new(new StackPanel { FlowDirection = FlowDirection.RightToLeft, Margin = new Thickness(20), Children = { control } }, finger: finger);

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_slider_grows_to_the_left(bool finger)
    {
        var slider = new Slider { Maximum = 100, Value = 20, Width = 300 };
        using var person = Open(slider, finger);
        var thumb = person.Center(person.Find<Avalonia.Controls.Primitives.Thumb>());
        Assert.True(thumb.X > person.Center(slider).X);
        person.Drag(thumb, thumb - new Vector(120, 0));
        Assert.InRange(slider.Value, 55, 70);
    }

    [AvaloniaFact]
    public void A_range_slider_grows_to_the_left()
    {
        var slider = new Slider { Maximum = 100, IsRange = true, Value = 20, UpperValue = 60, Width = 300 };
        using var person = Open(slider);
        var track = person.Find<SliderRangeTrack>();
        person.Drag(person.Center(track, .6), person.Center(track, .8));
        Assert.Equal(20, slider.Value);
        Assert.InRange(slider.UpperValue, 75, 85);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void The_last_star_is_on_the_left(bool finger)
    {
        var rating = new Rating { Maximum = 5, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left };
        using var person = Open(rating, finger);
        var stars = rating.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>().Select(x => person.Center(x)).OrderBy(x => x.X).ToList();
        person.Press(stars[0]);
        Assert.Equal(5, rating.Value);
        person.Press(stars[^1]);
        Assert.Equal(1, rating.Value);
    }

    [AvaloniaTheory]
    [InlineData("Rating")]
    [InlineData("Slider")]
    [InlineData("Range slider")]
    public void The_left_arrow_is_more(string name)
    {
        Control control = name switch
        {
            "Rating" => new Rating { Value = 2 },
            "Slider" => new Slider { Maximum = 10, Value = 2, SmallChange = 1, Width = 300 },
            _ => new Slider { Maximum = 10, Value = 2, UpperValue = 8, IsRange = true, SmallChange = 1, Width = 300 },
        };
        using var person = Open(control);
        double Value() => control is Rating rating ? rating.Value : ((Slider)control).Value;
        person.Key(PhysicalKey.Tab);
        person.Key(PhysicalKey.ArrowLeft);
        Assert.Equal(3, Value());
        person.Key(PhysicalKey.ArrowRight);
        person.Key(PhysicalKey.ArrowRight);
        Assert.Equal(1, Value());
    }

    [AvaloniaFact]
    public void Tabs_and_segments_start_on_the_right()
    {
        var tabs = new Tabs { Width = 300, Items = { new Tab { Header = "One", Content = "1" }, new Tab { Header = "Two", Content = "2" }, new Tab { Header = "Three", Content = "3" } } };
        using var person = Open(tabs);
        double X(string text) => person.Center(person.All<TextBlock>().Last(x => x.Text == text)).X;
        Assert.True(X("One") > X("Two"));
        person.Press("Three");
        Assert.Equal(2, tabs.SelectedIndex);

        using var other = Open(new SegmentedControl { ItemsSource = new[] { "Day", "Week", "Month" }, Width = 300 });
        other.Press("Month");
        Assert.Equal(2, other.Find<SegmentedControl>().SelectedIndex);
    }

    [AvaloniaFact]
    public void A_color_is_picked_where_it_is_pressed()
    {
        var picker = new ColorPicker { Color = Colors.Teal, Width = 280 };
        using var person = Open(picker);
        var strip = person.Find<ColorTrack>();
        person.Press(strip, .5);
        Assert.InRange(picker.Hue, 170, 190);
        person.Press(strip, .25);
        Assert.InRange(picker.Hue, 80, 95);
    }

    [AvaloniaFact]
    public void The_columns_of_a_grid_start_on_the_right()
    {
        var grid = new DataGrid { ItemsSource = new[] { "Ghent", "Lyon" }, Height = 200, Columns = { new DataGridColumn { Header = "City", ValueSelector = x => x }, new DataGridColumn { Header = "Letters", ValueSelector = x => ((string)x).Length, Width = 100 } } };
        using var person = Open(grid);
        double X(string text) => person.Center(person.All<TextBlock>().Last(x => x.Text == text)).X;
        Assert.True(X("City") > X("Letters"));
        Assert.True(X("Lyon") > X("4"));
        person.Press("Lyon");
        Assert.Equal("Lyon", grid.SelectedItem);
    }

    [AvaloniaFact]
    public void A_drawer_comes_from_the_right()
    {
        var drawer = new NavigationDrawer { Drawer = new Border { Width = 200, Child = new TextBlock { Text = "Menu" } }, Content = "x" };
        using var person = new Person(new Panel { FlowDirection = FlowDirection.RightToLeft, Children = { drawer } });
        drawer.IsOpen = true;
        Person.Wait(500);
        Assert.True(person.Center(person.All<TextBlock>().First(x => x.Text == "Menu")).X > 250);
        person.Press(new Point(30, 250));
        Person.Wait(500);
        Assert.False(drawer.IsOpen);
    }
}
