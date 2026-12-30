# Composed Chart

## Overview

A chart that draws bars, lines and areas over the same categories. Use it when two measures belong together but not in
the same shape: orders as bars with the conversion rate as a line, or a forecast area behind the actual figures.

## Examples

<Example example="chart-interaction" poster="/snapshots/fig-composed-chart-light.png" posterDark="/snapshots/fig-composed-chart-dark.png" :height="760" caption="Point at a value, switch a series off in the legend, scroll to zoom and drag with Ctrl held to pan." />

```xml
<mw:ComposedChart Height="280" ShowAxisLabels="True" PlotPadding="48,14,48,28" Minimum="0"
                  CategoryLabels="{Binding Months}">
    <mw:ComposedChart.Series>
        <mw:ChartSeries Id="orders" Label="Orders" Kind="Bar" Values="{Binding Orders}" />
        <mw:ChartSeries Id="rate" Label="Conversion" Kind="Line" Values="{Binding Conversion}">
            <mw:ChartSeries.Axis>
                <mw:ChartAxis Label="Percent" />
            </mw:ChartSeries.Axis>
        </mw:ChartSeries>
    </mw:ComposedChart.Series>
</mw:ComposedChart>
```

`Kind` decides how a series is drawn. The series are drawn in order, so put bars and areas first and lines last.

### A scale of its own

Series share the chart's scale unless they have an `Axis`. Give one to a series with different units, and its values fill
the height on their own terms. With `ShowAxisLabels` on, that scale is written on the right in the color of the series.
Leave room for it on the right side of `PlotPadding`. `LabelFormatter` on the axis writes units.

```csharp
rate.Axis = new ChartAxis { LabelFormatter = value => value.ToString("0.0") + "%" };
```

Two scales can suggest a link that is not there, because either can be stretched to match the other. Label both, and use
two charts when the comparison is the point.

### A legend

```xml
<StackPanel Spacing="8">
    <mw:ComposedChart x:Name="Sales" Height="280" Series="{Binding Series}" CategoryLabels="{Binding Months}" />
    <mw:ChartLegend Chart="{Binding #Sales}" />
</StackPanel>
```

Pressing a name in the [`ChartLegend`](/csharp/chart-legend) hides or shows that series, and the scale adjusts to what is
left.

### Pointing, zooming and selecting

Pointing at a value shows its label. The arrow keys move between values once the chart has focus, and Enter raises
`ItemActivated`. `EnableZoom` turns on the wheel, plus and minus keys to zoom, Ctrl and drag to pan, and Escape to reset.
`EnableBrushSelection` lets people hold Shift and drag over a region, which raises `RegionSelected`.

To link two charts, pass one's highlight to the other. They match series by `Id`.

```csharp
sales.HighlightChanged += (_, e) =>
{
    if (e.Item is { } item) costs.Highlight(item.SeriesId, item.Index);
};
```

## Usage notes

When every series has the same shape, use [Line Chart](/components/line-chart), [Bar Chart](/components/bar-chart) or
[Area Chart](/components/area-chart), which have options of their own such as stacking and interpolation.

Category labels thin themselves out when there is no room for all of them. A chart is a picture to a screen reader, so
offer the numbers too: `GetAccessibleData()` returns every value with its labels, ready for a table.

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`ComposedChart`](/csharp/composed-chart) and [`ChartSeries`](/csharp/chart-series) list everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Accent` | `IBrush?` | `null` | Series color. Uses the active theme primary brush when unset. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `CategoryLabels` | `IReadOnlyList<string>` | `empty` | Names of the values, by index. Shown in tooltips, read by assistive technology and, with `ShowAxisLabels`, written along the axis. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ChartSeries.Axis` | [`ChartAxis`](/csharp/chart-axis)`?` | `null` | A scale of its own for this series, written on the right. |
| `ChartSeries.Brush` | `IBrush?` | `null` | Stroke/bar override; null selects a stable theme palette color. |
| `ChartSeries.Fill` | `IBrush?` | `null` | Area fill override; null selects a translucent series color. |
| `ChartSeries.Id` | `string?` | `null` | Names the series in events and in `Highlight()`. |
| `ChartSeries.IsVisible` | `bool` | `true` | Includes the series in rendering and automatic scale calculation. |
| `ChartSeries.Kind` | [`ChartSeriesKind`](/csharp/chart-series-kind) | `Line` | Whether the series is drawn as bars, a line or an area. |
| `ChartSeries.Label` | `string?` | `null` | The name of the series in a legend and in tooltips. |
| `ChartSeries.Values` | `IReadOnlyList<double>` | `empty` | Observations at category indexes; nonfinite values are missing data. |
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
| `PlotPadding` | `Thickness` | `12` | Insets the plotting area from the control bounds. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ReferenceLines` | `ObservableCollection<`[`ChartReferenceLine`](/csharp/chart-reference-line)`>` | `empty` | Horizontal lines marking values of interest, such as a target. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `Series` | `IList<`[`ChartSeries`](/csharp/chart-series)`>` | `empty` | The series to draw, in order. When it has any, it replaces `Values`. <span class="millwork-from">(Inherited from [CategoryChartBase](/csharp/category-chart-base))</span> |
| `ShowAxisLabels` | `bool` | `false` | Whether tick and category labels are drawn. Leave room for them with `PlotPadding`. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `ShowGridLines` | `bool` | `true` | Shows grid lines behind the data. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `StrokeThickness` | `double` | `2` | Thickness of the line and area strokes. |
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

Style the control through its type, `mw|ComposedChart`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| Millwork surface, foreground, primary and outline resources | Shared colors used by the composed/native controls. |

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
