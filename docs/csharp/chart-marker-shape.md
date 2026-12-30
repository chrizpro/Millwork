# ChartMarkerShape Enum

The shape of a line chart's observation markers.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum ChartMarkerShape
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [ChartMarkerShape](/csharp/chart-marker-shape)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new LineChart { MarkerShape = ChartMarkerShape.Circle };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Circle` | 0 | A circular marker. |
| `Square` | 1 | A square marker. |
| `Diamond` | 2 | A diamond marker. |

## Used by

- [`LineChart.MarkerShape`](/csharp/line-chart)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
