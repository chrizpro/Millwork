# ChartInterpolation Enum

How a trend connects consecutive observations.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum ChartInterpolation
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [ChartInterpolation](/csharp/chart-interpolation)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var chart = new LineChart { Interpolation = ChartInterpolation.Linear };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Linear` | 0 | A straight line between observations. |
| `StepBefore` | 1 | Change to the next value at the previous observation's X position. |
| `StepAfter` | 2 | Keep the previous value until the next observation's X position. |
| `StepCenter` | 3 | Change value halfway between observations. |

## Used by

- [`TrendChartBase.Interpolation`](/csharp/trend-chart-base)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
