# Sparkline

## Overview

A small chart without axes, to put beside a number or in a table. It shows whether something goes up or down, not the exact
values.

For values that people need to read, use a [Line Chart](/components/line-chart).

## Examples

### Basic use

```xml
<mw:Sparkline Values="{Binding WeeklyOrders}" Width="150" Height="48" />
<mw:Sparkline Values="{Binding Revenue}" Kind="Bar" Width="150" Height="48" />
```

<Example example="sparkline" poster="/snapshots/fig-sparkline-graphs-light.png" posterDark="/snapshots/fig-sparkline-graphs-dark.png" :height="510" caption="Choose line, area, or bar treatment for a compact trend beside a metric." />

`Kind` is `Line`, `Area` or `Bar`. Bars start at zero. The scale follows the values, so two sparklines beside each other cannot be compared by height.

## Usage notes

- `ShowLastPoint` marks the newest value.
- **When you change a plain list or array**, call `Refresh()`. An `ObservableCollection` is followed by itself.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`Sparkline`](/csharp/sparkline) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Fill` | `IBrush?` | `null` | Area fill, used only for `Area`. |
| `Kind` | [`SparklineKind`](/csharp/sparkline-kind) | `Line` | Line, Area, or Bar. |
| `ShowLastPoint` | `bool` | `true` | Marks the newest value on line and area views. |
| `Stroke` | `IBrush?` | `null` | Line or column color. |
| `StrokeThickness` | `double` | `2.5` | Line width. |
| `Values` | `IReadOnlyList<double>?` | `null` | Ordered series; notifying collections redraw automatically. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Refresh()` | `void` | Redraws after editing a non-notifying series in place. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| — | — | No component-specific public events. Standard Avalonia input and lifecycle events remain available. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Sparkline`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushPrimary` | Line. |
| `MillworkBrushPrimarySubtle` | Fill. |
