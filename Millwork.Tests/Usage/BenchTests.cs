using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.VisualTree;
using Millwork.Controls;
using Xunit;
using Calendar = Millwork.Controls.Calendar;

namespace Millwork.Tests.Usage;

/// <summary>What the tag bench of the Mislaid sample ran into.</summary>
public class BenchTests
{
    private const string Long = "Red and white, cut to the length of an arm, and never long enough for anything that wriggles when it is tied.";

    /// <summary>Plain text is the first thing anyone puts in a control. It should not run off the edge.</summary>
    [AvaloniaTheory]
    [InlineData("AccordionItem")]
    [InlineData("Card")]
    [InlineData("Alert")]
    [InlineData("TimelineItem")]
    [InlineData("Dialog")]
    [InlineData("Sheet")]
    [InlineData("AlertDialog")]
    [InlineData("CheckBox")]
    [InlineData("RadioButton")]
    [InlineData("Switch")]
    [InlineData("ListItem")]
    [InlineData("Tab")]
    public void Plain_text_wraps(string kind)
    {
        Control Make() => kind switch
        {
            "AccordionItem" => new AccordionItem { Header = "Twine", Content = Long, IsExpanded = true },
            "Card" => new Card { Title = "Twine", Content = Long },
            "Alert" => new Alert { Title = "Twine", Content = Long, IsOpen = true },
            "TimelineItem" => new Timeline { Items = { new TimelineItem { Header = "Twine", Content = Long } } },
            "Dialog" => new Dialog { Title = "Twine", Content = Long, IsOpen = true },
            "CheckBox" => new Millwork.Controls.CheckBox { Content = Long },
            "RadioButton" => new Millwork.Controls.RadioButton { Content = Long },
            "Switch" => new Switch { Content = Long },
            "ListItem" => new List { Items = { new ListItem { Content = Long } } },
            "Tab" => new Tabs { Items = { new Tab { Header = "Twine", Content = Long } } },
            "AlertDialog" => new AlertDialog { Title = "Twine", Content = Long, IsOpen = true },
            _ => new Sheet { Title = "Twine", Content = Long, IsOpen = true },
        };
        using var person = new Person(new Panel { Children = { Make() } }, 320, 500);
        Person.Wait(50);
        var text = person.Window.GetVisualDescendants().OfType<TextBlock>().Single(block => block.Text == Long);
        Assert.True(text.TextLayout.TextLines.Count > 1, $"{kind} keeps its text on one line.");
    }

    [AvaloniaFact]
    public void The_parts_of_the_color_picker_take_up_room_of_their_own()
    {
        var hue = new ColorTrack { Maximum = 360 }; var square = new ColorSpectrum();
        using var person = new Person(new StackPanel { Width = 200, Children = { hue, square } });
        Assert.Equal((200, 22), (hue.Bounds.Width, hue.Bounds.Height));
        Assert.Equal((200, 160), (square.Bounds.Width, square.Bounds.Height));
    }

    [AvaloniaTheory]
    [InlineData(ProgressVariant.Linear)]
    [InlineData(ProgressVariant.Segmented)]
    public void Stroke_thickness_is_the_height_of_a_bar(ProgressVariant variant)
    {
        var bar = new Progress { Variant = variant, Value = 40, StrokeThickness = 18 };
        using var person = new Person(new StackPanel { Width = 200, Children = { bar } });
        double Height() => bar.GetVisualDescendants().OfType<Control>().Single(part => part.IsVisible && part.Name is "PART_Track" or "PART_Segments" && part.IsEffectivelyVisible).Bounds.Height;
        Assert.Equal(18, Height());
        bar.StrokeThickness = double.NaN; bar.MinHeight = 7; Person.Settle();
        Assert.Equal(7, Height());
    }

    [AvaloniaFact]
    public void The_remove_button_of_a_chip_has_the_color_of_its_text()
    {
        var chip = new Chip { Content = "Fragile", Variant = ChipVariant.Solid, IsRemovable = true };
        using var person = new Person(chip);
        var remove = chip.GetVisualDescendants().OfType<Avalonia.Controls.Button>().Single(button => button.Name == "PART_RemoveButton");
        Assert.Equal((chip.Foreground as ISolidColorBrush)!.Color, (remove.Foreground as ISolidColorBrush)!.Color);
    }

    [AvaloniaFact]
    public void Outlined_segments_reach_both_edges()
    {
        var choice = new SegmentedControl { Variant = SegmentedControlVariant.Outlined, Items = { new SegmentedControlItem { Content = "A" }, new SegmentedControlItem { Content = "B" } } };
        using var person = new Person(new StackPanel { Width = 300, Children = { choice } });
        var items = choice.GetVisualDescendants().OfType<SegmentedControlItem>().ToArray();
        Assert.Equal(0, items[0].TranslatePoint(default, choice)!.Value.X);
        Assert.Equal(300, items[1].TranslatePoint(new Point(items[1].Bounds.Width, 0), choice)!.Value.X);
        Assert.Equal(4, items[1].Bounds.X - items[0].Bounds.Right);
    }
}
