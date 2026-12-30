# BoxPlotItem Struct

The five numbers a `BoxPlot` draws for one group.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public readonly record struct BoxPlotItem
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [BoxPlotItem](/csharp/box-plot-item)

## Constructors

| Name | Description |
| --- | --- |
| `BoxPlotItem(double, double, double, double, double)` | The five numbers a `BoxPlot` draws for one group. |

::: details Declarations
```csharp
public BoxPlotItem(double Minimum, double FirstQuartile, double Median, double ThirdQuartile, double Maximum);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `FirstQuartile` | `double` | The value a quarter of the group falls below: the lower edge of the box. |
| `Maximum` | `double` | The highest value, where the upper whisker ends. |
| `Median` | `double` | The middle value, drawn as a line across the box. |
| `Minimum` | `double` | The lowest value, where the lower whisker ends. |
| `ThirdQuartile` | `double` | The value three quarters of the group fall below: the upper edge of the box. |

## Used by

- [`BoxPlot.Boxes`](/csharp/box-plot)

## See also

- [BoxPlot component](/components/box-plot)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
