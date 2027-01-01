# Time Field

## Overview

`TimeField` puts a label, helper text and an error message around a time-of-day picker. It picks a
time and nothing else. To pick a date, or a date and a time together, use
[`DateTimeField`](/components/date-time-field).

## Examples

<Example
  example="time-field"
  poster="/snapshots/fig-time-field-light.png"
  posterDark="/snapshots/fig-time-field-dark.png"
  :height="600"
  caption="Press a field to open its wheels." />

```xml
<mw:TimeField Label="Reminder" SelectedTime="{Binding Reminder}" MinuteIncrement="5" />
<mw:TimeField Label="Departure" SelectedTime="{Binding Departure}" Is24Hour="True" />
```

The picker inside is the framework's `TimePicker`. Its wheels are already sized for a finger and
already handle clock formats. `SelectedTime` is a `TimeSpan?`: it binds two-way and may be null.

`ErrorText` works as it does on [`TextField`](/components/text-field): a non-empty value switches the
field to its error appearance and takes the place of `HelperText`.

`SetTime()` / `ClearTime()` enforce time-of-day restrictions and raise `TimeCommitted`. Picker
confirmations use the same acceptance path. Both preserve their two-way bindings and expose a
protected `OnTimeCommitted` hook.

### Bounds, unavailable values, and read-only

<Example example="time-field"
  poster="/snapshots/fig-time-field-constraints-light.png"
  posterDark="/snapshots/fig-time-field-constraints-dark.png"
  :height="600"
  caption="Try time bounds, clear actions, and read-only." />

```csharp
var time = new TimeField
{
    Label = "Office hours",
    MinTime = TimeSpan.FromHours(9),
    MaxTime = TimeSpan.FromHours(17),
    MinuteIncrement = 15,
    IsClearable = true,
};
time.ExcludedTimes.Add(TimeSpan.FromHours(12));
```

An earlier `MaxTime` than `MinTime` describes an overnight interval. `22:00` through `06:00`, for
example, includes late evening and early morning but excludes noon. `MinuteIncrement` controls
the wheel's choices; it does not round or reject externally supplied time values.

`IsReadOnly` prevents editing and clearing while valid application bindings still update the value.
Call `RefreshConstraints()` after changing data captured by an unavailable-time callback.

`UseDigitalList` swaps the wheels for a list of times at a fixed `DigitalIncrement`, which suits
appointment slots. `HideUnavailableTimes` leaves out the slots that cannot be chosen.

## Usage notes

### Not in this version

The wheels are the framework's, in Millwork's colors and type, and they open in a popup on a phone as well, not in a sheet.
They still show times that cannot be chosen, and explain why when you confirm one. `UseDigitalList` with
`HideUnavailableTimes` lists only the ones that can.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`TimeField`](/csharp/time-field) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ClockIdentifier` | `string` | `—` | What the inner picker is told, derived from Is24Hour. |
| `DigitalIncrement` | `TimeSpan` | `00:30:00` | Gap between the times in the list. |
| `DraftValue` | `TimeSpan?` | `null` | The time being chosen, before it is accepted. Read-only. |
| `ErrorText` | `string?` | `null` | Validation message. Non-empty switches to the error appearance and replaces HelperText. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `ExcludedTimes` | `IList<TimeSpan>` | empty | Unavailable times of day; collection changes refresh constraints. |
| `HelperText` | `string?` | `null` | Guidance below the picker. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `HideUnavailableTimes` | `bool` | `false` | Leaves unavailable times out of the list. |
| `Is24Hour` | `bool` | `false` | Uses a 24-hour clock instead of AM and PM. |
| `IsClearable` | `bool` | `false` | Offers a button to clear the selected time. |
| `IsEditing` | `bool` | `false` | Whether a draft is in progress. Read-only. |
| `IsReadOnly` | `bool` | `false` | Prevents user edits while allowing valid model updates. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `IsTimeUnavailable` | `Func<TimeSpan, bool>?` | `null` | Returns true for an unavailable time, such as a booked appointment. |
| `Label` | `string?` | `null` | Caption above the picker. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `MaxTime` | `TimeSpan?` | `null` | Inclusive latest accepted time. |
| `MinTime` | `TimeSpan?` | `null` | Inclusive earliest accepted time. An earlier maximum makes an overnight interval. |
| `MinuteIncrement` | `int` | `1` | Step between the minutes offered: 5 or 15 for appointments. |
| `PreserveInvalidValue` | `bool` | `false` | Keeps a value that breaks a rule and shows the error, rather than going back to the last valid one. |
| `ReferenceValue` | `TimeSpan?` | `null` | Where the picker starts when nothing is chosen. It is not shown as the value. |
| `RequireConfirmation` | `bool` | `false` | Keeps a new time as a draft until it is applied, with Apply and Cancel buttons in the picker. |
| `SelectedTime` | `TimeSpan?` | `null` | The chosen time of day, or null. Binds two-way. |
| `Shortcuts` | `ObservableCollection<`[`PickerShortcut`](/csharp/picker-shortcut)`<TimeSpan>>` | `empty` | One-press choices such as Now or Noon, listed in the picker. |
| `SupportingText` | `string?` | `—` | The line under the picker: the error if there is one, the helper text otherwise. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `TimeFormat` | `string?` | `null` | How the time is written, as a .NET format such as `HH:mm`. When null, it follows `Is24Hour`. |
| `UseDigitalList` | `bool` | `false` | Shows a list of times instead of wheels. |
| `UseTextEntry` | `bool` | `false` | Lets the time be typed as well as picked. |
| `ValidationReason` | [`SelectionValidationReason`](/csharp/selection-validation-reason) | `None` | Why the draft cannot be accepted, or `None`. Read-only. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Accept()` | `bool` | Takes the draft as the time. Returns false when it breaks a rule. |
| `ApplyShortcut(PickerShortcut<TimeSpan> shortcut)` | `bool` | Puts a shortcut's time in the draft, and accepts it when the shortcut says so. |
| `BeginEdit()` | `bool` | Starts a draft from the current time. Returns false when the field is read-only or disabled. |
| `Cancel()` | `bool` | Abandons the draft. |
| `ClearTime()` | `bool` | Clears the selected time. |
| `GetDigitalChoices()` | `IReadOnlyList<`[`TimeChoice`](/csharp/time-choice)`>` | The times the list offers. |
| `IsTimeSelectable(TimeSpan time)` | `bool` | Checks bounds, overnight ranges and exclusions. |
| `PreviewValue(TimeSpan? value, InputChangeSource source = InputChangeSource.Programmatic)` | `bool` | Puts a time in the draft. Returns whether it could be accepted. |
| `RefreshConstraints()` | `void` | Rechecks selection after external rule data changes. |
| `SetTime(TimeSpan? time)` | `bool` | Sets an available time of day inside the configured interval. |
| `ValidateTime(TimeSpan time)` | [`SelectionValidationReason`](/csharp/selection-validation-reason) | Checks a time against every limit on the field. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `TimeCommitted` | `EventArgs` | Raised after `SetTime()` or the picker changes the time. |
| `PreviewChanged` | [`PickerValueEventArgs`](/csharp/picker-value-event-args)`<TimeSpan>` | Raised when the draft changes. |
| `Accepted` | [`PickerValueEventArgs`](/csharp/picker-value-event-args)`<TimeSpan>` | Raised when a draft becomes the time. |
| `Canceled` | `EventArgs` | Raised when a draft is abandoned. |
| `ValidationChanged` | [`SelectionValidationEventArgs`](/csharp/selection-validation-event-args) | Raised when the draft starts or stops breaking a rule. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|TimeField`. A name with a colon is a state: add it to the type, as in `mw|TimeField:error`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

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
| `MillworkBrushDanger` | Border of the picker in `:error`. |
| `MillworkBrushDangerText` | Text of the helper in `:error`. |
| `MillworkBrushForeground` | Text. |
| `MillworkBrushForegroundMuted` | Text of the label. |
| `MillworkBrushForegroundSubtle` | Text of the helper. |
| `MillworkBrushOutline` | Border of the picker. |
| `MillworkControlHeightMd` | Minimum height of the picker. |
| `MillworkFontSizeSm` | Text size of the label; text size of the helper. |
| `MillworkRadiusMd` | Corners of the picker. |
| `MillworkTouchTargetMin` | Minimum height of the picker in `:touch`. |
