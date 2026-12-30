# DateRangeField Class

Two date editors whose interval is validated and committed atomically.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class DateRangeField : UserControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [UserControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_UserControl) → [DateRangeField](/csharp/date-range-field)

<!-- inherits Avalonia.Controls.UserControl -->

## Constructors

| Name | Description |
| --- | --- |
| `DateRangeField()` | Creates a `DateRangeField`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AllowOpenEndedProperty` | `StyledProperty<bool>` | Identifies the `AllowOpenEnded` property. |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. |
| `IsRangeUnavailableProperty` | `StyledProperty<Func<DateRange, bool>?>` | Identifies the `IsRangeUnavailable` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `MaximumDurationProperty` | `StyledProperty<TimeSpan?>` | Identifies the `MaximumDuration` property. |
| `MinimumDurationProperty` | `StyledProperty<TimeSpan?>` | Identifies the `MinimumDuration` property. |
| `ValidationMessageProperty` | `DirectProperty<DateRangeField, string?>` | Identifies the `ValidationMessage` property. |
| `ValueProperty` | `StyledProperty<DateRange>` | Identifies the `Value` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AllowOpenEnded` | `bool` | Whether a range with only a start or only an end is accepted. |
| `End` | [`DateTimeField`](/csharp/date-time-field) | The field for the last day. Set its label, limits and other options here. |
| `ErrorText` | `string?` | An error of your own, shown under the field. |
| `IsRangeUnavailable` | `Func<DateRange, bool>?` | Refuses a complete range, such as one that overlaps a booking. |
| `IsReadOnly` | `bool` | Shows the range without letting people change it. |
| `MaximumDuration` | `TimeSpan?` | The longest range people can choose, or null. |
| `MinimumDuration` | `TimeSpan?` | The shortest range people can choose, or null. |
| `Start` | [`DateTimeField`](/csharp/date-time-field) | The field for the first day. Set its label, limits and other options here. |
| `ValidationMessage` | `string?` | Why the last attempt to apply the range was refused, or null. Read-only. |
| `Value` | [`DateRange`](/csharp/date-range) | The range that was accepted. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Accept()` | `bool` | Checks both ends together and keeps them. Returns false, with a message, when they do not make a valid range. |
| `Cancel()` | `void` | Puts both ends back to the last accepted range. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Accepted` | `EventArgs` | Raised when a range is accepted. |
| `Canceled` | `EventArgs` | Raised when changes are abandoned. |

## See also

- [TemporalRanges component](/components/temporal-ranges)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
