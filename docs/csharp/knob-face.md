# KnobFace Class

The raised face and short indicator drawn for a Knob.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class KnobFace : DialGauge
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [DialGauge](/csharp/dial-gauge) → [KnobFace](/csharp/knob-face)

<!-- inherits Avalonia.Controls.Control -->

## Constructors

| Name | Description |
| --- | --- |
| `KnobFace()` | Creates a `KnobFace`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `FocusBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `FocusBrush` property. <span class="millwork-from">(Inherited from [DialGauge](/csharp/dial-gauge))</span> |
| `FractionProperty` | `StyledProperty<double>` | Identifies the `Fraction` property. <span class="millwork-from">(Inherited from [DialGauge](/csharp/dial-gauge))</span> |
| `StartAngleProperty` | `StyledProperty<double>` | Identifies the `StartAngle` property. <span class="millwork-from">(Inherited from [DialGauge](/csharp/dial-gauge))</span> |
| `SweepAngleProperty` | `StyledProperty<double>` | Identifies the `SweepAngle` property. <span class="millwork-from">(Inherited from [DialGauge](/csharp/dial-gauge))</span> |
| `ThicknessProperty` | `StyledProperty<double>` | Identifies the `Thickness` property. <span class="millwork-from">(Inherited from [DialGauge](/csharp/dial-gauge))</span> |
| `ThumbBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `ThumbBrush` property. <span class="millwork-from">(Inherited from [DialGauge](/csharp/dial-gauge))</span> |
| `TickCountProperty` | `StyledProperty<int>` | Identifies the `TickCount` property. <span class="millwork-from">(Inherited from [DialGauge](/csharp/dial-gauge))</span> |
| `TrackBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `TrackBrush` property. <span class="millwork-from">(Inherited from [DialGauge](/csharp/dial-gauge))</span> |
| `ValueBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `ValueBrush` property. <span class="millwork-from">(Inherited from [DialGauge](/csharp/dial-gauge))</span> |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `FocusBrush` | `IBrush?` | When set, a ring in this brush is drawn round the thumb. <span class="millwork-from">(Inherited from [DialGauge](/csharp/dial-gauge))</span> |
| `Fraction` | `double` | How much of the arc is filled, from 0 to 1. <span class="millwork-from">(Inherited from [DialGauge](/csharp/dial-gauge))</span> |
| `StartAngle` | `double` | Where the arc begins, in degrees clockwise from twelve o'clock. The default is `-135`. <span class="millwork-from">(Inherited from [DialGauge](/csharp/dial-gauge))</span> |
| `SweepAngle` | `double` | How far round the arc runs, in degrees. The default is `270`. <span class="millwork-from">(Inherited from [DialGauge](/csharp/dial-gauge))</span> |
| `Thickness` | `double` | Stroke width of the arc. The default is `6`. <span class="millwork-from">(Inherited from [DialGauge](/csharp/dial-gauge))</span> |
| `ThumbBrush` | `IBrush?` | Fill of the thumb. <span class="millwork-from">(Inherited from [DialGauge](/csharp/dial-gauge))</span> |
| `TickCount` | `int` | How many tick marks are spread along the arc. <span class="millwork-from">(Inherited from [DialGauge](/csharp/dial-gauge))</span> |
| `TrackBrush` | `IBrush?` | Brush of the unfilled arc and the tick marks. <span class="millwork-from">(Inherited from [DialGauge](/csharp/dial-gauge))</span> |
| `ValueBrush` | `IBrush?` | Brush of the filled arc and the rim of the thumb. <span class="millwork-from">(Inherited from [DialGauge](/csharp/dial-gauge))</span> |

## See also

- [Knob component](/components/knob)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
