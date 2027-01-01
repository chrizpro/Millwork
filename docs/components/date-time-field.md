# Date and Time Field

## Overview

A field for a date, or for a date and a time. People press it and choose the date from wheels or a calendar. They can also type it, if you allow that.

For a time without a date, use a [Time Field](/components/time-field). For a period, use
[Temporal Ranges](/components/temporal-ranges). To show a month on the page, use a [Calendar](/components/calendar).

## Examples

### Basic use

<Example
  example="date-time-field"
  poster="/snapshots/fig-date-time-field-light.png"
  posterDark="/snapshots/fig-date-time-field-dark.png"
  :height="700"
  caption="Press a field to open its wheels. Turn on Include the time to add a time picker." />

```xml
<!-- A date -->
<mw:DateTimeField Label="Due date" SelectedDate="{Binding Due}" ErrorText="{Binding DueError}" />

<!-- A date and a time -->
<mw:DateTimeField Label="Appointment" IncludeTime="True" MinuteIncrement="15"
                  SelectedDate="{Binding Appointment}" />
```

`SelectedDate` binds two-way and is null when nothing is chosen. Set `UseCalendar="True"` for a calendar in place of the wheels, and
`UseTextEntry="True"` to let people type.

### Date and time

With `IncludeTime="True"`, `SelectedDate` has the time as well. Changing the date keeps the time, and the other way round. When people
choose a time first, the date becomes `ReferenceValue`, or today. When they choose a date first, the time is that of `ReferenceValue`, or 00:00.

`Is24Hour` and `MinuteIncrement` change the choice of times.

### Which dates can be chosen

<Example example="date-time-field"
  poster="/snapshots/fig-date-time-field-constraints-light.png"
  posterDark="/snapshots/fig-date-time-field-constraints-dark.png"
  :height="700"
  caption="Try date bounds, weekend exclusions, clear actions, and read-only." />

```csharp
var date = new DateTimeField
{
    Label = "Appointment",
    UseCalendar = true,
    IncludeTime = true,
    MinDate = new DateTimeOffset(2026, 10, 1, 0, 0, 0, TimeSpan.Zero),
    MaxDate = new DateTimeOffset(2026, 12, 31, 0, 0, 0, TimeSpan.Zero),
    IsDateUnavailable = day => day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday,
    IsClearable = true,
};
date.ExcludedDates.Add(new DateTimeOffset(2026, 11, 26, 0, 0, 0, TimeSpan.Zero));
```

- `MinDate` and `MaxDate` are the first and last day. `DisablePast` and `DisableFuture` do it from today.
- `ExcludedDates` lists single days. `IsDateUnavailable` decides for each day. If its answer can change, call
  `RefreshConstraints()` when it does.
- These look at the day only, not at the time.

A calendar disables the days that cannot be chosen. The wheels show them, and explain it when people confirm one.

When a limit changes and the chosen date no longer fits, the field empties. Set `PreserveInvalidValue="True"` to keep the
date and show an error.

## Usage notes

- **To add choices such as Today or Next week**, fill `Shortcuts`.
- **To ask for confirmation**, set `RequireConfirmation="True"`. The picker then has Apply and Cancel buttons.
- **For another way to write the date**, set `DateFormat`, such as `yyyy-MM-dd`.
- **Time zones.** A date from the calendar is midnight UTC, unless `IncludeTime` is on. The field does not convert between time zones.
- Label, helper text and errors work as in a [Text Field](/components/text-field).

### Not in this version

On a phone, the picker opens in a popup and not in a sheet.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`DateTimeField`](/csharp/date-time-field) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `DateFormat` | `string?` | `null` | Custom .NET date format, or null for the culture's short format (plus its short time when `IncludeTime` is on). |
| `DisableFuture` | `bool` | `false` | Makes days after today unavailable. |
| `DisablePast` | `bool` | `false` | Makes days before today unavailable. |
| `DraftValue` | `DateTimeOffset?` | `null` | The date being chosen, before it is accepted. Read-only. |
| `ErrorText` | `string?` | `null` | Validation message. Non-empty switches to the error appearance and replaces HelperText. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `ExcludedDates` | `IList<DateTimeOffset>` | empty | Unavailable calendar dates; collection changes refresh constraints. |
| `FirstDayOfWeek` | `DayOfWeek` | `Sunday` | First weekday in calendar mode. |
| `HelperText` | `string?` | `null` | Guidance below the picker. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `IncludeTime` | `bool` | `false` | Adds a time picker under the date, so `SelectedDate` carries the time of day too. |
| `Is24Hour` | `bool` | `false` | Uses a 24-hour clock for the time picker instead of AM and PM. |
| `IsClearable` | `bool` | `false` | Offers a button to clear the selected date. |
| `IsDateUnavailable` | `Func<DateTimeOffset, bool>?` | `null` | Returns true for a date that cannot be selected, such as a weekend. Call RefreshConstraints after external rule data changes. |
| `IsEditing` | `bool` | `false` | Whether a draft is in progress. Read-only. |
| `IsMonthUnavailable` | `Func<int, int, bool>?` | `null` | Decides which months cannot be chosen, given the year and the month. |
| `IsReadOnly` | `bool` | `false` | Prevents user edits while allowing application bindings to update the displayed value. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `IsYearUnavailable` | `Func<int, bool>?` | `null` | Decides which years cannot be chosen. |
| `Label` | `string?` | `null` | Caption above the picker. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `MaxDate` | `DateTimeOffset?` | `null` | Inclusive latest date. Only the local calendar date is compared. |
| `MaxYear` | `DateTimeOffset` | `12/31/2100 00:00:00 +00:00` | The latest year offered. |
| `MinDate` | `DateTimeOffset?` | `null` | Inclusive earliest date. Only the local calendar date is compared. |
| `MinuteIncrement` | `int` | `1` | Step between the minutes offered by the time picker. |
| `MinYear` | `DateTimeOffset` | `01/01/1900 00:00:00 +00:00` | The earliest year offered. |
| `Placeholder` | `string?` | `"Choose a date"` | Empty calendar field prompt. |
| `PreserveInvalidValue` | `bool` | `false` | Keeps a value that breaks a rule and shows the error, rather than going back to the last valid one. |
| `ReferenceValue` | `DateTimeOffset?` | `null` | Where the picker starts when nothing is chosen. It is not shown as the value. |
| `RequireConfirmation` | `bool` | `false` | Keeps a new date as a draft until it is applied, with Apply and Cancel buttons in the picker. |
| `SelectedDate` | `DateTimeOffset?` | `null` | The chosen date, with its time of day when `IncludeTime` is on. Binds two-way. |
| `Shortcuts` | `ObservableCollection<`[`PickerShortcut`](/csharp/picker-shortcut)`<DateTimeOffset>>` | `empty` | One-press choices such as Today or Next week, listed in the picker. |
| `SupportingText` | `string?` | `—` | The line under the picker: the error if there is one, the helper text otherwise. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `UseCalendar` | `bool` | `false` | Shows a calendar with unavailable days disabled. False preserves the wheel picker. |
| `UseTextEntry` | `bool` | `false` | Lets the date be typed as well as picked. |
| `ValidationReason` | [`SelectionValidationReason`](/csharp/selection-validation-reason) | `None` | Why the draft cannot be accepted, or `None`. Read-only. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Accept()` | `bool` | Takes the draft as the date. Returns false when it breaks a rule. |
| `ApplyShortcut(PickerShortcut<DateTimeOffset> shortcut)` | `bool` | Puts a shortcut's date in the draft, and accepts it when the shortcut says so. |
| `BeginEdit()` | `bool` | Starts a draft from the current date. Returns false when the field is read-only or disabled. |
| `Cancel()` | `bool` | Abandons the draft. |
| `ClearDate()` | `bool` | Clears the selected date. |
| `IsDateSelectable(DateTimeOffset date)` | `bool` | Checks all bounds and exclusions. |
| `PreviewValue(DateTimeOffset? value, InputChangeSource source = InputChangeSource.Programmatic)` | `bool` | Puts a date in the draft. Returns whether it could be accepted. |
| `RefreshConstraints()` | `void` | Rechecks selection and unavailable calendar days. |
| `SetDate(DateTimeOffset? date)` | `bool` | Sets a date that satisfies all bounds and exclusions. |
| `ValidateDate(DateTimeOffset date)` | [`SelectionValidationReason`](/csharp/selection-validation-reason) | Checks a date against every limit on the field. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `DateCommitted` | `EventArgs` | Raised after `SetDate()` or the picker changes the date. |
| `PreviewChanged` | [`PickerValueEventArgs`](/csharp/picker-value-event-args)`<DateTimeOffset>` | Raised when the draft changes. |
| `Accepted` | [`PickerValueEventArgs`](/csharp/picker-value-event-args)`<DateTimeOffset>` | Raised when a draft becomes the date. |
| `Canceled` | `EventArgs` | Raised when a draft is abandoned. |
| `ValidationChanged` | [`SelectionValidationEventArgs`](/csharp/selection-validation-event-args) | Raised when the draft starts or stops breaking a rule. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|DateTimeField`. A name with a colon is a state: add it to the type, as in `mw|DateTimeField:error`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:error` | `ErrorText` is set. |
| `:has-helper` | `HelperText` or `ErrorText` is set. |
| `:has-label` | `Label` is set. |
| `:readonly` | `IsReadOnly` is true. |
| `:touch` | The last input was a finger. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDanger` | Border of the picker in `:error`; border of the calendar in `:error`. |
| `MillworkBrushDangerText` | Text of the helper in `:error`. |
| `MillworkBrushForeground` | Text. |
| `MillworkBrushForegroundMuted` | Text of the label. |
| `MillworkBrushForegroundSubtle` | Text of the helper. |
| `MillworkBrushOutline` | Border of the picker. |
| `MillworkControlHeightMd` | Minimum height of the picker; minimum height of the calendar. |
| `MillworkFontSizeSm` | Text size of the label; text size of the helper. |
| `MillworkRadiusMd` | Corners of the picker. |
| `MillworkTouchTargetMin` | Minimum height of the picker in `:touch`; minimum height of the calendar in `:touch`. |
