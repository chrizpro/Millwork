# ChartItemEventArgs Class

Which item a chart event is about.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public sealed class ChartItemEventArgs : EventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [ChartItemEventArgs](/csharp/chart-item-event-args)

<!-- inherits System.EventArgs -->

## Constructors

| Name | Description |
| --- | --- |
| `ChartItemEventArgs(ChartDataItem?)` | Which item a chart event is about. |

::: details Declarations
```csharp
public ChartItemEventArgs(ChartDataItem? item);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Item` | [`ChartDataItem`](/csharp/chart-data-item)`?` | The data item, or null when the highlight is cleared. |

## See also

- [LineChart component](/components/line-chart)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
