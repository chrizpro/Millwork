# RadarGridShape Enum

The shape of a radar chart's concentric grid.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum RadarGridShape
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [RadarGridShape](/csharp/radar-grid-shape)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new RadarChart { GridShape = RadarGridShape.Polygon };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Polygon` | 0 | One polygon ring per grid level. |
| `Circle` | 1 | One circular ring per grid level. |

## Used by

- [`RadarChart.GridShape`](/csharp/radar-chart)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
