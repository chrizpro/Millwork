# RangeSelectionEventArgs Class

A preview or committed interval, with its input origin.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class RangeSelectionEventArgs : EventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [RangeSelectionEventArgs](/csharp/range-selection-event-args)

<!-- inherits System.EventArgs -->

## Constructors

| Name | Description |
| --- | --- |
| `RangeSelectionEventArgs(SliderRange, SliderRange, InputChangeSource)` | A preview or committed interval, with its input origin. |

::: details Declarations
```csharp
public RangeSelectionEventArgs(SliderRange previousValue, SliderRange value, InputChangeSource source);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `PreviousValue` | [`SliderRange`](/csharp/slider-range) | The range before the change. |
| `Source` | [`InputChangeSource`](/csharp/input-change-source) | How the change was made. |
| `Value` | [`SliderRange`](/csharp/slider-range) | The range after the change. |

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
