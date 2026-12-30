using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using Millwork.Controls;
using Xunit;
using Slider = Millwork.Controls.Slider;

namespace Millwork.Tests.Usage;

/// <summary>
/// The event an app saves on. It must come once when somebody has finished, not once for every step on the way, and not
/// when the app itself set the value.
/// </summary>
public class EventTests
{
    private static StackPanel Page(params Control[] controls)
    {
        var panel = new StackPanel { Margin = new Thickness(20), Spacing = 10 };
        foreach (var control in controls) { control.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left; panel.Children.Add(control); }
        return panel;
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Dragging_a_slider_commits_once(bool finger)
    {
        var slider = new Slider { Maximum = 100, Width = 300 };
        var saved = new List<double>();
        slider.ValueCommitted += (_, e) => saved.Add(e.Value);
        using var person = new Person(Page(slider), finger: finger);
        slider.Value = 20;
        Person.Settle();
        Assert.Empty(saved);

        var thumb = person.Center(person.Find<Avalonia.Controls.Primitives.Thumb>());
        person.Drag(thumb, thumb + new Vector(120, 0));
        Assert.Single(saved);
        Assert.Equal(slider.Value, saved[0]);
        Assert.InRange(slider.Value, 55, 70);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Turning_a_dial_commits_once(bool finger)
    {
        var dial = new Dial { Maximum = 100, Value = 10, Diameter = 160 };
        var saved = new List<double>();
        dial.ValueCommitted += (_, e) => saved.Add(e.Value);
        using var person = new Person(Page(dial), finger: finger);
        person.Drag(person.Center(dial, .1, .5), person.Center(dial, .9, .5));
        Assert.Single(saved);
        Assert.Equal(dial.Value, saved[0]);
        Assert.NotEqual(10, dial.Value);
    }

    [AvaloniaTheory]
    [InlineData(false, NumericUpdateTrigger.PropertyChanged)]
    [InlineData(true, NumericUpdateTrigger.PropertyChanged)]
    [InlineData(false, NumericUpdateTrigger.LostFocus)]
    [InlineData(true, NumericUpdateTrigger.LostFocus)]
    public void Typing_a_number_commits_once(bool enter, NumericUpdateTrigger trigger)
    {
        var field = new NumericField { Maximum = 100, Value = 5, UpdateTrigger = trigger, Width = 200 };
        var saved = new List<double>();
        field.ValueCommitted += (_, _) => saved.Add(field.Value);
        using var person = new Person(Page(field, new TextField { Label = "Next", Width = 200 }));
        field.Value = 6;
        Assert.Empty(saved);

        person.Press(person.Find<TextBox>(), .2);
        person.Key(PhysicalKey.A, RawInputModifiers.Control);
        person.Type("42");
        Assert.Empty(saved);
        if (enter) person.Key(PhysicalKey.Enter);
        person.Key(PhysicalKey.Tab);
        person.Press(person.Find<TextField>(x => x.Label == "Next"));
        Assert.Equal([42d], saved);
    }

    [AvaloniaFact]
    public void A_number_that_is_too_large_is_corrected_on_leaving_the_field()
    {
        var field = new NumericField { Maximum = 100, Value = 5, Width = 200 };
        using var person = new Person(Page(field, new TextField { Label = "Next", Width = 200 }));
        person.Press(person.Find<TextBox>(), .2);
        person.Key(PhysicalKey.A, RawInputModifiers.Control);
        person.Type("450");
        person.Press(person.Find<TextField>(x => x.Label == "Next"));
        Assert.Equal(100, field.Value);
        Assert.Equal("100", field.Text);
    }

    [AvaloniaFact]
    public void Visiting_a_number_without_changing_it_commits_nothing()
    {
        var field = new NumericField { Maximum = 100, Value = 5.123456, FormatString = "0.##", Width = 200 };
        var saved = 0;
        field.ValueCommitted += (_, _) => saved++;
        using var person = new Person(Page(field, new TextField { Label = "Next", Width = 200 }));
        person.Press(person.Find<TextBox>(), .2);
        person.Press(person.Find<TextField>(x => x.Label == "Next"));
        Assert.Equal(0, saved);
        Assert.Equal(5.123456, field.Value);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Dragging_a_color_commits_once(bool finger)
    {
        var picker = new ColorPicker { Color = Colors.Teal, Width = 280 };
        var changed = 0;
        var saved = new List<Color>();
        picker.ColorChanged += (_, _) => changed++;
        picker.ColorCommitted += (_, _) => saved.Add(picker.Color);
        using var person = new Person(Page(picker), finger: finger);
        picker.Color = Colors.Navy;
        Assert.Empty(saved);

        changed = 0;
        var square = person.Find<ColorSpectrum>();
        person.Drag(person.Center(square, .2, .2), person.Center(square, .8, .4));
        Assert.True(changed > 3);
        Assert.Equal([picker.Color], saved);

        var strip = person.Find<ColorTrack>();
        person.Drag(person.Center(strip, .2), person.Center(strip, .6));
        Assert.Equal(2, saved.Count);
        Assert.Equal(picker.Color, saved[1]);

        person.Key(PhysicalKey.ArrowRight);
        Assert.Equal(3, saved.Count);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Typing_a_color_commits_once(bool enter)
    {
        var picker = new ColorPicker { Color = Colors.Teal, Width = 280 };
        var saved = new List<Color>();
        picker.ColorCommitted += (_, _) => saved.Add(picker.Color);
        using var person = new Person(Page(picker, new TextField { Label = "Next", Width = 200 }), height: 700);
        person.Press(person.Find<TextBox>(x => x.Name == "PART_Hex"));
        person.Key(PhysicalKey.A, RawInputModifiers.Control);
        person.Type("#ff0000");
        Assert.Empty(saved);
        if (enter) person.Key(PhysicalKey.Enter);
        person.Press(person.Find<TextField>(x => x.Label == "Next"));
        Assert.Equal([Colors.Red], saved);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Choosing_a_swatch_commits_once(bool finger)
    {
        var picker = new ColorPicker { Color = Colors.Teal, Palette = [Colors.Red, Colors.Lime], Width = 280 };
        var saved = new List<Color>();
        picker.ColorCommitted += (_, _) => saved.Add(picker.Color);
        using var person = new Person(Page(picker), height: 700, finger: finger);
        person.Press(person.All<ListBoxItem>().Last());
        Assert.Equal([Colors.Lime], saved);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Rating_commits_once(bool finger)
    {
        var rating = new Rating { Maximum = 5 };
        var saved = new List<double>();
        rating.RatingCommitted += (_, _) => saved.Add(rating.Value);
        using var person = new Person(Page(rating), finger: finger);
        rating.Value = 1;
        Assert.Empty(saved);
        person.Press(rating, .7);
        Assert.Equal([rating.Value], saved);
        rating.IsReadOnly = true;
        person.Press(rating, .1);
        Assert.Single(saved);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Choosing_from_a_dropdown_opens_commits_and_closes_once(bool finger)
    {
        var dropdown = new Dropdown { ItemsSource = new[] { "Ghent", "Lyon", "Porto" }, Width = 200 };
        var log = new List<string>();
        dropdown.Opened += (_, _) => log.Add("opened");
        dropdown.Closed += (_, _) => log.Add("closed");
        dropdown.SelectionCommitted += (_, e) => log.Add($"{e.PreviousItem}>{e.Item}");
        using var person = new Person(Page(dropdown), finger: finger);
        dropdown.SelectedItem = "Ghent";
        log.Clear(); // A choice made in code counts too.

        person.Press(dropdown);
        Person.Wait(350);
        person.Press("Porto");
        Person.Wait(350);
        Assert.Equal(["closed", "Ghent>Porto", "opened"], log.Order());
        Assert.Equal("opened", log[0]);

        log.Clear();
        person.Press(dropdown);
        Person.Wait(350);
        person.Key(PhysicalKey.Escape);
        Person.Wait(350);
        Assert.Equal(["opened", "closed"], log);
        Assert.Equal("Porto", dropdown.SelectedItem);
    }

    [AvaloniaFact]
    public void Choosing_a_date_commits_once()
    {
        var field = new DateTimeField { UseCalendar = true, SelectedDate = new DateTimeOffset(new DateTime(2026, 3, 4)), Width = 300 };
        var saved = 0;
        field.DateCommitted += (_, _) => saved++;
        using var person = new Person(Page(field));
        field.SelectedDate = new DateTimeOffset(new DateTime(2026, 3, 5));
        Assert.Equal(0, saved);
        person.Press(field.GetTemplateButton(person));
        Person.Wait(300);
        person.Press("18");
        Person.Wait(300);
        Assert.Equal(1, saved);
        Assert.Equal(18, field.SelectedDate?.Day);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_dialog_says_each_thing_once_and_in_order(bool finger)
    {
        var dialog = new Dialog { Title = "Delete?", Content = "It cannot be undone.", IsDismissible = true, ShowCloseButton = true };
        var log = new List<string>();
        dialog.Opening += (_, _) => log.Add("opening");
        dialog.Opened += (_, _) => log.Add("opened");
        dialog.Closing += (_, e) => log.Add($"closing {e.Reason}");
        dialog.Closed += (_, e) => log.Add($"closed {e.Reason}");
        dialog.Footer = new Millwork.Controls.Button { Content = "Keep it", Command = dialog.CloseCommand };
        using var person = new Person(new Panel { Children = { dialog } }, finger: finger);
        Assert.Empty(log);

        dialog.IsOpen = true;
        Person.Wait(400);
        Assert.Equal(["opening", "opened"], log);
        person.Press("Keep it");
        Person.Wait(400);
        Assert.False(dialog.IsOpen);
        Assert.Equal(4, log.Count);
        Assert.StartsWith("closing", log[2]);
        Assert.StartsWith("closed", log[3]);

        // Refused, and then allowed.
        log.Clear();
        var refuse = true;
        dialog.Closing += (_, e) => e.Cancel = refuse;
        dialog.IsOpen = true;
        Person.Wait(400);
        person.Key(PhysicalKey.Escape);
        Person.Wait(400);
        Assert.True(dialog.IsOpen);
        Assert.DoesNotContain(log, x => x.StartsWith("closed"));
        refuse = false;
        person.Key(PhysicalKey.Escape);
        Person.Wait(400);
        Assert.False(dialog.IsOpen);
        Assert.Single(log, x => x.StartsWith("closed"));
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_sheet_says_each_thing_once_and_in_order(bool finger)
    {
        var sheet = new Sheet { Title = "Filters", Content = "x" };
        var log = new List<string>();
        sheet.Opening += (_, _) => log.Add("opening");
        sheet.Opened += (_, _) => log.Add("opened");
        sheet.Closing += (_, _) => log.Add("closing");
        sheet.Closed += (_, _) => log.Add("closed");
        using var person = new Person(new Panel { Children = { sheet } }, finger: finger);
        sheet.IsOpen = true;
        Person.Wait(500);
        person.Press(new Point(250, 10));
        Person.Wait(500);
        Assert.False(sheet.IsOpen);
        Assert.Equal(["opening", "opened", "closing", "closed"], log);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void Changing_the_tab_is_reported_once(bool finger)
    {
        var tabs = new Tabs { Width = 300, Items = { new Tab { Header = "One", Content = "1" }, new Tab { Header = "Two", Content = "2" } } };
        using var person = new Person(Page(tabs), finger: finger);
        var changes = 0;
        tabs.SelectionChanged += (_, _) => changes++;
        person.Press("Two");
        Assert.Equal(1, changes);
        Assert.Contains(person.All<TextBlock>(), x => x.Text == "2");
        Assert.DoesNotContain(person.All<TextBlock>(), x => x.Text == "1");
    }

    [AvaloniaFact]
    public void A_text_field_clears_reveals_and_submits()
    {
        var field = new TextField { Label = "Name", IsClearable = true, SubmitOnEnter = true, Width = 250 };
        var password = new TextField { Label = "Password", IsPassword = true, Text = "s3cret", Width = 250 };
        int cleared = 0, submitted = 0, revealed = 0;
        field.TextCleared += (_, _) => cleared++;
        field.Submitted += (_, _) => submitted++;
        password.RevealChanged += (_, _) => revealed++;
        using var person = new Person(Page(field, password));

        person.Press(field);
        person.Type("Ada");
        person.Key(PhysicalKey.Enter);
        Assert.Equal((1, "Ada"), (submitted, field.Text));
        person.Press(field.GetTemplateButton(person));
        Assert.Equal(1, cleared);
        Assert.True(string.IsNullOrEmpty(field.Text));
        person.Type("Grace"); // Still in the field.
        Assert.Equal("Grace", field.Text);

        person.Press(password.GetTemplateButton(person));
        Assert.True(password.IsPasswordRevealed);
        Assert.Equal(1, revealed);
        person.Press(password.GetTemplateButton(person));
        Assert.False(password.IsPasswordRevealed);
        Assert.Equal("s3cret", password.Text);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_code_is_complete_once(bool finger)
    {
        var code = new OtpField { Length = 4 };
        var completed = 0;
        code.Completed += (_, _) => completed++;
        using var person = new Person(Page(code), finger: finger);
        person.Press(code);
        person.Type("123");
        Assert.Equal(0, completed);
        person.Type("4");
        Assert.Equal(1, completed);
        Assert.Equal("1234", code.Text);
        person.Key(PhysicalKey.Backspace);
        person.Type("5");
        Assert.Equal(("1235", 2), (code.Text, completed));
    }
}
