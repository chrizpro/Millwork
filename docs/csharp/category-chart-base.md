# CategoryChartBase Class

Shared series, scale, and collection updates for category-based charts.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public abstract class CategoryChartBase : CartesianChartBase
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [ChartBase](/csharp/chart-base) → [CartesianChartBase](/csharp/cartesian-chart-base) → [CategoryChartBase](/csharp/category-chart-base)  
**Derived:** [BarChart](/csharp/bar-chart), [ComposedChart](/csharp/composed-chart), [RadarChart](/csharp/radar-chart), [TrendChartBase](/csharp/trend-chart-base)

<!-- inherits Avalonia.Controls.Control -->

## Constructors

| Name | Description |
| --- | --- |
| `CategoryChartBase()` <span class="millwork-access">protected</span> | Creates a chart with an independent, empty series collection. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AccentProperty` | `StyledProperty<IBrush?>` | Identifies the `Accent` property. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `CategoryLabelsProperty` | `StyledProperty<IReadOnlyList<string>>` | Identifies the `CategoryLabels` property. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `DataItemsProviderProperty` | `StyledProperty<Func<IReadOnlyList<ChartDataItem>>?>` | Identifies the `DataItemsProvider` property. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `EnableBrushSelectionProperty` | `StyledProperty<bool>` | Identifies the `EnableBrushSelection` property. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `EnableZoomProperty` | `StyledProperty<bool>` | Identifies the `EnableZoom` property. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `GridLineBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `GridLineBrush` property. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `GridLineCountProperty` | `StyledProperty<int>` | Identifies the `GridLineCount` property. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `GridLineThicknessProperty` | `StyledProperty<double>` | Identifies the `GridLineThickness` property. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `HighlightedItemProperty` | `DirectProperty<ChartBase, ChartDataItem?>` | Identifies the `HighlightedItem` property. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `IsInteractiveProperty` | `StyledProperty<bool>` | Identifies the `IsInteractive` property. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `MaximumProperty` | `StyledProperty<double>` | Identifies the `Maximum` property. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `MinimumProperty` | `StyledProperty<double>` | Identifies the `Minimum` property. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `PlotPaddingProperty` | `StyledProperty<Thickness>` | Identifies the `PlotPadding` property. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ReferenceLinesProperty` | `DirectProperty<CartesianChartBase, IList<ChartReferenceLine>>` | Identifies the `ReferenceLines` property. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `SeriesProperty` | `StyledProperty<IList<ChartSeries>>` | Identifies the `Series` property. |
| `ShowAxisLabelsProperty` | `StyledProperty<bool>` | Identifies the `ShowAxisLabels` property. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `ShowGridLinesProperty` | `StyledProperty<bool>` | Identifies the `ShowGridLines` property. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `TooltipFormatterProperty` | `StyledProperty<Func<ChartDataItem, string>?>` | Identifies the `TooltipFormatter` property. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `TooltipModeProperty` | `StyledProperty<ChartTooltipMode>` | Identifies the `TooltipMode` property. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ValueAxisProperty` | `StyledProperty<ChartAxis?>` | Identifies the `ValueAxis` property. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `ValuesProperty` | `StyledProperty<IReadOnlyList<double>>` | Identifies the `Values` property. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Accent` | `IBrush?` | The main color of the chart. When null, the theme's primary color. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `CategoryLabels` | `IReadOnlyList<string>` | Names of the values, by index. Used in tooltips, by assistive technology and along the category axis. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `CentersCategories` <span class="millwork-access">protected</span> | `bool` | Whether a category label sits in the middle of its slot, as under a bar, instead of on its point. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `DataItemsProvider` | `Func<IReadOnlyList<ChartDataItem>>?` | Supplies the items that tooltips, highlighting and assistive technology describe, in place of the ones the chart works out from its data. An item without a position stands where the chart draws the item with the same index. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `DefaultFill` <span class="millwork-access">protected</span> | `IBrush` | The soft fill used under lines and behind boxes when no fill is set. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `DefaultGrid` <span class="millwork-access">protected</span> | `IBrush` | The grid line color after falling back to the theme. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `EffectiveMaximum` <span class="millwork-access">protected</span> | `double` | Upper end of the value axis after fitting it to the data. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `EffectiveMinimum` <span class="millwork-access">protected</span> | `double` | Lower end of the value axis after fitting it to the data. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `EnableBrushSelection` | `bool` | Whether Shift+drag selects a region. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `EnableZoom` | `bool` | Whether the wheel, keyboard and Ctrl+drag zoom and pan along the category axis. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `GridLineBrush` | `IBrush?` | Color of the grid lines. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `GridLineCount` | `int` | Number of grid lines, from 2 to 12. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `GridLineThickness` | `double` | Thickness of the grid lines. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `HighlightedItem` | [`ChartDataItem`](/csharp/chart-data-item)`?` | The value the pointer, the keyboard or `Highlight()` is on, or null. Read-only. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `IsInteractive` | `bool` | Whether pointer and keyboard input can highlight and activate values. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Maximum` | `double` | Upper end of the value axis. `NaN` fits the data. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `Minimum` | `double` | Lower end of the value axis. `NaN` fits the data. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `Plot` <span class="millwork-access">protected</span> | `Rect` | The rectangle the data is drawn in, in the chart's coordinates. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `PlotPadding` | `Thickness` | The room kept around the plot for labels and captions. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Primary` <span class="millwork-access">protected</span> | `IBrush` | The brush the chart draws with: `Accent`, or the theme's primary color. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ReferenceLines` | `IList<ChartReferenceLine>` | Horizontal lines marking values of interest. Edit this list, or bind one of your own. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `Series` | `IList<ChartSeries>` | Named series. A nonempty collection replaces Values; hiding every series leaves an empty plot. |
| `ShowAxisLabels` | `bool` | Whether tick and category labels are drawn. Leave room for them with `PlotPadding`. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `ShowGridLines` | `bool` | Whether grid lines are drawn behind the data. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `SupportsZoom` <span class="millwork-access">protected</span> | `bool` | Whether this chart can zoom, pan and select regions. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `TooltipFormatter` | `Func<ChartDataItem, string>?` | Writes the tooltip for a value. Unset, the tooltip reads `Label: value`. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `TooltipMode` | [`ChartTooltipMode`](/csharp/chart-tooltip-mode) | Whether a tooltip describes one value or every value at the same index. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ValueAxis` | [`ChartAxis`](/csharp/chart-axis)`?` | Ticks, formatting and scale of the value axis. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `Values` | `IReadOnlyList<double>` | The numbers to draw. Replace the list to change them. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ViewportPlot` <span class="millwork-access">protected</span> | `Rect` | The visible plot area, inside `PlotPadding`. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `CategoryLabel(int)` <span class="millwork-access">protected</span> | `string` | The label of a category, or its number when it has none. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ClearValues()` | `void` | Removes every value. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `DrawAxes(DrawingContext)` <span class="millwork-access">protected</span> | `void` | Draws the axis labels and reference lines. The default is a vertical value axis beside the plot. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `DrawGrid(DrawingContext, bool)` <span class="millwork-access">protected</span> | `void` | Draws the grid lines behind the data. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `DrawInteractionOverlay(DrawingContext)` <span class="millwork-access">protected</span> | `void` | Draws the ring around the highlighted value. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `FormatValue(double)` <span class="millwork-access">protected</span> | `string` | Formats a value for tooltips and assistive technology. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `GetAccessibleData()` | `IReadOnlyList<ChartDataItem>` | Every item the chart shows, as data. Use it to offer the same figures as a table. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `GetDataItems()` <span class="millwork-access">protected</span> | `IReadOnlyList<ChartDataItem>` | The values a person can point at, with their positions. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `GetRange(IReadOnlyList<RenderedSeries>)` <span class="millwork-access">protected</span> | `(double, double)` | Computes finite scale bounds once for a rendering pass. |
| `GetRenderedSeries()` <span class="millwork-access">protected</span> | `IReadOnlyList<RenderedSeries>` | Resolves visible series without changing their category indexes or palette positions. |
| `GetScaleValues(IReadOnlyList<RenderedSeries>)` <span class="millwork-access">protected</span> | `IEnumerable<double>` | Values used by the automatic scale. Stacked charts can supply cumulative bounds. |
| `GetValueRange()` | `(double, double)` | Returns the value scale shared by all visible series, including explicit Minimum/Maximum overrides. |
| `Highlight(string?, int)` | `void` | Highlights an item as if the pointer were over it. Pass a null series to clear it. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `HitTestItem(Point, IReadOnlyList<ChartDataItem>)` <span class="millwork-access">protected</span> | [`ChartDataItem`](/csharp/chart-data-item)`?` | Finds the value under a position: by default the nearest one, within reach. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Normalize(double)` <span class="millwork-access">protected</span> | `double` | Maps a value to a fraction of the value axis. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `NormalizeValue(double, double, double)` <span class="millwork-access">protected</span> | `double` | Normalizes a finite value without overflow across large positive/negative ranges. |
| `OnDataChanged()` <span class="millwork-access">protected</span> | `void` | Called after the data changes. Raises `DataChanged`. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `PointAt(int, double)` <span class="millwork-access">protected</span> | `Point` | The position of a value in the plot. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `Refresh()` | `void` | Redraws after editing a non-notifying collection in place and raises DataChanged. |
| `ResetView()` | `void` | Shows all the data again. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `ResourceBrush(string, IBrush)` <span class="millwork-access">protected</span> | `IBrush` | Finds a theme brush by its resource key, or returns the fallback. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `SetValues(IEnumerable<double>?)` | `void` | Replaces the values. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `SetView(double, double)` | `void` | Shows part of the data. Both ends are fractions of the whole, from 0 to 1. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `TryGetValue(int, double)` | `bool` | Reads a value by index. Returns false when the index is out of range. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `TryHitTest(Point, ChartDataItem)` | `bool` | Finds the item at a position in the chart's coordinates. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Zoom(double, double)` | `void` | Zooms the view. A factor above 1 zooms in; the anchor, from 0 to 1, is the place along the plot that stays put. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |

::: details Declarations
```csharp
protected (double, double) GetRange(IReadOnlyList<RenderedSeries> series);
protected IReadOnlyList<RenderedSeries> GetRenderedSeries();
protected virtual IEnumerable<double> GetScaleValues(IReadOnlyList<RenderedSeries> series);
public (double, double) GetValueRange();
protected double NormalizeValue(double value, double minimum, double maximum);
public void Refresh();
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `DataChanged` | `EventArgs` | Raised after the data the chart draws changes. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `HighlightChanged` | [`ChartItemEventArgs`](/csharp/chart-item-event-args) | Raised when another item is highlighted by the pointer, a key or `Highlight()`. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ItemActivated` | [`ChartItemEventArgs`](/csharp/chart-item-event-args) | Raised when an item is clicked, tapped, or chosen with Enter. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `RegionSelected` | [`ChartRegionEventArgs`](/csharp/chart-region-event-args) | Raised when someone drags out a region of the plot. A drag straight along one direction takes all of the other. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `ViewChanged` | `EventArgs` | Raised when the visible part of the category axis changes. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `bool CentersCategories` | Whether a category label sits in the middle of its slot, as under a bar, instead of on its point. |
| `void DrawAxes(DrawingContext context)` | Draws the axis labels and reference lines. The default is a vertical value axis beside the plot. |
| `void DrawInteractionOverlay(DrawingContext context)` | Draws the ring around the highlighted value. |
| `double EffectiveMaximum` | Upper end of the value axis after fitting it to the data. |
| `double EffectiveMinimum` | Lower end of the value axis after fitting it to the data. |
| `string FormatValue(double value)` | Formats a value for tooltips and assistive technology. |
| `IReadOnlyList<ChartDataItem> GetDataItems()` | The values a person can point at, with their positions. |
| `IEnumerable<double> GetScaleValues(IReadOnlyList<RenderedSeries> series)` | Values used by the automatic scale. Stacked charts can supply cumulative bounds. |
| `ChartDataItem? HitTestItem(Point position, IReadOnlyList<ChartDataItem> points)` | Finds the value under a position: by default the nearest one, within reach. |
| `void OnDataChanged()` | Called after the data changes. Raises `DataChanged`. |
| `Rect Plot` | The rectangle the data is drawn in, in the chart's coordinates. |
| `bool SupportsZoom` | Whether this chart can zoom, pan and select regions. |

## Used by

- [`ChartLegend.Chart`](/csharp/chart-legend)

## See also

- [LineChart component](/components/line-chart)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
