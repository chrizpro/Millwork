# BarChartLayout Enum

BarChartLayout.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum BarChartLayout
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [BarChartLayout](/csharp/bar-chart-layout)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new BarChart { Layout = BarChartLayout.Grouped };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Grouped` | 0 | The bars stand side by side. |
| `Stacked` | 1 | The bars sit on top of each other. Positive and negative values stack away from zero separately. |

## Used by

- [`BarChart.Layout`](/csharp/bar-chart)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
