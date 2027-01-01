using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.VisualTree;
using Millwork.Controls;
using Mislaid.Data;
using Mislaid.ViewModels;
using Carousel = Millwork.Controls.Carousel;
using Calendar = Millwork.Controls.Calendar;
using Button = Millwork.Controls.Button;
using CheckBox = Millwork.Controls.CheckBox;
using MenuItem = Millwork.Controls.MenuItem;

namespace Mislaid.Walk;

public static partial class Walks
{
    [Walk("office")]
    private static void The_handbook_is_read_and_signed(Visitor v)
    {
        var book = v.Get<NavigationStack>("Book"); v.Click("Things that move"); v.Wait(400); Noted("Handbook, turned", "Things that move"); v.Click("Goldfish"); v.Wait(400); Same(3, book.Depth, "pages deep"); Expect(v.Says("Page 3 deep"), "how deep we are");
        v.Click(Inside<Button>(book, b => b.Classes.Contains("back"))); v.Wait(400); Same(3, book.Depth, "pages deep before signing"); v.Click(Inside<Avalonia.Controls.CheckBox>(book)); v.Click(Inside<Button>(book, b => b.Classes.Contains("back"))); v.Wait(400); Same(2, book.Depth, "pages deep after signing"); v.Click("Back to the cover"); v.Wait(400); Same(1, book.Depth, "pages deep at the cover"); Expect(!v.All<Button>().Any(b => b.Classes.Contains("back")), "no way back from the cover");
    }

    [Walk("office")]
    private static void Shifts_are_chosen(Visitor v)
    {
        var roster = v.Get<Calendar>("Roster"); var model = v.Page<OfficeViewModel>(); Control Day(int day) => Inside<Border>(roster, b => b.Classes.Contains("cell") && b.GetVisualDescendants().OfType<TextBlock>().Any(t => t.Text == $"{day}") && !b.Classes.Contains("outside") && !b.Classes.Contains("other"));
        var free = Enumerable.Range(3, 25).First(d => { var date = Office.Today.AddDays(d - Office.Today.Day); return d is not (4 or 11 or 25 or 19 or 20) && date.DayOfWeek != DayOfWeek.Sunday; }); v.Click(Day(free)); v.Wait(60); Same(3, model.Shifts.Count, "shifts"); Expect(v.Says("You work on"), "which days"); v.Click(Day(11)); v.Wait(60); Same(3, model.Shifts.Count, "shifts after pressing a full day"); v.Click(Day(free)); v.Wait(60); Same(2, model.Shifts.Count, "shifts after pressing it again");
        v.Click("Week numbers"); Expect(roster.ShowWeekNumbers, "week numbers"); v.Click("Days around the month"); Expect(!roster.ShowOutsideDays, "only this month"); var was = roster.Bounds.Height; v.Click("Big days"); v.Wait(60); Expect(roster.Bounds.Height > was, $"bigger days, {was} became {roster.Bounds.Height}");
        roster.Focus(NavigationMethod.Tab); v.Key("PageDown"); v.Wait(150); Same(Office.Today.AddMonths(1).Month, model.Month?.Month, "the month after Page Down"); model.Shifts.Clear(); v.Wait(60); Same(0, roster.SelectedDates.Count, "days in the calendar after the list was emptied");
    }

    [Walk("office")]
    private static void The_office_is_closed(Visitor v)
    {
        var steps = v.Get<Steps>("Closing"); v.Click("Lock the basement"); Same(0, steps.SelectedIndex, "the step, as steps are taken in order"); v.Click(v.Get<Button>("Counted")); v.Wait(100); v.Click(v.Get<Button>("SkipFish")); v.Wait(100); Same(2, steps.SelectedIndex, "the step after skipping one"); Expect(v.Says("Skipped"), "a word about the goldfish"); v.Click(v.Get<Button>("Stuck")); v.Wait(60); Expect(v.Get<StepItem>("Lock").HasError, "trouble with the lock");
        v.Click(v.Get<Button>("Locked")); v.Wait(100); Expect(!v.Get<StepItem>("Lock").HasError, "the trouble over"); v.Click("Count the umbrellas"); v.Wait(100); Same(0, steps.SelectedIndex, "an earlier step"); v.Click("Turn off the lights"); v.Wait(100); Same(3, steps.SelectedIndex, "the furthest step again"); v.Click(v.Get<Button>("Again")); v.Wait(100); Same(0, steps.SelectedIndex, "the first step"); Same(0, steps.FurthestIndex, "how far we were"); Expect(!v.Says("Skipped"), "no word about the goldfish");
    }

    [Walk("office")]
    private static void The_house_rules_are_agreed_to(Visitor v)
    {
        var width = 0d; foreach (var size in new[] { "Small", "Large" }) { v.Click(v.All<SegmentedControlItem>().First(i => Equals(i.Content, size))); v.Click(v.Get<Button>("OpenRules")); v.Wait(400); Expect(v.Get<Dialog>("Rules").IsOpen, "the rules"); Expect(v.Get<Button>("Agree").IsKeyboardFocusWithin, "the cursor on the button that agrees"); var surface = v.Get<Border>("PART_Surface").Bounds; Expect(surface.Width > width, $"a wider dialog for {size}, it is {surface.Width}"); Expect(surface.Height <= 421, $"not higher than it may be, it is {surface.Height}"); width = surface.Width; v.Key("Escape"); v.Wait(400); Expect(!v.All<Dialog>().Any(d => d.Name == "Rules" && d.IsOpen), "it shut with Escape"); }
        v.Click("Only the buttons close it"); v.Click(v.All<SegmentedControlItem>().First(i => Equals(i.Content, "Bottom"))); v.Click(v.Get<Button>("OpenRules")); v.Wait(400); var at = v.Middle(v.Get<Border>("PART_Surface")).At; Expect(at.Y > 450, $"the dialog at the bottom, it is at {at.Y}"); v.Key("Escape"); v.Wait(200); v.ClickAt(v.Window, new(20, 300)); v.Wait(300); Expect(v.Get<Dialog>("Rules").IsOpen, "it still open");
        v.Click("I will behave"); v.Wait(200); Noted("House rules", "Not without a tick"); Expect(v.Get<Dialog>("Rules").IsOpen, "it open without a tick"); v.Click("Truly"); v.Click("I will behave"); v.Wait(400); Noted("House rules", "Closed by Programmatic");
    }

    [Walk("office")]
    private static void The_tuba_is_nearly_auctioned(Visitor v)
    {
        var model = v.Page<OfficeViewModel>(); v.Click(v.Get<Button>("OpenAuction")); v.Wait(400); v.Key("Escape"); v.Wait(300); Expect(v.Says("Auction the tuba?"), "the question, which wants an answer"); v.Click("Keep it"); v.Wait(400); Expect(!model.IsAuctioned, "the tuba here");
        v.Click(v.Get<Button>("OpenAuction")); v.Wait(400); v.Click("Auction it"); v.Wait(400); Expect(model.IsAuctioned, "the tuba sold"); v.Click("Undo"); v.Wait(200); Expect(!model.IsAuctioned, "the tuba back"); Noted("Auction", "The tuba stays");
    }

    [Walk("office")]
    private static void Somebody_is_at_the_door(Visitor v)
    {
        double Height() => v.All<Border>().First(b => b.Name == "PART_Panel" && b.FindAncestorOfType<Sheet>()?.Name == "Door").Bounds.Height; v.Click(v.Get<Button>("OpenSheet")); v.Wait(500); var small = Height(); v.Click("Keep the chain on"); v.Key("Escape"); v.Wait(300); Noted("Door", "The chain is on"); Expect(v.Get<Sheet>("Door").IsOpen, "the door shut to them"); v.Click("Keep the chain on"); v.Click("Let them in"); v.Wait(500); Noted("Door", "Closed by Programmatic");
        v.Click(v.All<SegmentedControlItem>().First(i => Equals(i.Content, "Half"))); v.Click(v.Get<Button>("OpenSheet")); v.Wait(500); var half = Height(); Expect(half > small, $"a higher sheet, {small} became {half}"); v.ClickAt(v.Window, new(30, 30)); v.Wait(500); Expect(DayBook.Has("Door", "Closed by"), "it closed by a press beside it"); Expect(!v.All<Sheet>().Any(s => s.Name == "Door" && s.IsOpen), "the sheet away");
        v.Click(v.Get<Button>("Why")); v.Wait(200); Expect(v.Says("It is the law"), "the reason"); v.Click("Keep this open"); v.Key("Escape"); v.Wait(150); Noted("Popover", "Stays open"); v.Click("Keep this open"); v.Key("Escape"); v.Wait(150); Expect(!v.Says("It is the law"), "it away");
    }

    [Walk("office")]
    private static void Things_are_announced(Visitor v)
    {
        bool Told(string words) => v.All<ToastItem>().Any(t => $"{t.Content}".Contains(words)); v.Click(v.Get<Button>("Announce")); v.Wait(200); Expect(Told("Announcement 1"), "the first"); v.Click("Correct the last one"); v.Wait(200); Expect(Told("it was a decoy duck") && !Told("Announcement 1"), "the correction in its place"); v.Click("Three at once"); v.Wait(200); Expect(Told("Announcement 2") && !Told("Announcement 3"), "the next, and the others waiting"); v.Click("Quiet, please"); v.Wait(500); Expect(!Told(""), "quiet"); v.Click("Correct the last one"); v.Wait(100); Noted("Correction", "Too late");
    }

    [Walk("office")]
    private static void The_clerks_are_fetched_and_rung(Visitor v)
    {
        var model = v.Page<OfficeViewModel>(); Expect(v.Get<StackPanel>("Waiting").IsVisible, "grey bars at first"); v.Click("Fetch the list"); v.Wait(100); Expect(v.Says("Priya Nair") && v.Says("Ext. 15"), "the clerks"); v.RightClick(v.Text("Priya Nair")); v.Wait(200); v.Click("Ring them"); v.Wait(100); Noted("Clerks", "Rang Priya Nair"); v.Get<List>("Clerks").BringIntoView(); v.Wait(100); foreach (var name in new[] { "Ines Aalto", "Tomas Brandt" }) v.Click(name); Same(3, v.Get<List>("Clerks").SelectedItems!.Count, "clerks chosen");
        v.Get<List>("Clerks").Focus(NavigationMethod.Tab); v.RightClick(v.Text("Tomas Brandt")); v.Wait(200); v.Window.MouseMove(new(5, 5)); for (var i = 0; i < 3 && v.All<MenuItem>().Any(m => Equals(m.Header, "Send home") && !m.IsSelected); i++) v.Key("Down"); v.Key("Enter"); v.Wait(100); Noted("Clerks", "Sent Tomas Brandt home");
    }

    [Walk("office")]
    private static void The_posters_go_round(Visitor v)
    {
        var posters = v.Get<Carousel>("Posters"); posters.BringIntoView(); v.Wait(100); v.Get<PageIndicator>("PosterBar").Focus(NavigationMethod.Tab); v.Key("Right"); v.Wait(400); Same(1, posters.SelectedIndex, "the poster"); Same(1, v.Get<PageIndicator>("PosterBar").SelectedIndex, "the bar"); v.Drag(posters, 300, 0); v.Wait(400); Same(0, posters.SelectedIndex, "the poster after a swipe back"); v.Click(Inside<Avalonia.Controls.Button>(posters, b => b.Name?.Contains("Prev") == true)); v.Wait(400); Same(2, posters.SelectedIndex, "the last poster before the first");
        var bar = v.Get<PageIndicator>("PosterBar"); v.Click(bar); v.Wait(400); Same(1, posters.SelectedIndex, "the poster after pressing the middle of the bar");
        v.Page<OfficeViewModel>().Posters.Add("One more"); v.Wait(100); for (var i = 0; i < 2; i++) { v.Click(Inside<Avalonia.Controls.Button>(posters, b => b.Name?.Contains("Next") == true)); v.Wait(400); } Same(3, posters.SelectedIndex, "the poster that was just hung up");
    }

    [Walk("office")]
    private static void The_notice_is_written_and_somebody_rung(Visitor v)
    {
        var model = v.Page<OfficeViewModel>(); var notice = v.Get<RichTextEditor>("Notice"); var box = Inside<TextBox>(notice); v.Click(box); v.Key("Ctrl+A"); v.Type("Closed today"); v.Wait(80); Expect(v.Says("2 words"), "how many words"); v.Key("Ctrl+A"); v.Click(Inside<Avalonia.Controls.Button>(notice, b => Avalonia.Automation.AutomationProperties.GetName(b)?.Contains("Bold") == true)); v.Wait(80); Same("**Closed today**", model.Notice, "the notice in bold");
        var bell = v.Get<SpeedDial>("Bell"); v.Hover(bell); v.Wait(300); Expect(bell.IsOpen, "the bell open under the pointer"); v.Click(v.Get<SpeedDialAction>("Tea")); Noted("Bell", "Rang for Tea"); Expect(bell.IsOpen, "it still open"); v.Hover(v.Get<Carousel>("Posters")); v.Wait(400); Expect(!bell.IsOpen, "it shut when the pointer has gone");
    }

    [Walk("office", 390, 844)]
    private static void The_office_fits_a_phone(Visitor v) { Fits(v); v.Click(v.Get<Button>("OpenRules")); v.Wait(400); Fits(v); v.Click("Truly"); v.Click("I will behave"); v.Wait(400); v.Click(v.Get<Button>("OpenSheet")); v.Wait(500); Fits(v); }
}
