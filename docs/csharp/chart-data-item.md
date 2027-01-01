# ChartDataItem Record

One thing a chart shows: a bar, a slice, a point. Tooltips, highlights and events use it.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public sealed record ChartDataItem
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ChartDataItem](/csharp/chart-data-item)

## Constructors

| Name | Description |
| --- | --- |
| `ChartDataItem(string, int, string, double, Point)` | One thing a chart shows: a bar, a slice, a point. Tooltips, highlights and events use it. |

::: details Declarations
```csharp
public ChartDataItem(string SeriesId, int Index, string Label, double Value, Point Position = default);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Index` | `int` | The item's position in its series. |
| `Label` | `string` | The name of the item, usually its category. |
| `Position` | `Point` | Where the item is drawn, in the chart's coordinates. An item from `DataItemsProvider` can leave it out. |
| `SeriesId` | `string` | Which series the item belongs to. |
| `Value` | `double` | The item's number. |

## Used by

- [`ChartBase.TooltipFormatter`](/csharp/chart-base)
- [`ChartBase.DataItemsProvider`](/csharp/chart-base)
- [`ChartBase.HighlightedItem`](/csharp/chart-base)
- [`ChartItemEventArgs.Item`](/csharp/chart-item-event-args)

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
