using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.VisualTree;
using Millwork.Controls;
using Xunit;
using Button = Millwork.Controls.Button;
using CheckBox = Millwork.Controls.CheckBox;

namespace Millwork.Tests.Usage;

/// <summary>Things that open over the page and sometimes refuse to go away.</summary>
public class OverlayTests
{
    [AvaloniaTheory, InlineData(true), InlineData(false)]
    public void A_popover_that_refused_to_close_closes_later(bool escape)
    {
        var asked = 0; var stay = new CheckBox { Content = "Stay" }; var popover = new Popover { Content = stay }; popover.CloseRequested += (_, e) => { asked++; e.Cancel = stay.IsChecked == true; };
        var button = new Button { Content = "Why", Flyout = popover }; using var person = new Person(new StackPanel { Children = { button } }, 900);
        void Leave() { if (escape) person.Key(PhysicalKey.Escape); else person.Press(new Point(700, 400)); Person.Wait(50); }
        person.Press(button); Person.Wait(100); stay.Focus(); stay.IsChecked = true;
        Leave(); Leave(); Assert.True(popover.IsOpen); Assert.Equal(2, asked);
        stay.IsChecked = false; Leave(); Assert.False(popover.IsOpen); Assert.Equal(3, asked);
    }

    [AvaloniaTheory, InlineData(HorizontalAlignment.Left, false), InlineData(HorizontalAlignment.Left, true), InlineData(HorizontalAlignment.Right, false), InlineData(HorizontalAlignment.Right, true)]
    public void A_dial_that_opens_under_the_pointer_shuts_when_it_leaves(HorizontalAlignment side, bool keyboard)
    {
        var opened = 0; var tea = new SpeedDialAction { Content = "A pot of tea", Icon = "T" }; var help = new SpeedDialAction { Content = "Help", Icon = "H" };
        var dial = new SpeedDial { Icon = "+", OpenOnHover = true, CloseOnAction = false, VerticalAlignment = VerticalAlignment.Bottom, HorizontalAlignment = side, Items = { tea, help } }; dial.PropertyChanged += (_, e) => { if (e.Property == SpeedDial.IsOpenProperty && dial.IsOpen) opened++; };
        using var person = new Person(new Panel { Children = { dial } }); Person.Wait(100);
        var button = person.Center(person.All<Avalonia.Controls.Button>().First()); person.Window.MouseMove(button); Person.Wait(250);
        Assert.True(dial.IsOpen); Assert.Equal(button.X, person.Center(person.All<Avalonia.Controls.Button>().First(b => b.Name == "PART_Trigger")).X, 1);

        // Slowly, across the gaps, to the action that is furthest away.
        var round = tea.GetVisualDescendants().OfType<Border>().First(b => b.Name == "PART_Round"); var to = person.Center(round);
        for (var i = 1; i <= 40; i++) { person.Window.MouseMove(button + (to - button) * i / 40); Person.Settle(); }
        Assert.Equal(1, opened); Assert.True(dial.IsOpen);

        if (keyboard) tea.Focus(NavigationMethod.Tab); else person.Press(to);
        person.Window.MouseMove(new Point(250, 50)); Person.Wait(50);
        Assert.Equal(keyboard, dial.IsOpen);
    }
}
