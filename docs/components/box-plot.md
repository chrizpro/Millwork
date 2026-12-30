# Box Plot

## Overview

Shows how values are spread: the middle half as a box, the median as a line in it, and the lowest and highest at the ends. Use it to compare
the spread of several groups.

Many people do not know how to read one. For a general audience, a [Bar Chart](/components/bar-chart) of the medians is clearer.
For the shape of one group, use a [Histogram](/components/histogram).

## Examples

### Basic use

<Example example="box-plot" poster="/snapshots/fig-box-plot-light.png" posterDark="/snapshots/fig-box-plot-dark.png" :height="620" />

```xml
<mw:BoxPlot Boxes="{Binding QuarterlyDistributions}" />
```

`Boxes` is a list of [`BoxPlotItem`](/csharp/chart-data). Each has five numbers, from low to high: minimum, first quartile, median, third quartile and
maximum.

## Usage notes

- The chart does not work out these numbers from your data. An item whose numbers are not in order is left out.
- **To fix the scale**, set `Minimum` and `Maximum`.
- `BoxWidthRatio`, `BoxFill` and `StrokeThickness` change the boxes.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`BoxPlot`](/csharp/box-plot) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Accent` | `IBrush?` | `null` | Series color. Uses the active theme primary brush when unset. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Boxes` | `IReadOnlyList<BoxPlotItem>` | `empty` | Five-number summaries: minimum, first quartile, median, third quartile, maximum. |
| `BoxFill` | `IBrush?` | `null` | Fill brush for each quartile box. |
| `BoxWidthRatio` | `double` | `0.48` | Fraction of a category slot occupied by its box. |
| `CategoryLabels` | `IReadOnlyList<string>` | `empty` | Names of the values, by index. Shown in tooltips, read by assistive technology and, with `ShowAxisLabels`, written along the axis. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `DataItemsProvider` | `Func<IReadOnlyList<`[`ChartDataItem`](/csharp/chart-data-item)`>>?` | `null` | Supplies the items that tooltips, highlighting and assistive technology describe, in place of the ones the chart works out itself. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `GridLineBrush` | `IBrush?` | `null` | Color of the grid lines. Follows the theme when unset. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `GridLineCount` | `int` | `5` | Number of grid lines, from 2 to 12. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `GridLineThickness` | `double` | `1` | Thickness of the grid lines. Zero hides them. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `HighlightedItem` | [`ChartDataItem`](/csharp/chart-data-item)`?` | `null` | The value the pointer, the keyboard or `Highlight()` is on. Read-only. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `IsInteractive` | `bool` | `true` | Whether the pointer and the keyboard can highlight and activate values. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Maximum` | `double` | `NaN` | Upper Y/value bound. NaN chooses an automatic bound. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `Minimum` | `double` | `NaN` | Lower Y/value bound. NaN chooses an automatic bound. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `PlotPadding` | `Thickness` | `12` | Insets the plotting area from the control bounds. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ReferenceLines` | `ObservableCollection<`[`ChartReferenceLine`](/csharp/chart-reference-line)`>` | `empty` | Horizontal lines marking values of interest, such as a target. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `ShowAxisLabels` | `bool` | `false` | Whether tick and category labels are drawn. Leave room for them with `PlotPadding`. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `ShowGridLines` | `bool` | `true` | Shows grid lines behind the data. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `StrokeThickness` | `double` | `2` | Width of the series stroke. |
| `TooltipFormatter` | `Func<`[`ChartDataItem`](/csharp/chart-data-item)`, string>?` | `null` | Writes the tooltip for a value. Unset, it reads `Label: value`. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `TooltipMode` | [`ChartTooltipMode`](/csharp/chart-tooltip-mode) | `Item` | Whether a tooltip describes one value or every value at the same index. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ValueAxis` | [`ChartAxis`](/csharp/chart-axis)`?` | `null` | Ticks, number format and scale of the value axis. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearBoxes()` | `void` | Clears box summaries and raises DataChanged. |
| `GetAccessibleData()` | `IReadOnlyList<`[`ChartDataItem`](/csharp/chart-data-item)`>` | Every item the chart shows, as data. Use it to offer the same figures as a table. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Highlight(string? seriesId, int index = -1)` | `void` | Highlights an item as if the pointer were over it. Pass a null series to clear it. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `SetBoxes(IEnumerable<BoxPlotItem>? boxes)` | `void` | Replaces box summaries and raises DataChanged. |
| `TryHitTest(Point position, out ChartDataItem item)` | `bool` | Finds the item at a position in the chart's coordinates. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `DataChanged` | `EventArgs` | Raised by the component data-update methods after replacing or clearing data. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `HighlightChanged` | [`ChartItemEventArgs`](/csharp/chart-item-event-args) | Raised when another item is highlighted by the pointer, a key or `Highlight()`. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ItemActivated` | [`ChartItemEventArgs`](/csharp/chart-item-event-args) | Raised when an item is clicked, tapped, or chosen with Enter. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|BoxPlot`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `BoxPlot` | Style the rendered plot through its brush, stroke, padding, and geometry properties above. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushForegroundMuted` | Axis labels. |
| `MillworkBrushOutline` | Grid lines, unless `GridLineBrush` is set. |
| `MillworkBrushPrimary` | The marks, unless `Accent` is set. |
| `MillworkBrushPrimarySubtle` | The soft fill, when none is set. |
