using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.VisualTree;
using Millwork.Adaptive;
using Millwork.Controls;
using Millwork.Validation;
using Xunit;
using Rules = Millwork.Validation.Validation;

namespace Millwork.Tests.Usage;

/// <summary>What the claim form of the Mislaid sample ran into.</summary>
public class ClaimFormTests
{
    // A binding holds its target weakly, so the targets are kept here until the test has ended.
    private readonly List<TextBlock> _targets = [];

    private List<T?> Follow<T>(AvaloniaObject source, AvaloniaProperty property)
    {
        var seen = new List<T?>(); var target = new TextBlock();
        target.PropertyChanged += (_, e) => { if (e.Property == Control.TagProperty) seen.Add((T?)e.NewValue); };
        target.Bind(Control.TagProperty, new Binding(property.Name) { Source = source });
        _targets.Add(target);
        return seen;
    }

    [AvaloniaFact]
    public void Text_bound_to_a_rating_follows_the_score()
    {
        var rating = new Rating { Value = 2 };
        var seen = Follow<string>(rating, Rating.ValueTextProperty);
        rating.Value = 3; rating.Maximum = 10; rating.ValueTextFormatter = value => $"{value} hearts";
        Assert.Equal(["2 of 5", "3 of 5", "3 of 10", "3 hearts"], seen);
    }

    [AvaloniaFact]
    public void Buttons_bound_to_a_stepper_and_a_code_field_follow_them()
    {
        var steps = new Timeline { Mode = TimelineMode.Stepper, Items = { new TimelineItem(), new TimelineItem() } };
        var next = Follow<object>(steps, Timeline.CanGoNextProperty); var back = Follow<object>(steps, Timeline.CanGoBackProperty);
        steps.CurrentIndex = 1; steps.Items.Add(new TimelineItem());
        Assert.Equal([true, false, true], next); Assert.Equal([false, true], back);

        var code = new OtpField { Length = 3 };
        var complete = Follow<object>(code, OtpField.IsCompleteProperty);
        code.Text = "12"; code.Text = "123"; code.Text = "";
        Assert.Equal([false, true, false], complete);
    }

    [AvaloniaFact]
    public void A_validation_summary_takes_a_title_of_its_own()
    {
        var name = new TextField(); Rules.SetRule(name, "required");
        var summary = new ValidationSummary { Title = "Before we can file this" };
        var form = new Form { Content = new StackPanel { Children = { name, summary } } };
        using var person = new Person(form);
        form.Validate();
        Assert.Equal("Before we can file this", summary.Title);
        summary.Title = null;
        Assert.Equal("1 thing needs fixing", summary.Title);
    }

    [AvaloniaTheory]
    [InlineData(InputMode.Pointer)]
    [InlineData(InputMode.Touch)]
    public void Fields_side_by_side_are_equally_tall(InputMode mode)
    {
        var date = new DateTimeField { UseCalendar = true }; var wheels = new DateTimeField(); var time = new TimeField();
        var panel = new StackPanel { Children = { date, wheels, time } };
        MillworkAdaptive.SetInputMode(panel, mode);
        using var person = new Person(panel);
        var wanted = (double)Application.Current!.FindResource(mode == InputMode.Touch ? "MillworkTouchTargetMin" : "MillworkControlHeightMd")!;
        double Box(Control field) => field.GetVisualDescendants().OfType<Control>().First(part => part is CalendarDatePicker or DatePicker or TimePicker && part.IsVisible).Bounds.Height;
        Assert.Equal([wanted, wanted, wanted], new[] { Box(date), Box(wheels), Box(time) });
    }

    [AvaloniaFact]
    public void Step_buttons_do_not_make_a_number_field_taller()
    {
        var plain = new NumericField { Value = 1 }; var steps = new NumericField { Value = 1, ShowStepButtons = true };
        using var person = new Person(new StackPanel { HorizontalAlignment = HorizontalAlignment.Left, Width = 240, Children = { plain, steps } });
        Assert.Equal(plain.Bounds.Height, steps.Bounds.Height);
        person.Press(steps.GetVisualDescendants().OfType<Avalonia.Controls.Button>().Single(button => Equals(button.Content, "+") || Avalonia.Automation.AutomationProperties.GetName(button) == "Increase"));
        Assert.Equal(2, steps.Value);
    }

    [AvaloniaFact]
    public void A_date_that_can_be_typed_shows_how()
    {
        var field = new DateTimeField { UseTextEntry = true, DateFormat = "dd/MM/yyyy" };
        using var person = new Person(field);
        Assert.Equal("Type it, such as 31/12/2026", field.GetVisualDescendants().OfType<TextField>().Single(entry => entry.Name == "PART_TextEntry").Watermark);
        MillworkPreferences.SetStrings(field, new MillworkStrings { TypeExample = "Zum Beispiel {0}" });
        field.DateFormat = "dd.MM.yyyy";
        Assert.Equal("Zum Beispiel 31.12.2026", field.GetVisualDescendants().OfType<TextField>().Single(entry => entry.Name == "PART_TextEntry").Watermark);
    }
}
