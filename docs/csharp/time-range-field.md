# TimeRangeField Class

A time-of-day interval, optionally crossing midnight.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class TimeRangeField : UserControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [UserControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_UserControl) → [TimeRangeField](/csharp/time-range-field)

<!-- inherits Avalonia.Controls.UserControl -->

## Constructors

| Name | Description |
| --- | --- |
| `TimeRangeField()` | Creates a `TimeRangeField`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AllowOvernightProperty` | `StyledProperty<bool>` | Identifies the `AllowOvernight` property. |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `MaximumDurationProperty` | `StyledProperty<TimeSpan?>` | Identifies the `MaximumDuration` property. |
| `MinimumDurationProperty` | `StyledProperty<TimeSpan?>` | Identifies the `MinimumDuration` property. |
| `ValidationMessageProperty` | `DirectProperty<TimeRangeField, string?>` | Identifies the `ValidationMessage` property. |
| `ValueProperty` | `StyledProperty<TimeRange>` | Identifies the `Value` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AllowOvernight` | `bool` | Whether the end may be earlier than the start, meaning the next day. On by default. |
| `End` | [`TimeField`](/csharp/time-field) | The field for the last time. Set its label, limits and other options here. |
| `ErrorText` | `string?` | An error of your own, shown under the field. |
| `IsReadOnly` | `bool` | Shows the range without letting people change it. |
| `MaximumDuration` | `TimeSpan?` | The longest range people can choose, or null. |
| `MinimumDuration` | `TimeSpan?` | The shortest range people can choose, or null. |
| `Start` | [`TimeField`](/csharp/time-field) | The field for the first time. Set its label, limits and other options here. |
| `ValidationMessage` | `string?` | Why the last attempt to apply the range was refused, or null. Read-only. |
| `Value` | [`TimeRange`](/csharp/time-range) | The range that was accepted. |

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
