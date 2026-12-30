# Compare

## Overview

`Compare` puts two pieces of content in the same space and lets people drag a divider to reveal one or the
other. Use it for a before-and-after photo, two versions of a design, a light and a dark theme, or any pair
where seeing them in the same place is the point.

## Examples

<Example example="compare" poster="/snapshots/fig-compare-light.png" posterDark="/snapshots/fig-compare-dark.png" :height="620" caption="Drag the divider, or press anywhere on the picture. Focus it and use the arrow keys." />

```xml
<mw:Compare FirstLabel="Before" SecondLabel="After" Width="440" Height="260">
  <mw:Compare.First><Image Source="before.jpg" Stretch="UniformToFill" /></mw:Compare.First>
  <mw:Compare.Second><Image Source="after.jpg" Stretch="UniformToFill" /></mw:Compare.Second>
</mw:Compare>
```

`First` shows on the left and `Second` on the right. Both are laid out at the full size of the control, so they
line up exactly and neither is squeezed as the divider moves. Give both the same size and stretch, as in the
example, and a photo stays put while the divider passes over it.

`Position` runs from 0, with the divider at the left edge and only `Second` showing, to 1, with the divider at the
right edge and only `First` showing. It binds two-way. `PositionCommitted` fires once when a drag or a key press
finishes, with the final position, which is the moment to save it.

```xml
<mw:Compare Position="{Binding Split, Mode=TwoWay}" Orientation="Vertical" ShowHandle="False" />
```

### Direction and handle

`Orientation` sets how the two contents are arranged. Horizontal, the default, puts them side by side with an
upright divider. Vertical stacks them, `First` on top, with a flat divider that moves up and down.
`ShowHandle` turns off the round grip when you want a plain line, as in a hero banner.

### Labels

`FirstLabel` and `SecondLabel` draw a small caption in the corner of each side and give screen readers the name of
each. They are clipped with their side, so a label never floats over the other picture.

### Keyboard, touch and read-only

The control takes focus when pressed. **Left** and **Right** move the divider for a horizontal comparison, **Up** and
**Down** for a vertical one, by `KeyboardStep` of the whole. **Page Up** and **Page Down** move four steps, and
**Home** and **End** jump to the edges. The whole surface is the drag target, so a thumb does not have to find a
thin line. `IsReadOnly` shows the position but ignores the pointer and keyboard, while a binding can still move it.

## Usage notes

Make the two contents the same size and shape, or the comparison will mislead. For more than two things to
compare, use [Tabs](/components/tabs) or a [Carousel](/components/carousel). When the pointer should not be able to
drag over interactive content, such as buttons inside `First`, set `IsReadOnly` and move the divider with a
[Slider](/components/slider) bound to `Position`.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`Compare`](/csharp/compare) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `First` | `object?` | `null` | What shows on the left, or on the top when vertical. It fills the whole control. |
| `FirstLabel` | `string?` | `null` | A short caption for the first side, such as "Before". |
| `IsReadOnly` | `bool` | `false` | Ignores the pointer and keyboard. Bindings can still move the divider. |
| `KeyboardStep` | `double` | `0.05` | How far an arrow key moves the divider, as a fraction of the whole. |
| `Orientation` | `Orientation` | `Horizontal` | Side by side with an upright divider, or stacked with a flat one. |
| `Position` | `double` | `0.5` | Where the divider sits, from 0 to 1. Binds two-way. |
| `Second` | `object?` | `null` | What shows on the right, or on the bottom. It fills the whole control. |
| `SecondLabel` | `string?` | `null` | A short caption for the second side, such as "After". |
| `ShowHandle` | `bool` | `true` | Shows the round grip on the divider. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| — | — | No component-specific public methods. Standard Avalonia methods remain available. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `PositionCommitted` | [`CompareEventArgs`](/csharp/compare-event-args) | Raised when a drag or key press finishes moving the divider, with the final `Position`. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Compare`. A name with a colon is a state: add it to the type, as in `mw|Compare:dragging`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `MillworkBrushOutline` | The border around the comparison. |
| `MillworkBrushForegroundOnAccent` | The divider line. |
| `MillworkBrushSurfaceRaised` | The round grip. |
| `MillworkBrushFocusRing` | The border and grip when focused from the keyboard. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:dragging` | Someone is dragging it. |
| `:no-handle` | `ShowHandle` is false. |
| `:readonly` | `IsReadOnly` is true. |
| `:vertical` | `Orientation` has this value. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushFocusRing` | Border in `:focus-visible`; border of the handle in `:focus-visible`. |
| `MillworkBrushForeground` | Text of the grip. |
| `MillworkBrushForegroundOnAccent` | Background of the line. |
| `MillworkBrushOutline` | Border. |
| `MillworkBrushOutlineStrong` | Border of the handle. |
| `MillworkBrushPrimarySubtle` | Background of the handle in `:dragging`. |
| `MillworkBrushSurfaceRaised` | Background of the handle. |
| `MillworkBrushSurfaceVariant` | Background. |
| `MillworkFontSizeSm` | Text size of the text. |
| `MillworkRadiusMd` | Corners. |
