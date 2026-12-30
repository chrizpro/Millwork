# Dial

## Overview

A round scale with a needle, for a value that people read by its position: a temperature, a pressure, a direction.

To set something by turning it, such as a volume, use a [Knob](/components/knob). For a value that people cannot change, use a
[Progress](/components/progress) with `Variant="Gauge"`. For most settings, a [Slider](/components/slider) is easier to use.

## Examples

### Basic use

<Example
  example="dial"
  poster="/snapshots/fig-dial-light.png"
  posterDark="/snapshots/fig-dial-dark.png"
  :height="480"
  caption="The needle points to the current value. Tick marks and the arc provide scale." />

```xml
<mw:Dial Label="Heating" Minimum="10" Maximum="30" Value="{Binding Temperature}"
         TickFrequency="2" IsSnapToTickEnabled="True" FormatString="{}{0:0}°" />
```

`Value` binds two-way. People drag around the face, or use the arrow keys, <kbd>Page Up</kbd>, <kbd>Page Down</kbd>,
<kbd>Home</kbd> and <kbd>End</kbd>. The mouse wheel works while the dial has focus.

`TickFrequency` is the distance between the marks. `IsSnapToTickEnabled` keeps the value on them. `FormatString` is how the
value is written.

## Usage notes

- **To change the arc**, set `StartAngle` and `SweepAngle`, in degrees.
- **To refuse some values**, set `CanChangeValue`.
- **To change the face**, replace the control theme. Its `PART_Gauge` is a `DialFace`.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`Dial`](/csharp/dial) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CanChangeValue` | `Func<double, bool>?` | `null` | Policy applied to pointer, keyboard, wheel, and method requests. |
| `Diameter` | `double` | `80` | Width and height of the dial face. Set by `Size` through the theme. |
| `FormatString` | `string` | `"0.##"` | Value display format. |
| `Fraction` | `double` | `—` | How far along the arc the value is, from 0 to 1. Read-only. |
| `IsSnapToTickEnabled` | `bool` | `false` | Constrains changes to tick values. |
| `Label` | `string?` | `null` | Caption below the face. |
| `LargeChange` | `double` | `10` | Keyboard step sizes. <span class="millwork-from millwork-from--avalonia">(Inherited from [RangeBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_RangeBase))</span> |
| `Maximum` | `double` | `100` | Range bounds. <span class="millwork-from millwork-from--avalonia">(Inherited from [RangeBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_RangeBase))</span> |
| `Minimum` | `double` | `0` | Range bounds. <span class="millwork-from millwork-from--avalonia">(Inherited from [RangeBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_RangeBase))</span> |
| `ShowValue` | `bool` | `true` | Displays the numeric value below the face. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Face and type scale. |
| `SmallChange` | `double` | `1` | Keyboard step sizes. <span class="millwork-from millwork-from--avalonia">(Inherited from [RangeBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_RangeBase))</span> |
| `StartAngle` | `double` | `-135` | Where the arc begins, in degrees clockwise from twelve o'clock. |
| `SweepAngle` | `double` | `270` | How far round the arc runs, from 30 to 360 degrees. |
| `TickCount` | `int` | `—` | How many tick marks `TickFrequency` produces. Read-only. |
| `TickFrequency` | `double` | `0` | Value interval between ticks; zero uses the default visual scale. |
| `TrackThickness` | `double` | `6` | Stroke width of the arc. |
| `Value` | `double` | `0` | Two-way range value. <span class="millwork-from millwork-from--avalonia">(Inherited from [RangeBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_RangeBase))</span> |
| `ValueText` | `string` | `—` | The value as the dial shows it. Read-only. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Decrease()` | `bool` | Moves one effective step counter-clockwise. |
| `Increase()` | `bool` | Moves one effective step clockwise. |
| `SetDialValue(double value)` | `bool` | Requests a value through snapping, clamping, and policy. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `ValueCommitted` | [`RangeValueCommittedEventArgs`](/csharp/range-value-committed-event-args) | Raised once when people let go after turning the dial, and after a key, the wheel or a method changes the value. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Dial`. A name with a colon is a state: add it to the type, as in `mw|Dial:dragging`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `Dial:dragging` | Someone is dragging it. |
| `Dial:has-label` | `Label` is set. |
| `Dial:large`, `Dial:medium`, `Dial:small` | `Size` has this value. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDisabledForeground` | Text of `Dial:disabled`; value brush of the gauge in `Dial:disabled`. |
| `MillworkBrushFocusRing` | Focus brush of the gauge in `Dial:focus-visible`. |
| `MillworkBrushForeground` | Text of `Dial`. |
| `MillworkBrushForegroundMuted` | Text of the label in `Dial`. |
| `MillworkBrushPrimary` | Value brush of the gauge in `Dial`. |
| `MillworkBrushSurfaceRaised` | Thumb brush of the gauge in `Dial`. |
| `MillworkBrushSurfaceVariant` | Track brush of the gauge in `Dial`. |
| `MillworkFontSize2Xl` | Text size of `Dial:large`. |
| `MillworkFontSizeLg` | Text size of `Dial`. |
| `MillworkFontSizeSm` | Text size of the label in `Dial`; text size of `Dial:small`. |
