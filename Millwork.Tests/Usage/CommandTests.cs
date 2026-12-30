using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Millwork.Controls;
using Xunit;
using Button = Millwork.Controls.Button;

namespace Millwork.Tests.Usage;

/// <summary>A command that counts how often it ran, and can be turned off while a page is open.</summary>
internal sealed class Counter : ICommand
{
    private bool _allowed = true;

    public List<object?> Runs { get; } = [];

    public bool Allowed
    {
        get => _allowed;
        set { _allowed = value; CanExecuteChanged?.Invoke(this, EventArgs.Empty); }
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => _allowed;

    public void Execute(object? parameter) => Runs.Add(parameter);
}

/// <summary>Everything that runs a command: once per press, with its parameter, and never while it may not.</summary>
public class CommandTests
{
    private static readonly StreamGeometry Dot = StreamGeometry.Parse("M0,0 L10,0 10,10 0,10 Z");

    private static Dictionary<string, Func<ICommand, Control>> Controls => new()
    {
        ["Button"] = c => new Button { Content = "Save", Command = c, CommandParameter = 7 },
        ["FloatingActionButton"] = c => new FloatingActionButton { Content = "Save", Command = c, CommandParameter = 7 },
        ["Card"] = c => new Card { Title = "Save", IsClickable = true, Command = c, CommandParameter = 7, Width = 200 },
        ["Chip"] = c => new Chip { Content = "Save", IsClickable = true, Command = c, CommandParameter = 7 },
        ["SplitButton"] = c => new Millwork.Controls.SplitButton { Content = "Save", Command = c, CommandParameter = 7 },
        ["CheckBox"] = c => new Millwork.Controls.CheckBox { Content = "Save", Command = c, CommandParameter = 7 },
        ["Switch"] = c => new Switch { Content = "Save", Command = c, CommandParameter = 7 },
    };

    public static TheoryData<string, bool> Names()
    {
        var data = new TheoryData<string, bool>();
        foreach (var name in Controls.Keys) { data.Add(name, false); data.Add(name, true); }
        return data;
    }

    private static StackPanel Page(params Control[] controls)
    {
        var panel = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 10 };
        foreach (var control in controls)
        {
            control.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left;
            panel.Children.Add(control);
        }

        return panel;
    }

    [AvaloniaTheory]
    [MemberData(nameof(Names))]
    public void A_press_runs_it_once_with_the_parameter(string name, bool finger)
    {
        var command = new Counter();
        var control = Controls[name](command);
        using var person = new Person(Page(control), finger: finger);

        person.Press("Save");
        Assert.Equal([7], command.Runs);

        command.Allowed = false;
        Person.Settle();
        if (control is Card) Assert.False(control.Focusable); // Buttons on a card still work, so the card itself stays enabled.
        else Assert.False(control.IsEffectivelyEnabled);
        person.Press("Save");
        Assert.Single(command.Runs);

        command.Allowed = true;
        Person.Settle();
        Assert.True(control.IsEffectivelyEnabled);
        person.Press("Save");
        Assert.Equal(2, command.Runs.Count);
    }

    [AvaloniaTheory]
    [MemberData(nameof(Names))]
    public void The_keyboard_runs_it_once(string name, bool space)
    {
        if (!space && name is "CheckBox" or "Switch") return; // Avalonia toggles these with Space alone.
        var command = new Counter();
        var control = Controls[name](command);
        using var person = new Person(Page(control));
        person.Key(PhysicalKey.Tab);
        person.Key(space ? PhysicalKey.Space : PhysicalKey.Enter);
        Assert.Equal([7], command.Runs);
    }

    [AvaloniaFact]
    public void A_button_that_is_loading_cannot_be_pressed_twice()
    {
        var command = new Counter();
        var button = new Button { Content = "Save", Command = command };
        button.Click += (_, _) => button.IsLoading = true;
        using var person = new Person(Page(button));
        var at = person.Center(button);
        person.Press(at);
        person.Press(at);
        person.Key(PhysicalKey.Enter);
        Assert.Single(command.Runs);

        button.IsLoading = false;
        Person.Settle();
        person.Press(at);
        Assert.Equal(2, command.Runs.Count);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Enter_and_escape_reach_the_default_and_the_cancel_button(bool inField)
    {
        var save = new Counter();
        var cancel = new Counter();
        using var person = new Person(Page(
            new TextField { Label = "Name", Width = 200 },
            new Button { Content = "Cancel", IsCancel = true, Command = cancel },
            new Button { Content = "Save", IsDefault = true, Command = save }));
        if (inField) { person.Press(person.Find<TextBox>()); person.Type("Ada"); }

        person.Key(PhysicalKey.Enter);
        Assert.Single(save.Runs);
        Assert.Empty(cancel.Runs);
        person.Key(PhysicalKey.Escape);
        Assert.Single(cancel.Runs);
        Assert.Single(save.Runs);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_button_on_a_clickable_card_does_not_open_the_card(bool finger)
    {
        var open = new Counter();
        var delete = new Counter();
        using var person = new Person(Page(new Card
        {
            Title = "Order", IsClickable = true, Command = open, Width = 300,
            Content = new Button { Content = "Delete", Command = delete },
        }), finger: finger);
        person.Press("Delete");
        Assert.Single(delete.Runs);
        Assert.Empty(open.Runs);
        person.Press("Order");
        Assert.Single(open.Runs);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_removable_chip_asks_to_be_removed_once(bool finger)
    {
        var remove = new Counter();
        var chip = new Chip { Content = "Filter", IsRemovable = true, RemoveCommand = remove };
        var removed = 0;
        chip.Removed += (_, _) => removed++;
        using var person = new Person(Page(chip), finger: finger);
        person.Press(chip.GetTemplateButton(person));
        Assert.Single(remove.Runs);
        Assert.Equal(1, removed);
    }

    [AvaloniaFact]
    public void A_menu_item_runs_its_command_and_closes_the_menu()
    {
        var command = new Counter();
        var split = new Millwork.Controls.SplitButton
        {
            Content = "Save",
            Flyout = new Avalonia.Controls.MenuFlyout { Items = { new Avalonia.Controls.MenuItem { Header = "Save as", Command = command, CommandParameter = "as" } } },
        };
        using var person = new Person(Page(split));
        person.Press(split, .95);
        Person.Wait(200);
        person.Press("Save as");
        Person.Wait(100);
        Assert.Equal(["as"], command.Runs);
        Assert.DoesNotContain(person.All<TextBlock>(), x => x.Text == "Save as");
    }

    [AvaloniaFact]
    public void A_command_that_is_bound_later_works()
    {
        var model = new Model();
        var button = new Button { Content = "Save" };
        button.Bind(Avalonia.Controls.Button.CommandProperty, new Binding("Value") { Source = model });
        using var person = new Person(Page(button));
        var command = new Counter { Allowed = false };
        model.Value = command;
        Person.Settle();
        Assert.False(button.IsEffectivelyEnabled);
        command.Allowed = true;
        Person.Settle();
        person.Press("Save");
        Assert.Single(command.Runs);
    }
}

internal static class PersonExtensions
{
    /// <summary>The button inside a control's own template.</summary>
    public static Avalonia.Controls.Button GetTemplateButton(this Control control, Person person) =>
        person.All<Avalonia.Controls.Button>().First(x => x != control && Avalonia.VisualTree.VisualExtensions.IsVisualAncestorOf(control, x));
}
