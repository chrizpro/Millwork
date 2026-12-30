using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.VisualTree;
using Millwork.Adaptive;
using Millwork.Controls;
using Xunit;
using Button = Millwork.Controls.Button;
using CheckBox = Millwork.Controls.CheckBox;
using RadioButton = Millwork.Controls.RadioButton;

namespace Millwork.Tests.Usage;

/// <summary>Somebody who never touches the mouse.</summary>
public class KeyboardTests
{
    private static readonly string[] Cities = ["Ghent", "Lyon", "Porto", "Turin"];

    private static StackPanel Page(params Control[] controls)
    {
        var panel = new StackPanel { Margin = new Thickness(20), Spacing = 10 };
        panel.Children.AddRange(controls);
        return panel;
    }

    [AvaloniaFact]
    public void Tab_goes_through_a_form_once_each_and_in_order()
    {
        Control[] fields =
        [
            new TextField { Label = "Name", IsClearable = true, Text = "Ada" },
            new TextField { Label = "Password", IsPassword = true, ShowRevealButton = false },
            new NumericField { Label = "Age" },
            new Dropdown { ItemsSource = Cities },
            new CheckBox { Content = "Agree" },
            new Switch { Content = "News" },
            new Rating(),
            new Millwork.Controls.Slider(),
            new TextArea { Label = "Notes" },
            new Button { Content = "Save" },
        ];
        using var person = new Person(Page(fields), height: 900);
        var visited = new List<Control>();
        for (var i = 0; i < 30 && visited.Count < fields.Length; i++)
        {
            person.Key(PhysicalKey.Tab);
            var at = person.Window.FocusManager?.GetFocusedElement() as Visual;
            var field = fields.FirstOrDefault(x => x == at || (at is not null && x.IsVisualAncestorOf(at)));
            Assert.NotNull(field);
            if (visited.LastOrDefault() != field) visited.Add(field);
        }

        Assert.Equal(fields, visited);
    }

    [AvaloniaFact]
    public void A_dropdown_opens_moves_chooses_and_gives_the_focus_back()
    {
        var dropdown = new Dropdown { ItemsSource = Cities, SelectedIndex = 0, Width = 200, Presentation = DropdownPresentation.Popup };
        using var person = new Person(Page(dropdown, new Button { Content = "Next" }));
        person.Key(PhysicalKey.Tab);
        person.Key(PhysicalKey.ArrowDown, RawInputModifiers.Alt);
        Person.Wait(100);
        Assert.True(dropdown.IsDropDownOpen);
        person.Key(PhysicalKey.ArrowDown);
        person.Key(PhysicalKey.ArrowDown);
        person.Key(PhysicalKey.Enter);
        Person.Wait(100);
        Assert.False(dropdown.IsDropDownOpen);
        Assert.Equal("Porto", dropdown.SelectedItem);
        Assert.True(dropdown.IsKeyboardFocusWithin);
        person.Key(PhysicalKey.Tab);
        Assert.True(person.Find<Button>(x => x.Content as string == "Next").IsKeyboardFocusWithin);
    }

    [AvaloniaFact]
    public void An_autocomplete_is_searched_and_chosen()
    {
        var box = new Autocomplete { ItemsSource = Cities, Width = 200, DebounceDelay = TimeSpan.Zero };
        using var person = new Person(Page(box));
        person.Key(PhysicalKey.Tab);
        person.Type("r");
        Person.Wait(60);
        person.Key(PhysicalKey.ArrowDown);
        person.Key(PhysicalKey.ArrowDown);
        person.Key(PhysicalKey.Enter);
        Person.Wait(60);
        Assert.Equal("Turin", box.SelectedItem);
        Assert.Equal("Turin", person.Find<TextBox>().Text);
    }

    [AvaloniaFact]
    public void Tabs_segments_and_radio_buttons_move_with_the_arrows()
    {
        var tabs = new Tabs { Items = { new Tab { Header = "One", Content = "1" }, new Tab { Header = "Two", Content = "2" } } };
        var segments = new SegmentedControl { ItemsSource = new[] { "Day", "Week" }, SelectedIndex = 0 };
        var fast = new RadioButton { Content = "Fast", IsChecked = true };
        var slow = new RadioButton { Content = "Slow" };
        using var person = new Person(Page(tabs, segments, new StackPanel { Children = { fast, slow } }));
        person.Key(PhysicalKey.Tab);
        person.Key(PhysicalKey.ArrowRight);
        Assert.Equal(1, tabs.SelectedIndex);
        segments.GetVisualDescendants().OfType<ListBoxItem>().First().Focus();
        person.Key(PhysicalKey.ArrowRight);
        Assert.Equal(1, segments.SelectedIndex);
        slow.Focus();
        person.Key(PhysicalKey.Space);
        Assert.Equal((false, true), (fast.IsChecked, slow.IsChecked));
    }

    [AvaloniaTheory]
    [InlineData("SegmentedControl")]
    [InlineData("BottomNavigation")]
    [InlineData("Tabs")]
    [InlineData("Steps")]
    public void The_arrows_home_and_end_move_along_a_row_of_choices(string name)
    {
        Avalonia.Controls.Primitives.SelectingItemsControl control = name switch
        {
            "SegmentedControl" => new SegmentedControl { ItemsSource = Cities, SelectedIndex = 0, Width = 400 },
            "BottomNavigation" => new BottomNavigation { Items = { new BottomNavigationItem { Label = "A" }, new BottomNavigationItem { Label = "B" }, new BottomNavigationItem { Label = "C" }, new BottomNavigationItem { Label = "D" } }, SelectedIndex = 0, Width = 400 },
            "Tabs" => new Tabs { Items = { new Tab { Header = "A" }, new Tab { Header = "B" }, new Tab { Header = "C" }, new Tab { Header = "D" } } },
            _ => new Steps { IsLinear = false, Items = { new StepItem { Header = "A" }, new StepItem { Header = "B" }, new StepItem { Header = "C" }, new StepItem { Header = "D" } } },
        };
        using var person = new Person(Page(control));
        person.Key(PhysicalKey.Tab);
        person.Key(PhysicalKey.ArrowRight);
        Assert.Equal(1, control.SelectedIndex);
        person.Key(PhysicalKey.ArrowRight);
        person.Key(PhysicalKey.ArrowLeft);
        Assert.Equal(1, control.SelectedIndex);
        person.Key(PhysicalKey.End);
        Assert.Equal(3, control.SelectedIndex);
        person.Key(PhysicalKey.Home);
        Assert.Equal(0, control.SelectedIndex);
        control.FlowDirection = Avalonia.Media.FlowDirection.RightToLeft;
        person.Key(PhysicalKey.ArrowLeft);
        Assert.Equal(1, control.SelectedIndex);
    }

    [AvaloniaFact]
    public void Several_segments_are_chosen_with_space()
    {
        var segments = new SegmentedControl { ItemsSource = Cities, SelectionMode = SelectionMode.Multiple | SelectionMode.Toggle, Width = 400 };
        using var person = new Person(Page(segments));
        person.Key(PhysicalKey.Tab);
        person.Key(PhysicalKey.Space);
        person.Key(PhysicalKey.ArrowRight);
        person.Key(PhysicalKey.ArrowRight);
        Assert.Equal(["Ghent"], segments.SelectedItems!.Cast<string>());
        person.Key(PhysicalKey.Space);
        Assert.Equal(["Ghent", "Porto"], segments.SelectedItems!.Cast<string>());
        person.Key(PhysicalKey.Space);
        Assert.Equal(["Ghent"], segments.SelectedItems!.Cast<string>());
    }

    [AvaloniaFact]
    public void Focus_stays_in_a_dialog_and_returns_to_what_opened_it()
    {
        var dialog = new Dialog { Title = "Delete?", Content = new TextField { Label = "Type the name" }, ShowCloseButton = false };
        var open = new Button { Content = "Delete…" };
        open.Click += (_, _) => dialog.Open();
        dialog.Footer = new Button { Content = "Keep", Command = dialog.CloseCommand };
        using var person = new Person(new Panel { Children = { Page(open, new Button { Content = "Other" }), dialog } });
        person.Key(PhysicalKey.Tab);
        person.Key(PhysicalKey.Enter);
        Person.Wait(400);
        for (var i = 0; i < 6; i++)
        {
            Assert.True(dialog.IsKeyboardFocusWithin, $"Focus left the dialog after {i} tabs.");
            person.Key(PhysicalKey.Tab);
        }

        person.Key(PhysicalKey.Escape);
        Person.Wait(400);
        Assert.False(dialog.IsOpen);
        Assert.True(open.IsKeyboardFocusWithin);
    }

    [AvaloniaFact]
    public void A_list_is_moved_through_and_chosen_from()
    {
        var list = new List { ItemsSource = Cities, Width = 300 };
        using var person = new Person(Page(list));
        person.Key(PhysicalKey.Tab);
        person.Key(PhysicalKey.ArrowDown);
        person.Key(PhysicalKey.ArrowDown);
        Assert.NotNull(list.SelectedItem);
        person.Key(PhysicalKey.End);
        Assert.Equal("Turin", list.SelectedItem);
        person.Key(PhysicalKey.Home);
        Assert.Equal("Ghent", list.SelectedItem);
    }
}
