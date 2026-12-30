# MeterLegendPlacement Enum

Where the legend of a `MeterGroup` sits relative to its bar.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum MeterLegendPlacement
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [MeterLegendPlacement](/csharp/meter-legend-placement)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new MeterGroup { LegendPlacement = MeterLegendPlacement.Bottom };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Bottom` | 0 | Under a horizontal bar, or after a vertical one. The default. |
| `Top` | 1 | Above a horizontal bar. |
| `Start` | 2 | Before the bar, on its left. |
| `End` | 3 | After the bar, on its right. |
| `None` | 4 | No legend; the bar stands alone. |

## Used by

- [`MeterGroup.LegendPlacement`](/csharp/meter-group)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
