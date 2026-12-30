# Line Chart

## Overview

A line through values in order, usually over time. It is the best chart for a trend, and for comparing several trends.

For values without an order, use a [Bar Chart](/components/bar-chart). For numbers along both axes, use a
[Scatter Plot](/components/scatter-plot).

## Examples

### Basic use

<Example example="line-chart" poster="/snapshots/fig-line-chart-light.png" posterDark="/snapshots/fig-line-chart-dark.png" :height="620" />

```xml
<mw:LineChart Values="{Binding WeeklyActiveUsers}" />
```

The values are spaced evenly, whatever the time between them.

### Without markers

```xml
<mw:LineChart Values="{Binding Latency}" ShowMarkers="False" StrokeThickness="2" />
```

Markers help with a few values. With many, they make the line hard to follow.

### Steps and gaps

```xml
<mw:LineChart Values="{Binding Inventory}"
              Interpolation="StepAfter" MarkerShape="Square" />
```

`Interpolation` draws the line in steps, for a value that stays the same until something happens, such as a price.
`StepAfter` changes at the next value, `StepBefore` at the previous one, and `StepCenter` halfway.

Use `double.NaN` for a missing value. It leaves a gap, unless you set `SpanGaps="True"`. Do not leave it out of the list, because
the later values would move.

### Stroke and marker styling

```csharp
var chart = new LineChart
{
    Values = new double[] { 10, 18, double.NaN, 25, 22 },
    StrokeDashArray = new double[] { 4, 2 },
    MarkerShape = ChartMarkerShape.Diamond,
    MarkerFill = Brushes.Transparent,
    MarkerOutline = Brushes.Teal,
    MarkerOutlineThickness = 2,
};
```

`StrokeThickness="0"` leaves only the markers.

### Several series

```csharp
chart.Series.Add(new ChartSeries { Label = "Current", Values = new double[] { 20, 35, 28 } });
chart.Series.Add(new ChartSeries { Label = "Previous", Values = new double[] { 15, 40, 24 } });
// Hide a series without changing its palette index:
chart.Series[1].IsVisible = false;
```

Series share one scale. `Brush` is the color of a series. Without it, each gets a color from the theme, and keeps it when another is
hidden.

### Axes, a legend and tooltips

```xml
<StackPanel Spacing="8">
    <mw:LineChart x:Name="Orders" Height="260" ShowAxisLabels="True" PlotPadding="48,14,14,28"
                  CategoryLabels="{Binding Months}" Series="{Binding Series}" EnableZoom="True" />
    <mw:ChartLegend Chart="{Binding #Orders}" />
</StackPanel>
```

`ShowAxisLabels` writes the scale and the categories, and `PlotPadding` leaves room for them. People see a value by pointing at it or
with the arrow keys. Pressing a name in the [`ChartLegend`](/csharp/chart-legend) hides or shows that series.

```csharp
Orders.ValueAxis = new ChartAxis { LabelFormatter = value => value.ToString("N0") + " t" };
Orders.ReferenceLines.Add(new ChartReferenceLine(40, "Target"));
Orders.ItemActivated += (_, e) => ShowDetails(e.Item);
```

## Usage notes

- **When you change a plain list or array**, call `Refresh()`. An `ObservableCollection` is followed by itself.
- **For people who cannot see the chart**, offer the numbers as well. `GetAccessibleData()` returns every value with its labels.
- To mix lines with bars, or to give a series a scale of its own, use a [Composed Chart](/components/composed-chart).

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`LineChart`](/csharp/line-chart) and [`ChartSeries`](/csharp/chart-series) list everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Accent` | `IBrush?` | `null` | Series color. Uses the active theme primary brush when unset. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `CategoryLabels` | `IReadOnlyList<string>` | `empty` | Names of the values, by index. Shown in tooltips, read by assistive technology and, with `ShowAxisLabels`, written along the axis. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ChartSeries.Brush` | `IBrush?` | `null` | Stroke/bar override; null selects a stable theme palette color. |
| `ChartSeries.Fill` | `IBrush?` | `null` | Area fill override; null selects a translucent series color. |
| `ChartSeries.IsVisible` | `bool` | `true` | Includes the series in rendering and automatic scale calculation. |
| `ChartSeries.Label` | `string?` | `null` | The name of the series in a legend and in tooltips. |
| `ChartSeries.Values` | `IReadOnlyList<double>` | `empty` | Observations at category indexes; nonfinite values are missing data. |
| `DataItemsProvider` | `Func<IReadOnlyList<`[`ChartDataItem`](/csharp/chart-data-item)`>>?` | `null` | Supplies the items that tooltips, highlighting and assistive technology describe, in place of the ones the chart works out itself. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `EnableBrushSelection` | `bool` | `false` | Whether holding Shift and dragging selects a region. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `EnableZoom` | `bool` | `false` | Whether the wheel, the keyboard, and Ctrl with a drag zoom and pan along the category axis. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `GridLineBrush` | `IBrush?` | `null` | Color of the grid lines. Follows the theme when unset. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `GridLineCount` | `int` | `5` | Number of grid lines, from 2 to 12. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `GridLineThickness` | `double` | `1` | Thickness of the grid lines. Zero hides them. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `HighlightedItem` | [`ChartDataItem`](/csharp/chart-data-item)`?` | `null` | The value the pointer, the keyboard or `Highlight()` is on. Read-only. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Interpolation` | [`ChartInterpolation`](/csharp/chart-interpolation) | `Linear` | How observations are connected. Defaults to straight lines. <span class="millwork-from">(Inherited from [TrendChartBase](/csharp/trend-chart-base))</span> |
| `IsInteractive` | `bool` | `true` | Whether the pointer and the keyboard can highlight and activate values. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `MarkerFill` | `IBrush?` | `null` | Marker fill brush; null uses the series accent. |
| `MarkerOutline` | `IBrush?` | `null` | Marker outline brush. |
| `MarkerOutlineThickness` | `double` | `0` | Marker outline width; zero omits the outline. |
| `MarkerShape` | [`ChartMarkerShape`](/csharp/chart-marker-shape) | `Circle` | Circle, Square, or Diamond observation markers. |
| `MarkerSize` | `double` | `8` | Marker diameter in device-independent pixels. |
| `Maximum` | `double` | `NaN` | Upper Y/value bound. NaN chooses an automatic bound. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `Minimum` | `double` | `NaN` | Lower Y/value bound. NaN chooses an automatic bound. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `PlotPadding` | `Thickness` | `12` | Insets the plotting area from the control bounds. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ReferenceLines` | `ObservableCollection<`[`ChartReferenceLine`](/csharp/chart-reference-line)`>` | `empty` | Horizontal lines marking values of interest, such as a target. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `Series` | `IList<`[`ChartSeries`](/csharp/chart-series)`>` | `empty` | Named series; when nonempty, replaces Values. Each chart owns its default collection. <span class="millwork-from">(Inherited from [CategoryChartBase](/csharp/category-chart-base))</span> |
| `ShowAxisLabels` | `bool` | `false` | Whether tick and category labels are drawn. Leave room for them with `PlotPadding`. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `ShowGridLines` | `bool` | `true` | Shows grid lines behind the data. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `ShowMarkers` | `bool` | `true` | Shows a marker at each finite observation. |
| `SpanGaps` | `bool` | `false` | Connect across NaN and infinity values. Missing positions still occupy their original X slot. <span class="millwork-from">(Inherited from [TrendChartBase](/csharp/trend-chart-base))</span> |
| `StrokeDashArray` | `IReadOnlyList<double>` | `empty` | Alternating dash and gap lengths in stroke-width units. Empty means solid. Replace the list to update it. <span class="millwork-from">(Inherited from [TrendChartBase](/csharp/trend-chart-base))</span> |
| `StrokeThickness` | `double` | `3` | Width of the series stroke. |
| `TooltipFormatter` | `Func<`[`ChartDataItem`](/csharp/chart-data-item)`, string>?` | `null` | Writes the tooltip for a value. Unset, it reads `Label: value`. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `TooltipMode` | [`ChartTooltipMode`](/csharp/chart-tooltip-mode) | `Item` | Whether a tooltip describes one value or every value at the same index. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ValueAxis` | [`ChartAxis`](/csharp/chart-axis)`?` | `null` | Ticks, number format and scale of the value axis. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `Values` | `IReadOnlyList<double>` | `empty` | Ordered observations. Replace the list or use SetValues() to update the chart. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearValues()` | `void` | Clears the values through SetValues(). <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `GetAccessibleData()` | `IReadOnlyList<`[`ChartDataItem`](/csharp/chart-data-item)`>` | Every item the chart shows, as data. Use it to offer the same figures as a table. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `GetValueRange()` | `(double Minimum, double Maximum)` | Shared visible-series scale, including explicit overrides. <span class="millwork-from">(Inherited from [CategoryChartBase](/csharp/category-chart-base))</span> |
| `Highlight(string? seriesId, int index = -1)` | `void` | Highlights an item as if the pointer were over it. Pass a null series to clear it. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Refresh()` | `void` | Redraws after an in-place data edit and raises DataChanged. <span class="millwork-from">(Inherited from [CategoryChartBase](/csharp/category-chart-base))</span> |
| `ResetView()` | `void` | Shows all the data again. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `SetValues(IEnumerable<double>? values)` | `void` | Replaces the values, preserves the binding, and raises DataChanged. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `SetView(double start, double end)` | `void` | Shows part of the data. Both ends are fractions of the whole, from 0 to 1. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `TryGetValue(int index, out double value)` | `bool` | Returns whether the index exists and writes the value to the out parameter. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `TryHitTest(Point position, out ChartDataItem item)` | `bool` | Finds the item at a position in the chart's coordinates. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Zoom(double factor, double anchor = 0.5)` | `void` | Zooms the view. A factor above 1 zooms in; the anchor, from 0 to 1, is the place along the plot that stays put. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `DataChanged` | `EventArgs` | Raised by data-update methods and observed series/value changes while attached. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `HighlightChanged` | [`ChartItemEventArgs`](/csharp/chart-item-event-args) | Raised when another item is highlighted by the pointer, a key or `Highlight()`. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ItemActivated` | [`ChartItemEventArgs`](/csharp/chart-item-event-args) | Raised when an item is clicked, tapped, or chosen with Enter. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `RegionSelected` | [`ChartRegionEventArgs`](/csharp/chart-region-event-args) | Raised when someone drags out a region of the plot. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `ViewChanged` | `EventArgs` | Raised when the visible part of the category axis changes. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|LineChart`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `LineChart` | Style the rendered plot through its brush, stroke, padding, and geometry properties above. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDanger` | The fourth series. |
| `MillworkBrushForegroundMuted` | Axis labels. |
| `MillworkBrushInfo` | The fifth series; after it the colors start again. |
| `MillworkBrushOutline` | Grid lines, unless `GridLineBrush` is set. |
| `MillworkBrushPrimary` | The first series, unless `Accent` or the series' `Brush` is set. |
| `MillworkBrushSuccess` | The second series. |
| `MillworkBrushWarning` | The third series. |
