# Progress Class

Shows how far something has got, or that it is busy: a bar, a ring, a gauge or a row of segments.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class Progress : TemplatedControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [Progress](/csharp/progress)

<!-- inherits Avalonia.Controls.Primitives.TemplatedControl -->

## Examples

```csharp
using Millwork.Controls;

var bar = new Progress { Label = "Uploading", ShowValue = true, Value = 42 };
var ring = new Progress { Variant = ProgressVariant.Circular, IsIndeterminate = true, Diameter = 24 };
var steps = new Progress { Variant = ProgressVariant.Segmented, SegmentCount = 4, Value = 50 };
```

## Remarks

One control with several looks, so the same `Value`, `Minimum`, `Maximum` and `IsIndeterminate` work wherever it is placed. It sizes itself to its content, which lets it sit inside a `Button` as its loading indicator, in a `DataGrid` cell through `DataGridProgressColumn`, over a card, or on a page by itself.

## Constructors

| Name | Description |
| --- | --- |
| `Progress()` | Creates a determinate linear progress indicator. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ArcStartAngleProperty` | `DirectProperty<Progress, double>` | Identifies the `ArcStartAngle` property. |
| `ArcTrackSweepProperty` | `DirectProperty<Progress, double>` | Identifies the `ArcTrackSweep` property. |
| `BufferBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `BufferBrush` property. |
| `BufferValueProperty` | `StyledProperty<double?>` | Identifies the `BufferValue` property. |
| `CenterFontSizeProperty` | `DirectProperty<Progress, double>` | Identifies the `CenterFontSize` property. |
| `DiameterProperty` | `StyledProperty<double>` | Identifies the `Diameter` property. |
| `EffectiveStrokeThicknessProperty` | `DirectProperty<Progress, double>` | Identifies the `EffectiveStrokeThickness` property. |
| `IsAnimationEnabledProperty` | `StyledProperty<bool>` | Identifies the `IsAnimationEnabled` property. |
| `IsIndeterminateProperty` | `StyledProperty<bool>` | Identifies the `IsIndeterminate` property. |
| `IsStripedProperty` | `StyledProperty<bool>` | Identifies the `IsStriped` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |
| `MaximumProperty` | `StyledProperty<double>` | Identifies the `Maximum` property. |
| `MinimumProperty` | `StyledProperty<double>` | Identifies the `Minimum` property. |
| `SegmentCountProperty` | `StyledProperty<int>` | Identifies the `SegmentCount` property. |
| `SegmentsProperty` | `DirectProperty<Progress, IReadOnlyList<ProgressSegment>>` | Identifies the `Segments` property. |
| `ShapeProperty` | `StyledProperty<ProgressShape>` | Identifies the `Shape` property. |
| `ShowTrackProperty` | `StyledProperty<bool>` | Identifies the `ShowTrack` property. |
| `ShowValueProperty` | `StyledProperty<bool>` | Identifies the `ShowValue` property. |
| `StrokeThicknessProperty` | `StyledProperty<double>` | Identifies the `StrokeThickness` property. |
| `SweepAngleProperty` | `DirectProperty<Progress, double>` | Identifies the `SweepAngle` property. |
| `TrackBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `TrackBrush` property. |
| `ValueFormatProperty` | `StyledProperty<string>` | Identifies the `ValueFormat` property. |
| `ValueProperty` | `StyledProperty<double>` | Identifies the `Value` property. |
| `ValueTextProperty` | `DirectProperty<Progress, string>` | Identifies the `ValueText` property. |
| `VariantProperty` | `StyledProperty<ProgressVariant>` | Identifies the `Variant` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ArcStartAngle` | `double` | Where the arc starts, in degrees. Read-only. |
| `ArcTrackSweep` | `double` | The angle the unfilled track covers: a full circle, or three quarters for a gauge. Read-only. |
| `BufferBrush` | `IBrush?` | Brush for the buffered part. Null uses the foreground at low opacity. |
| `BufferFraction` | `double` | The buffered proportion from 0 to 1. Never less than `Fraction`. |
| `BufferValue` | `double?` | How much is prepared or downloaded ahead of `Value`, drawn as a fainter fill behind it on a linear bar. Null hides it. |
| `CenterFontSize` | `double` | Text size for the value in the middle of a ring or gauge. Read-only. |
| `Diameter` | `double` | Outer size of a circular or gauge variant, in device-independent pixels. The default is `40`. |
| `EffectiveStrokeThickness` | `double` | The stroke width actually used once `StrokeThickness` is resolved. Read-only. |
| `Fraction` | `double` | The proportion done, from 0 to 1, whatever the units. |
| `IsAnimationEnabled` | `bool` | Allows the indeterminate sweep, spin and pulse. It is also off under `MillworkPreferences.ReduceMotion`. The default is `true`. |
| `IsIndeterminate` | `bool` | Shows that something is happening without saying how much is done. |
| `IsStriped` | `bool` | Draws diagonal stripes over the filled part of a linear bar, a texture that reads as "work in progress". |
| `Label` | `string?` | A caption above a linear or segmented bar. |
| `Maximum` | `double` | The value at which progress is full. One hundred by default. |
| `Minimum` | `double` | The value at which progress is empty. Zero by default. |
| `SegmentCount` | `int` | How many segments a segmented variant has, from 2 to 24. Five by default. |
| `Segments` | `IReadOnlyList<ProgressSegment>` | The segments of a segmented variant, each filled or not. The list stays the same one and says which segments change. Read-only. |
| `Shape` | [`ProgressShape`](/csharp/progress-shape) | The corners of a linear bar: fully rounded, the default, gently rounded, or square. |
| `ShowTrack` | `bool` | Whether the faint unfilled part of a circular or gauge variant is drawn. Turn it off on a busy background. The default is `true`. |
| `ShowValue` | `bool` | Shows the value as text: above a bar, opposite the label, or in the middle of a ring or gauge. |
| `StrokeThickness` | `double` | How thick the ring, gauge, bar or segments are. NaN, the default, scales a ring with `Diameter` and makes a bar as high as its `MinHeight`. |
| `SweepAngle` | `double` | Angle of the filled arc, as the ring and gauge templates draw it. Read-only. |
| `TrackBrush` | `IBrush?` | Brush for the unfilled part. Null uses the theme's track color. |
| `Value` | `double` | How far along it is, kept between `Minimum` and `Maximum`. |
| `ValueFormat` | `string` | Composite format for the percentage, such as `"{0:0}%"` or `"{0:0.0} of 100"`. The default is `"{0:0}%"`. |
| `ValueText` | `string` | The percentage as text, formatted with `ValueFormat`. Read-only. |
| `Variant` | [`ProgressVariant`](/csharp/progress-variant) | Which look to draw. Linear by default. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Increment(double)` | `bool` | Adds an amount to determinate progress. |
| `OnCompleted()` <span class="millwork-access">protected</span> | `void` | Raises `Completed`. |
| `SetProgress(double)` | `bool` | Sets determinate progress, clamps it to the range, and preserves bindings. |

::: details Declarations
```csharp
public bool Increment(double amount = 1);
protected virtual void OnCompleted();
public bool SetProgress(double value);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Completed` | `EventArgs` | Raised when a determinate value reaches `Maximum`. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnCompleted()` | Raises `Completed`. |

## See also

- [Progress component](/components/progress)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
