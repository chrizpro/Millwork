# ChartOrientation Enum

ChartOrientation.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public enum ChartOrientation
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [ChartOrientation](/csharp/chart-orientation)

## Examples

```csharp
using Millwork.Controls;

var control = new BarChart { Orientation = ChartOrientation.Vertical };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Vertical` | 0 | The bars stand up. |
| `Horizontal` | 1 | The bars run across. |

## Used by

- [`BarChart.Orientation`](/csharp/bar-chart)

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
