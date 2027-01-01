# ChartBase Class

What every Millwork chart shares: values, accent, plot padding, tooltips and highlighting. Grid lines, the
value range, axis labels and zooming belong to [CartesianChartBase](/csharp/cartesian-chart-base), because
a pie or a heat map has no axes to apply them to.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public abstract class ChartBase : Control
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [ChartBase](/csharp/chart-base)  
**Derived:** [CartesianChartBase](/csharp/cartesian-chart-base), [HeatMap](/csharp/heat-map), [PieChart](/csharp/pie-chart)

<!-- inherits Avalonia.Controls.Control -->

## Constructors

| Name | Description |
| --- | --- |
| `ChartBase()` <span class="millwork-access">protected</span> | Creates a `ChartBase`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AccentProperty` | `StyledProperty<IBrush?>` | Identifies the `Accent` property. |
| `CategoryLabelsProperty` | `StyledProperty<IReadOnlyList<string>>` | Identifies the `CategoryLabels` property. |
| `DataItemsProviderProperty` | `StyledProperty<Func<IReadOnlyList<ChartDataItem>>?>` | Identifies the `DataItemsProvider` property. |
| `HighlightedItemProperty` | `DirectProperty<ChartBase, ChartDataItem?>` | Identifies the `HighlightedItem` property. |
| `IsInteractiveProperty` | `StyledProperty<bool>` | Identifies the `IsInteractive` property. |
| `PlotPaddingProperty` | `StyledProperty<Thickness>` | Identifies the `PlotPadding` property. |
| `TooltipFormatterProperty` | `StyledProperty<Func<ChartDataItem, string>?>` | Identifies the `TooltipFormatter` property. |
| `TooltipModeProperty` | `StyledProperty<ChartTooltipMode>` | Identifies the `TooltipMode` property. |
| `ValuesProperty` | `StyledProperty<IReadOnlyList<double>>` | Identifies the `Values` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Accent` | `IBrush?` | The main color of the chart. When null, the theme's primary color. |
| `CategoryLabels` | `IReadOnlyList<string>` | Names of the values, by index. Used in tooltips, by assistive technology and along the category axis. |
| `DataItemsProvider` | `Func<IReadOnlyList<ChartDataItem>>?` | Supplies the items that tooltips, highlighting and assistive technology describe, in place of the ones the chart works out from its data. An item without a position stands where the chart draws the item with the same index. |
| `DefaultFill` <span class="millwork-access">protected</span> | `IBrush` | The soft fill used under lines and behind boxes when no fill is set. |
| `HighlightedItem` | [`ChartDataItem`](/csharp/chart-data-item)`?` | The value the pointer, the keyboard or `Highlight()` is on, or null. Read-only. |
| `IsInteractive` | `bool` | Whether pointer and keyboard input can highlight and activate values. |
| `Plot` <span class="millwork-access">protected</span> | `Rect` | The rectangle the data is drawn in, in the chart's coordinates. |
| `PlotPadding` | `Thickness` | The room kept around the plot for labels and captions. |
| `Primary` <span class="millwork-access">protected</span> | `IBrush` | The brush the chart draws with: `Accent`, or the theme's primary color. |
| `TooltipFormatter` | `Func<ChartDataItem, string>?` | Writes the tooltip for a value. Unset, the tooltip reads `Label: value`. |
| `TooltipMode` | [`ChartTooltipMode`](/csharp/chart-tooltip-mode) | Whether a tooltip describes one value or every value at the same index. |
| `Values` | `IReadOnlyList<double>` | The numbers to draw. Replace the list to change them. |
| `ViewportPlot` <span class="millwork-access">protected</span> | `Rect` | The visible plot area, inside `PlotPadding`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `CategoryLabel(int)` <span class="millwork-access">protected</span> | `string` | The label of a category, or its number when it has none. |
| `ClearValues()` | `void` | Removes every value. |
| `DrawInteractionOverlay(DrawingContext)` <span class="millwork-access">protected</span> | `void` | Draws the ring around the highlighted value. |
| `FormatValue(double)` <span class="millwork-access">protected</span> | `string` | Formats a value for tooltips and assistive technology. |
| `GetAccessibleData()` | `IReadOnlyList<ChartDataItem>` | Every item the chart shows, as data. Use it to offer the same figures as a table. |
| `GetDataItems()` <span class="millwork-access">protected</span> | `IReadOnlyList<ChartDataItem>` | The values a person can point at, with their positions. |
| `Highlight(string?, int)` | `void` | Highlights an item as if the pointer were over it. Pass a null series to clear it. |
| `HitTestItem(Point, IReadOnlyList<ChartDataItem>)` <span class="millwork-access">protected</span> | [`ChartDataItem`](/csharp/chart-data-item)`?` | Finds the value under a position: by default the nearest one, within reach. |
| `OnDataChanged()` <span class="millwork-access">protected</span> | `void` | Called after the data changes. Raises `DataChanged`. |
| `ResourceBrush(string, IBrush)` <span class="millwork-access">protected</span> | `IBrush` | Finds a theme brush by its resource key, or returns the fallback. |
| `SetValues(IEnumerable<double>?)` | `void` | Replaces the values. |
| `TryGetValue(int, double)` | `bool` | Reads a value by index. Returns false when the index is out of range. |
| `TryHitTest(Point, ChartDataItem)` | `bool` | Finds the item at a position in the chart's coordinates. |

::: details Declarations
```csharp
protected string CategoryLabel(int index);
public void ClearValues();
protected virtual void DrawInteractionOverlay(DrawingContext context);
protected virtual string FormatValue(double value);
public IReadOnlyList<ChartDataItem> GetAccessibleData();
protected virtual IReadOnlyList<ChartDataItem> GetDataItems();
public void Highlight(string? seriesId, int index = -1);
protected virtual ChartDataItem? HitTestItem(Point position, IReadOnlyList<ChartDataItem> points);
protected virtual void OnDataChanged();
protected IBrush ResourceBrush(string key, IBrush fallback);
public void SetValues(IEnumerable<double>? values);
public bool TryGetValue(int index, out double value);
public bool TryHitTest(Point position, out ChartDataItem item);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `DataChanged` | `EventArgs` | Raised after the data the chart draws changes. |
| `HighlightChanged` | [`ChartItemEventArgs`](/csharp/chart-item-event-args) | Raised when another item is highlighted by the pointer, a key or `Highlight()`. |
| `ItemActivated` | [`ChartItemEventArgs`](/csharp/chart-item-event-args) | Raised when an item is clicked, tapped, or chosen with Enter. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void DrawInteractionOverlay(DrawingContext context)` | Draws the ring around the highlighted value. |
| `string FormatValue(double value)` | Formats a value for tooltips and assistive technology. |
| `IReadOnlyList<ChartDataItem> GetDataItems()` | The values a person can point at, with their positions. |
| `ChartDataItem? HitTestItem(Point position, IReadOnlyList<ChartDataItem> points)` | Finds the value under a position: by default the nearest one, within reach. |
| `void OnDataChanged()` | Called after the data changes. Raises `DataChanged`. |
| `Rect Plot` | The rectangle the data is drawn in, in the chart's coordinates. |

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
