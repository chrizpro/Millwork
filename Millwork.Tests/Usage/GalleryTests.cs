using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using Millwork.Controls;
using Button = Millwork.Controls.Button;
using Xunit;

namespace Millwork.Tests.Usage;

/// <summary>What the seven small apps of the showcase ran into.</summary>
public class GalleryTests
{
    /// <summary>A quantity box is narrow, and its number has to fit between the step buttons.</summary>
    [AvaloniaTheory]
    [InlineData(112, ControlSize.Small)]
    [InlineData(130, ControlSize.Large)]
    public void A_narrow_stepper_has_room_for_its_number(double width, ControlSize size)
    {
        var field = new NumericField { Width = width, Size = size, Minimum = 1, Maximum = 99, ShowStepButtons = true, Value = 20 };
        var window = new Window { Width = 400, Height = 200, Content = field }; window.Show(); window.UpdateLayout();
        var room = field.GetVisualDescendants().OfType<ScrollViewer>().First().Bounds.Width;
        var number = field.GetVisualDescendants().OfType<TextPresenter>().First().TextLayout.WidthIncludingTrailingWhitespace;
        Assert.True(room >= number, $"{room} pixels for a number of {number}");
        window.Close();
    }

    /// <summary>A row of a poll is a button whose content is as wide as the button.</summary>
    [AvaloniaFact]
    public void The_content_of_a_button_can_stretch()
    {
        var content = new Border { Height = 20 };
        var button = new Button { IsFullWidth = true, HorizontalContentAlignment = HorizontalAlignment.Stretch, Padding = default, BorderThickness = default, Icon = "x", IconPlacement = IconPlacement.Right, Content = content };
        var window = new Window { Width = 400, Height = 200, Content = button }; window.Show(); window.UpdateLayout();
        Assert.InRange(content.Bounds.Width, 350, 392);
        window.Close();
    }

    /// <summary>A mute key is a small square chip with one letter in the middle.</summary>
    [AvaloniaFact]
    public void The_label_of_a_chip_can_be_in_the_middle()
    {
        var chip = new Chip { Width = 120, Content = "M", HorizontalContentAlignment = HorizontalAlignment.Center };
        var window = new Window { Width = 400, Height = 200, Content = chip }; window.Show(); window.UpdateLayout();
        var label = chip.GetVisualDescendants().OfType<TextBlock>().First(t => t.Text == "M");
        Assert.InRange(label.TranslatePoint(new Point(label.Bounds.Width / 2, 0), chip)!.Value.X, 58, 62);
        window.Close();
    }

    /// <summary>The meters of a drum machine move thirty times a second. Only the segments that change are made again.</summary>
    [AvaloniaFact]
    public void A_meter_keeps_the_segments_that_do_not_change()
    {
        var meter = new Progress { Variant = ProgressVariant.Segmented, SegmentCount = 8, Value = 50, IsAnimationEnabled = false, Width = 200 };
        var window = new Window { Width = 400, Height = 200, Content = meter }; window.Show(); window.UpdateLayout();
        var items = meter.GetVisualDescendants().OfType<ItemsControl>().Single(); Assert.Equal([true, true, true, true, false, false, false, false], meter.Segments.Select(s => s.IsFilled));
        var before = Enumerable.Range(0, 8).Select(items.ContainerFromIndex).ToList();
        meter.Value = 52; window.UpdateLayout(); Assert.Equal(before, Enumerable.Range(0, 8).Select(items.ContainerFromIndex));
        meter.Value = 63; window.UpdateLayout();
        Assert.Equal([0, 1, 2, 3, 5, 6, 7], Enumerable.Range(0, 8).Where(i => items.ContainerFromIndex(i) == before[i]));
        Assert.Equal(5, meter.Segments.Count(s => s.IsFilled));
        meter.SegmentCount = 4; window.UpdateLayout(); Assert.Equal(4, items.GetRealizedContainers().Count());
        window.Close();
    }

    [AvaloniaFact]
    public void A_label_that_is_too_long_ends_in_an_ellipsis()
    {
        var button = new Button { Width = 120, Icon = "x", Content = "Go to checkout with everything" };
        var window = new Window { Width = 400, Height = 200, Content = button }; window.Show(); window.UpdateLayout();
        var label = button.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Text == "Go to checkout with everything");
        Assert.True(label.TextLayout.TextLines[0].HasCollapsed);
        Assert.True(label.TranslatePoint(new Point(label.Bounds.Width, 0), button)!.Value.X <= 120);
        window.Close();
    }

    /// <summary>The words are shown when the app gives them. Avalonia's own "On" and "Off" are not.</summary>
    [AvaloniaFact]
    public void A_switch_says_which_way_it_is()
    {
        var plain = new Switch(); var worded = new Switch { OnContent = "Far side", OffContent = "Near side" };
        var window = new Window { Width = 400, Height = 200, Content = new StackPanel { Children = { plain, worded } } }; window.Show(); window.UpdateLayout();
        string[] Words(Switch of) => [.. of.GetVisualDescendants().OfType<TextBlock>().Where(t => t.IsEffectivelyVisible).Select(t => t.Text!)];
        Assert.Empty(Words(plain)); Assert.Equal(["Near side"], Words(worded));
        worded.IsChecked = true; window.UpdateLayout();
        Assert.Equal(["Far side"], Words(worded));
        window.Close();
    }

    /// <summary>The hint of an empty text area starts where the text will start.</summary>
    [AvaloniaFact]
    public void The_hint_of_a_text_area_is_at_the_top_and_wraps()
    {
        var area = new TextArea { Width = 160, Height = 160, Watermark = "Say something to whoever is listening tonight" };
        var window = new Window { Width = 400, Height = 300, Content = area }; window.Show(); window.UpdateLayout();
        var hint = area.GetVisualDescendants().OfType<TextBlock>().First(t => t.Text == area.Watermark && t.IsEffectivelyVisible);
        Assert.InRange(hint.TranslatePoint(default, area)!.Value.Y, 0, 24);
        Assert.True(hint.TextLayout.TextLines.Count > 1);
        Assert.Equal(160, area.GetVisualDescendants().OfType<Border>().First(b => b.Name == "PART_Field").Bounds.Height);
        window.Close();
    }

    /// <summary>A yellow button stays yellow under the pointer, and a themed one takes the hover color of the theme.</summary>
    [AvaloniaFact]
    public void A_button_keeps_the_background_it_was_given()
    {
        var yellow = new Button { Content = "Rest a while", Background = Brushes.Gold }; var plain = new Button { Content = "Walk on" };
        var window = new Window { Width = 400, Height = 200, Content = new StackPanel { Children = { yellow, plain } } }; window.Show(); window.UpdateLayout();
        IBrush? Fill(Button of) => of.GetVisualDescendants().OfType<Border>().First(b => b.Name == "PART_Root").Background;
        void Over(Button button) { window.MouseMove(button.TranslatePoint(new Point(8, 8), window)!.Value); window.UpdateLayout(); Assert.True(button.IsPointerOver); }
        foreach (var root in new[] { yellow, plain }.Select(b => b.GetVisualDescendants().OfType<Border>().First(x => x.Name == "PART_Root"))) root.Transitions = null;
        Over(yellow); Assert.Equal(Colors.Gold, ((ISolidColorBrush)Fill(yellow)!).Color);
        var before = ((ISolidColorBrush)Fill(plain)!).Color; Over(plain); Assert.NotEqual(before, ((ISolidColorBrush)Fill(plain)!).Color);
        window.Close();
    }

    /// <summary>The words on the track follow the amount that is typed above it.</summary>
    [AvaloniaFact]
    public void A_slide_says_its_new_words()
    {
        var slide = new SlideToConfirm { Width = 300, Content = "Type an amount" };
        var window = new Window { Width = 400, Height = 200, Content = slide }; window.Show(); window.UpdateLayout();
        slide.Content = "Slide to send £2.50"; window.UpdateLayout();
        Assert.Contains(slide.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "Slide to send £2.50");
        window.Close();
    }

    /// <summary>A chart asks for 180 pixels, unless it is told to be smaller.</summary>
    [AvaloniaFact]
    public void A_chart_can_be_low()
    {
        var low = new AreaChart { Height = 62, Values = [1, 3, 2] }; var free = new AreaChart { Values = [1, 3, 2] };
        var window = new Window { Width = 400, Height = 600, Content = new StackPanel { Children = { low, free } } }; window.Show(); window.UpdateLayout();
        Assert.Equal(62, low.Bounds.Height); Assert.Equal(180, free.Bounds.Height); Assert.Equal(400, free.Bounds.Width);
        window.Close();
    }

    /// <summary>The lowest of a row of bars is still a bar.</summary>
    [AvaloniaFact]
    public void Bars_start_at_zero()
    {
        var bars = new Sparkline { Kind = SparklineKind.Bar, Values = [10, 20], Width = 100, Height = 40, Stroke = Brushes.Red };
        var window = new Window { Width = 100, Height = 40, Background = Brushes.White, Content = bars }; window.Show();
        using var picture = window.CaptureRenderedFrame()!;
        using var pixels = picture.Lock();
        int Reds(int x) { var n = 0; for (var y = 0; y < 40; y++) if (Marshal.ReadByte(pixels.Address, y * pixels.RowBytes + x * 4 + 1) < 80) n++; return n; }
        var low = Reds(27); var high = Reds(72);
        Assert.InRange(low, high / 2 - 2, high / 2 + 2);
        window.Close();
    }
}
