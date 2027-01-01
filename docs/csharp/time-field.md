# TimeField Class

A labeled time picker: hour and minute wheels behind a field.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class TimeField : PickerField
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [PickerField](/csharp/picker-field) → [TimeField](/csharp/time-field)

<!-- inherits Avalonia.Controls.Primitives.TemplatedControl -->

## Constructors

| Name | Description |
| --- | --- |
| `TimeField()` | Creates a time field with independent exclusions. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ClockIdentifierProperty` | `DirectProperty<TimeField, string>` | Identifies the `ClockIdentifier` property. |
| `DigitalIncrementProperty` | `StyledProperty<TimeSpan>` | Identifies the `DigitalIncrement` property. |
| `DraftValueProperty` | `DirectProperty<TimeField, TimeSpan?>` | Identifies the `DraftValue` property. |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `ExcludedTimesProperty` | `DirectProperty<TimeField, IList<TimeSpan>>` | Identifies the `ExcludedTimes` property. |
| `HelperTextProperty` | `StyledProperty<string?>` | Identifies the `HelperText` property. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `HideUnavailableTimesProperty` | `StyledProperty<bool>` | Identifies the `HideUnavailableTimes` property. |
| `Is24HourProperty` | `StyledProperty<bool>` | Identifies the `Is24Hour` property. |
| `IsClearableProperty` | `StyledProperty<bool>` | Identifies the `IsClearable` property. |
| `IsEditingProperty` | `DirectProperty<TimeField, bool>` | Identifies the `IsEditing` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `IsTimeUnavailableProperty` | `StyledProperty<Func<TimeSpan, bool>?>` | Identifies the `IsTimeUnavailable` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `MaxTimeProperty` | `StyledProperty<TimeSpan?>` | Identifies the `MaxTime` property. |
| `MinTimeProperty` | `StyledProperty<TimeSpan?>` | Identifies the `MinTime` property. |
| `MinuteIncrementProperty` | `StyledProperty<int>` | Identifies the `MinuteIncrement` property. |
| `PreserveInvalidValueProperty` | `StyledProperty<bool>` | Identifies the `PreserveInvalidValue` property. |
| `ReferenceValueProperty` | `StyledProperty<TimeSpan?>` | Identifies the `ReferenceValue` property. |
| `RequireConfirmationProperty` | `StyledProperty<bool>` | Identifies the `RequireConfirmation` property. |
| `SelectedTimeProperty` | `StyledProperty<TimeSpan?>` | Identifies the `SelectedTime` property. |
| `SupportingTextProperty` | `DirectProperty<PickerField, string?>` | Identifies the `SupportingText` property. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `TimeFormatProperty` | `StyledProperty<string?>` | Identifies the `TimeFormat` property. |
| `UseDigitalListProperty` | `StyledProperty<bool>` | Identifies the `UseDigitalList` property. |
| `UseTextEntryProperty` | `StyledProperty<bool>` | Identifies the `UseTextEntry` property. |
| `ValidationReasonProperty` | `DirectProperty<TimeField, SelectionValidationReason>` | Identifies the `ValidationReason` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ClockIdentifier` | `string` | What the inner picker is told, derived from `Is24Hour`. Read-only. |
| `DigitalIncrement` | `TimeSpan` | The gap between the times in the list. The default is `00:30:00`. |
| `DraftValue` | `TimeSpan?` | The time being chosen, before it is accepted. Read-only. |
| `ErrorText` | `string?` | Validation message. Non-empty switches to the error appearance and replaces `HelperText`. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `ExcludedTimes` | `IList<TimeSpan>` | Individual excluded times. Changes recheck the selected value. Edit this list, or bind one of your own. |
| `HelperText` | `string?` | Guidance below the picker. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `HideUnavailableTimes` | `bool` | Leaves unavailable times out of the list, rather than showing them disabled. |
| `Is24Hour` | `bool` | Uses a 24-hour clock instead of AM and PM. |
| `IsClearable` | `bool` | Offers a button to clear the selected time. |
| `IsEditing` | `bool` | Whether a draft is in progress. Read-only. |
| `IsReadOnly` | `bool` | Prevents user edits while allowing application bindings to update the displayed value. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `IsTimeUnavailable` | `Func<TimeSpan, bool>?` | Returns true for an unavailable time, such as a booked appointment. |
| `Label` | `string?` | Caption above the picker. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `MaxTime` | `TimeSpan?` | Inclusive latest accepted time. |
| `MinTime` | `TimeSpan?` | Inclusive earliest accepted time. An earlier maximum makes an overnight interval. |
| `MinuteIncrement` | `int` | Step between the minutes offered: 5 or 15 for appointments. The default is `1`. |
| `PreserveInvalidValue` | `bool` | Keeps a value that breaks a rule and shows the error, rather than going back to the last valid one. |
| `ReferenceValue` | `TimeSpan?` | Where the picker starts when nothing is chosen. It is not shown as the value. |
| `RequireConfirmation` | `bool` | Keeps a new time as a draft until it is applied, with Apply and Cancel buttons in the picker. |
| `SelectedTime` | `TimeSpan?` | The chosen time of day, or null. Binds two-way. |
| `Shortcuts` | `ObservableCollection<PickerShortcut<TimeSpan>>` | One-press choices such as Now or Noon, listed in the picker. |
| `SupportingText` | `string?` | The line under the picker: the error if there is one, the helper text otherwise. Read-only. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `TimeFormat` | `string?` | How the time is written, as a .NET format such as `HH:mm`. When null, it follows `Is24Hour`. |
| `UseDigitalList` | `bool` | Shows a list of times in place of wheels. |
| `UseTextEntry` | `bool` | Lets the time be typed as well as picked. |
| `ValidationReason` | [`SelectionValidationReason`](/csharp/selection-validation-reason) | Why the draft cannot be accepted, or `None`. Read-only. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Accept()` | `bool` | Takes the draft as the time. Returns false when it breaks a rule. |
| `ApplyShortcut(PickerShortcut<TimeSpan>)` | `bool` | Puts a shortcut's time in the draft, and accepts it when the shortcut says so. |
| `BeginEdit()` | `bool` | Starts a draft from the current time. Returns false when the field is read-only or disabled. |
| `Cancel()` | `bool` | Abandons the draft. |
| `ClearTime()` | `bool` | Clears the selected time. |
| `GetDigitalChoices()` | `IReadOnlyList<TimeChoice>` | The times the list offers. |
| `IsTimeSelectable(TimeSpan)` | `bool` | Checks day bounds, overnight intervals, and excluded times. |
| `OnTimeCommitted()` <span class="millwork-access">protected</span> | `void` | Raises `TimeCommitted`. |
| `PreviewValue(TimeSpan?, InputChangeSource)` | `bool` | Puts a time in the draft. Returns whether it could be accepted. |
| `RefreshConstraints()` | `void` | Rechecks the selection after external rule data changes. |
| `ReportSelectionError(string?)` <span class="millwork-access">protected</span> | `void` | Reports picker rejection without replacing an application-supplied ErrorText. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `SetTime(TimeSpan?)` | `bool` | Sets a time of day, rejecting values outside one day. |
| `ValidateTime(TimeSpan)` | [`SelectionValidationReason`](/csharp/selection-validation-reason) | Checks a time against every limit on the field. |

::: details Declarations
```csharp
public bool Accept();
public bool ApplyShortcut(PickerShortcut<TimeSpan> shortcut);
public bool BeginEdit();
public bool Cancel();
public bool ClearTime();
public IReadOnlyList<TimeChoice> GetDigitalChoices();
public bool IsTimeSelectable(TimeSpan time);
protected virtual void OnTimeCommitted();
public bool PreviewValue(TimeSpan? value, InputChangeSource source = InputChangeSource.Programmatic);
public void RefreshConstraints();
public bool SetTime(TimeSpan? time);
public SelectionValidationReason ValidateTime(TimeSpan time);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Accepted` | [`PickerValueEventArgs<TimeSpan>`](/csharp/picker-value-event-args) | Raised when a draft becomes the time. |
| `Canceled` | `EventArgs` | Raised when a draft is abandoned. |
| `PreviewChanged` | [`PickerValueEventArgs<TimeSpan>`](/csharp/picker-value-event-args) | Raised when the draft changes. |
| `TimeCommitted` | `EventArgs` | Raised after `SetTime()` or the picker changes the time. |
| `ValidationChanged` | [`SelectionValidationEventArgs`](/csharp/selection-validation-event-args) | Raised when the draft starts or stops breaking a rule. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnTimeCommitted()` | Raises `TimeCommitted`. |

## Used by

- [`TimeRangeField.Start`](/csharp/time-range-field)
- [`TimeRangeField.End`](/csharp/time-range-field)

## See also

- [TimeField component](/components/time-field)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
