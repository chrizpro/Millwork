# SliderRange Struct

An atomic pair of slider endpoints.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public readonly record struct SliderRange
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [SliderRange](/csharp/slider-range)

## Constructors

| Name | Description |
| --- | --- |
| `SliderRange(double, double)` | An atomic pair of slider endpoints. |

::: details Declarations
```csharp
public SliderRange(double Start, double End);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `End` | `double` | The upper end. |
| `Start` | `double` | The lower end. |

## Used by

- [`RangeSelectionEventArgs.PreviousValue`](/csharp/range-selection-event-args)
- [`RangeSelectionEventArgs.Value`](/csharp/range-selection-event-args)
- [`Slider.CanChangeRange`](/csharp/slider)
- [`Slider.Range`](/csharp/slider)

## See also

- [Slider component](/components/slider)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
