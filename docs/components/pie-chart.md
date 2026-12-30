# Pie Chart

## Overview

A circle cut into the parts of a whole. It works for two to five parts, when a rough idea is enough.

To compare parts, or with more of them, use a [Bar Chart](/components/bar-chart). People compare lengths better than angles.

## Examples

### Basic use

<Example example="pie-chart" poster="/snapshots/fig-pie-chart-light.png" posterDark="/snapshots/fig-pie-chart-dark.png" :height="620" />

```xml
<mw:PieChart Values="{Binding ChannelShare}" />
```

The chart works out the shares, so the values do not need to add up to 100. They cannot be negative.

### A donut

```xml
<mw:PieChart Values="{Binding ChannelShare}" InnerRadiusRatio="0.6" SliceOutlineThickness="3" />
```

`InnerRadiusRatio` makes a hole, from 0 to 0.9. It is a good place for the total.

## Usage notes

- **To choose the colors**, set `Palette`.
- **To name the parts**, set `CategoryLabels`. The names show when people point at a part.
- `StartAngle` turns the circle, and `SliceOutlineThickness` draws a line between the parts.
- **For people who cannot see the chart**, offer the numbers as well. `GetAccessibleData()` returns every value with its label.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`PieChart`](/csharp/pie-chart) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Accent` | `IBrush?` | `null` | Series color. Uses the active theme primary brush when unset. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `CategoryLabels` | `IReadOnlyList<string>` | `empty` | Names of the values, by index. Shown in tooltips, read by assistive technology and, with `ShowAxisLabels`, written along the axis. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `DataItemsProvider` | `Func<IReadOnlyList<`[`ChartDataItem`](/csharp/chart-data-item)`>>?` | `null` | Supplies the items that tooltips, highlighting and assistive technology describe, in place of the ones the chart works out itself. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `HighlightedItem` | [`ChartDataItem`](/csharp/chart-data-item)`?` | `null` | The value the pointer, the keyboard or `Highlight()` is on. Read-only. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `InnerRadiusRatio` | `double` | `0` | Hole radius as a fraction of the outer radius; zero draws a pie. |
| `IsInteractive` | `bool` | `true` | Whether the pointer and the keyboard can highlight and activate values. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Palette` | `IReadOnlyList<IBrush>` | `empty` | Slice brushes, repeated when there are more slices than brushes. Empty uses theme colors. |
| `PlotPadding` | `Thickness` | `12` | Insets the plotting area from the control bounds. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `SliceOutline` | `IBrush?` | `null` | Slice outline brush; null uses the theme surface brush. |
| `SliceOutlineThickness` | `double` | `0` | Slice outline width; zero omits the outline. |
| `StartAngle` | `double` | `-90` | Start angle of the first slice in degrees. |
| `TooltipFormatter` | `Func<`[`ChartDataItem`](/csharp/chart-data-item)`, string>?` | `null` | Writes the tooltip for a value. Unset, it reads `Label: value`. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Values` | `IReadOnlyList<double>` | `empty` | Ordered observations. Replace the list or use SetValues() to update the chart. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearValues()` | `void` | Clears the values through SetValues(). <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `GetAccessibleData()` | `IReadOnlyList<`[`ChartDataItem`](/csharp/chart-data-item)`>` | Every item the chart shows, as data. Use it to offer the same figures as a table. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Highlight(string? seriesId, int index = -1)` | `void` | Highlights an item as if the pointer were over it. Pass a null series to clear it. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `SetValues(IEnumerable<double>? values)` | `void` | Replaces the values, preserves the binding, and raises DataChanged. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `TryGetValue(int index, out double value)` | `bool` | Returns whether the index exists and writes the value to the out parameter. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `TryHitTest(Point position, out ChartDataItem item)` | `bool` | Finds the item at a position in the chart's coordinates. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `DataChanged` | `EventArgs` | Raised by the component data-update methods after replacing or clearing data. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `HighlightChanged` | [`ChartItemEventArgs`](/csharp/chart-item-event-args) | Raised when another item is highlighted by the pointer, a key or `Highlight()`. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ItemActivated` | [`ChartItemEventArgs`](/csharp/chart-item-event-args) | Raised when an item is clicked, tapped, or chosen with Enter. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|PieChart`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `PieChart` | Style the rendered plot through its brush, stroke, padding, and geometry properties above. |
| `MillworkBrushSuccess` | Second default slice color. |
| `MillworkBrushWarning` | Third default slice color. |
| `MillworkBrushDanger` | Fourth default slice color. |
| `MillworkBrushInfo` | Fifth default slice color. |
| `MillworkBrushSurface` | Default slice-outline brush. |
| `MillworkBrushSurfaceRaised` | Fill of the donut center. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDanger` | The fourth slice. |
| `MillworkBrushInfo` | The fifth slice; after it the colors start again. |
| `MillworkBrushPrimary` | The first slice, unless `Accent` or `Palette` is set. |
| `MillworkBrushSuccess` | The second slice. |
| `MillworkBrushSurface` | The line between slices, unless `SliceOutline` is set. |
| `MillworkBrushWarning` | The third slice. |
