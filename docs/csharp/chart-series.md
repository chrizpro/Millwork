# ChartSeries Class

A named series of evenly spaced observations shared by bar, line, area, and radar charts.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class ChartSeries : AvaloniaObject
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [ChartSeries](/csharp/chart-series)

<!-- inherits Avalonia.AvaloniaObject -->

## Constructors

| Name | Description |
| --- | --- |
| `ChartSeries()` | Creates a `ChartSeries`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AxisProperty` | `StyledProperty<ChartAxis?>` | Identifies the `Axis` property. |
| `BrushProperty` | `StyledProperty<IBrush?>` | Identifies the `Brush` property. |
| `FillProperty` | `StyledProperty<IBrush?>` | Identifies the `Fill` property. |
| `IdProperty` | `StyledProperty<string?>` | Identifies the `Id` property. |
| `IsVisibleProperty` | `StyledProperty<bool>` | Identifies the `IsVisible` property. |
| `KindProperty` | `StyledProperty<ChartSeriesKind>` | Identifies the `Kind` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |
| `ValuesProperty` | `StyledProperty<IReadOnlyList<double>>` | Identifies the `Values` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Axis` | [`ChartAxis`](/csharp/chart-axis)`?` | A value axis of its own, instead of the shared one, in a `ComposedChart`. Its scale fits this series alone, and with `ShowAxisLabels` its labels stand to the right of the plot in the color of the series. |
| `Brush` | `IBrush?` | Series stroke/bar brush. Null chooses a stable theme color by series index. |
| `Fill` | `IBrush?` | Area/radar fill override. Null chooses a translucent version of the series color. |
| `Id` | `string?` | Stable identity used for linked chart highlights and legends. Unset, the series is known by its position. |
| `IsVisible` | `bool` | Includes the series in rendering and automatic scale calculation. The default is `true`. |
| `Kind` | [`ChartSeriesKind`](/csharp/chart-series-kind) | How a `ComposedChart` draws this series. The default is `Line`. |
| `Label` | `string?` | Name available to an application-supplied legend or tooltip. |
| `Values` | `IReadOnlyList<double>` | Observations at category indexes. NaN and infinity denote missing observations. |

## Used by

- [`CategoryChartBase.Series`](/csharp/category-chart-base)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
