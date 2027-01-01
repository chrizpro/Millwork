using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using Millwork.Controls;
using Mislaid.Data;
using Carousel = Millwork.Controls.Carousel;
using Slider = Millwork.Controls.Slider;
using Mislaid.ViewModels;

namespace Mislaid.Walk;

public static partial class Walks
{
    [Walk("counter")]
    private static void A_tag_is_typed_on_the_board(Visitor v)
    {
        var tag = Office.Items[4].Tag; v.Click(v.Get<OtpField>("Board")); v.Type(tag.ToLowerInvariant());
        Noted("Board", "filled"); Expect(v.Until(() => v.Page<CounterViewModel>().HasFound), $"something for {tag}"); v.Wait(100); Expect(v.Says(Office.Items[4].What), "what it is"); Expect(v.Says($"of 90 days left"), "how long it stays");
        v.Click("Not this one"); v.Wait(80); Expect(v.Says("Nothing looked up yet"), "the empty card"); Same("", v.Get<OtpField>("Board").Text ?? "", "the board");
    }

    [Walk("counter")]
    private static void A_number_we_do_not_have(Visitor v)
    {
        v.Click("Z0000"); Expect(v.Until(() => v.Says("We have nothing with that number")), "an error"); Expect(v.Get<OtpField>("Board").HasError, "red flaps");
        v.Click(v.Get<OtpField>("Board")); v.Key("Back"); v.Wait(80); Expect(!v.Get<OtpField>("Board").HasError, "the error to go when the number is corrected");
        v.Click("Z0000"); v.Until(() => v.Says("Clear the board")); v.Click("Clear the board"); v.Wait(400); Expect(!v.Says("We have nothing"), "no error");
    }

    [Walk("counter")]
    private static void The_card_unfolds_its_history_and_gives_the_thing_back(Visitor v)
    {
        v.Click(v.Get<ItemsControl>("Examples").GetVisualDescendants().OfType<Chip>().First()); v.Until(() => v.Page<CounterViewModel>().HasFound); v.Wait(150);
        var card = v.Get<Card>("Found"); var toggle = card.GetVisualDescendants().OfType<Avalonia.Controls.Button>().First(b => b.Name == "PART_ExpandToggle" && b.IsEffectivelyVisible); v.Click(toggle); v.Wait(350);
        Expect(v.Says("Put on shelf"), "its history"); Noted("Card", "history"); v.Click(toggle); v.Wait(350); Expect(!v.Says("Put on shelf"), "its history folded away");
        v.Click("Give it back"); v.Wait(100); Same(Fate.Returned, Office.Items[1].Fate, "its fate");
    }

    [Walk("counter")]
    private static void Rows_are_swiped_both_ways(Visitor v)
    {
        var rows = v.All<SwipeActionRow>().ToArray(); Expect(rows.Length > 3, "rows"); var first = (Arrival)rows[0].DataContext!; var second = (Arrival)rows[1].DataContext!;
        v.Drag(rows[0], 140, 0); v.Wait(300); Same(SwipeRevealSide.Leading, first.Side, "the first row"); v.Drag(rows[1], -140, 0); v.Wait(300); Same(SwipeRevealSide.None, first.Side, "the first row, when another opens");
        if (!second.Item.IsFragile) Same(SwipeRevealSide.Trailing, second.Side, "the second row");
        v.Drag(rows[0], 140, 0); v.Wait(300); v.Click(rows[0].GetVisualDescendants().OfType<TextBlock>().First(t => t.Text == "Shelve")); v.Wait(200); Expect(v.Until(() => v.Says("Put it back")), "a snackbar");
        v.Click("Put it back"); v.Wait(200); Noted("Snackbar", "back on the counter"); Noted("Snackbar closed", "Action");
    }

    [Walk("counter")]
    private static void Notices_stories_and_steps(Visitor v)
    {
        var close = v.Get<Alert>("Fee").GetVisualDescendants().OfType<Avalonia.Controls.Button>().First(b => b.IsEffectivelyVisible); v.Click(close); v.Wait(400); Expect(!v.Says("closes at 18:00"), "the notice gone"); Noted("Alert closed", "CloseButton");
        var stories = v.Get<Carousel>("Reunions"); stories.MovePrevious(); v.Wait(500); Same(3, stories.SelectedIndex, "before the first story comes the last"); Noted("Carousel", "Story 4");
        var dots = v.Get<PageIndicator>("StepDots"); dots.Focus(Avalonia.Input.NavigationMethod.Tab); v.Key("Right"); v.Key("Right"); Same(2, v.Page<CounterViewModel>().Step, "the step"); Expect(v.Says("one coin a week"), "the words of step three"); Same(2, v.Get<PageIndicator>("StepWords").SelectedIndex, "the counter in words");
    }

    [Walk("counter")]
    private static void Something_is_handed_in(Visitor v)
    {
        var button = v.Get<FloatingActionButton>("HandIn"); v.Click(button); v.Wait(400); var what = v.Get<TextField>("HandInWhat"); Expect(what.IsKeyboardFocusWithin, "the cursor in the field"); v.Type("A single oar");
        v.Key("Escape"); v.Wait(400); Expect(!v.Get<Panel>("Root").GetVisualDescendants().OfType<Sheet>().Any(s => s.IsOpen), "the sheet closed"); Noted("Sheet", "EscapeKey");
        v.Click(button); v.Wait(400); v.Click(v.Get<Millwork.Controls.Button>("Print")); Expect(v.Until(() => !v.Page<CounterViewModel>().IsHandInOpen, 5000), "the sheet to close when the tag is printed");
    }

    [Walk("counter", 390, 844)]
    private static void The_counter_fits_a_phone(Visitor v) => Fits(v);
}
