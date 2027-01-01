using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using Millwork.Controls;
using Xunit;
using Button = Millwork.Controls.Button;
using RadioButton = Millwork.Controls.RadioButton;

namespace Millwork.Tests.Usage;

/// <summary>Found while filling in the claim form and walking the stores of the Mislaid sample.</summary>
public class ClaimTests
{
    private const PhysicalKey Back = PhysicalKey.Backspace;

    [AvaloniaTheory]
    [InlineData("(000) 000-0000", "5551234567", "(555) 123-4567")]
    [InlineData("(000) 000-0000", "555-123-4567", "(555) 123-4567")]
    [InlineData("0000 0000", "12345678", "1234 5678")]
    [InlineData("AA-000", "ab12c3", "ab-123")]
    [InlineData("+49 000", "123", "+49 123")]
    public void Digits_typed_into_a_mask_stay_in_order(string mask, string typed, string expected)
    {
        var model = new Model(""); var field = new TextField { Mask = mask }; field.Bind(TextBox.TextProperty, new Avalonia.Data.Binding(nameof(Model.Value)) { Source = model, Mode = Avalonia.Data.BindingMode.TwoWay });
        using var person = new Person(new StackPanel { Children = { field } }); person.Press(field); person.Type(typed);
        Assert.Equal(expected, field.Text); Assert.Equal(expected, model.Value); Assert.Equal(expected.Length, field.CaretIndex);
        person.Key(PhysicalKey.A, RawInputModifiers.Control); person.Type(typed); Assert.Equal(expected, field.Text);
    }

    [AvaloniaFact]
    public void A_masked_number_can_be_corrected_in_the_middle()
    {
        var field = new TextField { Mask = "(000) 000-0000", Text = "(555) 123-4567" }; using var person = new Person(new StackPanel { Children = { field } }); person.Press(field);
        field.CaretIndex = 8; person.Key(Back); person.Type("9"); Assert.Equal("(555) 193-4567", field.Text); Assert.Equal(8, field.CaretIndex);
        for (var i = 0; i < 4; i++) person.Key(Back); Assert.Equal("(553) 456-7", field.Text); person.Type("5"); person.Type("1"); Assert.Equal("(555) 134-567", field.Text);
        field.Text = "4441112222"; Person.Settle(); Assert.Equal("(444) 111-2222", field.Text); field.CaretIndex = 2; Assert.Equal(2, field.CaretIndex);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Arrow_keys_choose_a_radio_button(bool named)
    {
        var name = named ? "way" : null; RadioButton Make(string text) => new() { Content = text, GroupName = name }; var clicks = 0;
        var (one, two, off, three) = (Make("One"), Make("Two"), Make("Off"), Make("Three")); off.IsEnabled = false; one.IsChecked = true; two.Click += (_, _) => clicks++;
        var other = new RadioButton { Content = "Else", GroupName = "other" }; Control page = named ? new StackPanel { Children = { new StackPanel { Children = { one, two } }, other, new StackPanel { Children = { off, three } } } } : new StackPanel { Children = { one, two, off, three } };
        using var person = new Person(page); person.Press(one);
        person.Key(PhysicalKey.ArrowDown); Assert.True(two.IsChecked); Assert.False(one.IsChecked); Assert.True(two.IsFocused); Assert.Equal(1, clicks);
        person.Key(PhysicalKey.ArrowRight); Assert.True(three.IsChecked); person.Key(PhysicalKey.ArrowDown); Assert.True(one.IsChecked); person.Key(PhysicalKey.ArrowUp); Assert.True(three.IsChecked); Assert.NotEqual(true, other.IsChecked);
        page.FlowDirection = FlowDirection.RightToLeft; person.Key(PhysicalKey.ArrowRight); Assert.True(two.IsChecked);
    }

    [AvaloniaFact]
    public void A_tree_says_why_a_branch_did_not_load()
    {
        var tries = 0; var branch = new TreeNode { Header = "Cupboard", LoadChildrenAsync = async (_, _) => { await Task.Yield(); if (++tries < 3) throw new InvalidOperationException("Nobody has the key."); return [new TreeNode { Header = "Broom" }]; } };
        var tree = new Tree { Items = { branch, new TreeNode { Header = "Next" } } }; using var person = new Person(tree); bool Says(string text) => person.All<TextBlock>().Any(t => t.Text == text);
        person.Press("Cupboard"); person.Key(PhysicalKey.ArrowRight); Person.Wait(50); Assert.True(Says("Nobody has the key.")); Assert.False(Says("Loading…")); Assert.Contains(":load-failed", branch.Classes);
        person.Key(PhysicalKey.ArrowLeft); Assert.True(!branch.IsExpanded); Assert.False(Says("Nobody has the key.")); person.Key(PhysicalKey.ArrowRight); Person.Wait(50); Assert.Equal(2, tries); Assert.True(Says("Nobody has the key."));
        person.Press("Retry"); Person.Wait(50); Assert.True(Says("Broom")); Assert.False(Says("Nobody has the key.")); Assert.Null(branch.LoadError);
    }

    [AvaloniaFact]
    public void An_open_branch_goes_on_loading_after_its_page_was_left()
    {
        var slow = new TaskCompletionSource(); var tries = 0; var branch = new TreeNode { Header = "Aisle", LoadChildrenAsync = async (_, token) => { if (++tries == 1) await slow.Task.WaitAsync(token); return [new TreeNode { Header = "Bay" }]; } };
        var tree = new Tree { Items = { branch } }; using var person = new Person(new ContentControl { Content = tree }); branch.IsExpanded = true; Person.Settle(); var page = (ContentControl)person.Window.Content!;
        page.Content = null; Person.Wait(30); page.Content = tree; Person.Wait(50); Assert.Contains(person.All<TextBlock>(), t => t.Text == "Bay");
    }

    [AvaloniaFact]
    public void Lists_open_at_the_start_of_the_field()
    {
        var search = new Autocomplete { ItemsSource = new[] { "Bees", "Keys" } }; var where = new TreeSelect(); where.Model.Roots.Add(new HierarchyNode("a", "Coast line")); var day = new DateTimeField { UseCalendar = true };
        using var person = new Person(new StackPanel { Margin = new(20), Spacing = 10, Children = { search, where, day } }, 700, 700);
        person.Press(search); var list = person.Find<ListBox>().FindAncestorOfType<Border>()!; var left = person.All<Border>().Where(b => b.Child is StackPanel && b.GetVisualDescendants().OfType<ListBox>().Any()).Last(); Assert.Equal(20, left.TranslatePoint(default, person.Window)!.Value.X, 1.0); Assert.Equal(660, left.Bounds.Width, 1.0); person.Key(PhysicalKey.Escape);
        person.Press(person.All<Button>().First(b => b.FindAncestorOfType<TreeSelect>() is not null)); Assert.Equal(30, person.Find<HierarchicalTree>().TranslatePoint(default, person.Window)!.Value.X, 1.5); person.Key(PhysicalKey.Escape);
        person.Press(person.Find<Avalonia.Controls.Button>(b => b.Name == "PART_Button")); Assert.Equal(20, person.Find<Avalonia.Controls.Calendar>().TranslatePoint(default, person.Window)!.Value.X, 1.5);
    }

    [AvaloniaTheory]
    [InlineData(HierarchySelectionMode.Single)]
    [InlineData(HierarchySelectionMode.Leaf)]
    public void A_heading_in_a_tree_opens_when_its_name_is_pressed(HierarchySelectionMode mode)
    {
        var line = new HierarchyNode("coast", "Coast line") { IsSelectable = false }; line.Children.Add(new HierarchyNode("dun", "Dunmouth"));
        var tree = new HierarchicalTree { Height = 300 }; tree.Model.SelectionMode = mode; tree.Model.Roots.Add(line); using var person = new Person(tree);
        person.Press("Coast line"); Assert.Empty(tree.Model.SelectedKeys); person.Press("Dunmouth"); Assert.Equal(["dun"], tree.Model.SelectedKeys);
        person.Press("Coast line"); Assert.DoesNotContain(person.All<TextBlock>(), t => t.Text == "Dunmouth");
    }

    [AvaloniaFact]
    public void A_rating_is_as_wide_as_its_stars_and_a_disabled_text_button_has_no_border()
    {
        var rating = new Rating(); var button = new Button { Variant = ButtonVariant.Text, Content = "Clear", IsEnabled = false }; using var person = new Person(new StackPanel { Children = { rating, button } }, 600);
        Assert.InRange(rating.Bounds.Width, 60, 250); person.Window.MouseMove(new(500, 10)); Assert.Null(rating.HoverValue);
        Assert.Equal(0, (person.Find<Border>(b => b.Name == "PART_Root" && b.FindAncestorOfType<Button>() == button).BorderBrush as ISolidColorBrush)?.Color.A ?? 0);
    }

    [AvaloniaFact]
    public void The_list_of_an_autocomplete_does_not_eat_the_next_press()
    {
        var search = new Autocomplete { ItemsSource = new[] { "Bees", "Keys" } }; var name = new TextField(); var presses = 0; var save = new Button { Content = "Save" }; save.Click += (_, _) => presses++;
        using var person = new Person(new StackPanel { Margin = new(20), Children = { save, search, new Border { Height = 250 }, name } }); bool Open() => person.All<TextBlock>().Any(t => t.Text == "Bees");
        person.Press(search); Assert.True(Open()); person.Press("Save"); Assert.Equal(1, presses); Assert.False(Open());
        person.Press(search); person.Type("ke"); Person.Wait(550); person.Press(search); person.Type("y"); Assert.Equal("key", search.QueryText?.ToLowerInvariant()); Assert.True(person.All<TextBlock>().Any(t => t.Text == "Keys"));
        person.Press(name); Assert.True(name.IsKeyboardFocusWithin); Assert.False(Open()); person.Type("Ada"); Assert.Equal("Ada", name.Text);
        person.Press(search); person.Key(PhysicalKey.A, RawInputModifiers.Control); person.Key(Back); person.Press("Bees"); Assert.Equal("Bees", search.SelectedItem);
    }

    [AvaloniaFact]
    public void A_list_of_times_marks_the_time_that_counts()
    {
        var field = new TimeField { UseDigitalList = true, RequireConfirmation = true, MinTime = new(8, 0, 0), HideUnavailableTimes = true, TimeFormat = "HH:mm", SelectedTime = new(9, 0, 0) }; using var person = new Person(new StackPanel { Children = { field } }); string? Marked() => (person.Find<ListBox>().SelectedItem as TimeChoice)?.Label;
        Assert.Equal("09:00", Marked()); person.Press("10:00"); Assert.Equal("10:00", Marked()); Assert.Equal(new TimeSpan(9, 0, 0), field.SelectedTime); person.Press("Cancel"); Assert.Equal("09:00", Marked());
        person.Press("10:00"); person.Press("Apply"); Assert.Equal(new TimeSpan(10, 0, 0), field.SelectedTime); field.SelectedTime = new(8, 30, 0); Person.Settle(); Assert.Equal("08:30", Marked()); field.SelectedTime = null; Person.Settle(); Assert.Null(Marked());
    }

    [AvaloniaFact]
    public void A_day_from_the_calendar_starts_at_the_reference_time()
    {
        var field = new DateTimeField { UseCalendar = true, IncludeTime = true, DateFormat = "yyyy-MM-dd", ReferenceValue = new DateTimeOffset(2026, 11, 2, 8, 0, 0, TimeSpan.Zero) }; using var person = new Person(new StackPanel { Children = { field } });
        var box = person.Find<TextBox>(b => b.FindAncestorOfType<CalendarDatePicker>() is not null); person.Press(box); person.Type("2026-11-16"); person.Key(PhysicalKey.Enter); Assert.Equal(new DateTime(2026, 11, 16, 8, 0, 0), field.SelectedDate?.DateTime);
        person.Press(box); person.Key(PhysicalKey.A, RawInputModifiers.Control); person.Type("2026-11-17"); person.Key(PhysicalKey.Enter); Assert.Equal(new DateTime(2026, 11, 17, 8, 0, 0), field.SelectedDate?.DateTime);
        field.DateFormat = null; Person.Settle(); person.Press(box); person.Key(PhysicalKey.A, RawInputModifiers.Control); person.Type("11/18/2026 09:30"); person.Key(PhysicalKey.Enter); Assert.Equal(new DateTime(2026, 11, 18, 9, 30, 0), field.SelectedDate?.DateTime);
    }

    [AvaloniaFact]
    public void Tab_goes_from_a_slider_to_the_next_control()
    {
        var slider = new Millwork.Controls.Slider { Value = 50, Maximum = 100 }; var next = new Button { Content = "Next" }; using var person = new Person(new StackPanel { Children = { slider, next } });
        person.Key(PhysicalKey.Tab); Assert.True(slider.IsFocused); person.Key(PhysicalKey.Tab); Assert.True(next.IsFocused);
    }

    [AvaloniaFact]
    public void A_step_counts_from_the_number_that_was_typed()
    {
        var field = new NumericField { Maximum = 1000, Value = 10, LargeStep = 50, UpdateTrigger = NumericUpdateTrigger.LostFocus }; using var person = new Person(new StackPanel { Children = { field } }); person.Press(field);
        person.Key(PhysicalKey.A, RawInputModifiers.Control); person.Type("300"); Assert.Equal(10, field.Value); person.Key(PhysicalKey.ArrowUp); Assert.Equal(301, field.Value); Assert.Equal("301", field.Text);
        person.Key(PhysicalKey.PageUp); Assert.Equal(351, field.Value); person.Key(PhysicalKey.PageDown); person.Key(PhysicalKey.ArrowDown); Assert.Equal(300, field.Value);
        person.Key(PhysicalKey.A, RawInputModifiers.Control); person.Type("x"); person.Key(PhysicalKey.ArrowUp); Assert.Equal(301, field.Value);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_counter_that_cannot_be_typed_in_counts(bool editable)
    {
        var model = new Model(1d); var other = new TextField(); var field = new NumericField { Label = "Trains", IsTextEditable = editable, ShowStepButtons = true, Maximum = 9 }; field.Bind(NumericField.ValueProperty, new Avalonia.Data.Binding(nameof(Model.Value)) { Source = model, Mode = Avalonia.Data.BindingMode.TwoWay });
        using var person = new Person(new StackPanel { Children = { other, field } }); person.Press(other); var plus = person.All<Avalonia.Controls.Button>().Last();
        person.Press(plus); Assert.Equal(2d, model.Value); person.Press(plus); Assert.Equal(3d, model.Value); person.Press(field); person.Type("7"); person.Press(other); Assert.Equal(editable ? 9d : 3d, model.Value);
    }

    [AvaloniaTheory]
    [InlineData("plus")]
    [InlineData("clear")]
    [InlineData("reveal")]
    public void A_button_in_a_field_that_is_half_out_of_view_still_works(string kind)
    {
        TextField field = kind switch { "plus" => new NumericField { Label = "Trains", ShowStepButtons = true, Value = 1 }, "clear" => new TextField { Label = "Name", IsClearable = true, Text = "Ada" }, _ => new TextField { Label = "Secret", IsPassword = true, ShowRevealButton = true, Text = "Ada" } };
        var other = new Button { Content = "Other" }; var page = new ScrollViewer { Content = new StackPanel { Children = { new Border { Height = 400 }, field, new Border { Height = 600 }, other } } }; using var person = new Person(page, 400, 300);
        var button = person.All<Avalonia.Controls.Button>().Last(b => b.FindAncestorOfType<TextField>() == field); page.Offset = new(0, 426); Person.Settle(); person.Press(button); Assert.Equal(426, page.Offset.Y);
        Assert.True(kind switch { "plus" => ((NumericField)field).Value == 2, "clear" => string.IsNullOrEmpty(field.Text), _ => field.IsPasswordRevealed });
        other.Focus(); page.Offset = new(0, 500); Person.Settle(); field.Focus(); Person.Settle(); Assert.True(page.Offset.Y <= 400, "Reached with the keyboard, it still scrolls into view.");
    }
}
