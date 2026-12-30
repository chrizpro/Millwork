# Date, Time and Timestamp Ranges

## Overview

Three fields for a pair of values that only make sense together:

| Field | Value | Typical use |
| --- | --- | --- |
| `DateRangeField` | `DateRange`, two dates | A stay, a report period |
| `TimeRangeField` | `TimeRange`, two times of day | Opening hours, a shift |
| `DateTimeRangeField` | `DateTimeRange`, two moments | A meeting, a maintenance window |

Each one holds back `Value` until both ends are filled in and valid, so your view model never sees a stay that ends
before it starts.

## Examples

<Example example="range-examples" poster="/snapshots/fig-temporal-ranges-light.png" posterDark="/snapshots/fig-temporal-ranges-dark.png" :height="760" caption="Change either end and apply, or give the time range an end earlier than its start." />

```xml
<mw:DateRangeField x:Name="Stay"
                   Value="{Binding Stay, Mode=TwoWay}"
                   MinimumDuration="1.00:00:00"
                   MaximumDuration="14.00:00:00" />
```

```csharp
[ObservableProperty]
private DateRange _stay = new(DateTimeOffset.Now.Date.AddDays(7), DateTimeOffset.Now.Date.AddDays(9));
```

Editing either end starts a draft. **Apply** checks both ends together and writes them to `Value` at once. **Cancel**
puts back the last applied range. `Accept()` and `Cancel()` do the same from code.

### Setting up each end

`Start` and `End` are ordinary fields. Set their labels, limits and other options in code, after `InitializeComponent()`.

```csharp
Stay.Start.Label = "Check in";
Stay.End.Label = "Check out";
Stay.Start.DisablePast = true;
```

In `DateRangeField` and `DateTimeRangeField` they are [`DateTimeField`](/components/date-time-field)s, and in
`TimeRangeField` they are [`TimeField`](/components/time-field)s.

### Rules for the pair

`MinimumDuration` and `MaximumDuration` limit the length. For dates that is the number of days between them, so a stay
from the 9th to the 13th is four days. For `DateTimeRangeField` it is the time that passes, which on the day the
clocks change is an hour more or less than the clock faces suggest.

For any other rule on a date range, return true from `IsRangeUnavailable` to refuse it.

```csharp
Stay.IsRangeUnavailable = range =>
    bookings.Any(booking => booking.Start <= range.End && booking.End >= range.Start);
```

When the pair is refused, `ValidationMessage` says why, the message shows under the fields, and `Value` keeps the last
good range.

### Open-ended dates

`AllowOpenEnded` accepts a date range with only one end, such as "from March 9 onward". The missing end is null.

### Past midnight

A `TimeRangeField` whose end is earlier than its start means the next day, so 22:00 to 06:00 is an eight-hour shift.
Set `AllowOvernight` to false to refuse it.

## Usage notes

Set `ErrorText` for messages from your own form or server. It shows as well as the field's own message.
[Validation](/validation/controls) rules look at the applied `Value`, and a range with neither end counts as empty.

For a range on a calendar that stays on the page, use [Calendar](/components/calendar) with `SelectionMode="Range"`. For a
range of numbers, use a [Slider](/components/slider) with `IsRange`.

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`DateRangeField`](/csharp/date-range-field), [`DateTimeRangeField`](/csharp/date-time-range-field) and [`TimeRangeField`](/csharp/time-range-field) list everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `DateRangeField.AllowOpenEnded` | `bool` | `false` | Whether a range with only a start or only an end is accepted. |
| `DateRangeField.End` | [`DateTimeField`](/csharp/date-time-field) | `—` | The field for the last day. Set its label, limits and other options here. |
| `DateRangeField.ErrorText` | `string?` | `null` | An error of your own, shown under the field. |
| `DateRangeField.IsRangeUnavailable` | `Func<`[`DateRange`](/csharp/date-range)`, bool>?` | `null` | Refuses a complete range, such as one that overlaps a booking. |
| `DateRangeField.IsReadOnly` | `bool` | `false` | Shows the range without letting people change it. |
| `DateRangeField.MaximumDuration` | `TimeSpan?` | `null` | The longest range people can choose, or null. |
| `DateRangeField.MinimumDuration` | `TimeSpan?` | `null` | The shortest range people can choose, or null. |
| `DateRangeField.Start` | [`DateTimeField`](/csharp/date-time-field) | `—` | The field for the first day. Set its label, limits and other options here. |
| `DateRangeField.ValidationMessage` | `string?` | `null` | Why the last attempt to apply the range was refused, or null. Read-only. |
| `DateRangeField.Value` | [`DateRange`](/csharp/date-range) | `—` | The range that was accepted. |
| `DateTimeRangeField.End` | [`DateTimeField`](/csharp/date-time-field) | `—` | The field for the last moment. Set its label, limits and other options here. |
| `DateTimeRangeField.ErrorText` | `string?` | `null` | An error of your own, shown under the field. |
| `DateTimeRangeField.IsReadOnly` | `bool` | `false` | Shows the range without letting people change it. |
| `DateTimeRangeField.MaximumDuration` | `TimeSpan?` | `null` | The longest range people can choose, or null. |
| `DateTimeRangeField.MinimumDuration` | `TimeSpan?` | `null` | The shortest range people can choose, or null. |
| `DateTimeRangeField.Start` | [`DateTimeField`](/csharp/date-time-field) | `—` | The field for the first moment. Set its label, limits and other options here. |
| `DateTimeRangeField.ValidationMessage` | `string?` | `null` | Why the last attempt to apply the range was refused, or null. Read-only. |
| `DateTimeRangeField.Value` | [`DateTimeRange`](/csharp/date-time-range) | `—` | The range that was accepted. |
| `TimeRangeField.AllowOvernight` | `bool` | `true` | Whether the end may be earlier than the start, meaning the next day. On by default. |
| `TimeRangeField.End` | [`TimeField`](/csharp/time-field) | `—` | The field for the last time. Set its label, limits and other options here. |
| `TimeRangeField.ErrorText` | `string?` | `null` | An error of your own, shown under the field. |
| `TimeRangeField.IsReadOnly` | `bool` | `false` | Shows the range without letting people change it. |
| `TimeRangeField.MaximumDuration` | `TimeSpan?` | `null` | The longest range people can choose, or null. |
| `TimeRangeField.MinimumDuration` | `TimeSpan?` | `null` | The shortest range people can choose, or null. |
| `TimeRangeField.Start` | [`TimeField`](/csharp/time-field) | `—` | The field for the first time. Set its label, limits and other options here. |
| `TimeRangeField.ValidationMessage` | `string?` | `null` | Why the last attempt to apply the range was refused, or null. Read-only. |
| `TimeRangeField.Value` | [`TimeRange`](/csharp/time-range) | `—` | The range that was accepted. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `DateRangeField.Accept()` | `bool` | Checks both ends together and keeps them. Returns false, with a message, when they do not make a valid range. |
| `DateRangeField.Cancel()` | `void` | Puts both ends back to the last accepted range. |
| `DateTimeRangeField.Accept()` | `bool` | Checks both ends together and keeps them. Returns false, with a message, when they do not make a valid range. |
| `DateTimeRangeField.Cancel()` | `void` | Puts both ends back to the last accepted range. |
| `TimeRangeField.Accept()` | `bool` | Checks both ends together and keeps them. Returns false, with a message, when they do not make a valid range. |
| `TimeRangeField.Cancel()` | `void` | Puts both ends back to the last accepted range. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `DateRangeField.Accepted` | `EventArgs` | Raised when a range is accepted. |
| `DateRangeField.Canceled` | `EventArgs` | Raised when changes are abandoned. |
| `DateTimeRangeField.Accepted` | `EventArgs` | Raised when a range is accepted. |
| `DateTimeRangeField.Canceled` | `EventArgs` | Raised when changes are abandoned. |
| `TimeRangeField.Accepted` | `EventArgs` | Raised when a range is accepted. |
| `TimeRangeField.Canceled` | `EventArgs` | Raised when changes are abandoned. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|DateRangeField`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| Millwork surface, foreground, primary and outline resources | Shared colors used by the composed/native controls. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDangerText` | The error message under the field. |
