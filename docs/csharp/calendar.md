# Calendar Class

A month at a glance that stays on the page, for choosing a day, several days or a range, with markers for busy days.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class Calendar : TemplatedControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [Calendar](/csharp/calendar)

<!-- inherits Avalonia.Controls.Primitives.TemplatedControl -->

## Examples

```csharp
using Millwork.Controls;

var calendar = new Calendar
{
    SelectionMode = DateSelectionMode.Range,
    Minimum = DateTimeOffset.Now,
    ShowWeekNumbers = true,
};
calendar.Markers.Add(new CalendarMarker(DateTimeOffset.Now.AddDays(3), label: "Dentist"));
calendar.SelectionChanged += (_, _) => Update(calendar.RangeStart, calendar.RangeEnd);
```

## Remarks

`CalendarMarker` has `Date`, `Brush` and `Label` properties. `DateSelectionMode` is `Single`, `Multiple`, `Range` or `None`. The enum is named `DateSelectionMode`, not `CalendarSelectionMode`, so it does not clash with the one in `Avalonia.Controls`.

## Constructors

| Name | Description |
| --- | --- |
| `Calendar()` | Creates a calendar. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `DateFilterProperty` | `StyledProperty<Func<DateTimeOffset, bool>?>` | Identifies the `DateFilter` property. |
| `DisabledDatesProperty` | `DirectProperty<Calendar, IList<DateTimeOffset>>` | Identifies the `DisabledDates` property. |
| `DisplayDateProperty` | `StyledProperty<DateTimeOffset?>` | Identifies the `DisplayDate` property. |
| `FirstDayOfWeekProperty` | `StyledProperty<DayOfWeek>` | Identifies the `FirstDayOfWeek` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `MarkersProperty` | `DirectProperty<Calendar, IList<CalendarMarker>>` | Identifies the `Markers` property. |
| `MaximumProperty` | `StyledProperty<DateTimeOffset?>` | Identifies the `Maximum` property. |
| `MinimumProperty` | `StyledProperty<DateTimeOffset?>` | Identifies the `Minimum` property. |
| `RangeEndProperty` | `StyledProperty<DateTimeOffset?>` | Identifies the `RangeEnd` property. |
| `RangeStartProperty` | `StyledProperty<DateTimeOffset?>` | Identifies the `RangeStart` property. |
| `SelectedDateProperty` | `StyledProperty<DateTimeOffset?>` | Identifies the `SelectedDate` property. |
| `SelectedDatesProperty` | `DirectProperty<Calendar, IList<DateTimeOffset>>` | Identifies the `SelectedDates` property. |
| `SelectionModeProperty` | `StyledProperty<DateSelectionMode>` | Identifies the `SelectionMode` property. |
| `ShowOutsideDaysProperty` | `StyledProperty<bool>` | Identifies the `ShowOutsideDays` property. |
| `ShowTodayButtonProperty` | `StyledProperty<bool>` | Identifies the `ShowTodayButton` property. |
| `ShowWeekNumbersProperty` | `StyledProperty<bool>` | Identifies the `ShowWeekNumbers` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `DateFilter` | `Func<DateTimeOffset, bool>?` | A rule for the days that can be chosen: return false for a day that cannot, such as every weekend. It is asked once for each shown day. |
| `DisabledDates` | `IList<DateTimeOffset>` | Days that cannot be chosen, such as holidays or days that are fully booked. Edit this list, or bind one of your own. |
| `DisplayDate` | `DateTimeOffset?` | Any date in the month being shown. Unset, the calendar shows the month of the chosen day, or this month. Binds two-way. |
| `FirstDayOfWeek` | `DayOfWeek` | The day each week starts on. It defaults to the current culture's. |
| `IsReadOnly` | `bool` | Shows the dates and the current choice but ignores the pointer and keyboard. Bindings and code can still change it. |
| `Markers` | `IList<CalendarMarker>` | Days that have something on them. Each shows up to three dots under its number. Edit this list, or bind one of your own. |
| `Maximum` | `DateTimeOffset?` | The latest day that can be chosen. Later days are shown dimmed. |
| `Minimum` | `DateTimeOffset?` | The earliest day that can be chosen. Earlier days are shown dimmed. |
| `RangeEnd` | `DateTimeOffset?` | The last day of the range. It is empty while the first day has been chosen and the last has not. Binds two-way. |
| `RangeStart` | `DateTimeOffset?` | The first day of the range in `Range` mode. Binds two-way. |
| `SelectedDate` | `DateTimeOffset?` | The chosen day in `Single` mode. Binds two-way. Any time of day it carries is kept. |
| `SelectedDates` | `IList<DateTimeOffset>` | The days chosen in `Multiple` mode. Edit this list, or bind one of your own. |
| `SelectionMode` | [`DateSelectionMode`](/csharp/date-selection-mode) | How days are chosen: one, several, a range, or none. The default is `Single`. |
| `ShowOutsideDays` | `bool` | Shows the last days of the month before and the first days of the month after, dimmed, to fill the first and last weeks. The default is `true`. |
| `ShowTodayButton` | `bool` | Adds a Today button below the days that shows this month and, when it can be chosen, chooses today in single mode. |
| `ShowWeekNumbers` | `bool` | Adds a column of ISO week numbers before the days. |
| `Size` | [`ControlSize`](/csharp/control-size) | Size of the day cells and their text. The default is `Medium`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `ClearSelection()` | `void` | Clears the chosen day, days or range. |
| `GoToToday()` | `void` | Shows today's month and, in single mode, chooses today when it can be chosen. |
| `IsSelectable(DateTimeOffset)` | `bool` | Whether a day can be chosen: inside `Minimum` and `Maximum`, not disabled, and allowed by `DateFilter`. |

::: details Declarations
```csharp
public void ClearSelection();
public void GoToToday();
public bool IsSelectable(DateTimeOffset date);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `SelectionChanged` | `EventArgs` | Raised when the chosen day, days or range changes, by the person or by code. |

## See also

- [Calendar component](/components/calendar)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
