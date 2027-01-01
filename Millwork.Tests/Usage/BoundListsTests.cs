using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Headless.XUnit;
using Avalonia.Markup.Xaml;
using Millwork.Controls;
using Xunit;
using Avalonia.VisualTree;
using Calendar = Millwork.Controls.Calendar;

namespace Millwork.Tests.Usage;

/// <summary>Lists that hold an app's data come from its view model, so they have to be bindable.</summary>
public class BoundListsTests
{
    private static readonly DateTimeOffset Day = new(2026, 11, 18, 0, 0, 0, TimeSpan.Zero);
    private static Control DayCell(Calendar calendar, int day) => calendar.GetVisualDescendants().OfType<TextBlock>().Where(text => text.Text == day.ToString()).OrderByDescending(text => text.Opacity).First();

    [AvaloniaFact]
    public void Every_list_of_data_takes_a_list_from_a_view_model()
    {
        // These are filled by code or by the control itself, never from a view model.
        string[] fine = ["Calendar", "DateTimeField", "TimeField", "MeterGroup", "Autocomplete", "CartesianChartBase", "CommandPalette"];
        foreach (var name in fine)
        {
            var type = typeof(Calendar).Assembly.GetType($"Millwork.Controls.{name}")!;
            var lists = type.GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.DeclaredOnly)
                .Where(p => p.Name != "Shortcuts" && typeof(System.Collections.IEnumerable).IsAssignableFrom(p.PropertyType) && p.PropertyType != typeof(string) && p.PropertyType.IsGenericType && p.PropertyType.GetGenericTypeDefinition() == typeof(IList<>)).ToArray();
            Assert.NotEmpty(lists);
            Assert.All(lists, p => { Assert.True(p.CanWrite, $"{name}.{p.Name}"); Assert.NotNull(type.GetField(p.Name + "Property")); });
        }
    }

    [AvaloniaFact]
    public void A_calendar_shares_the_chosen_days_with_a_view_model()
    {
        var mine = new ObservableCollection<DateTimeOffset> { Day };
        var calendar = new Calendar { SelectionMode = DateSelectionMode.Multiple, DisplayDate = Day };
        calendar.Bind(Calendar.SelectedDatesProperty, new Binding { Source = mine });
        using var person = new Person(calendar);
        var raised = 0; calendar.SelectionChanged += (_, _) => raised++;

        person.Press(DayCell(calendar, 20));
        Assert.Equal([18, 20], mine.Select(d => d.Day)); Assert.Equal(1, raised);
        mine.RemoveAt(0); Assert.Equal(2, raised); Person.Settle();
        person.Press(DayCell(calendar, 20)); Assert.Empty(mine);
    }

    [AvaloniaFact]
    public void A_plain_list_works_as_well()
    {
        var mine = new List<DateTimeOffset>(); var raised = 0;
        var calendar = new Calendar { SelectionMode = DateSelectionMode.Multiple, DisplayDate = Day, SelectedDates = mine };
        using var person = new Person(calendar);
        calendar.SelectionChanged += (_, _) => raised++;
        person.Press(DayCell(calendar, 12));
        Assert.Equal(12, Assert.Single(mine).Day); Assert.Equal(1, raised);
    }

    [AvaloniaFact]
    public void Days_and_times_that_are_taken_come_from_a_view_model()
    {
        var full = new ObservableCollection<DateTimeOffset> { Day };
        var calendar = new Calendar { DisabledDates = full }; Assert.False(calendar.IsSelectable(Day));
        full.Clear(); Assert.True(calendar.IsSelectable(Day));

        var days = new ObservableCollection<DateTimeOffset>(); var field = new DateTimeField { SelectedDate = Day, ExcludedDates = days };
        days.Add(Day); Assert.Null(field.SelectedDate);
        var times = new ObservableCollection<TimeSpan>(); var time = new TimeField { SelectedTime = new(9, 0, 0), ExcludedTimes = times };
        times.Add(new(9, 0, 0)); Assert.Null(time.SelectedTime);
    }

    [AvaloniaFact]
    public void A_meter_follows_a_list_and_the_items_in_it()
    {
        var shares = new ObservableCollection<MeterItem> { new("Bags", 20) };
        var meter = new MeterGroup { Items = shares }; var total = new TextBlock(); total.Bind(Control.TagProperty, new Binding("Total") { Source = meter });
        using var person = new Person(new StackPanel { Children = { meter, total } });
        Assert.Equal(20d, total.Tag);
        shares.Add(new("Hats", 5)); Assert.Equal(25d, total.Tag);
        shares[0].Value = 30; Assert.Equal(35d, total.Tag);
        var gone = shares[1]; shares.RemoveAt(1); gone.Value = 99; Assert.Equal(30d, total.Tag);
    }

    [AvaloniaFact]
    public void The_choices_of_an_autocomplete_are_shared()
    {
        var chosen = new ObservableCollection<object>();
        var field = new Autocomplete { IsMultiple = true, ItemsSource = new[] { "Tuba", "Duck" }, SelectedItems = chosen };
        using var person = new Person(field);
        field.Select("Tuba"); Assert.Equal(["Tuba"], chosen);
        chosen.Add("Duck"); Assert.False(field.Select("Duck"));
        field.Remove("Tuba"); Assert.Equal(["Duck"], chosen);
    }

    [AvaloniaFact]
    public void Clearing_the_binding_gives_the_control_a_list_of_its_own()
    {
        var calendar = new Calendar { SelectedDates = new List<DateTimeOffset> { Day } };
        calendar.SelectedDates = null!;
        Assert.Empty(calendar.SelectedDates); calendar.SelectedDates.Add(Day); Assert.Single(calendar.SelectedDates);
    }

    [AvaloniaFact]
    public void A_view_model_does_not_keep_a_calendar_alive()
    {
        var mine = new ObservableCollection<DateTimeOffset>(); var marks = new ObservableCollection<CalendarMarker> { new(Day, null, "Van") };
        var weak = Make(mine, marks);
        for (var i = 0; i < 5 && weak.IsAlive; i++) { GC.Collect(); GC.WaitForPendingFinalizers(); }
        Assert.False(weak.IsAlive); GC.KeepAlive(mine); GC.KeepAlive(marks);

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        static WeakReference Make(IList<DateTimeOffset> days, IList<CalendarMarker> marks) => new(new Calendar { SelectedDates = days, Markers = marks });
    }

    [AvaloniaFact]
    public void Numbers_and_texts_are_written_in_XAML()
    {
        var chart = AvaloniaRuntimeXamlLoader.Parse<LineChart>("""
            <mw:LineChart xmlns="https://github.com/avaloniaui" xmlns:mw="urn:millwork" StrokeDashArray="4,2" CategoryLabels="Mon, Tue, Wed">
              <mw:LineChart.Series><mw:ChartSeries Label="Found" Values="1, 2.5, NaN" /></mw:LineChart.Series>
              <mw:LineChart.ValueAxis><mw:ChartAxis Ticks="0,5,10" /></mw:LineChart.ValueAxis>
            </mw:LineChart>
            """);
        Assert.Equal([4d, 2d], chart.StrokeDashArray); Assert.Equal(["Mon", "Tue", "Wed"], chart.CategoryLabels);
        Assert.Equal([1d, 2.5, double.NaN], chart.Series[0].Values); Assert.Equal([0d, 5, 10], chart.ValueAxis!.Ticks!);
        Assert.Equal([3d, 1], AvaloniaRuntimeXamlLoader.Parse<Sparkline>("""<mw:Sparkline xmlns:mw="urn:millwork" Values="3,1" />""").Values!);
        Assert.Equal(["Often", "Heavy"], AvaloniaRuntimeXamlLoader.Parse<RadarChart>("""<mw:RadarChart xmlns:mw="urn:millwork" Labels="Often,Heavy" />""").Labels);
    }
}
