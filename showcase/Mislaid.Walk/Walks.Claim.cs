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
    private static void Fill(Visitor v, Control field, string words) { v.Click(field.GetVisualDescendants().OfType<TextBox>().FirstOrDefault(t => t.IsEffectivelyVisible) ?? field); v.Key("Ctrl+A"); v.Type(words); }
    private static T Inside<T>(Control parent, Func<T, bool>? which = null) where T : Control => parent.GetVisualDescendants().OfType<T>().First(c => c.IsEffectivelyVisible && (which is null || which(c)));

    [Walk("claim")]
    private static void An_empty_claim_is_refused(Visitor v)
    {
        v.Click(v.Get<Button>("Submit")); Expect(v.Until(() => DayBook.Has("Form", "put right")), "the form to refuse"); v.Wait(100);
        Expect(v.Get<TextField>("Who").IsKeyboardFocusWithin, "the cursor in the first field that is wrong"); Expect(v.Says("Before we can file this"), "a list of what is wrong"); Expect(v.Says("Your name is required"), "the reason at the field");
        v.Click(v.Get<ValidationSummary>("Summary").GetVisualDescendants().OfType<Avalonia.Controls.Button>().First(b => b.DataContext is Millwork.Validation.ValidationError { } error && $"{error}".Contains("kind of thing", StringComparison.OrdinalIgnoreCase))); v.Wait(100); Expect(v.Get<Dropdown>("Kind").IsKeyboardFocusWithin, "the field to have the cursor after its line in the list is pressed");
        Fill(v, v.Get<TextField>("Who"), "Nobody"); Expect(v.Until(() => v.Says("banned since 1987")), "a rule that has to ask somebody"); v.Type(" Else"); v.Wait(50); v.Key("Ctrl+A"); v.Type("Ada"); Expect(v.Until(() => !v.Says("banned since")), "the message to go");
    }

    [Walk("claim")]
    private static void A_claim_is_filed_and_signed(Visitor v)
    {
        var model = v.Page<ClaimViewModel>(); Fill(v, v.Get<TextField>("Who"), "Ada Byron"); Fill(v, v.Get<TextField>("Phone"), "5551234567"); Same("(555) 123-4567", model.Phone, "the phone number");
        Fill(v, v.Get<TextField>("Secret"), "engine"); Fill(v, v.Get<TextField>("Again"), "engin"); v.Key("Tab"); v.Wait(60); Expect(v.Says("match"), "a word about the two not matching"); Fill(v, v.Get<TextField>("Again"), "engine"); v.Wait(60); Expect(!v.Says("must match"), "it to go");
        v.Click(v.Get<CheckBox>("ShowSecret")); Expect(v.Get<TextField>("Secret").IsPasswordRevealed, "the secret to show"); Noted("Text field", "Secret showing");
        v.Click(v.Get<Dropdown>("Kind")); v.Wait(150); Noted("Dropdown", "as a list"); v.Click("Sport"); Expect(model.Kind is null, "sport to be refused"); if (!v.Get<Dropdown>("Kind").IsDropDownOpen) { v.Click(v.Get<Dropdown>("Kind")); v.Wait(150); } v.Click("Music"); v.Wait(150); Same("Music", model.Kind?.Name, "the kind"); Noted("Dropdown chosen", "Nothing to Music");
        Fill(v, v.Get<Autocomplete>("Traits"), "keys"); v.Wait(500); v.Key("Enter"); v.Wait(60); Same(1, v.Get<Autocomplete>("Traits").SelectedItems.Count, "marks"); v.Key("Escape");
        v.Click("Tomorrow"); v.Wait(60); Same(Office.Today.AddDays(1).Date, model.PickUp?.Date, "the day"); v.Click(v.Get<CheckBox>("Truth"));
        v.Click(v.Get<Button>("Submit")); Expect(v.Until(() => model.IsFiled, 6000), $"the claim to be filed; still wrong: {string.Join(" | ", v.Get<Form>("Claim").Problems.Select(p => p.Message))}"); v.Wait(200); Expect(v.Says("Claim 1 is filed for Ada Byron"), "the outcome");
        var sign = v.Get<SlideToConfirm>("Signature"); var (root, _) = v.Middle(sign); var thumb = Inside<Border>(sign, b => b.Name == "PART_Thumb"); var from = v.Middle(thumb).At;
        v.DragFrom(root, from, new(sign.Bounds.Width, 0)); Expect(!model.IsSigned, "nothing signed by a quick swipe"); v.Wait(400); from = v.Middle(thumb).At;
        root.MouseDown(from, MouseButton.Left); for (var i = 1; i <= 10; i++) { root.MouseMove(from + new Point(sign.Bounds.Width * i / 10, 0), RawInputModifiers.LeftMouseButton); v.Wait(10); } v.Wait(500); root.MouseUp(from + new Point(sign.Bounds.Width, 0), MouseButton.Left); v.Wait(100);
        Expect(model.IsSigned, "it to be signed after holding"); Noted("Slide to confirm", "Signed: Ada Byron"); Expect(v.Says("Signed"), "the word on the slider"); v.Click("Make another claim"); v.Wait(400); Expect(!v.All<Alert>().Any(a => a.Name == "Outcome" && a.IsOpen), "the outcome gone"); Same("", v.Get<TextField>("Who").Text ?? "", "the name on a new claim");
    }

    [Walk("claim")]
    private static void Money_the_German_way(Visitor v)
    {
        var worth = v.Get<NumericField>("Worth"); TextBox box = worth; Fill(v, worth, "1234,5"); Same(40d, v.Page<ClaimViewModel>().Worth, "the worth while typing"); v.Key("Tab"); v.Key("Escape"); Same(1234.5, v.Page<ClaimViewModel>().Worth, "the worth after leaving"); Same("1.234,50", box.Text, "the text");
        Fill(v, worth, "a lot"); v.Key("Tab"); v.Key("Escape"); Noted("Numeric field", "not a number"); Same(1234.5, v.Page<ClaimViewModel>().Worth, "the worth after nonsense"); Fill(v, worth, "9000"); v.Key("Tab"); v.Key("Escape"); Noted("Numeric field", "station master"); Same(1234.5, v.Page<ClaimViewModel>().Worth, "the worth after too much");
        v.Click(box); v.Key("Up"); Same(1235d, v.Page<ClaimViewModel>().Worth, "a step up"); v.Key("PageUp"); Same(1335d, v.Page<ClaimViewModel>().Worth, "a large step up");
        var missed = v.Get<NumericField>("Missed"); v.Click(missed.GetVisualDescendants().OfType<Avalonia.Controls.Button>().First(b => b.Content is "+")); Same(2d, v.Page<ClaimViewModel>().Missed, "trains after a press on plus");
        v.Click(missed.GetVisualDescendants().OfType<Avalonia.Controls.Presenters.TextPresenter>().First()); v.Type("7"); v.Key("Tab"); v.Key("Escape"); Same(2d, v.Page<ClaimViewModel>().Missed, "trains, which cannot be typed");
    }

    [Walk("claim")]
    private static void Marks_are_looked_up_made_up_and_refused(Visitor v)
    {
        var traits = v.Get<Autocomplete>("Traits"); Fill(v, traits, "gold"); v.Wait(600); Expect(v.Says("Everyone says gold"), "what went wrong in the back room"); v.Key("Ctrl+A"); v.Type("be"); Expect(v.Until(() => v.Says("Bees")), "bees"); v.Click("We would rather not · Bees"); Same(0, traits.SelectedItems.Count, "marks after bees");
        v.Click(Inside<TextBox>(traits)); v.Key("Ctrl+A"); v.Type("dog hair"); Expect(v.Until(() => v.Says("Nobody has mentioned that")), "nothing found"); v.Key("Enter"); v.Wait(80); Same("Dog hair", $"{traits.SelectedItems.OfType<Trait>().FirstOrDefault()}", "a mark in our own words");
        foreach (var mark in new[] { "letter", "initials" }) { v.Type(mark); v.Wait(500); v.Key("Enter"); v.Wait(80); } Same(3, traits.SelectedItems.Count, "marks"); v.Key("Escape"); v.Key("Tab"); v.Wait(120); Expect(v.Says("+1"), "one mark counted and not shown");
        var colors = v.Get<TagsInput>("Colors"); v.Click(Inside<TextBox>(colors)); foreach (var color in new[] { "red", "loud", "blue", "grey", "green", "pink" }) { v.Key("Ctrl+A"); v.Type(color); v.Key("Enter"); } Same("red, blue, grey, green", string.Join(", ", colors.SelectedItems), "colors, four at most and none of them loud");
        v.Key("Ctrl+A"); v.Key("Back"); v.Key("Back"); Same(3, colors.SelectedItems.Count, "colors after Backspace in an empty field");
    }

    [Walk("claim")]
    private static void The_night_clerk_and_starting_over(Visitor v)
    {
        var form = v.Get<Form>("Claim"); Fill(v, v.Get<TextField>("Phone"), "5551234567"); v.Click(v.Get<Button>("Doubt")); v.Wait(100); Noted("Form", "placed 2 remarks"); Expect(v.Says("A bakery answered") && v.Says("color-blind"), "both remarks at their fields");
        Fill(v, v.Get<TextField>("Phone"), "5550000000"); v.Wait(80); Expect(!v.Says("A bakery answered"), "the remark to go when the number is changed"); Fill(v, v.Get<TextArea>("Story"), "It was raining."); v.Click(v.Get<Button>("Reset")); v.Wait(150);
        Same("", v.Page<ClaimViewModel>().Phone ?? "", "the phone after starting over"); Same("", v.Page<ClaimViewModel>().Story ?? "", "the story after starting over"); Expect(!form.IsDirty, $"nothing changed, but: {string.Join(", ", form.DirtyFields)}"); Expect(!v.Says("color-blind"), "no remarks");
    }

    [Walk("claim")]
    private static void Days_and_times(Visitor v)
    {
        var model = v.Page<ClaimViewModel>(); var at = v.Get<TimeField>("At"); at.BringIntoView(); v.Wait(100); Expect(!v.All<TextBlock>().Any(t => t.Text is "12:30" or "15:00" or "15:30"), "times that are not offered to be missing"); v.Click("10:00"); v.Wait(60); Expect(model.At is null, "the time to wait for Apply"); v.Click(Inside<Button>(at, b => b.Content is "Apply")); Same(new TimeSpan(10, 0, 0), model.At, "the time"); Noted("Time field", "10:00");
        v.Click("11:00"); v.Click(Inside<Button>(at, b => b.Content is "Cancel")); Same(new TimeSpan(10, 0, 0), model.At, "the time after Cancel");
        var day = v.Get<DateTimeField>("PickUp"); var text = Inside<TextBox>(day); v.Click(text); v.Key("Ctrl+A"); v.Type("Fri 20 Nov 2026"); v.Key("Enter"); v.Wait(60); Expect(model.PickUp is null, "a day that is taken to be refused"); v.Key("Ctrl+A"); v.Type("Thu 19 Nov 2026"); v.Key("Enter"); v.Wait(60); Same(19, model.PickUp?.Day, "the day");
        var range = v.Get<DateTimeRangeField>("Window"); void Say(DateTimeField field, string words) { v.Click(Inside<TextBox>(field)); v.Key("Ctrl+A"); v.Type(words); v.Key("Enter"); v.Wait(40); }
        Say(range.Start, "11/16/2026 09:00"); Say(range.End, "11/16/2026 08:00"); v.Click("Apply date-time range"); Expect(!DayBook.Has("Date and time range", "16 Nov"), "an end before the start to be refused"); Say(range.End, "11/17/2026 08:00"); v.Click("Apply date-time range"); v.Wait(60); Noted("Date and time range", "16 Nov 09:00 to 17 Nov 08:00");
    }

    [Walk("claim")]
    private static void Hearts_and_squares(Visitor v)
    {
        var fond = v.Get<Rating>("Fondness"); v.Click(Inside<Control>(fond, c => c.Name == "PART_Stars")); Expect(fond.Value is > 2 and < 3.1, $"half the hearts, it is {fond.Value}"); Noted("Rating", $"{fond.Value:0.##}"); var was = fond.Value; v.Click(Inside<Control>(fond, c => c.Name == "PART_Stars")); Same(0d, fond.Value, "the same heart again"); Expect(v.Says("Then why are we here"), "the words for none");
        fond.Focus(NavigationMethod.Tab); v.Key("Right"); Same(.25, fond.Value, "a quarter of a heart"); var temper = v.Get<Rating>("Temper"); temper.Focus(NavigationMethod.Tab); v.Key("End"); Expect(v.Says("Suspiciously well"), "the last word"); v.Key("Home"); Expect(temper.Value > 0 || !temper.AllowClear, "something left");
        v.Click(v.Get<Millwork.Controls.RadioButton>("Post")); Expect(v.Get<Millwork.Controls.RadioButton>("Collect").IsChecked == false, "one way back at a time"); v.Key("Right"); Expect(v.Get<Millwork.Controls.RadioButton>("Keep").IsChecked == true, "the next with an arrow key");
    }

    [Walk("claim", 390, 844)]
    private static void The_claim_fits_a_phone(Visitor v) { Fits(v); v.Click(v.Get<Dropdown>("Kind")); v.Wait(300); v.Click("Bag"); v.Wait(300); Same("Bag", v.Page<ClaimViewModel>().Kind?.Name, "the kind"); }
}
