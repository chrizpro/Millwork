using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Millwork.Adaptive;
using Millwork.Controls;
using Xunit;
using Button = Millwork.Controls.Button;
using CheckBox = Millwork.Controls.CheckBox;
using RadioButton = Millwork.Controls.RadioButton;
using SplitButton = Millwork.Controls.SplitButton;

namespace Millwork.Tests.Usage;

/// <summary>A finger needs at least 44 pixels, and never makes a control smaller than the application asked for.</summary>
public class TouchTargetTests
{
    private static Window Show(Control content, InputMode? mode, double width = 390)
    {
        var window = new Window { Width = width, Height = 700, Content = content }; if (mode is { } m) MillworkAdaptive.SetInputMode(window, m);
        window.Show(); Settle(window); return window;
    }
    private static void Settle(Window window) { for (var i = 0; i < 2; i++) { Dispatcher.UIThread.RunJobs(); window.UpdateLayout(); } }

    private static readonly Func<Control>[] Controls =
    [
        () => new Button { Content = "A" }, () => new Button { Content = "A", Size = Millwork.Controls.ControlSize.Small }, () => new TextField(), () => new TextField { Text = "A", IsClearable = true },
        () => new TextField { RevealPassword = false, PasswordChar = '•' }, () => new SearchBar(), () => new NumericField { ShowStepButtons = true }, () => new Switch(), () => new CheckBox { Content = "A" }, () => new RadioButton { Content = "A" },
        () => new Rating(), () => new Chip { Content = "A" }, () => new SplitButton { Content = "A" }, () => new Dropdown(), () => new PageIndicator { Count = 3 }
    ];

    [AvaloniaFact]
    public void A_control_is_44_high_for_a_finger_and_goes_back() => Assert.All(Controls, make =>
    {
        var control = make(); control.VerticalAlignment = VerticalAlignment.Top; var window = Show(control, InputMode.Pointer); var before = control.Bounds.Height;
        MillworkAdaptive.SetInputMode(window, InputMode.Touch); Settle(window); Assert.InRange(control.Bounds.Height, 44, 48);
        MillworkAdaptive.SetInputMode(window, InputMode.Pointer); Settle(window); Assert.Equal(before, control.Bounds.Height); window.Close();
    });

    [AvaloniaFact]
    public void A_size_the_app_styled_is_kept_when_it_is_larger()
    {
        var button = new Button { Content = "Buy", VerticalAlignment = VerticalAlignment.Top }; var small = new Button { Classes = { "tiny" }, VerticalAlignment = VerticalAlignment.Top, Size = Millwork.Controls.ControlSize.Small };
        var panel = new StackPanel { Children = { button, small } };
        panel.Styles.Add(new Style(s => s.OfType<Button>().Not(x => x.Class("tiny"))) { Setters = { new Setter(Layoutable.MinHeightProperty, 56d) } });
        panel.Styles.Add(new Style(s => s.OfType<Button>().Class("tiny")) { Setters = { new Setter(MillworkAdaptive.TouchMinHeightProperty, 0d) } });
        var window = Show(panel, InputMode.Touch); Assert.Equal(56, button.Bounds.Height); Assert.Equal(30, small.Bounds.Height); window.Close();
    }

    [AvaloniaFact]
    public void Every_control_says_that_a_finger_is_used()
    {
        var box = new TextBox(); var later = new Avalonia.Controls.Button(); var panel = new StackPanel { Children = { box } }; var window = Show(panel, InputMode.Touch);
        panel.Children.Add(later); Settle(window); Assert.Contains(":touch", box.Classes); Assert.Contains(":touch", later.Classes);
        MillworkAdaptive.SetInputMode(window, InputMode.Pointer); Assert.DoesNotContain(":touch", box.Classes); Assert.DoesNotContain(":touch", later.Classes); window.Close();
    }

    [AvaloniaFact]
    public void Steps_go_under_each_other_without_room()
    {
        var steps = new Steps { IsLinear = false }; for (var i = 0; i < 4; i++) steps.Items.Add(new StepItem { Header = "Step " + i, Content = "Body " + i });
        var window = Show(steps, null, 800); steps.SelectedIndex = 2; Assert.Equal(2, steps.SelectedIndex); Settle(window); var items = steps.GetRealizedContainers().ToList();
        Assert.Single(items.Select(i => i.Bounds.Y).Distinct());
        window.Width = 390; Settle(window); items = steps.GetRealizedContainers().ToList();
        Assert.Equal(4, items.Select(i => i.Bounds.Y).Distinct().Count()); Assert.All(items, i => Assert.Contains(":vertical", i.Classes)); Assert.Equal(2, steps.SelectedIndex); Assert.False(steps.IsVertical);
        steps.MinStepWidth = 0; Settle(window); Assert.Single(steps.GetRealizedContainers().Select(i => i.Bounds.Y).Distinct());
        steps.MinStepWidth = 110; window.Width = 800; Settle(window); Assert.Single(steps.GetRealizedContainers().Select(i => i.Bounds.Y).Distinct()); Assert.Equal(2, steps.SelectedIndex); window.Close();
    }

    [AvaloniaFact]
    public void A_timeline_goes_down_the_page_without_room()
    {
        var line = new Timeline { Mode = TimelineMode.Stepper, Orientation = Orientation.Horizontal, CurrentIndex = 1 }; for (var i = 0; i < 6; i++) line.Items.Add(new TimelineItem { Header = "Step " + i });
        var window = Show(line, null, 800); Assert.Single(line.GetRealizedContainers().Select(i => i.Bounds.Y).Distinct());
        window.Width = 390; Settle(window); Assert.Equal(6, line.GetRealizedContainers().Select(i => i.Bounds.Y).Distinct().Count());
        window.Width = 800; Settle(window); Assert.Single(line.GetRealizedContainers().Select(i => i.Bounds.Y).Distinct()); window.Close();
    }

    [AvaloniaFact]
    public void A_pick_list_puts_its_lists_under_each_other_without_room()
    {
        var pick = new PickList { SourceItems = new System.Collections.ObjectModel.ObservableCollection<string> { "A", "B" }, TargetItems = new System.Collections.ObjectModel.ObservableCollection<string> { "C" } }; var window = Show(pick, null, 800);
        (Rect, Rect) Lists() { var l = pick.GetVisualDescendants().OfType<ListBox>().ToList(); return (l.First(x => x.Name == "PART_Source").Bounds, l.First(x => x.Name == "PART_Target").Bounds); }
        var (a, b) = Lists(); Assert.True(b.X > a.Right); window.Width = 390; Settle(window); (a, b) = Lists(); Assert.True(b.Y > a.Bottom); Assert.True(a.Width > 350 && b.Width > 350);
        window.Width = 800; Settle(window); (a, b) = Lists(); Assert.True(b.X > a.Right); window.Close();
    }
}
