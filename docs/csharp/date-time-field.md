# DateTimeField Class

A labeled date picker, with an optional time of day: wheels or a calendar behind a field.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class DateTimeField : PickerField
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [PickerField](/csharp/picker-field) → [DateTimeField](/csharp/date-time-field)

<!-- inherits Avalonia.Controls.Primitives.TemplatedControl -->

## Remarks

Uses the framework's touch-friendly DatePicker wheels by default. `UseCalendar` offers a calendar with unavailable dates disabled. Both modes enforce bounds and exclusion rules. `IncludeTime` adds a time picker under the date, so `SelectedDate` carries the time of day too. To pick a time with no date, use `TimeField`.

## Constructors

| Name | Description |
| --- | --- |
| `DateTimeField()` | Creates a date field with independent exclusions. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `DateFormatProperty` | `StyledProperty<string?>` | Identifies the `DateFormat` property. |
| `DisableFutureProperty` | `StyledProperty<bool>` | Identifies the `DisableFuture` property. |
| `DisablePastProperty` | `StyledProperty<bool>` | Identifies the `DisablePast` property. |
| `DraftValueProperty` | `DirectProperty<DateTimeField, DateTimeOffset?>` | Identifies the `DraftValue` property. |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `ExcludedDatesProperty` | `DirectProperty<DateTimeField, IList<DateTimeOffset>>` | Identifies the `ExcludedDates` property. |
| `FirstDayOfWeekProperty` | `StyledProperty<DayOfWeek>` | Identifies the `FirstDayOfWeek` property. |
| `HelperTextProperty` | `StyledProperty<string?>` | Identifies the `HelperText` property. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `IncludeTimeProperty` | `StyledProperty<bool>` | Identifies the `IncludeTime` property. |
| `Is24HourProperty` | `StyledProperty<bool>` | Identifies the `Is24Hour` property. |
| `IsClearableProperty` | `StyledProperty<bool>` | Identifies the `IsClearable` property. |
| `IsDateUnavailableProperty` | `StyledProperty<Func<DateTimeOffset, bool>?>` | Identifies the `IsDateUnavailable` property. |
| `IsEditingProperty` | `DirectProperty<DateTimeField, bool>` | Identifies the `IsEditing` property. |
| `IsMonthUnavailableProperty` | `StyledProperty<Func<int, int, bool>?>` | Identifies the `IsMonthUnavailable` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `IsYearUnavailableProperty` | `StyledProperty<Func<int, bool>?>` | Identifies the `IsYearUnavailable` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `MaxDateProperty` | `StyledProperty<DateTimeOffset?>` | Identifies the `MaxDate` property. |
| `MaxYearProperty` | `StyledProperty<DateTimeOffset>` | Identifies the `MaxYear` property. |
| `MinDateProperty` | `StyledProperty<DateTimeOffset?>` | Identifies the `MinDate` property. |
| `MinuteIncrementProperty` | `StyledProperty<int>` | Identifies the `MinuteIncrement` property. |
| `MinYearProperty` | `StyledProperty<DateTimeOffset>` | Identifies the `MinYear` property. |
| `PlaceholderProperty` | `StyledProperty<string?>` | Identifies the `Placeholder` property. |
| `PreserveInvalidValueProperty` | `StyledProperty<bool>` | Identifies the `PreserveInvalidValue` property. |
| `ReferenceValueProperty` | `StyledProperty<DateTimeOffset?>` | Identifies the `ReferenceValue` property. |
| `RequireConfirmationProperty` | `StyledProperty<bool>` | Identifies the `RequireConfirmation` property. |
| `SelectedDateProperty` | `StyledProperty<DateTimeOffset?>` | Identifies the `SelectedDate` property. |
| `SupportingTextProperty` | `DirectProperty<PickerField, string?>` | Identifies the `SupportingText` property. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `UseCalendarProperty` | `StyledProperty<bool>` | Identifies the `UseCalendar` property. |
| `UseTextEntryProperty` | `StyledProperty<bool>` | Identifies the `UseTextEntry` property. |
| `ValidationReasonProperty` | `DirectProperty<DateTimeField, SelectionValidationReason>` | Identifies the `ValidationReason` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `DateFormat` | `string?` | Custom .NET date format in calendar mode, or null for the culture's short format. |
| `DisableFuture` | `bool` | Makes days after today unavailable. |
| `DisablePast` | `bool` | Makes days before today unavailable. |
| `DraftValue` | `DateTimeOffset?` | The date being chosen, before it is accepted. Read-only. |
| `ErrorText` | `string?` | Validation message. Non-empty switches to the error appearance and replaces `HelperText`. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `ExcludedDates` | `IList<DateTimeOffset>` | Individual excluded dates; collection changes update the picker automatically. Edit this list, or bind one of your own. |
| `FirstDayOfWeek` | `DayOfWeek` | First weekday in calendar mode. The default is `Sunday`. |
| `HelperText` | `string?` | Guidance below the picker. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `IncludeTime` | `bool` | Adds a time picker beside the date, so `SelectedDate` carries the time of day too. False, the default, picks a date only. |
| `Is24Hour` | `bool` | Uses a 24-hour clock for the time part instead of AM and PM. |
| `IsClearable` | `bool` | Offers a button to clear the selected date. |
| `IsDateUnavailable` | `Func<DateTimeOffset, bool>?` | Returns true for a date that cannot be selected, such as a weekend. Call RefreshConstraints after external rule data changes. |
| `IsEditing` | `bool` | Whether a draft is in progress. Read-only. |
| `IsMonthUnavailable` | `Func<int, int, bool>?` | Decides which months cannot be chosen, given the year and the month. |
| `IsReadOnly` | `bool` | Prevents user edits while allowing application bindings to update the displayed value. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `IsYearUnavailable` | `Func<int, bool>?` | Decides which years cannot be chosen. |
| `Label` | `string?` | Caption above the picker. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `MaxDate` | `DateTimeOffset?` | Inclusive latest date. Only the local calendar date is compared. |
| `MaxYear` | `DateTimeOffset` | The latest year offered. |
| `MinDate` | `DateTimeOffset?` | Inclusive earliest date. Only the local calendar date is compared. |
| `MinuteIncrement` | `int` | Step between the minutes offered by the time part. The default is `1`. |
| `MinYear` | `DateTimeOffset` | The earliest year offered. |
| `Placeholder` | `string?` | Empty calendar field prompt. The default is `"Choose a date"`. |
| `PreserveInvalidValue` | `bool` | Keeps a value that breaks a rule and shows the error, rather than going back to the last valid one. |
| `ReferenceValue` | `DateTimeOffset?` | Where the picker starts when nothing is chosen. It is not shown as the value. |
| `RequireConfirmation` | `bool` | Keeps a new date as a draft until it is applied, with Apply and Cancel buttons in the picker. |
| `SelectedDate` | `DateTimeOffset?` | The chosen date, or null. Binds two-way. |
| `Shortcuts` | `ObservableCollection<PickerShortcut<DateTimeOffset>>` | One-press choices such as Today or Next week, listed in the picker. |
| `SupportingText` | `string?` | The line under the picker: the error if there is one, the helper text otherwise. Read-only. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `UseCalendar` | `bool` | Shows a calendar with unavailable days disabled. False preserves the wheel picker. |
| `UseTextEntry` | `bool` | Lets the date be typed as well as picked. |
| `ValidationReason` | [`SelectionValidationReason`](/csharp/selection-validation-reason) | Why the draft cannot be accepted, or `None`. Read-only. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Accept()` | `bool` | Takes the draft as the date. Returns false when it breaks a rule. |
| `ApplyShortcut(PickerShortcut<DateTimeOffset>)` | `bool` | Puts a shortcut's date in the draft, and accepts it when the shortcut says so. |
| `BeginEdit()` | `bool` | Starts a draft from the current date. Returns false when the field is read-only or disabled. |
| `Cancel()` | `bool` | Abandons the draft. |
| `ClearDate()` | `bool` | Clears the selected date. |
| `IsDateSelectable(DateTimeOffset)` | `bool` | Reports whether a date is inside all bounds and not excluded. |
| `OnDateCommitted()` <span class="millwork-access">protected</span> | `void` | Raises `DateCommitted`. |
| `PreviewValue(DateTimeOffset?, InputChangeSource)` | `bool` | Puts a date in the draft. Returns whether it could be accepted. |
| `RefreshConstraints()` | `void` | Rechecks the selection and refreshes disabled calendar days after external rule data changes. |
| `ReportSelectionError(string?)` <span class="millwork-access">protected</span> | `void` | Reports picker rejection without replacing an application-supplied ErrorText. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `SetDate(DateTimeOffset?)` | `bool` | Sets a date inside the configured year range. |
| `ValidateDate(DateTimeOffset)` | [`SelectionValidationReason`](/csharp/selection-validation-reason) | Checks a date against every limit on the field. |

::: details Declarations
```csharp
public bool Accept();
public bool ApplyShortcut(PickerShortcut<DateTimeOffset> shortcut);
public bool BeginEdit();
public bool Cancel();
public bool ClearDate();
public bool IsDateSelectable(DateTimeOffset date);
protected virtual void OnDateCommitted();
public bool PreviewValue(DateTimeOffset? value, InputChangeSource source = InputChangeSource.Programmatic);
public void RefreshConstraints();
public bool SetDate(DateTimeOffset? date);
public SelectionValidationReason ValidateDate(DateTimeOffset date);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Accepted` | [`PickerValueEventArgs<DateTimeOffset>`](/csharp/picker-value-event-args) | Raised when a draft becomes the date. |
| `Canceled` | `EventArgs` | Raised when a draft is abandoned. |
| `DateCommitted` | `EventArgs` | Raised after `SetDate()` or the picker changes the date. |
| `PreviewChanged` | [`PickerValueEventArgs<DateTimeOffset>`](/csharp/picker-value-event-args) | Raised when the draft changes. |
| `ValidationChanged` | [`SelectionValidationEventArgs`](/csharp/selection-validation-event-args) | Raised when the draft starts or stops breaking a rule. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnDateCommitted()` | Raises `DateCommitted`. |

## Used by

- [`DateRangeField.Start`](/csharp/date-range-field)
- [`DateRangeField.End`](/csharp/date-range-field)
- [`DateTimeRangeField.Start`](/csharp/date-time-range-field)
- [`DateTimeRangeField.End`](/csharp/date-time-range-field)

## See also

- [DateTimeField component](/components/date-time-field)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
