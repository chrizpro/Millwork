# LogarithmicSliderScale Class

A logarithmic domain; minimum and maximum must both be positive.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class LogarithmicSliderScale : ISliderScale
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [LogarithmicSliderScale](/csharp/logarithmic-slider-scale)  
**Implements:** [ISliderScale](/csharp/i-slider-scale)

## Constructors

| Name | Description |
| --- | --- |
| `LogarithmicSliderScale()` | Creates a `LogarithmicSliderScale`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `FromPosition(double, double, double)` | `double` | Turns a place along the track, from 0 to 1, into a value. |
| `ToPosition(double, double, double)` | `double` | Turns a value into its place along the track, from 0 to 1. |

::: details Declarations
```csharp
public double FromPosition(double position, double minimum, double maximum);
public double ToPosition(double value, double minimum, double maximum);
```
:::

## See also

- [Slider component](/components/slider)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
