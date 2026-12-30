# Radar Chart

## Overview

Compares scores on several subjects, set around a center: quality, speed, support and so on. The shape shows at a glance where
something is strong and weak.

Every subject uses the same scale, so convert different units first. It works for three to about eight subjects and two or
three series. For more, use a [Bar Chart](/components/bar-chart).

## Examples

### Basic use

<Example example="radar-chart" poster="/snapshots/fig-radar-chart-light.png" posterDark="/snapshots/fig-radar-chart-dark.png" :height="680" caption="Category labels, radial grids, markers, and overlapping comparison series." />

```xml
<mw:RadarChart Values="{Binding Scores}" Labels="{Binding Categories}"
               Minimum="0" Maximum="100" Height="360" />
```

Set `Minimum` and `Maximum`, so that a score looks the same in every chart.

### Several series

```csharp
chart.Labels = new[] { "Quality", "Speed", "Support", "Value", "Reliability", "Reach" };
chart.Minimum = 0;
chart.Maximum = 100;
chart.Series.Add(new ChartSeries { Label = "Current", Values = new double[] { 85, 65, 90, 75, 55, 80 } });
chart.Series.Add(new ChartSeries { Label = "Comparison", Values = new double[] { 70, 85, 65, 80, 90, 60 } });
```

`Brush` is the color of a series, and `IsVisible` hides it.

### Lines and shape

```xml
<mw:RadarChart Values="{Binding Scores}" Labels="{Binding Categories}"
               GridShape="Circle" ShowFill="False" ShowMarkers="True"
               StartAngle="-90" Clockwise="True" />
```

`GridShape` is `Polygon` or `Circle`. `ShowGridLines` draws the rings and `ShowAxisLines` the lines from the center.
`ShowFill`, `ShowMarkers` and `ShowLabels` turn the other parts on and off.

## Usage notes

- A series with a missing value is drawn as a line with a gap, without a fill.
- **When you change a plain list or array**, call `Refresh()`. An `ObservableCollection` is followed by itself.
- **For people who cannot see the chart**, offer the numbers as well. `GetAccessibleData()` returns every value with its labels.

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`RadarChart`](/csharp/radar-chart) and [`ChartSeries`](/csharp/chart-series) list everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Accent` | `IBrush?` | `null` | First-series color override. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `CategoryLabels` | `IReadOnlyList<string>` | `empty` | Names of the values, by index. Shown in tooltips, read by assistive technology and, with `ShowAxisLabels`, written along the axis. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ChartSeries.Brush` | `IBrush?` | `null` | Series stroke/bar brush. Null chooses a stable theme color by series index. |
| `ChartSeries.Fill` | `IBrush?` | `null` | Area/radar fill override. Null chooses a translucent version of the series color. |
| `ChartSeries.IsVisible` | `bool` | `true` | Includes the series in rendering and automatic scale calculation. |
| `ChartSeries.Label` | `string?` | `null` | Name available to an application-supplied legend or tooltip. |
| `ChartSeries.Values` | `IReadOnlyList<double>` | `empty` | Observations at category indexes. NaN and infinity denote missing observations. |
| `Clockwise` | `bool` | `true` | Direction of category progression. |
| `DataItemsProvider` | `Func<IReadOnlyList<`[`ChartDataItem`](/csharp/chart-data-item)`>>?` | `null` | Supplies the items that tooltips, highlighting and assistive technology describe, in place of the ones the chart works out itself. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Fill` | `IBrush?` | `null` | Chart-wide polygon fill override. |
| `FillOpacity` | `double` | `1` | Additional fill opacity, clamped to 0–1. |
| `GridLineBrush` | `IBrush?` | `null` | Ring and spoke brush; null uses the outline token. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `GridLineCount` | `int` | `5` | Number of rings, clamped to 2–12. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `GridLineThickness` | `double` | `1` | Ring and spoke width; zero hides both. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `GridShape` | [`RadarGridShape`](/csharp/radar-grid-shape) | `Polygon` | Polygon or Circle rings. |
| `HighlightedItem` | [`ChartDataItem`](/csharp/chart-data-item)`?` | `null` | The value the pointer, the keyboard or `Highlight()` is on. Read-only. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `IsInteractive` | `bool` | `true` | Whether the pointer and the keyboard can highlight and activate values. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `LabelBrush` | `IBrush?` | `null` | Caption brush; null uses muted foreground. |
| `LabelFontSize` | `double` | `12` | Caption size, clamped to 1–96. |
| `LabelGap` | `double` | `8` | Space between captions and the outer ring. |
| `Labels` | `IReadOnlyList<string>` | `empty` | Category captions in observation order. |
| `MarkerSize` | `double` | `6` | Marker diameter in pixels. |
| `Minimum / Maximum` | `double` | `NaN` | Explicit shared radial scale bounds; NaN chooses automatic bounds. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `PlotPadding` | `Thickness` | `12` | Space around the chart, before label reservation. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ReferenceLines` | `ObservableCollection<`[`ChartReferenceLine`](/csharp/chart-reference-line)`>` | `empty` | Horizontal lines marking values of interest, such as a target. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `Series` | `IList<`[`ChartSeries`](/csharp/chart-series)`>` | `empty` | Named, styled, visible/hidden profiles sharing the scale. <span class="millwork-from">(Inherited from [CategoryChartBase](/csharp/category-chart-base))</span> |
| `ShowAxisLabels` | `bool` | `false` | Whether tick and category labels are drawn. Leave room for them with `PlotPadding`. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `ShowAxisLines` | `bool` | `true` | Spoke visibility, independently of rings. |
| `ShowFill` | `bool` | `true` | Fills complete polygons. |
| `ShowGridLines` | `bool` | `true` | Concentric ring visibility. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `ShowLabels` | `bool` | `true` | Caption visibility and space reservation. |
| `ShowMarkers` | `bool` | `true` | Finite observation marker visibility. |
| `StartAngle` | `double` | `-90` | First axis angle in degrees; normalized modulo 360. |
| `StrokeThickness` | `double` | `2` | Profile outline width; zero hides strokes. |
| `TooltipFormatter` | `Func<`[`ChartDataItem`](/csharp/chart-data-item)`, string>?` | `null` | Writes the tooltip for a value. Unset, it reads `Label: value`. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `TooltipMode` | [`ChartTooltipMode`](/csharp/chart-tooltip-mode) | `Item` | Whether a tooltip describes one value or every value at the same index. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ValueAxis` | [`ChartAxis`](/csharp/chart-axis)`?` | `null` | Ticks, number format and scale of the value axis. <span class="millwork-from">(Inherited from [CartesianChartBase](/csharp/cartesian-chart-base))</span> |
| `Values` | `IReadOnlyList<double>` | `empty` | Single-profile fallback when Series is empty. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearValues()` | `void` | Clears fallback Values. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `GetAccessibleData()` | `IReadOnlyList<`[`ChartDataItem`](/csharp/chart-data-item)`>` | Every item the chart shows, as data. Use it to offer the same figures as a table. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `GetValueRange()` | `(double Minimum, double Maximum)` | Shared finite bounds across visible series and explicit overrides. <span class="millwork-from">(Inherited from [CategoryChartBase](/csharp/category-chart-base))</span> |
| `Highlight(string? seriesId, int index = -1)` | `void` | Highlights an item as if the pointer were over it. Pass a null series to clear it. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Refresh()` | `void` | Redraws after in-place edits and raises DataChanged. <span class="millwork-from">(Inherited from [CategoryChartBase](/csharp/category-chart-base))</span> |
| `SetValues(IEnumerable<double>? values)` | `void` | Replaces fallback Values and raises DataChanged. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `TryGetPoint(int seriesIndex, int categoryIndex, out Point point)` | `bool` | Gets a visible finite observation in local coordinates; false for missing data, hidden series, fewer than three axes, or no plot room. |
| `TryGetValue(int index, out double value)` | `bool` | Queries the fallback list, independent of Series. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `TryHitTest(Point position, out ChartDataItem item)` | `bool` | Finds the item at a position in the chart's coordinates. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `DataChanged` | `EventArgs` | Explicit data methods, series changes, and notifying label/value/series updates while attached. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `HighlightChanged` | [`ChartItemEventArgs`](/csharp/chart-item-event-args) | Raised when another item is highlighted by the pointer, a key or `Highlight()`. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ItemActivated` | [`ChartItemEventArgs`](/csharp/chart-item-event-args) | Raised when an item is clicked, tapped, or chosen with Enter. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|RadarChart`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `RadarChart` | Style the custom-drawn chart through its public properties. |
| `MillworkBrushPrimary / MillworkBrushPrimarySubtle` | Default first-series stroke and subtle fill. |
| `MillworkBrushSuccess / MillworkBrushWarning / MillworkBrushDanger / MillworkBrushInfo` | Stable comparison-series palette. |
| `MillworkBrushOutline` | Default rings and spokes. |
| `MillworkBrushForegroundMuted` | Default category captions. |
| `ChartSeries.Brush / Fill` | Per-profile semantic colors and polygon fill. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDanger` | The fourth series. |
| `MillworkBrushForegroundMuted` | Axis labels. |
| `MillworkBrushInfo` | The fifth series; after it the colors start again. |
| `MillworkBrushPrimary` | The first series, unless `Accent` or the series' `Brush` is set. |
| `MillworkBrushSuccess` | The second series. |
| `MillworkBrushWarning` | The third series. |
