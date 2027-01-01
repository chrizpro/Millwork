# Slider

## Overview

Picks a value from a range by dragging, or two values when `IsRange` is on. Use it when the exact number matters less than
where it lies, such as a volume or a price range. For an exact number, use a [Numeric Field](/components/numeric-field).

## Examples

### Basic use

```xml
<mw:Slider Label="Volume"
           Minimum="0" Maximum="100"
           Value="{Binding Volume}"
           ShowValue="True"
           ValueSuffix="%" />
```

<Example
  example="slider-anatomy"
  poster="/snapshots/slider-anatomy-light.png"
  posterDark="/snapshots/slider-anatomy-dark.png"
  :height="640"
  caption="Drag the thumb — the bubble above it shows the value the readout will settle on." />

`Label` names the value and `ShowValue` writes it beside the label. While the thumb is dragged, a bubble above it shows the
value too, which helps when a finger covers the thumb. Turn that off with `ShowValueTooltip="False"`.

It is an Avalonia `Slider`, so `Minimum`, `Maximum`, `SmallChange` and `LargeChange` work as they do there.

### Units and format

```xml
<mw:Slider Label="Storage" Maximum="512" ShowValue="True" ValueSuffix=" GB" />
<mw:Slider Label="Opacity" Maximum="1" ShowValue="True" ValueFormat="P0" />
<mw:Slider Label="Budget"  Maximum="500" ShowValue="True" ValueFormat="C0" />
```

`ValueFormat` is a .NET number format, and `ValueSuffix` is added after it. Without a format, the value has at most two
decimals.

### Two values

<Example
  example="slider-range"
  poster="/snapshots/fig-slider-range-light.png"
  posterDark="/snapshots/fig-slider-range-dark.png"
  :height="560"
  caption="Drag either thumb. Press F6 to switch thumbs from the keyboard." />

```xml
<mw:Slider Label="Price" IsRange="True" Minimum="0" Maximum="500"
           Value="{Binding LowPrice}" UpperValue="{Binding HighPrice}"
           ShowValue="True" ValueSuffix=" USD" MinimumDistance="20" />
```

`Value` is the lower end and `UpperValue` the upper end. Both bind two-way, and `Range` gives them as a pair. The label, ticks,
sizes and messages work as they do for one value.

- `MinimumDistance` keeps the two thumbs apart.
- `AllowThumbSwap` lets a thumb be dragged past the other.
- `CanChangeRange` can refuse a pair.
- `RangePreviewChanged` is raised during a drag, and `RangeCommitted` once at its end.

### Ticks

<Example
  example="slider-ticks"
  poster="/snapshots/slider-ticks-light.png"
  posterDark="/snapshots/slider-ticks-dark.png"
  :height="560"
  caption="Turn snapping on and drag: the thumb lands on ticks whether or not they are drawn." />

```xml
<!-- Marks, no snapping -->
<mw:Slider ShowTicks="True" TickFrequency="10" />

<!-- Snapping, no marks -->
<mw:Slider TickFrequency="5" IsSnapToTickEnabled="True" />
```

`ShowTicks` draws marks and `IsSnapToTickEnabled` moves the value to them. The two are separate: a volume slider may move in
steps of five without showing them.

`Marks` puts labels at values you choose, and `SnapToMarksOnly` allows only those values.

### Size

<Example
  example="slider-sizing"
  poster="/snapshots/slider-sizes-light.png"
  posterDark="/snapshots/slider-sizes-dark.png"
  :height="480" />

### Vertical

<Example
  example="slider-orientation"
  poster="/snapshots/slider-orientation-light.png"
  posterDark="/snapshots/slider-orientation-dark.png"
  :height="430" />

```xml
<mw:Slider Orientation="Vertical" Height="180" Value="{Binding Gain}" />
```

A vertical slider takes its length from `Height`.

### Where the fill starts

<Figure src="/snapshots/fig-slider-origin-light.png" dark="/snapshots/fig-slider-origin-dark.png" alt="Sliders whose filled portion starts at the start, at the center, and at the end" />

```xml
<mw:Slider Minimum="-10" Maximum="10" Origin="Center" Value="4" />
<mw:Slider Minimum="0" Maximum="100" Origin="End" Value="30" />
```

`Origin="Center"` suits a value that goes both ways, such as a balance. It applies to a slider with one value.

### An error, or disabled

<Example
  example="slider-states"
  poster="/snapshots/slider-states-light.png"
  posterDark="/snapshots/slider-states-dark.png"
  :height="520" />

`ErrorText` takes the place of `HelperText` and turns the slider red.

### Uneven steps

`Mapping` decides where each value lies on the track. With `LogarithmicSliderScale` every step multiplies the value, which
suits a range such as 1 to 10,000. The minimum then has to be above zero. You can also
[write a scale of your own](/csharp/models#give-a-slider-your-own-scale).

`Scale` is something else: it changes the number that is shown and not the value.

## Usage notes

- **Save on `ValueCommitted`**, which is raised once when a change is finished. `Value` changes all through a drag.
- **Keyboard:** the arrow keys move by `SmallChange`, or by one tick when the slider snaps to ticks and `SmallChange` is not set; <kbd>Page Up</kbd> and <kbd>Page Down</kbd> by a larger step, and
  <kbd>Home</kbd> and <kbd>End</kbd> go to the ends. In a range, <kbd>F6</kbd> changes to the other thumb and <kbd>Esc</kbd>
  undoes the drag.
- **Touch:** the thumb grows from 18 to 26 pixels, and the area around it to 44.
- `SetSliderValue()`, `Increase()` and `Decrease()` change the value from code and keep its binding.

<Figure
  src="/snapshots/slider-touch-light.png"
  dark="/snapshots/slider-touch-dark.png"
  alt="The same slider with a pointer and with touch, showing the larger knob and taller row"
  :width="420" />

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`Slider`](/csharp/slider) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AllowThumbSwap` | `bool` | `false` | Lets a thumb pass the other, trading places, when the distance is zero. |
| `CanChangeRange` | `Func<SliderRange, bool>?` | `null` | Policy evaluated before a range changes. |
| `CanChangeValue` | `Func<double, bool>?` | `null` | Decides whether a value can be chosen. |
| `DisplayValue` | `string` | `—` | Read-only. The formatted value with the suffix, used by both the readout and the bubble so they cannot disagree. |
| `ErrorText` | `string?` | `null` | Validation message. Non-empty switches the appearance and replaces HelperText. |
| `HelperText` | `string?` | `null` | Guidance below the track. |
| `IsRange` | `bool` | `false` | Adds a second thumb. `Value` is the lower end and `UpperValue` the upper. |
| `IsReadOnly` | `bool` | `false` | Prevents user edits while allowing application bindings to update the displayed value. |
| `Label` | `string?` | `null` | Caption above the track. |
| `LargeChange` | `double` | `10` | How far Page Up and Page Down move the value. <span class="millwork-from millwork-from--avalonia">(Inherited from [RangeBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_RangeBase))</span> |
| `Mapping` | [`ISliderScale`](/csharp/i-slider-scale)`?` | `null` | How values are spread along the track, such as `LogarithmicSliderScale`. |
| `Marks` | `ObservableCollection<`[`SliderMark`](/csharp/slider-mark)`>` | `empty` | Named stops along the track. |
| `Maximum` | `double` | `100` | The high end of the range. <span class="millwork-from millwork-from--avalonia">(Inherited from [RangeBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_RangeBase))</span> |
| `Minimum` | `double` | `0` | The low end of the range. <span class="millwork-from millwork-from--avalonia">(Inherited from [RangeBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_RangeBase))</span> |
| `MinimumDistance` | `double` | `0` | The nearest the two thumbs may come. |
| `Orientation` | `Orientation` | `Horizontal` | Whether it runs across or down. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.Slider](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Slider))</span> |
| `Origin` | [`SliderOrigin`](/csharp/slider-origin) | `Start` | Where the filled portion of the rail starts. |
| `Range` | `SliderRange` | `—` | Both ends as one pair. Read-only. |
| `Scale` | `Func<double, double>?` | `null` | Transforms the raw value for labels. Does not alter the native track's position mapping. |
| `ShowTicks` | `bool` | `false` | Draws tick marks. Display only — snapping is IsSnapToTickEnabled. |
| `ShowValue` | `bool` | `false` | Shows the current value at the trailing end of the label row. |
| `ShowValueTooltip` | `bool` | `true` | Shows the value in a bubble above the thumb while it is dragged. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Small, Medium or Large. Moves the track thickness and the thumb together. |
| `SmallChange` | `double` | `1` | How far an arrow key moves the value. <span class="millwork-from millwork-from--avalonia">(Inherited from [RangeBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_RangeBase))</span> |
| `SnapToMarksOnly` | `bool` | `false` | Lets the thumb stop only at the `Marks`. |
| `TrackMode` | [`SliderTrackMode`](/csharp/slider-track-mode) | `Normal` | Which part of the track is filled. |
| `UpperValue` | `double` | `100` | The upper end of a range. Binds two-way. |
| `Value` | `double` | `0` | The current value, kept between `Minimum` and `Maximum`. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [RangeBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_RangeBase))</span> |
| `ValueFormat` | `string?` | `null` | Standard .NET numeric format string for the readout and the bubble. Defaults to 0.##. |
| `ValueLabelMode` | [`SliderValueLabelMode`](/csharp/slider-value-label-mode) | `Drag` | When the bubble over the thumb is shown. |
| `ValueSuffix` | `string?` | `null` | Appended after the formatted value, for a unit that should not go through the format string. |
| `ValueTextFormatter` | `Func<double, string>?` | `null` | Writes the value as text, in place of `ValueFormat`. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `CancelInteraction()` | `bool` | Abandons a drag and goes back to the value it started from. |
| `CancelRangeInteraction()` | `bool` | Abandons a range gesture in progress and restores the range it began with. |
| `Decrease()` | `bool` | Subtracts SmallChange. |
| `Increase()` | `bool` | Adds SmallChange. |
| `SetSliderValue(double value)` | `bool` | Requests a value, clamped and optionally snapped by the control's range model. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `ValueCommitted` | [`RangeValueCommittedEventArgs`](/csharp/range-value-committed-event-args) | Raised when people let go of the thumb, press a key, or a method changes the value. |
| `RangePreviewChanged` | [`RangeSelectionEventArgs`](/csharp/range-selection-event-args) | Raised continuously while a thumb of a range is dragged or a key is held. |
| `RangeCommitted` | [`RangeSelectionEventArgs`](/csharp/range-selection-event-args) | Raised once when a range gesture ends with a changed range. |
| `RangeInteractionCanceled` | `EventArgs` | Raised when a range gesture is canceled and the range is restored. |
| `PreviewChanged` | [`RangeValueCommittedEventArgs`](/csharp/range-value-committed-event-args) | Raised while the thumb is being dragged, before the value is committed. |
| `InteractionCanceled` | `EventArgs` | Raised when a drag is abandoned. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Slider`. A name with a colon is a state: add it to the type, as in `mw|Slider:dragging`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `:origin-offset` | Pseudo-class set while the fill starts away from the minimum. |
| `MillworkBrushPrimary` / `Pressed` / `Subtle` | The filled track, the pressed thumb and the hover halo. |
| `MillworkBrushSurfaceVariant` | The unfilled track. |
| `MillworkBrushDanger` / `DangerText` | The error appearance. |
| `MillworkSliderTrackSm` / `Md` / `Lg` | Track thickness — 3, 4 and 6. |
| `MillworkSliderThumbSm` / `Md` / `Lg` | Thumb diameter — 14, 18 and 22. |
| `MillworkSliderThumbTouch` | Thumb diameter on touch — 26. |
| `MillworkSliderDecreaseTheme` | The part of the track before the thumb. |
| `MillworkSliderIncreaseTheme` | The part of the track after the thumb. |
| `MillworkSliderThumbTheme` | The thumb. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `Slider:dragging` | Someone is dragging it. |
| `Slider:error` | `ErrorText` is set. |
| `Slider:has-helper` | `HelperText` or `ErrorText` is set. |
| `Slider:has-label` | `Label` is set. |
| `Slider:horizontal`, `Slider:vertical` | `Orientation` has this value. |
| `Slider:large`, `Slider:medium`, `Slider:small` | `Size` has this value. |
| `Slider:origin-offset` | The fill does not start at the beginning, because `Origin` is `Center` or `End`. |
| `Slider:pointer` | The last input was a mouse or a pen. |
| `Slider:range` | `IsRange` is true. |
| `Slider:show-ticks` | `ShowTicks` is true. |
| `Slider:show-value` | `ShowValue` is true. |
| `Slider:touch` | The last input was a finger. |
| `Slider:track-inverted` | `TrackMode` is `Inverted`. |
| `Slider:value-tooltip` | `ShowValueTooltip` is true. |
| `Slider:width-compact` | The window is 600 wide or less. |
| `Slider:width-expanded` | The window is wider than 1024. |
| `Slider:width-medium` | The window is between 600 and 1024 wide. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDanger` | Background of the decrease button in `Slider:error`; background of the thumb in `Slider:error`. |
| `MillworkBrushDangerText` | Text of the helper in `Slider:error`; text of the label in `Slider:error`. |
| `MillworkBrushDisabledForeground` | Background of the decrease button in `Slider:disabled`; background of the thumb in `Slider:disabled`. |
| `MillworkBrushFocusRing` | Border of the thumb in `Slider:focus-visible`. |
| `MillworkBrushForeground` | Text of `Slider`. |
| `MillworkBrushForegroundMuted` | Text of the label in `Slider`. |
| `MillworkBrushForegroundOnAccent` | Text of the display value in `Slider`. |
| `MillworkBrushForegroundSubtle` | Fill of the ticks in `Slider`; text of the helper in `Slider`. |
| `MillworkBrushPrimary` | Background of the origin fill in `Slider`; background of the bubble in `Slider`; background of the vertical bubble in `Slider`; background of the increase button in `Slider:track-inverted`. |
| `MillworkBrushSurfaceVariant` | Background of `Slider`. |
| `MillworkFontSizeSm` | Text size of `Slider`; text size of the display value in `Slider`; text size of the helper in `Slider`. |
| `MillworkRadiusPill` | Corners of `Slider`. |
| `MillworkRadiusSm` | Corners of the bubble in `Slider`; corners of the vertical bubble in `Slider`. |
| `MillworkShadow2` | Shadow of the bubble in `Slider`; shadow of the vertical bubble in `Slider`. |
| `MillworkSliderThumbLg` | Width of the thumb in `Slider:large`; height of the thumb in `Slider:large`. |
| `MillworkSliderThumbMd` | Width of the thumb in `Slider`; height of the thumb in `Slider`. |
| `MillworkSliderThumbSm` | Width of the thumb in `Slider:small`; height of the thumb in `Slider:small`. |
| `MillworkSliderThumbTouch` | Width of the thumb in `Slider:touch`; height of the thumb in `Slider:touch`. |
| `MillworkSliderTrackLg` | Height of the track background in `Slider:horizontal:large`; height of the decrease button in `Slider:horizontal:large`; height of the increase button in `Slider:horizontal:large`; width of the track background in `Slider:vertical:large`; and 2 more. |
| `MillworkSliderTrackMd` | Height of the track background in `Slider`; height of the decrease button in `Slider`; height of the increase button in `Slider`; width of the track background in `Slider:vertical`; and 2 more. |
| `MillworkSliderTrackSm` | Height of the track background in `Slider:horizontal:small`; height of the decrease button in `Slider:horizontal:small`; height of the increase button in `Slider:horizontal:small`; width of the track background in `Slider:vertical:small`; and 2 more. |
| `MillworkTouchTargetMin` | Minimum height of the track root in `Slider:horizontal:touch`; minimum width of the track root in `Slider:vertical:touch`. |
