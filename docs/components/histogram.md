# Histogram

## Overview

Shows how often values occur in each range, such as how many orders took 0 to 5 minutes, 5 to 10, and so on. The bars touch, because the ranges follow
each other.

For separate categories, use a [Bar Chart](/components/bar-chart). To compare the spread of several groups, use a
[Box Plot](/components/box-plot).

## Examples

### Basic use

<Example example="histogram" poster="/snapshots/fig-histogram-light.png" posterDark="/snapshots/fig-histogram-dark.png" :height="620" />

```xml
<mw:Histogram Values="{Binding BinCounts}" />
```

`Values` has the count for each range. The chart does not count for you:

```csharp
// Minutes per order, in ranges of 5
var counts = new double[12];
foreach (var minutes in durations)
    counts[Math.Min((int)(minutes / 5), 11)]++;
chart.Values = counts;
```

### Space between the bars

```xml
<mw:Histogram Values="{Binding BinCounts}" BinGap="0.2" OutlineThickness="0" />
```

`BinGap` goes from 0 to 0.8.

## Usage notes

- **To name the ranges**, set `CategoryLabels`. The names show when people point at a bar, and below the bars with `ShowAxisLabels="True"`.
- `Outline` and `OutlineThickness` draw a line around the bars.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`Histogram`](/csharp/histogram) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Accent` | `IBrush?` | `null` | Series color. Uses the active theme primary brush when unset. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `BinGap` | `double` | `0` | Fraction of each bin reserved for spacing, clamped to 0–0.8. |
| `CategoryLabels` | `IReadOnlyList<string>` | `empty` | Names of the values, by index. Shown in tooltips, read by assistive technology and, with `ShowAxisLabels`, written along the axis. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `DataItemsProvider` | `Func<IReadOnlyList<`[`ChartDataItem`](/csharp/chart-data-item)`>>?` | `null` | Supplies the items that tooltips, highlighting and assistive technology describe, in place of the ones the chart works out itself. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `EnableBrushSelection` | `bool` | `false` | Whether holding Shift and dragging selects a region. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `EnableZoom` | `bool` | `false` | Whether the wheel, the keyboard, and Ctrl with a drag zoom and pan along the category axis. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `GridLineBrush` | `IBrush?` | `null` | Color of the grid lines. Follows the theme when unset. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `GridLineCount` | `int` | `5` | Number of grid lines, from 2 to 12. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `GridLineThickness` | `double` | `1` | Thickness of the grid lines. Zero hides them. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `HighlightedItem` | [`ChartDataItem`](/csharp/chart-data-item)`?` | `null` | The value the pointer, the keyboard or `Highlight()` is on. Read-only. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `IsInteractive` | `bool` | `true` | Whether the pointer and the keyboard can highlight and activate values. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Maximum` | `double` | `NaN` | Upper Y/value bound. NaN chooses an automatic bound. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `Minimum` | `double` | `NaN` | Lower Y/value bound. NaN chooses an automatic bound. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `Outline` | `IBrush?` | `null` | Histogram bin outline brush. |
| `OutlineThickness` | `double` | `1` | Histogram bin outline width. |
| `PlotPadding` | `Thickness` | `12` | Insets the plotting area from the control bounds. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ReferenceLines` | `ObservableCollection<`[`ChartReferenceLine`](/csharp/chart-reference-line)`>` | `empty` | Horizontal lines marking values of interest, such as a target. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `ShowAxisLabels` | `bool` | `false` | Whether tick and category labels are drawn. Leave room for them with `PlotPadding`. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `ShowGridLines` | `bool` | `true` | Shows grid lines behind the data. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `TooltipFormatter` | `Func<`[`ChartDataItem`](/csharp/chart-data-item)`, string>?` | `null` | Writes the tooltip for a value. Unset, it reads `Label: value`. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `TooltipMode` | [`ChartTooltipMode`](/csharp/chart-tooltip-mode) | `Item` | Whether a tooltip describes one value or every value at the same index. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ValueAxis` | [`ChartAxis`](/csharp/chart-axis)`?` | `null` | Ticks, number format and scale of the value axis. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `Values` | `IReadOnlyList<double>` | `empty` | Ordered observations. Replace the list or use SetValues() to update the chart. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearValues()` | `void` | Clears the values through SetValues(). <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `GetAccessibleData()` | `IReadOnlyList<`[`ChartDataItem`](/csharp/chart-data-item)`>` | Every item the chart shows, as data. Use it to offer the same figures as a table. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Highlight(string? seriesId, int index = -1)` | `void` | Highlights an item as if the pointer were over it. Pass a null series to clear it. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ResetView()` | `void` | Shows all the data again. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `SetValues(IEnumerable<double>? values)` | `void` | Replaces the values, preserves the binding, and raises DataChanged. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `SetView(double start, double end)` | `void` | Shows part of the data. Both ends are fractions of the whole, from 0 to 1. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `TryGetValue(int index, out double value)` | `bool` | Returns whether the index exists and writes the value to the out parameter. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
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

Style the control through its type, `mw|Histogram`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `Histogram` | Style the rendered plot through its brush, stroke, padding, and geometry properties above. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushForegroundMuted` | Axis labels. |
| `MillworkBrushOutline` | Grid lines, unless `GridLineBrush` is set. |
| `MillworkBrushPrimary` | The marks, unless `Accent` is set. |
