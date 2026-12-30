using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Validation;
using Fairweather.Data;
using Fairweather.Sky;

namespace Fairweather.Pages;

/// <summary>Refuses beige. An app's own rule works everywhere a built-in one does.</summary>
public sealed class NotBeigeRule : ValidationRule
{
    protected override bool IsValid(ValidationContext context) => context.Value is not string text || !text.Contains("beige", StringComparison.OrdinalIgnoreCase);
    protected override string DefaultMessage(ValidationContext context) => $"{context.FieldName} cannot be beige.";
}

public partial class NewOrderDialog : Dialog
{
    private static int _next = 7541;
    private readonly Action<WeatherOrder>? _placed;

    public NewOrderDialog() : this(null) { }

    public NewOrderDialog(Action<WeatherOrder>? placed)
    {
        _placed = placed;
        InitializeComponent();
        Kind.ItemsSource = WeatherRecipe.House;
        Who.ItemsSource = Records.Clients; Who.ItemLabelSelector = item => ((Client)item).Name; Who.ItemGroupSelector = item => ((Client)item).Kind;
        Who.SelectionCommitted += (_, e) => { if (e.Value is Client client && string.IsNullOrEmpty(Place.Text)) Place.Text = client.Place; };
        Day.MinDate = Records.Today; Day.IsDateUnavailable = date => date.DayOfWeek == DayOfWeek.Sunday;
        Day.HelperText = "We rest on Sundays, which is why Sundays are like that.";
        Day.Shortcuts.Add(new("Tomorrow", () => Records.Today.AddDays(1))); Day.Shortcuts.Add(new("In a week", () => Records.Today.AddDays(7)));
        Validation.AddRules(Place, new NotBeigeRule());
        Validation.AddRules(Reason, new RequiredIfRule { Condition = _ => Kind.SelectedItem is WeatherRecipe { Thunder: > 0 }, Message = "Thunder needs a reason. Spite is a reason." }, new NotBeigeRule());
        Validation.AddRules(Price, CustomRule.WithContext(context => context.Value is not double price || price >= 20, "Even a breeze costs 20."));
        // Checked with the depot, which takes a moment.
        Validation.AddRules(Email, new CustomAsyncRule(async (value, token) => { await Task.Delay(500, token); return value is not string text || !text.StartsWith("nobody@", StringComparison.OrdinalIgnoreCase); }, "Nobody has complained about you. Use another address.") { Debounce = TimeSpan.FromMilliseconds(400) });
        Dismiss.Click += (_, _) => Close();
        Submit.Click += async (_, _) => { Submit.IsLoading = true; await Form.SubmitAsync(); Submit.IsLoading = false; };
        Form.Submitted += (_, _) => Finish();
        Opening += (_, _) => Form.Reset();
    }

    protected override Type StyleKeyOverride => typeof(Dialog);

    private void Finish()
    {
        var recipe = (WeatherRecipe)Kind.SelectedItem!; var client = (Client)Who.SelectedItem!;
        _placed?.Invoke(new WeatherOrder
        {
            Number = _next++, Client = client, Recipe = recipe, Glyph = Records.GlyphFor(recipe), Due = Day.SelectedDate!.Value.Date + (Time.SelectedTime ?? TimeSpan.Zero),
            Pressure = [.. Enumerable.Range(0, 14).Select(i => 1000 + Math.Sin(i) * 6)], Place = Place.Text!, Price = (decimal)Price.Value, Drama = recipe.Thunder > 0 ? 5 : 2, Status = OrderStatus.Brewing, Progress = 4,
        });
        Close();
    }
}
