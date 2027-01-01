# ChartReferenceLine Record

A line across the plot at a fixed value, such as a target or a limit.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public sealed record ChartReferenceLine
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ChartReferenceLine](/csharp/chart-reference-line)

## Constructors

| Name | Description |
| --- | --- |
| `ChartReferenceLine()` | Creates a line at zero, for XAML, where the properties are set next. |
| `ChartReferenceLine(double, string?, IBrush?)` | A line across the plot at a fixed value, such as a target or a limit. |

::: details Declarations
```csharp
public ChartReferenceLine();
public ChartReferenceLine(double Value, string? Label = null, IBrush? Brush = null);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Brush` | `IBrush?` | The color of the line. When null, a muted theme color. |
| `Label` | `string?` | Text at the end of the line. |
| `Value` | `double` | The value the line marks. |

## Used by

- [`CartesianChartBase.ReferenceLines`](/csharp/cartesian-chart-base)

## See also

- [LineChart component](/components/line-chart)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
