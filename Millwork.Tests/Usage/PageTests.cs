using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.VisualTree;
using Millwork.Controls;
using Xunit;
using Button = Millwork.Controls.Button;

namespace Millwork.Tests.Usage;

/// <summary>Getting around in an app: pages, steps, drawers, sheets, popovers and things that swipe.</summary>
public class PageTests
{
    private static bool Says(Person person, string text) => person.All<TextBlock>().Any(x => x.Text == text);

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Pages_are_pushed_and_go_back(bool finger)
    {
        var stack = new NavigationStack();
        var moves = 0;
        stack.NavigationCompleted += (_, _) => moves++;
        using var person = new Person(stack, finger: finger);
        Button Go(string text, object next) { var button = new Button { Content = text }; button.Click += (_, _) => stack.Push(next); return button; }
        stack.Push(Go("To orders", Go("To order 7", "Order 7")));
        Person.Wait(400);
        Assert.False(stack.CanGoBack);
        person.Press("To orders");
        Person.Wait(400);
        person.Press("To order 7");
        Person.Wait(400);
        Assert.True(Says(person, "Order 7"));
        Assert.True(stack.CanGoBack);
        Assert.Equal(3, moves);
        stack.BackCommand.Execute(null);
        Person.Wait(400);
        Assert.True(Says(person, "To order 7"));
        person.Press("To order 7"); // The page that came back still works.
        Person.Wait(400);
        Assert.True(Says(person, "Order 7"));
        stack.PopToRoot();
        Person.Wait(400);
        Assert.True(Says(person, "To orders"));
        Assert.False(stack.Pop());
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_sheet_is_dragged_shut_or_springs_back(bool finger)
    {
        var sheet = new Sheet { Title = "Filters", Content = new Border { Height = 200 }, ShowHandle = true };
        using var person = new Person(new Panel { Children = { sheet } }, finger: finger);
        sheet.IsOpen = true;
        Person.Wait(500);
        var title = person.All<TextBlock>().First(x => x.Text == "Filters");
        var from = person.Center(title) - new Vector(0, 14);
        person.Drag(from, from + new Vector(0, 20), hold: 150);
        Person.Wait(400);
        Assert.True(sheet.IsOpen);
        person.Drag(from, new Point(from.X, 490), hold: 150);
        Person.Wait(500);
        Assert.False(sheet.IsOpen);
        sheet.IsOpen = true;
        Person.Wait(500);
        Assert.Equal(from.Y, person.Center(person.All<TextBlock>().First(x => x.Text == "Filters")).Y - 14, 1.0);
    }

    [AvaloniaFact]
    public void Steps_go_forward_and_back_through_their_commands()
    {
        var steps = new Steps { Items = { new StepItem { Header = "Cart", Content = "The cart" }, new StepItem { Header = "Pay", Content = "The card" }, new StepItem { Header = "Done", Content = "Thanks" } } };
        using var person = new Person(new StackPanel { Children = { steps, new Button { Content = "Next", Command = steps.NextCommand }, new Button { Content = "Back", Command = steps.BackCommand } } });
        Assert.False(person.Find<Button>(x => x.Content as string == "Back").IsEffectivelyEnabled);
        person.Press("Next");
        Assert.True(Says(person, "The card"));
        person.Press("Next");
        Assert.True(Says(person, "Thanks"));
        person.Press("Back");
        Assert.True(Says(person, "The card"));
        Assert.Equal(1, steps.SelectedIndex);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_popover_opens_works_and_closes_on_a_press_outside(bool finger)
    {
        var command = new Counter();
        var button = new Button { Content = "More", Flyout = new Popover { Content = new Button { Content = "Rename", Command = command } } };
        using var person = new Person(new StackPanel { Margin = new Thickness(20), Children = { button } }, finger: finger);
        person.Press("More");
        Person.Wait(200);
        person.Press("Rename");
        Assert.Single(command.Runs);
        person.Press(new Point(450, 450));
        Person.Wait(200);
        Assert.False(Says(person, "Rename"));
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void An_accordion_opens_one_section_at_a_time(bool finger)
    {
        var accordion = new Accordion { Width = 300, Items = { new AccordionItem { Header = "Shipping", Content = "Two days" }, new AccordionItem { Header = "Returns", Content = "Free" } } };
        using var person = new Person(new StackPanel { Children = { accordion } }, finger: finger);
        person.Press("Shipping");
        Person.Wait(400);
        Assert.True(Says(person, "Two days"));
        person.Press("Returns");
        Person.Wait(400);
        Assert.Equal(1, accordion.ExpandedIndex);
        Assert.True(Says(person, "Free"));
    }

    [AvaloniaFact]
    public void Swiping_a_carousel_turns_one_page()
    {
        var carousel = new Millwork.Controls.Carousel { ItemsSource = new[] { "Page A", "Page B", "Page C" }, Width = 400, Height = 200 };
        using var person = new Person(new StackPanel { Children = { carousel } }, finger: true);
        var middle = person.Center(carousel);
        person.Drag(middle + new Vector(120, 0), middle - new Vector(120, 0));
        Person.Wait(500);
        Assert.Equal(1, carousel.SelectedIndex);
        person.Drag(middle - new Vector(120, 0), middle + new Vector(120, 0));
        Person.Wait(500);
        Assert.Equal(0, carousel.SelectedIndex);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_list_in_a_scrolling_page_scrolls_without_choosing(bool finger)
    {
        var command = new Counter();
        var rows = new StackPanel();
        for (var i = 0; i < 40; i++) rows.Children.Add(new Card { Title = $"Row {i}", IsClickable = true, Command = command });
        var scroll = new ScrollViewer { Content = rows };
        using var person = new Person(scroll, finger: finger);
        if (finger) person.Drag(new Point(250, 400), new Point(250, 100), steps: 15);
        else { Avalonia.Headless.HeadlessWindowExtensions.MouseWheel(person.Window, new Point(250, 250), new Vector(0, -3)); Person.Settle(); }
        Assert.True(scroll.Offset.Y > 50, $"It scrolled {scroll.Offset.Y}.");
        Assert.Empty(command.Runs); // A swipe that starts on a card is not a press.
    }
}
