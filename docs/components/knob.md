# Knob

## Overview

A round button that people turn, such as the volume of a mixer.

To read a value from a scale, use a [Dial](/components/dial). For most settings, a [Slider](/components/slider) is easier to
use.

## Examples

### Basic use

<Example
  example="knob"
  poster="/snapshots/fig-knob-light.png"
  posterDark="/snapshots/fig-knob-dark.png"
  :height="480"
  caption="The disc is the thing to turn; its indicator shows where it sits on the surrounding arc." />

```xml
<mw:Knob Label="Volume" Minimum="0" Maximum="100"
         Value="{Binding Volume}" FormatString="{}{0:0}%" />
```

`Value` binds two-way. The value and the label are below the knob.

## Usage notes

- A knob is a [Dial](/components/dial) with another look. The keys, marks, arc and events of a dial work here too.
- **To change the look**, replace the control theme. Its `PART_Gauge` is a `KnobFace`.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`Knob`](/csharp/knob) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CanChangeValue` | `Func<double, bool>?` | `null` | Composable policy for pointer, keyboard, wheel, and imperative value requests. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `Diameter` | `double` | `80` | Width and height of the dial face. Set by Size through the theme. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `FormatString` | `string` | `"0.##"` | Numeric format for the value in the middle. A composite string such as {0:0}% works too. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `Fraction` | `double` | `—` | How far along the arc the value is, from 0 to 1. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `IsSnapToTickEnabled` | `bool` | `false` | Makes the value land on tick marks only. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `Label` | `string?` | `null` | Caption under the dial. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `LargeChange` | `double` | `10` | How far Page Up and Page Down move the value. <span class="millwork-from millwork-from--avalonia">(Inherited from [RangeBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_RangeBase))</span> |
| `Maximum` | `double` | `100` | The high end of the range. <span class="millwork-from millwork-from--avalonia">(Inherited from [RangeBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_RangeBase))</span> |
| `Minimum` | `double` | `0` | The low end of the range. <span class="millwork-from millwork-from--avalonia">(Inherited from [RangeBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_RangeBase))</span> |
| `ShowValue` | `bool` | `true` | Whether the value is written in the middle of the dial. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Diameter, stroke and type scale. Defaults to Medium. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `SmallChange` | `double` | `1` | How far an arrow key moves the value. <span class="millwork-from millwork-from--avalonia">(Inherited from [RangeBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_RangeBase))</span> |
| `StartAngle` | `double` | `-135` | Where the arc begins, in degrees clockwise from twelve o'clock. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `SweepAngle` | `double` | `270` | How far round the arc runs, from 30 to 360 degrees. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `TickCount` | `int` | `—` | How many tick marks TickFrequency produces. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `TickFrequency` | `double` | `0` | Distance between tick marks, in value units. Zero, the default, draws none. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `TrackThickness` | `double` | `6` | Stroke width of the arc. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `Value` | `double` | `0` | The current value, kept between `Minimum` and `Maximum`. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [RangeBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_RangeBase))</span> |
| `ValueText` | `string` | `—` | The value as the dial shows it. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Decrease()` | `bool` | Moves one effective step counter-clockwise. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `Increase()` | `bool` | Moves one effective step clockwise. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `SetDialValue(double value)` | `bool` | Requests a value through snapping, clamping, and the configured policy. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `SetKnobValue(double value)` | `bool` | Requests a value through the shared snapping, clamping, and policy. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `ValueCommitted` | [`RangeValueCommittedEventArgs`](/csharp/range-value-committed-event-args) | Raised after a dial value request commits. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Knob`. A name with a colon is a state: add it to the type, as in `mw|Knob:dragging`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `Knob:dragging` | Someone is dragging it. |
| `Knob:has-label` | `Label` is set. |
| `Knob:large`, `Knob:medium`, `Knob:small` | `Size` has this value. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDisabledForeground` | Text of `Knob:disabled`; value brush of the gauge in `Knob:disabled`. |
| `MillworkBrushFocusRing` | Focus brush of the gauge in `Knob:focus-visible`. |
| `MillworkBrushForeground` | Text of `Knob`. |
| `MillworkBrushForegroundMuted` | Text of the label in `Knob`. |
| `MillworkBrushPrimary` | Value brush of the gauge in `Knob`. |
| `MillworkBrushSurfaceRaised` | Thumb brush of the gauge in `Knob`. |
| `MillworkBrushSurfaceVariant` | Track brush of the gauge in `Knob`. |
| `MillworkFontSize2Xl` | Text size of `Knob:large`. |
| `MillworkFontSizeLg` | Text size of `Knob`. |
| `MillworkFontSizeSm` | Text size of the label in `Knob`; text size of `Knob:small`. |
