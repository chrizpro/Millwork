# ISliderScale Interface

A scale maps domain values to normalized track positions and back.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public interface ISliderScale
```


## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `FromPosition(double, double, double)` | `double` | Maps a normalized position back into the domain. |
| `ToPosition(double, double, double)` | `double` | Maps a domain value into a position between zero and one. |

::: details Declarations
```csharp
double FromPosition(double position, double minimum, double maximum);
double ToPosition(double value, double minimum, double maximum);
```
:::

## Used by

- [`Slider.Mapping`](/csharp/slider)

## See also

- [Slider component](/components/slider)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
