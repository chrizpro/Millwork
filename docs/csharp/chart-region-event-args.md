# ChartRegionEventArgs Class

The part of a plot someone dragged out.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class ChartRegionEventArgs : EventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [ChartRegionEventArgs](/csharp/chart-region-event-args)

<!-- inherits System.EventArgs -->

## Constructors

| Name | Description |
| --- | --- |
| `ChartRegionEventArgs(double, double, double, double)` | The part of a plot someone dragged out. |

::: details Declarations
```csharp
public ChartRegionEventArgs(double start, double end, double minimum, double maximum);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `EndFraction` | `double` | Where the region ends along the plot, from 0 to 1. |
| `Maximum` | `double` | The highest value inside the region. |
| `Minimum` | `double` | The lowest value inside the region. |
| `StartFraction` | `double` | Where the region starts along the plot, from 0 to 1. |

## See also

- [LineChart component](/components/line-chart)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
