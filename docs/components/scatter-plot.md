# Scatter Plot

## Overview

A dot for each pair of numbers. It shows whether two things are related, and which cases stand out.

For a third number, use a [Bubble Map](/components/bubble-map). For values over time, use a
[Line Chart](/components/line-chart).

## Examples

### Basic use

<Example example="scatter-plot" poster="/snapshots/fig-scatter-plot-light.png" posterDark="/snapshots/fig-scatter-plot-dark.png" :height="620" />

```xml
<mw:ScatterPlot Points="{Binding ConversionByLatency}" />
```

`Points` is a list of [`ChartPoint`](/csharp/chart-data), each with an `X` and a `Y`.

### Many points

```xml
<mw:ScatterPlot Points="{Binding Samples}" MarkerSize="6" MarkerOutlineThickness="0" />
```

With many points, make them small and remove the outline, so that they do not grow into one patch.

## Usage notes

- **To fix the scale**, set `MinimumX` and `MaximumX` across, and `Minimum` and `Maximum` up.
- **To write the scale**, set `ShowAxisLabels="True"` and leave room with `PlotPadding`.
- `MarkerFill` and `MarkerOutline` are the colors of the points.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`ScatterPlot`](/csharp/scatter-plot) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Accent` | `IBrush?` | `null` | Series color. Uses the active theme primary brush when unset. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `CategoryLabels` | `IReadOnlyList<string>` | `empty` | Names of the values, by index. Shown in tooltips, read by assistive technology and, with `ShowAxisLabels`, written along the axis. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `DataItemsProvider` | `Func<IReadOnlyList<`[`ChartDataItem`](/csharp/chart-data-item)`>>?` | `null` | Supplies the items that tooltips, highlighting and assistive technology describe, in place of the ones the chart works out itself. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `EnableBrushSelection` | `bool` | `false` | Whether holding Shift and dragging selects a region. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `EnableZoom` | `bool` | `false` | Whether the wheel, the keyboard, and Ctrl with a drag zoom and pan along the category axis. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `GridLineBrush` | `IBrush?` | `null` | Color of the grid lines. Follows the theme when unset. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `GridLineCount` | `int` | `5` | Number of grid lines, from 2 to 12. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `GridLineThickness` | `double` | `1` | Thickness of the grid lines. Zero hides them. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `HighlightedItem` | [`ChartDataItem`](/csharp/chart-data-item)`?` | `null` | The value the pointer, the keyboard or `Highlight()` is on. Read-only. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `IsInteractive` | `bool` | `true` | Whether the pointer and the keyboard can highlight and activate values. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `MarkerFill` | `IBrush?` | `null` | Marker fill brush; null uses the series accent. |
| `MarkerOutline` | `IBrush?` | `null` | Marker outline brush. |
| `MarkerOutlineThickness` | `double` | `3` | Marker outline width; zero omits the outline. |
| `MarkerSize` | `double` | `10` | Marker diameter in device-independent pixels. |
| `Maximum` | `double` | `NaN` | Upper Y/value bound. NaN chooses an automatic bound. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `MaximumX` | `double` | `NaN` | Upper X bound. NaN chooses an automatic bound. |
| `Minimum` | `double` | `NaN` | Lower Y/value bound. NaN chooses an automatic bound. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `MinimumX` | `double` | `NaN` | Lower X bound. NaN chooses an automatic bound. |
| `PlotPadding` | `Thickness` | `12` | Insets the plotting area from the control bounds. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Points` | `IReadOnlyList<ChartPoint>` | `empty` | Typed coordinates plotted by the control. Replace the collection to update. |
| `ReferenceLines` | `ObservableCollection<`[`ChartReferenceLine`](/csharp/chart-reference-line)`>` | `empty` | Horizontal lines marking values of interest, such as a target. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `ShowAxisLabels` | `bool` | `false` | Whether tick and category labels are drawn. Leave room for them with `PlotPadding`. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `ShowGridLines` | `bool` | `true` | Shows grid lines behind the data. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `TooltipFormatter` | `Func<`[`ChartDataItem`](/csharp/chart-data-item)`, string>?` | `null` | Writes the tooltip for a value. Unset, it reads `Label: value`. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `TooltipMode` | [`ChartTooltipMode`](/csharp/chart-tooltip-mode) | `Item` | Whether a tooltip describes one value or every value at the same index. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ValueAxis` | [`ChartAxis`](/csharp/chart-axis)`?` | `null` | Ticks, number format and scale of the value axis. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `GetAccessibleData()` | `IReadOnlyList<`[`ChartDataItem`](/csharp/chart-data-item)`>` | Every item the chart shows, as data. Use it to offer the same figures as a table. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Highlight(string? seriesId, int index = -1)` | `void` | Highlights an item as if the pointer were over it. Pass a null series to clear it. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ResetView()` | `void` | Shows all the data again. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `SetView(double start, double end)` | `void` | Shows part of the data. Both ends are fractions of the whole, from 0 to 1. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `TryHitTest(Point position, out ChartDataItem item)` | `bool` | Finds the item at a position in the chart's coordinates. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Zoom(double factor, double anchor = 0.5)` | `void` | Zooms the view. A factor above 1 zooms in; the anchor, from 0 to 1, is the place along the plot that stays put. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `DataChanged` | `EventArgs` | Raised by the component data-update methods after replacing or clearing data. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `HighlightChanged` | [`ChartItemEventArgs`](/csharp/chart-item-event-args) | Raised when another item is highlighted by the pointer, a key or `Highlight()`. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ItemActivated` | [`ChartItemEventArgs`](/csharp/chart-item-event-args) | Raised when an item is clicked, tapped, or chosen with Enter. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `RegionSelected` | [`ChartRegionEventArgs`](/csharp/chart-region-event-args) | Raised when someone drags out a region of the plot. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `ViewChanged` | `EventArgs` | Raised when the visible part of the category axis changes. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|ScatterPlot`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `ScatterPlot` | Style the rendered plot through its brush, stroke, padding, and geometry properties above. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushForegroundMuted` | Axis labels. |
| `MillworkBrushOutline` | Grid lines, unless `GridLineBrush` is set. |
| `MillworkBrushPrimary` | The marks, unless `Accent` is set. |
| `MillworkBrushPrimarySubtle` | The outline of a marker, unless `MarkerOutline` is set. |
