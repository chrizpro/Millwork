# Rating

## Overview

A row of stars for giving or showing a score. For a number on a longer scale, use a [Slider](/components/slider).

## Examples

### Basic use

```xml
<mw:Rating Value="{Binding Score}" Maximum="5" />
```

<Example example="rating"
  poster="/snapshots/fig-rating-light.png"
  posterDark="/snapshots/fig-rating-dark.png"
  :height="520"
  caption="Try pointer and keyboard selection, then switch it to display-only." />

`Value` is a `double`, binds two-way, and stays between zero and `Maximum`. People can press a star, use the arrow keys, or
press <kbd>Home</kbd> for none and <kbd>End</kbd> for the most.

### Half stars

```xml
<mw:Rating Value="3.5" AllowHalf="True" />
```

With `AllowHalf`, the left half of a star is worth half. `Precision` sets any other step, such as `0.25`.

Both are about what people can choose. A value you set yourself is never rounded, so a read-only average of 4.7 fills the
last star for seven tenths.

### Clearing and colors

<Example example="rating-options" poster="/snapshots/fig-rating-options-light.png" posterDark="/snapshots/fig-rating-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<mw:Rating Value="{Binding Score}" AllowClear="False" ToggleOnClick="True"
           ActiveBrush="DeepPink" InactiveBrush="LightGray" />
```

- `AllowClear="False"` stops people from going back to no stars. A binding can still set zero, for *not rated yet*.
- `ToggleOnClick` clears the rating when the same star is pressed again.
- `ActiveBrush`, `InactiveBrush` and `SymbolGeometry` change the colors and the shape.

## Usage notes

- `RatingCommitted` is raised once for each choice a person makes. Save on that.
- `SetRating()` and `ClearRating()` change the value from code and return whether they could.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`Rating`](/csharp/rating) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ActiveBrush` | `IBrush?` | `null` | Custom brush for selected symbols. |
| `AllowClear` | `bool` | `true` | Allows interaction to clear the rating to zero. |
| `AllowHalf` | `bool` | `false` | Lets people choose half stars. |
| `CanRate` | `Func<double, bool>?` | `null` | Decides whether a rating can be given. |
| `EmptySymbolGeometry` | `Geometry?` | `null` | The shape of an empty star. When null, the same shape as a filled one. |
| `HighlightSelectedOnly` | `bool` | `false` | Fills only the chosen star, not the ones before it. |
| `HoverValue` | `double?` | `null` | The score under the pointer, or null. Read-only. |
| `InactiveBrush` | `IBrush?` | `null` | Custom brush for unselected symbols. |
| `IsReadOnly` | `bool` | `false` | Keeps the current value visible while disabling pointer and keyboard changes. |
| `Maximum` | `int` | `5` | Number of rating steps; coerced to at least one. |
| `Precision` | `double` | `1` | The smallest step people can choose, between zero and one. A value set by the app is not rounded to it. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Small, Medium or Large star scale. |
| `SymbolGeometry` | `Geometry?` | `null` | Custom vector geometry replacing the star. |
| `ToggleOnClick` | `bool` | `false` | Clicking the selected rating clears it when AllowClear is enabled. |
| `Value` | `double` | `0` | Two-way selected value, clamped to zero through Maximum. |
| `ValueText` | `string` | `"0 of 5"` | The score as text, such as "4 of 5". |
| `ValueTextFormatter` | `Func<double, string>?` | `null` | Writes the score as words, such as "Good", for the label and for screen readers. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearRating()` | `bool` | Clears the rating to zero. |
| `SetRating(double value)` | `bool` | Requests a rating between zero and Maximum. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `RatingCommitted` | `EventArgs` | Raised after a rating request commits. |
| `HoverChanged` | `EventArgs` | Raised when the pointer moves to another score. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Rating`. A name with a colon is a state: add it to the type, as in `mw|Rating:large`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

Filled stars use `MillworkBrushPrimary`; empty stars use `MillworkBrushOutlineStrong`. Hover and focus resolve through the same semantic interaction tokens as the rest of Millwork.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:large`, `:medium`, `:small` | `Size` has this value. |
| `:pointer` | The last input was a mouse or a pen. |
| `:readonly` | `IsReadOnly` is true. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushHover` | Background in `:pointer:pointerover`. |
| `MillworkBrushOutlineStrong` | Empty stars. |
| `MillworkBrushPrimary` | Filled stars. |
| `MillworkBrushPrimarySubtleHover` | Background in `:focus-visible`. |
| `MillworkControlHeightLg` | Minimum height in `:large`. |
| `MillworkControlHeightMd` | Minimum height. |
| `MillworkControlHeightSm` | Minimum height in `:small`. |
| `MillworkRadiusSm` | Corners. |
| `MillworkTouchTargetMin` | Touch min height. |
