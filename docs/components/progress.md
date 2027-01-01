# Progress

## Overview

Shows how far something is, or that it is busy. It can be a bar, a ring, a gauge or a row of segments.

Use it when people wait longer than about a second. For content that is still loading, a [Skeleton](/components/skeleton) shows where it
will come. For several parts of one total, use a [Meter Group](/components/meter-group).

## Examples

### Basic use

```xml
<mw:Progress Value="{Binding UploadedBytes}" Maximum="{Binding TotalBytes}" />
<mw:Progress Label="Uploading photos" ShowValue="True" Value="{Binding Percent}" />
<mw:Progress IsIndeterminate="True" />
```

<Figure src="/snapshots/fig-progress-light.png" dark="/snapshots/fig-progress-dark.png" alt="Bars at several values, bars with a label and percentage, a success-colored bar and a thicker bar" />

`Value` goes from `Minimum` to `Maximum`, 0 to 100 unless you change them. Give it the numbers you have, such as bytes sent and
bytes in total. `Foreground` changes the color.

### Bar, ring, gauge or segments

<Example
  example="progress"
  poster="/snapshots/fig-progress-variants-light.png"
  posterDark="/snapshots/fig-progress-variants-dark.png"
  :height="700"
  caption="Switch Variant to see the same value drawn four ways." />

```xml
<mw:Progress Variant="Circular" Value="65" ShowValue="True" Diameter="48" />
<mw:Progress Variant="Gauge" Value="72" ShowValue="True" Diameter="96" />
<mw:Progress Variant="Segmented" Value="60" SegmentCount="5" />
```

| Variant | Use it for |
| --- | --- |
| `Linear` | The default bar. Has a label, a percentage above it, and a buffer. Best for uploads and downloads. |
| `Circular` | A ring that fills clockwise from the top. Compact, so it fits inside a button, a table cell or an avatar. |
| `Gauge` | A three-quarter dial open at the bottom, with the value in the middle. For a score, a quota or a level. |
| `Segmented` | A bar split into equal pieces, filled a whole piece at a time. For steps completed, password strength or a rating. |

`ShowValue` writes the percentage, and `ValueFormat` how, such as `"{0:0.0}% complete"`. `Diameter` sizes a ring or a gauge, and
`StrokeThickness` is the height of a bar. Without it, a bar is as high as its `MinHeight`.

### When you do not know how long it takes

```xml
<mw:Progress IsIndeterminate="True" />
<mw:Progress Variant="Circular" IsIndeterminate="True" Diameter="20" />
```

Do not make up a percentage. Set `IsIndeterminate`, and the control moves without showing a value. It keeps still when people have asked for less
motion (`MillworkPreferences.ReduceMotion`).

### In a button

<Figure src="/snapshots/fig-progress-in-controls-light.png" dark="/snapshots/fig-progress-in-controls-dark.png" alt="Buttons showing a spinner and a ring filling to 40 and 85 percent, and a data grid with a progress bar column and a segmented column" />

`IsLoading` puts a spinner in a button, and `LoadingProgress` turns it into a ring that fills. For anything else, use
`LoadingContent`:

```xml
<mw:Button Content="Uploading" IsLoading="True" LoadingProgress="{Binding Percent}" />

<mw:Button Content="Importing" IsLoading="True">
    <mw:Button.LoadingContent>
        <mw:Progress Variant="Segmented" Value="{Binding Step}" Maximum="4" SegmentCount="4" Width="60" MinHeight="6" />
    </mw:Button.LoadingContent>
</mw:Button>
```

### In a table

```xml
<mw:DataGrid ItemsSource="{Binding Tasks}">
    <mw:DataGridColumn Header="Task" Binding="{Binding Name}" Flex="2" />
    <mw:DataGridProgressColumn Header="Done" Binding="{Binding Percent}" Flex="2" />
    <mw:DataGridProgressColumn Header="Level" Binding="{Binding Level}" Variant="Segmented"
                               Maximum="4" SegmentCount="4" ShowValue="False" Width="120" />
</mw:DataGrid>
```

`DataGridProgressColumn` draws the number of each row. People can sort and search it like any other column. For more than that, put a
`Progress` in a `CellTemplate`.

### Stripes and ends

<Figure src="/snapshots/fig-progress-shapes-light.png" dark="/snapshots/fig-progress-shapes-dark.png" alt="Progress bars with rounded, slightly rounded and square ends, and striped bars" />

```xml
<mw:Progress Value="65" IsStriped="True" Shape="Square" />
```

`Shape` is `Full` with round ends, `Rounded` or `Square`.

### Try the options

<Example example="progress-options" poster="/snapshots/fig-progress-options-light.png" posterDark="/snapshots/fig-progress-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

## Usage notes

- **For media that loads ahead**, set `BufferValue`. A bar draws it as a paler part in front of the value.
- **To react when it is done**, handle `Completed`.
- A row of segments fills whole segments only. With five segments, 60 fills three.

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`Progress`](/csharp/progress), [`Button`](/csharp/button) and [`DataGridProgressColumn`](/csharp/data-grid-progress-column) list everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ArcStartAngle` | `double` | `-90` | Where the arc starts, in degrees. Read-only. |
| `ArcTrackSweep` | `double` | `359.99` | The angle the unfilled track covers: a full circle, or three quarters for a gauge. Read-only. |
| `BufferBrush` | `IBrush?` | `null` | Brush for the buffered part. |
| `BufferFraction` | `double` | `0` | The buffered proportion from 0 to 1. Never less than `Fraction`. |
| `BufferValue` | `double?` | `null` | Amount prepared ahead of Value on a bar. Null hides it. |
| `Button.LoadingProgress` | `double?` | `null` | Turns a button's loading spinner into a ring that fills. |
| `CenterFontSize` | `double` | `10.4` | Text size for the value in the middle of a ring or gauge. Read-only. |
| `DataGridProgressColumn.Diameter` | `double` | `28` | Size of a ring or gauge cell. |
| `DataGridProgressColumn.Maximum` | `double` | `100` | The value that counts as full. One hundred by default. |
| `DataGridProgressColumn.Minimum` | `double` | `0` | The value that counts as empty. Zero by default. |
| `DataGridProgressColumn.SegmentCount` | `int` | `5` | Segments in a segmented cell. |
| `DataGridProgressColumn.ShowValue` | `bool` | `true` | Whether each cell also shows its percentage. |
| `DataGridProgressColumn.Variant` | [`ProgressVariant`](/csharp/progress-variant) | `Linear` | The look drawn in each cell. |
| `Diameter` | `double` | `40` | Outer size of a ring or gauge. |
| `EffectiveStrokeThickness` | `double` | `4` | The stroke width actually used once `StrokeThickness` is resolved. Read-only. |
| `Fraction` | `double` | `—` | The proportion done, from 0 to 1. Read-only. |
| `IsAnimationEnabled` | `bool` | `true` | Allows the sweep, spin and pulse. Also off under reduced motion. |
| `IsIndeterminate` | `bool` | `false` | Shows activity without a value. |
| `IsStriped` | `bool` | `false` | Draws diagonal stripes over the filled part. |
| `Label` | `string?` | `null` | Caption above a bar or segments. |
| `Maximum` | `double` | `100` | The value at which progress is full. |
| `Minimum` | `double` | `0` | The value at which progress is empty. |
| `SegmentCount` | `int` | `5` | Number of segments, from 2 to 24. |
| `Segments` | `IReadOnlyList<`[`ProgressSegment`](/csharp/progress-segment)`>` | `—` | The segments of a segmented variant, each filled or not. Read-only. |
| `Shape` | [`ProgressShape`](/csharp/progress-shape) | `Full` | Full, Rounded or Square ends. |
| `ShowTrack` | `bool` | `true` | Draws the faint unfilled part. |
| `ShowValue` | `bool` | `false` | Shows the percentage above a bar, or in the middle of a ring or gauge. |
| `StrokeThickness` | `double` | `NaN` | How thick the ring, gauge, bar or segments are. NaN scales a ring with `Diameter` and makes a bar as high as its `MinHeight`. |
| `SweepAngle` | `double` | `0` | Angle of the filled arc, as the ring and gauge templates draw it. Read-only. |
| `TrackBrush` | `IBrush?` | `null` | Brush for the unfilled part. |
| `Value` | `double` | `0` | How far along it is, kept between Minimum and Maximum. |
| `ValueFormat` | `string` | `"{0:0}%"` | Composite format for the percentage. |
| `ValueText` | `string` | `—` | The percentage as text. Read-only. |
| `Variant` | [`ProgressVariant`](/csharp/progress-variant) | `Linear` | `Linear`, `Circular`, `Gauge` or `Segmented`. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Increment(double amount = 1)` | `bool` | Adds to the current value. |
| `SetProgress(double value)` | `bool` | Clamps the value, switches to determinate and preserves bindings. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Completed` | `EventArgs` | Raised when a determinate value reaches Maximum. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Progress`. A name with a colon is a state: add it to the type, as in `mw|Progress:animated`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `:striped` | Pseudo-class set from `IsStriped`. |
| `MillworkBrushPrimary` | The fill. |
| `MillworkBrushSurfaceVariant` | The unfilled bar and segments. |
| `MillworkBrushForegroundMuted` | The label and the percentage above a bar. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:animated` | `IsAnimationEnabled` is true and motion is not reduced. |
| `:circular`, `:gauge`, `:linear`, `:segmented` | `Variant` has this value. |
| `:custom-stroke` | `StrokeThickness` is set. |
| `:custom-track` | `TrackBrush` is set. |
| `:has-header` | A bar has a `Label` or shows its value. |
| `:indeterminate` | `IsIndeterminate` is true. |
| `:shape-rounded`, `:shape-square` | `Shape` has this value. |
| `:show-center` | A ring shows its value in the middle. |
| `:show-track` | `ShowTrack` is true. |
| `:spinning` | A ring is indeterminate and animating. |
| `:striped` | `IsStriped` is true. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushForeground` | Text of the center. |
| `MillworkBrushForegroundMuted` | Text of the label; text of the value text. |
| `MillworkBrushPrimary` | Text. |
| `MillworkBrushSurfaceVariant` | Background of the track; background of the segments. |
| `MillworkFontSizeSm` | Text size of the label; text size of the value text. |
| `MillworkProgressStripes` | Background of the stripes. |
