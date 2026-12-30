# ChartPoint Struct

One point of a `ScatterPlot`.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public readonly record struct ChartPoint
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [ChartPoint](/csharp/chart-point)

## Constructors

| Name | Description |
| --- | --- |
| `ChartPoint(double, double)` | One point of a `ScatterPlot`. |

::: details Declarations
```csharp
public ChartPoint(double X, double Y);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `X` | `double` | Where the point is along the horizontal axis. |
| `Y` | `double` | Where the point is along the vertical axis. |

## Used by

- [`ScatterPlot.Points`](/csharp/scatter-plot)

## See also

- [ScatterPlot component](/components/scatter-plot)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
