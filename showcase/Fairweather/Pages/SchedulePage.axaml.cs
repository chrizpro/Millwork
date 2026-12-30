using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;
using Fairweather.Controls;
using Fairweather.Data;
using Fairweather.Sky;
using Fairweather.Themes;

namespace Fairweather.Pages;

public partial class SchedulePage : SkyPage
{
    private static readonly (double Hour, string Name, string Glyph, string Note)[] Day =
    [
        (6, "Dawn", "sunrise", "Mist, lightly combed"), (9.5, "Morning", "cloud-sun", "Loaves on the rise"), (12.5, "Noon", "sun", "Full sun, no returns"),
        (17.4, "Golden hour", "sunset", "All hands"), (19.6, "Dusk", "moon", "Put the blue away"), (22.8, "Night", "moon-star", "Stars, individually"),
    ];
    private readonly Weather _weather = Weather.Current;
    private readonly List<WeatherOrder> _orders = Records.Orders();

    public SchedulePage()
    {
        DataContext = _weather;
        InitializeComponent();

        foreach (var step in Day)
            Today.Items.Add(new TimelineItem { Header = step.Name, Time = Controls.Convert.ClockText(step.Hour), Content = new TextBlock { Text = step.Note, Classes = { "muted", "small" } }, Marker = new Glyph { Kind = step.Glyph, Size = 16 } });
        Today.CurrentIndex = Nearest(); Today.CurrentChanged += (_, e) => { _weather.Hour = Day[e.Index].Hour; Steps(); };
        Earlier.Click += (_, _) => Today.Back(); Later.Click += (_, _) => { if (!Today.Next()) Today.MoveTo(0); };
        Steps();

        var wardrobe = Wardrobe.Current;
        foreach (var day in _orders.GroupBy(o => o.Due.Date))
        {
            var loud = day.Any(o => o.Recipe.Thunder > 0);
            Month.Markers.Add(new CalendarMarker(new DateTimeOffset(day.Key, TimeSpan.Zero), wardrobe.Brush(loud ? "SkyRose" : "SkyTeal"), $"{day.Count()} deliveries{(loud ? ", one of them loud" : "")}"));
        }
        Month.DisplayDate = Records.Today; Month.SelectedDate = Records.Today; Month.Minimum = Records.Today.AddDays(-40); Month.Maximum = Records.Today.AddDays(60);
        Month.DateFilter = date => date.DayOfWeek != DayOfWeek.Sunday;
        Month.SelectionChanged += (_, _) => ShowDay();
        Choose.SelectionChanged += (_, _) => { Month.ClearSelection(); Month.SelectionMode = Choose.SelectedIndex switch { 1 => DateSelectionMode.Multiple, 2 => DateSelectionMode.Range, _ => DateSelectionMode.Single }; ShowDay(); };
        ShowDay();

        Nights.Value = new DateRange(Records.Today.AddDays(5), Records.Today.AddDays(9));
        Nights.Start.Label = "First night"; Nights.End.Label = "Last night"; Nights.Start.MinDate = Records.Today; Nights.Start.UseCalendar = Nights.End.UseCalendar = true;
        Nights.Start.UseTextEntry = Nights.End.UseTextEntry = Hours.Start.UseTextEntry = Hours.End.UseTextEntry = false;
        Nights.IsRangeUnavailable = range => range.Start <= Records.Today.AddDays(20) && range.End >= Records.Today.AddDays(18);
        Hours.Value = new TimeRange(TimeSpan.FromHours(20), TimeSpan.FromHours(5)); Hours.Start.Label = "From"; Hours.End.Label = "Until"; Hours.Start.Is24Hour = Hours.End.Is24Hour = true;
        foreach (var name in new[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" })
        {
            var chip = new Chip { Content = name, IsSelectable = true, IsChecked = name == "Sun", Size = ControlSize.Large, Margin = new Thickness(0, 0, 8, 8) };
            chip.IsCheckedChanged += (_, _) => Price(); Weekdays.Children.Add(chip);
        }
        Nights.PropertyChanged += (_, e) => { if (e.Property == DateRangeField.ValueProperty || e.Property == DateRangeField.ErrorTextProperty) Price(); };
        Hours.PropertyChanged += (_, e) => { if (e.Property == TimeRangeField.ValueProperty) Price(); };
        Book.Click += (_, _) => Shell.Current?.Say($"Booked. {_weather.Name} it is.", actionText: "Look up", action: () => Shell.Current.GoTo("sky"));
        Price();

        foreach (var (day, i) in new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" }.Select((d, i) => (d, i)))
            Week.Items.Add(new Tab { Header = day, Content = Sketch(i) });
    }

    private int Nearest() { var hour = _weather.Hour; return Enumerable.Range(0, Day.Length).MinBy(i => Math.Abs(Day[i].Hour - hour)); }

    private void Steps() { Earlier.IsEnabled = Today.CanGoBack; Later.Content = Today.CanGoNext ? "Later today" : "Tomorrow"; }

    private void ShowDay()
    {
        var days = Month.SelectionMode switch
        {
            DateSelectionMode.Range when Month.RangeStart is { } a => Enumerable.Range(0, ((Month.RangeEnd ?? a) - a).Days + 1).Select(i => a.AddDays(i).Date).ToHashSet(),
            DateSelectionMode.Multiple => Month.SelectedDates.Select(d => d.Date).ToHashSet(),
            _ => Month.SelectedDate is { } one ? [one.Date] : [],
        };
        var due = _orders.Where(o => days.Contains(o.Due.Date)).OrderBy(o => o.Due).ToList();
        DayTitle.Text = days.Count switch { 0 => "Pick a day", 1 => days.First().ToString("dddd, d MMMM", CultureInfo.InvariantCulture), _ => $"{days.Count} days, {due.Count} deliveries" };
        DayList.Items.Clear();
        foreach (var part in due.GroupBy(o => o.Due.Hour < 12 ? "Before noon" : o.Due.Hour < 17 ? "Afternoon" : "Evening"))
        {
            var section = new ListSection { Header = part.Key };
            foreach (var order in part)
                section.Items.Add(new ListItem { Content = order.Weather, SupportingText = $"{order.Client.Name}, {order.Place}", LeadingContent = new Glyph { Kind = order.Glyph, Size = 20 }, Value = order.Due.ToString("HH:mm", CultureInfo.InvariantCulture), HasDivider = true });
            DayList.Items.Add(section);
        }
    }

    private void Price()
    {
        var skipped = Weekdays.Children.OfType<Chip>().Where(c => c.IsChecked == true).Select(c => (string)c.Content!).ToHashSet();
        var valid = string.IsNullOrEmpty(Nights.ValidationMessage) && Nights.Value is { Start: not null, End: not null };
        Book.IsEnabled = valid;
        if (!valid) { Quote.Text = "Choose the days first. The 6th to the 8th of July are taken by a regatta."; return; }
        var nights = Enumerable.Range(0, (Nights.Value.End!.Value - Nights.Value.Start!.Value).Days + 1).Count(i => !skipped.Contains(Nights.Value.Start.Value.AddDays(i).ToString("ddd", CultureInfo.InvariantCulture)));
        Quote.Text = nights == 0 ? "You have skipped every day. That one is free." : $"{nights} nights of {_weather.Name.ToLowerInvariant()}, for {nights * 185:N0} altogether. Puddles stay with you.";
    }

    private static Control Sketch(int day)
    {
        (string Time, string Head, string Body, string Glyph, TimelineVariant Variant)[][] days =
        [
            [("07:30", "Shake out the clouds", "Outdoors, please. The office still has some.", "cloud", TimelineVariant.Neutral), ("11:00", "Kite Club, wind delivery", "They would like it from behind this time.", "wind", TimelineVariant.Primary), ("16:00", "Polish the sun", "Only the front.", "sun", TimelineVariant.Warning)],
            [("09:00", "Thunder rehearsal", "Opera on the Lake. Bring earplugs, not opinions.", "cloud-lightning", TimelineVariant.Danger), ("14:15", "Moss Museum", "Top up the damp.", "droplets", TimelineVariant.Success)],
            [("06:10", "Dawn, extra pink", "For a client who is painting it.", "sunrise", TimelineVariant.Primary), ("13:00", "Lost umbrella count", "Current total: 412.", "umbrella", TimelineVariant.Neutral), ("20:40", "Stars out", "Check the one that flickers.", "sparkles", TimelineVariant.Warning)],
            [("10:00", "Vineyard, light rain", "South rows only. The north rows know why.", "cloud-drizzle", TimelineVariant.Success), ("15:30", "Frost training", "For new starters.", "snowflake", TimelineVariant.Primary)],
            [("08:00", "Rainbow maintenance", "Indigo is slipping again.", "rainbow", TimelineVariant.Warning), ("17:24", "Golden hour", "Every client wants this one.", "sunset", TimelineVariant.Primary)],
            [("All day", "Weekend weather", "Good until about ten minutes after you light the barbecue.", "flame", TimelineVariant.Danger)],
        ];
        var line = new Timeline { Alignment = TimelineAlignment.Alternate, ItemSpacing = 18, Margin = new Thickness(0, 20, 0, 0) };
        foreach (var (time, head, body, glyph, variant) in days[day])
            line.Items.Add(new TimelineItem { Header = head, Content = new TextBlock { Text = body, Classes = { "muted" } }, OppositeContent = new TextBlock { Text = time, Classes = { "h3" } }, Marker = new Glyph { Kind = glyph, Size = 15 }, Variant = variant });
        return line;
    }
}
