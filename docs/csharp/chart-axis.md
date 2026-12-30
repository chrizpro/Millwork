# ChartAxis Class

Shared numeric axis formatting and explicit bounds.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class ChartAxis : AvaloniaObject
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [ChartAxis](/csharp/chart-axis)

<!-- inherits Avalonia.AvaloniaObject -->

## Constructors

| Name | Description |
| --- | --- |
| `ChartAxis()` | Creates a `ChartAxis`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `IsLogarithmicProperty` | `StyledProperty<bool>` | Identifies the `IsLogarithmic` property. |
| `LabelFormatterProperty` | `StyledProperty<Func<double, string>?>` | Identifies the `LabelFormatter` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |
| `TickCountProperty` | `StyledProperty<int>` | Identifies the `TickCount` property. |
| `TicksProperty` | `StyledProperty<IReadOnlyList<double>?>` | Identifies the `Ticks` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `IsLogarithmic` | `bool` | Whether the scale is logarithmic. |
| `Label` | `string?` | Caption drawn beside the axis. |
| `LabelFormatter` | `Func<double, string>?` | Formats tick labels and tooltip values. |
| `TickCount` | `int` | Number of evenly spaced ticks when `Ticks` is not set. The default is `5`. |
| `Ticks` | `IReadOnlyList<double>?` | Explicit tick values. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Format(double)` | `string` | Writes a value the way the axis labels do. |
| `Normalize(double, double, double)` | `double` | Turns a value into its place along the axis, from 0 to 1, on a linear or a logarithmic scale. |

::: details Declarations
```csharp
public string Format(double value);
public double Normalize(double value, double minimum, double maximum);
```
:::

## Used by

- [`CartesianChartBase.ValueAxis`](/csharp/cartesian-chart-base)
- [`ChartSeries.Axis`](/csharp/chart-series)

## See also

- [ComposedChart component](/components/composed-chart)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
