using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using AvaloniaControls.Kit.Controls;
using Calendar = AvaloniaControls.Kit.Controls.Calendar;
using CalendarMarker = AvaloniaControls.Kit.Controls.CalendarMarker;

namespace AvaloniaControls.Verification.Effects;

public static partial class Proofs
{
    private static IEnumerable<Proof> Dates() =>
    [
        P<Calendar>("DisabledDates", c => c.DisabledDates.Add(Day), see: s => s.Control.IsSelectable(Day)),
        P<Calendar>("IsReadOnly", c => c.IsReadOnly = true, when: s => s.Click("14"), see: s => s.Control.SelectedDate),
        P<Calendar>("Markers", c => c.Markers.Add(new CalendarMarker(Day, Brushes.Magenta, "Trip"))),
        P<Calendar>("Maximum", c => c.Maximum = Day.AddDays(-2), when: s => s.Click("14"), see: s => s.Control.SelectedDate),
        P<Calendar>("Minimum", c => c.Minimum = Day.AddDays(2), when: s => s.Click("14"), see: s => s.Control.SelectedDate),
        P<Calendar>("RangeEnd", c => c.RangeEnd = Day, c => { c.SelectionMode = DateSelectionMode.Range; c.RangeStart = Day.AddDays(-4); }),
        P<Calendar>("RangeStart", c => c.RangeStart = Day, c => c.SelectionMode = DateSelectionMode.Range),
        P<Calendar>("SelectedDates", c => c.SelectedDates.Add(Day), c => c.SelectionMode = DateSelectionMode.Multiple),
        P<Calendar>("SelectionMode", c => c.SelectionMode = DateSelectionMode.Multiple, when: s => { s.Click("14"); s.Click("15"); }, see: s => s.Control.SelectedDates.Count),

        P<DateTimeField>("DateFormat", c => c.DateFormat = "yyyy/MM/dd", Dated),
        P<DateTimeField>("DisableFuture", c => c.DisableFuture = true, Dated, see: s => s.Control.IsDateSelectable(DateTimeOffset.Now.AddYears(1))),
        P<DateTimeField>("DisablePast", c => c.DisablePast = true, Dated, see: s => s.Control.IsDateSelectable(DateTimeOffset.Now.AddYears(-1))),
        P<DateTimeField>("ExcludedDates", c => c.ExcludedDates.Add(Day), Dated, see: s => s.Control.IsDateSelectable(Day)),
        P<DateTimeField>("IsDateUnavailable", c => c.IsDateUnavailable = d => d.Day == 14, Dated, see: s => s.Control.IsDateSelectable(Day)),
        P<DateTimeField>("IsMonthUnavailable", c => c.IsMonthUnavailable = (_, m) => m == 10, Dated, see: s => s.Control.IsDateSelectable(Day)),
        P<DateTimeField>("IsYearUnavailable", c => c.IsYearUnavailable = y => y == 2026, Dated, see: s => s.Control.IsDateSelectable(Day)),
        P<DateTimeField>("MaxDate", c => c.MaxDate = Day.AddDays(-1), Dated, see: s => s.Control.IsDateSelectable(Day)),
        P<DateTimeField>("MinDate", c => c.MinDate = Day.AddDays(1), Dated, see: s => s.Control.IsDateSelectable(Day)),
        P<DateTimeField>("MaxYear", c => c.MaxYear = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero), see: s => s.All<DatePicker>().First().MaxYear.Year),
        P<DateTimeField>("MinYear", c => c.MinYear = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero), see: s => s.All<DatePicker>().First().MinYear.Year),
        P<DateTimeField>("FirstDayOfWeek", c => c.FirstDayOfWeek = DayOfWeek.Wednesday, Dated, see: s => s.All<CalendarDatePicker>().First().FirstDayOfWeek),
        P<DateTimeField>("Is24Hour", c => c.Is24Hour = !c.Is24Hour, c => { c.IncludeTime = true; c.SelectedDate = Day.AddHours(15); }),
        P<DateTimeField>("MinuteIncrement", c => c.MinuteIncrement = 15, c => c.IncludeTime = true, see: s => s.All<TimePicker>().First().MinuteIncrement),
        P<DateTimeField>("IsClearable", c => c.IsClearable = true, Dated),
        P<DateTimeField>("Placeholder", c => c.Placeholder = "When?", c => c.UseCalendar = true),
        P<DateTimeField>("PreserveInvalidValue", c => c.PreserveInvalidValue = true, Dated, s => s.Control.MinDate = Day.AddDays(1), s => s.Control.SelectedDate),
        P<DateTimeField>("ReferenceValue", c => c.ReferenceValue = Day.AddYears(-3), c => { c.UseCalendar = true; c.RequireConfirmation = true; }, s => s.Control.BeginEdit(), s => s.Control.DraftValue?.Year.ToString() + s.All<CalendarDatePicker>().FirstOrDefault()?.DisplayDate.Year),
        P<DateTimeField>("RequireConfirmation", c => c.RequireConfirmation = !c.RequireConfirmation, Dated, s => { s.Control.BeginEdit(); s.Settle(); }, see: s => s.Shows("PART_Accept")),
        P<DateTimeField>("Shortcuts", c => c.Shortcuts.Add(new PickerShortcut<DateTimeOffset>("My day", () => Day.AddDays(3))), Dated, see: s => s.Text()),
        R<DateTimeField>("DraftValue", c => c.DraftValue, s => { s.Control.BeginEdit(); s.Control.PreviewValue(Day.AddDays(3)); }, c => { Dated(c); c.RequireConfirmation = true; }),
        R<DateTimeField>("IsEditing", c => c.IsEditing, s => s.Control.BeginEdit(), c => { Dated(c); c.RequireConfirmation = true; }),
        R<DateTimeField>("ValidationReason", c => c.ValidationReason, s => { s.Control.PreserveInvalidValue = true; s.Control.MinDate = Day.AddDays(1); }, Dated),

        P<TimeField>("TimeFormat", c => c.TimeFormat = "HH.mm", c => { Timed(c); c.UseTextEntry = true; }),
        P<TimeField>("DigitalIncrement", c => c.DigitalIncrement = TimeSpan.FromHours(6), c => { Timed(c); c.UseDigitalList = true; }, see: s => s.Control.GetDigitalChoices().Count),
        P<TimeField>("ExcludedTimes", c => c.ExcludedTimes.Add(Noon), Timed, see: s => s.Control.IsTimeSelectable(Noon)),
        P<TimeField>("HideUnavailableTimes", c => c.HideUnavailableTimes = !c.HideUnavailableTimes, c => { Timed(c); c.UseDigitalList = true; c.MinTime = TimeSpan.FromHours(11); }, see: s => s.Control.GetDigitalChoices().Count),
        P<TimeField>("IsClearable", c => c.IsClearable = true, Timed),
        P<TimeField>("IsTimeUnavailable", c => c.IsTimeUnavailable = t => t == Noon, Timed, see: s => s.Control.IsTimeSelectable(Noon)),
        P<TimeField>("MaxTime", c => c.MaxTime = TimeSpan.FromHours(11), Timed, see: s => s.Control.IsTimeSelectable(Noon)),
        P<TimeField>("MinTime", c => c.MinTime = TimeSpan.FromHours(13), Timed, see: s => s.Control.IsTimeSelectable(Noon)),
        P<TimeField>("MinuteIncrement", c => c.MinuteIncrement = 15, Timed, see: s => s.All<TimePicker>().First().MinuteIncrement),
        P<TimeField>("PreserveInvalidValue", c => c.PreserveInvalidValue = true, Timed, s => s.Control.MinTime = TimeSpan.FromHours(13), s => s.Control.SelectedTime),
        P<TimeField>("ReferenceValue", c => c.ReferenceValue = TimeSpan.FromHours(5), c => c.UseTextEntry = true, s => s.Focus(s.Find<TextField>()).Press(Key.Up), s => s.Control.DraftValue),
        P<TimeField>("RequireConfirmation", c => c.RequireConfirmation = !c.RequireConfirmation, Timed, s => { s.Control.BeginEdit(); s.Settle(); }, see: s => s.Shows("PART_Accept")),
        P<TimeField>("Shortcuts", c => c.Shortcuts.Add(new PickerShortcut<TimeSpan>("Lunch", () => Noon)), Timed, see: s => s.Text()),
        R<TimeField>("ClockIdentifier", c => c.ClockIdentifier, s => s.Control.Is24Hour = !s.Control.Is24Hour),
        R<TimeField>("DraftValue", c => c.DraftValue, s => { s.Control.BeginEdit(); s.Control.PreviewValue(TimeSpan.FromHours(9)); }, c => { Timed(c); c.RequireConfirmation = true; }),
        R<TimeField>("IsEditing", c => c.IsEditing, s => s.Control.BeginEdit(), c => { Timed(c); c.RequireConfirmation = true; }),
        R<TimeField>("ValidationReason", c => c.ValidationReason, s => { s.Control.PreserveInvalidValue = true; s.Control.MinTime = TimeSpan.FromHours(13); }, Timed),

        P<DateRangeField>("AllowOpenEnded", c => c.AllowOpenEnded = true, when: s => { s.Control.Start.SelectedDate = Day; s.Control.Accept(); }, see: s => s.Control.Value.Start),
        P<DateRangeField>("IsRangeUnavailable", c => c.IsRangeUnavailable = r => r.Start == Day, when: s => { Fill(s.Control.Start, s.Control.End, 2); s.Control.Accept(); }, see: s => s.Control.Value.Start),
        P<DateRangeField>("MinimumDuration", c => c.MinimumDuration = TimeSpan.FromDays(5), when: s => { Fill(s.Control.Start, s.Control.End, 2); s.Control.Accept(); }, see: s => s.Control.Value.Start),
        P<DateRangeField>("MaximumDuration", c => c.MaximumDuration = TimeSpan.FromDays(1), when: s => { Fill(s.Control.Start, s.Control.End, 2); s.Control.Accept(); }, see: s => s.Control.Value.Start),
        P<DateRangeField>("IsReadOnly", c => c.IsReadOnly = true, when: s => { Fill(s.Control.Start, s.Control.End, 2); s.Control.Accept(); }, see: s => s.Control.Value.Start),
        R<DateRangeField>("Start", c => c.Start.SelectedDate, s => s.Control.Value = new DateRange(Day, Day.AddDays(1))),
        R<DateRangeField>("End", c => c.End.SelectedDate, s => s.Control.Value = new DateRange(Day, Day.AddDays(1))),
        R<DateRangeField>("ValidationMessage", c => c.ValidationMessage, s => { Fill(s.Control.Start, s.Control.End, -2); s.Control.Accept(); }),

        P<DateTimeRangeField>("MinimumDuration", c => c.MinimumDuration = TimeSpan.FromDays(5), when: s => { Fill(s.Control.Start, s.Control.End, 2); s.Control.Accept(); }, see: s => s.Control.Value.Start),
        P<DateTimeRangeField>("MaximumDuration", c => c.MaximumDuration = TimeSpan.FromDays(1), when: s => { Fill(s.Control.Start, s.Control.End, 2); s.Control.Accept(); }, see: s => s.Control.Value.Start),
        P<DateTimeRangeField>("IsReadOnly", c => c.IsReadOnly = true, when: s => { Fill(s.Control.Start, s.Control.End, 2); s.Control.Accept(); }, see: s => s.Control.Value.Start),
        R<DateTimeRangeField>("Start", c => c.Start.SelectedDate, s => s.Control.Value = new DateTimeRange(Day, Day.AddDays(1))),
        R<DateTimeRangeField>("End", c => c.End.SelectedDate, s => s.Control.Value = new DateTimeRange(Day, Day.AddDays(1))),
        R<DateTimeRangeField>("ValidationMessage", c => c.ValidationMessage, s => { Fill(s.Control.Start, s.Control.End, -2); s.Control.Accept(); }),

        P<TimeRangeField>("AllowOvernight", c => c.AllowOvernight = false, when: s => { FillTimes(s, 22, 6); s.Control.Accept(); }, see: s => s.Control.Value.Start),
        P<TimeRangeField>("MinimumDuration", c => c.MinimumDuration = TimeSpan.FromHours(5), when: s => { FillTimes(s, 9, 11); s.Control.Accept(); }, see: s => s.Control.Value.Start),
        P<TimeRangeField>("MaximumDuration", c => c.MaximumDuration = TimeSpan.FromHours(1), when: s => { FillTimes(s, 9, 11); s.Control.Accept(); }, see: s => s.Control.Value.Start),
        P<TimeRangeField>("IsReadOnly", c => c.IsReadOnly = true, when: s => { FillTimes(s, 9, 11); s.Control.Accept(); }, see: s => s.Control.Value.Start),
        R<TimeRangeField>("Start", c => c.Start.SelectedTime, s => s.Control.Value = new TimeRange(Noon, Noon)),
        R<TimeRangeField>("End", c => c.End.SelectedTime, s => s.Control.Value = new TimeRange(Noon, Noon)),
        R<TimeRangeField>("ValidationMessage", c => c.ValidationMessage, s => { s.Control.Start.SelectedTime = Noon; s.Control.Accept(); }),
    ];

    private static readonly TimeSpan Noon = TimeSpan.FromHours(12);
    private static void Dated(DateTimeField field) { field.UseCalendar = true; field.SelectedDate = Day; }
    private static void Timed(TimeField field) => field.SelectedTime = Noon;
    private static void Fill(DateTimeField start, DateTimeField end, int days) { start.SelectedDate = Day; end.SelectedDate = Day.AddDays(days); }
    private static void FillTimes(Scene<TimeRangeField> scene, int from, int to) { scene.Control.Start.SelectedTime = TimeSpan.FromHours(from); scene.Control.End.SelectedTime = TimeSpan.FromHours(to); }
}
