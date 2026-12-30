# SliderOrigin Enum

Where the fill of a `Slider` starts.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum SliderOrigin
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [SliderOrigin](/csharp/slider-origin)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Slider { Minimum = -10, Maximum = 10, Origin = SliderOrigin.Center };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Start` | 0 | At the minimum, so the fill grows from the start to the thumb. The default. |
| `Center` | 1 | At the middle of the range. The fill runs from the middle to the thumb, to either side: balance, pan, or a change from zero. |
| `End` | 2 | At the maximum, so the fill runs from the thumb to the end. |

## Used by

- [`Slider.Origin`](/csharp/slider)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
