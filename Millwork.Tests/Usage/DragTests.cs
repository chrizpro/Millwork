using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using Millwork.Controls;
using Xunit;
using Slider = Millwork.Controls.Slider;
using Carousel = Millwork.Controls.Carousel;

namespace Millwork.Tests.Usage;

/// <summary>Things that are dragged sideways, inside pages that are swiped sideways. Found by the Mislaid sample.</summary>
public class DragTests
{
    private static Tabs TwoPages(Control first) => new() { Items = { new Tab { Header = "One", Content = first }, new Tab { Header = "Two", Content = new TextBlock { Text = "Second" } } } };

    public static TheoryData<string> Draggable => ["row", "compare", "chart", "slider", "range", "text", "selectable", "spectrum", "dial", "confirm", "splitter", "carousel", "scroller"];

    private static Control Make(string kind) => kind switch
    {
        "row" => new SwipeActionRow { TrailingActions = "Delete", LeadingActions = "Keep", Content = new ListItem { Content = "A row" } },
        "compare" => new Compare { Height = 150, First = "a", Second = "b" },
        "chart" => new LineChart { Height = 200, Values = [1, 4, 2, 6, 3, 7], EnableZoom = true, EnableBrushSelection = true },
        "slider" => new Slider { Maximum = 100, Value = 50 },
        "range" => new Slider { Maximum = 100, IsRange = true, Value = 50, UpperValue = 80 },
        "text" => new TextField { Text = "Some words that somebody wants to select with the mouse" },
        "selectable" => new SelectableTextBlock { Text = "Some words that somebody wants to select with the mouse" },
        "spectrum" => new ColorSpectrum(),
        "dial" => new Dial { Maximum = 100, Value = 50 },
        "confirm" => new SlideToConfirm { Content = "Slide" },
        "splitter" => new Splitter { Height = 200, First = "a", Second = "b" },
        "carousel" => new Carousel { Height = 200, Items = { new Border { Background = Brushes.Red }, new Border { Background = Brushes.Blue }, new Border { Background = Brushes.Green } } },
        _ => new ScrollViewer { HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto, Height = 200, Content = new Border { Width = 2000, Height = 100, Background = Brushes.Red } },
    };

    [AvaloniaTheory]
    [MemberData(nameof(Draggable))]
    public void Dragging_something_inside_a_tab_does_not_leave_the_tab(string kind)
    {
        foreach (var finger in new[] { false, true })
        {
            if (kind == "scroller" && !finger) continue;
            var inside = Make(kind); inside.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top; if (inside is LineChart zoomed) zoomed.SetView(.2, .6);
            var tabs = TwoPages(inside); using var person = new Person(tabs, 600, finger: finger);
            // A finger that comes back to the same place within half a second is a double tap, which folds the splitter.
            if (kind == "splitter" && finger) Person.Wait(550);
            var held = kind == "chart" ? KeyModifiers.Control : KeyModifiers.None; if (kind == "chart" && finger) continue;
            var from = kind == "confirm" ? person.Center(person.Find<Border>(b => b.Name == "PART_Thumb")) : kind == "splitter" ? person.Center(person.Find<Border>(b => b.Name == "PART_Handle")) : person.Center(inside);
            person.Drag(from, from - new Point(200, 0), held: held); Person.Wait(30);
            Assert.True(tabs.SelectedIndex == 0, $"{kind}, {(finger ? "finger" : "mouse")}");
            if (inside is Carousel pages) Assert.True(pages.SelectedIndex == 1, $"{pages.SelectedIndex} with {(finger ? "finger" : "mouse")}");
            if (inside is SwipeActionRow row) Assert.Equal(SwipeRevealSide.Trailing, row.RevealSide);
            if (inside is Compare compare) Assert.True(compare.Position < .3);
        }
    }

    [AvaloniaFact]
    public void A_stretch_of_a_chart_is_picked_by_dragging_straight_along_it()
    {
        var regions = new List<ChartRegionEventArgs>(); var chart = new LineChart { Height = 300, Width = 400, Values = [1, 4, 2, 6], Minimum = 0, Maximum = 10, EnableBrushSelection = true, PlotPadding = default }; chart.RegionSelected += (_, e) => regions.Add(e);
        using var person = new Person(chart, 400, 300); person.Drag(new(100, 150), new(300, 150), held: KeyModifiers.Shift); person.Drag(new(100, 75), new(101, 150), held: KeyModifiers.Shift); person.Drag(new(100, 75), new(200, 150), held: KeyModifiers.Shift); person.Drag(new(100, 75), new(101, 76), held: KeyModifiers.Shift);
        Assert.Equal(["0.25-0.75 0-10", "0-1 5-7.5", "0.25-0.5 5-7.5"], regions.Select(r => FormattableString.Invariant($"{r.StartFraction:0.##}-{r.EndFraction:0.##} {r.Minimum:0.##}-{r.Maximum:0.##}")));
    }

    [AvaloniaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void Escape_leaves_the_color_picker_with_the_color_as_it_was(bool confirm)
    {
        var field = new ColorField { Label = "Ribbon", Color = Colors.Red, RequireConfirmation = confirm, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top }; var left = 0; field.Canceled += (_, _) => left++;
        using var person = new Person(field, 900, 700); person.Press(person.Find<Avalonia.Controls.Button>()); Assert.True(field.IsOpen);
        var square = person.Find<ColorSpectrum>(); var at = person.Center(square); person.Drag(at, at + new Point(30, 30)); Assert.NotEqual(Colors.Red, field.DraftColor); Assert.Equal(confirm, field.Color == Colors.Red);
        person.Key(PhysicalKey.Escape); Assert.False(field.IsOpen); Assert.Equal(Colors.Red, field.Color); Assert.Equal(1, left); Assert.True(person.Find<Avalonia.Controls.Button>().IsFocused);
    }

    [AvaloniaFact]
    public void A_refused_color_leaves_the_last_good_one()
    {
        var yellow = Color.Parse("#FFE000"); var picker = new ColorPicker { Color = Colors.Navy, CanSelectColor = color => color != yellow }; using var person = new Person(picker);
        var hex = person.Find<TextBox>(); hex.Focus(); hex.SelectAll(); person.Type("#FFE000"); Assert.Equal(Colors.Navy, picker.Color); person.Key(PhysicalKey.Enter); Assert.Equal(Colors.Navy, picker.Color); Assert.Equal("#000080", hex.Text);
        hex.SelectAll(); person.Type("#FFE001"); Assert.Equal(Color.Parse("#FFE001"), picker.Color);
    }

    [AvaloniaFact]
    public void A_list_that_can_be_pulled_lets_go_when_a_row_in_it_was_swiped()
    {
        var row = new SwipeActionRow { TrailingActions = "Delete", Content = new ListItem { Content = "A row" } }; var pull = new PullToRefresh { Content = new StackPanel { Children = { row } } };
        using var person = new Person(pull); person.Drag(new(300, 20), new(200, 20)); Assert.Equal(SwipeRevealSide.Trailing, row.RevealSide);
        person.Window.MouseMove(new(300, 200)); person.Window.MouseMove(new(300, 300)); Person.Settle(); Assert.Equal(0, pull.PullProgress); Assert.DoesNotContain(":pulling", pull.Classes);
        person.Drag(new(300, 100), new(300, 300)); Assert.True(pull.IsRefreshing);
    }

    [AvaloniaFact]
    public void A_carousel_in_a_page_is_swiped_with_a_finger_and_lets_the_page_scroll()
    {
        var pages = new Carousel { Height = 200, Items = { new Border { Background = Brushes.Red }, new Border { Background = Brushes.Blue } } };
        var page = new ScrollViewer { Content = new StackPanel { Children = { pages, new Border { Height = 2000, Background = Brushes.Green } } } }; using var person = new Person(page, finger: true);
        person.Drag(new(300, 150), new(290, 30)); Assert.True(page.Offset.Y > 60, $"{page.Offset}"); page.Offset = default; Person.Settle(); Assert.Equal(0, pages.SelectedIndex);
        person.Drag(new(300, 100), new(150, 105)); Assert.Equal(1, pages.SelectedIndex); person.Drag(new(150, 100), new(300, 105)); Assert.Equal(0, pages.SelectedIndex);
    }

    [AvaloniaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void Dragging_anything_else_goes_to_the_next_tab_unless_that_is_turned_off(bool allowed)
    {
        var button = new Millwork.Controls.Button { Content = "Press", Width = 300, Height = 100 }; var tabs = TwoPages(button); tabs.EnableSwipe = allowed;
        using var person = new Person(tabs, 600, finger: true); var from = person.Center(button);
        person.Drag(from, from - new Point(100, 0)); Assert.Equal(allowed ? 1 : 0, tabs.SelectedIndex);
        var pages = new Carousel { EnableSwipe = allowed, Items = { new Border { Background = Brushes.Red }, new Border { Background = Brushes.Blue } } }; using var other = new Person(pages, 600);
        other.Drag(new Point(400, 200), new Point(200, 200)); Assert.Equal(allowed ? 1 : 0, pages.SelectedIndex);
    }

    [AvaloniaFact]
    public void A_slider_that_snaps_to_halves_reaches_every_half_from_the_keyboard()
    {
        var slider = new Slider { Maximum = 12, Value = 3, TickFrequency = .5, IsSnapToTickEnabled = true }; using var person = new Person(slider); slider.Focus();
        person.Key(PhysicalKey.ArrowRight); Assert.Equal(3.5, slider.Value); person.Key(PhysicalKey.ArrowDown); person.Key(PhysicalKey.ArrowLeft); Assert.Equal(2.5, slider.Value);
        Assert.True(slider.Increase()); Assert.Equal(3, slider.Value); Assert.True(slider.Decrease()); Assert.Equal(2.5, slider.Value);
        slider.FlowDirection = FlowDirection.RightToLeft; person.Key(PhysicalKey.ArrowLeft); Assert.Equal(3, slider.Value);
        slider.FlowDirection = FlowDirection.LeftToRight; slider.IsDirectionReversed = true; person.Key(PhysicalKey.ArrowRight); Assert.Equal(2.5, slider.Value);
        slider.IsDirectionReversed = false; slider.SmallChange = 2; person.Key(PhysicalKey.ArrowRight); Assert.Equal(4.5, slider.Value);
        slider.IsReadOnly = true; person.Key(PhysicalKey.ArrowRight); Assert.Equal(4.5, slider.Value);
    }

    [AvaloniaFact]
    public void A_dial_says_that_a_key_turned_it()
    {
        var dial = new Dial { Maximum = 10 }; var sources = new List<InputChangeSource>(); dial.ValueCommitted += (_, e) => sources.Add(e.Source); using var person = new Person(dial); dial.Focus();
        person.Key(PhysicalKey.ArrowUp); dial.Increase(); Assert.Equal([InputChangeSource.Keyboard, InputChangeSource.Programmatic], sources);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_chip_with_too_many_words_keeps_its_icon_and_its_cross(bool rectangle)
    {
        var chip = new Chip { Content = "Belongs to somebody with a very long name indeed", Icon = "!", IsRemovable = true }; if (rectangle) chip.CornerRadius = default;
        var removed = 0; chip.Removed += (_, _) => removed++; using var person = new Person(new Border { Width = 160, Child = chip }); 
        var cross = person.Find<Avalonia.Controls.Button>(b => b.Name == "PART_RemoveButton"); var end = cross.TranslatePoint(new(cross.Bounds.Width, 0), chip)!.Value.X;
        Assert.InRange(end, 100, chip.Bounds.Width); Assert.InRange(chip.Bounds.Width, 140, 160); person.Press(cross); Assert.Equal(1, removed);
        var words = person.Find<TextBlock>(t => t.Text?.StartsWith("Belongs") == true); Assert.True(words.TranslatePoint(new(words.Bounds.Width, 0), chip)!.Value.X <= end - 20);
    }

    [AvaloniaFact]
    public void The_last_outlined_segment_keeps_its_border()
    {
        var control = new SegmentedControl { Variant = SegmentedControlVariant.Outlined, Width = 496, Items = { new SegmentedControlItem { Content = "Small" }, new SegmentedControlItem { Content = "Medium" }, new SegmentedControlItem { Content = "Large" } } };
        using var person = new Person(control); var last = person.All<SegmentedControlItem>().Last(); var end = last.TranslatePoint(new(last.Bounds.Width, 0), control)!.Value.X;
        Assert.True(end <= control.Bounds.Width || !control.ClipToBounds, $"{end} of {control.Bounds.Width}");
    }

    [AvaloniaFact]
    public void The_whole_of_a_bubble_can_be_pressed_and_has_the_name_it_was_given()
    {
        string[] names = ["Hall", "Platform 9"]; var heard = new List<string?>();
        var map = new BubbleMap { Height = 300, Width = 400, MinimumX = 0, MaximumX = 10, Minimum = 0, Maximum = 10, MinimumBubbleSize = 20, MaximumBubbleSize = 100, Points = [new(3, 5, 100), new(8, 5, 10)], DataItemsProvider = () => names.Select((name, i) => new ChartDataItem("places", i, name, i)).ToArray() };
        map.ItemActivated += (_, e) => heard.Add(e.Item?.Label); using var person = new Person(map);
        var hall = map.TranslatePoint(map.GetAccessibleData()[0].Position, person.Window)!.Value; person.Press(hall + new Point(40, 0)); person.Press(hall + new Point(60, 0));
        person.Press(map.TranslatePoint(map.GetAccessibleData()[1].Position, person.Window)!.Value); Assert.Equal(names, heard);
    }
}
