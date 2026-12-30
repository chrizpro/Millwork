# Heat Map

## Overview

A grid in which the color shows how high each value is. Use it to find a pattern over two things, such as the hours of each day.

People cannot read exact values from a color. If they need them, use a [Data Grid](/components/data-grid).

## Examples

### Basic use

<Example example="heat-map" poster="/snapshots/fig-heat-map-light.png" posterDark="/snapshots/fig-heat-map-dark.png" :height="620" />

```xml
<mw:HeatMap Cells="{Binding ActivityByDayAndHour}" Rows="7" Columns="24" />
```

`Cells` is a list of [`HeatMapCell`](/csharp/chart-data), each with a `Row`, a `Column` and a `Value`. Rows and columns count from 0. Without
`Rows` and `Columns`, the grid is as large as the cells need.

## Usage notes

- **To compare two heat maps**, give them the same `Minimum` and `Maximum`. The colors then mean the same.
- **To choose the colors**, set `LowBrush` and `HighBrush` to solid colors.
- The chart does not write names beside its rows and columns. Put them next to it.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`HeatMap`](/csharp/heat-map) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Accent` | `IBrush?` | `null` | Series color. Uses the active theme primary brush when unset. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `CategoryLabels` | `IReadOnlyList<string>` | `empty` | Names of the values, by index. Shown in tooltips, read by assistive technology and, with `ShowAxisLabels`, written along the axis. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `CellGap` | `double` | `3` | Spacing between heat-map cells in device-independent pixels. |
| `Cells` | `IReadOnlyList<HeatMapCell>` | `empty` | Heat-map cells containing row, column, and value. |
| `Columns` | `int` | `0` | Column count; zero infers it from the cells. |
| `DataItemsProvider` | `Func<IReadOnlyList<`[`ChartDataItem`](/csharp/chart-data-item)`>>?` | `null` | Supplies the items that tooltips, highlighting and assistive technology describe, in place of the ones the chart works out itself. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `HighBrush` | `IBrush?` | `null` | Color at the high end of the heat-map scale. |
| `HighlightedItem` | [`ChartDataItem`](/csharp/chart-data-item)`?` | `null` | The value the pointer, the keyboard or `Highlight()` is on. Read-only. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `IsInteractive` | `bool` | `true` | Whether the pointer and the keyboard can highlight and activate values. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `LowBrush` | `IBrush?` | `null` | Color at the low end of the heat-map scale. |
| `Maximum` | `double` | `NaN` | Upper color-domain bound. NaN chooses a bound from finite cell values. |
| `Minimum` | `double` | `NaN` | Lower color-domain bound. NaN chooses a bound from finite cell values. |
| `PlotPadding` | `Thickness` | `12` | Insets the plotting area from the control bounds. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Rows` | `int` | `0` | Row count; zero infers it from the cells. |
| `TooltipFormatter` | `Func<`[`ChartDataItem`](/csharp/chart-data-item)`, string>?` | `null` | Writes the tooltip for a value. Unset, it reads `Label: value`. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `TooltipMode` | [`ChartTooltipMode`](/csharp/chart-tooltip-mode) | `Item` | Whether a tooltip describes one value or every value at the same index. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearCells()` | `void` | Clears heat-map cells and raises DataChanged. |
| `GetAccessibleData()` | `IReadOnlyList<`[`ChartDataItem`](/csharp/chart-data-item)`>` | Every item the chart shows, as data. Use it to offer the same figures as a table. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `Highlight(string? seriesId, int index = -1)` | `void` | Highlights an item as if the pointer were over it. Pass a null series to clear it. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `SetCells(IEnumerable<HeatMapCell>? cells)` | `void` | Replaces heat-map cells and raises DataChanged. |
| `TryHitTest(Point position, out ChartDataItem item)` | `bool` | Finds the item at a position in the chart's coordinates. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `DataChanged` | `EventArgs` | Raised by the component data-update methods after replacing or clearing data. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `HighlightChanged` | [`ChartItemEventArgs`](/csharp/chart-item-event-args) | Raised when another item is highlighted by the pointer, a key or `Highlight()`. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |
| `ItemActivated` | [`ChartItemEventArgs`](/csharp/chart-item-event-args) | Raised when an item is clicked, tapped, or chosen with Enter. <span class="millwork-from">(Inherited from [ChartBase](/csharp/chart-base))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|HeatMap`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `HeatMap` | Style the rendered plot through its brush, stroke, padding, and geometry properties above. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushPrimary` | The cells with the highest values, unless `HighBrush` or `Accent` is set. |
| `MillworkBrushPrimarySubtle` | The cells with the lowest values, unless `LowBrush` is set. |
