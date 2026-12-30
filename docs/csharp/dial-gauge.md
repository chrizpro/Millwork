# DialGauge Class

Shared drawing properties for rotary range faces. The original ring face remains available to custom themes.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class DialGauge : Control
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [DialGauge](/csharp/dial-gauge)  
**Derived:** [DialFace](/csharp/dial-face), [KnobFace](/csharp/knob-face)

<!-- inherits Avalonia.Controls.Control -->

## Constructors

| Name | Description |
| --- | --- |
| `DialGauge()` | Creates a `DialGauge`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `FocusBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `FocusBrush` property. |
| `FractionProperty` | `StyledProperty<double>` | Identifies the `Fraction` property. |
| `StartAngleProperty` | `StyledProperty<double>` | Identifies the `StartAngle` property. |
| `SweepAngleProperty` | `StyledProperty<double>` | Identifies the `SweepAngle` property. |
| `ThicknessProperty` | `StyledProperty<double>` | Identifies the `Thickness` property. |
| `ThumbBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `ThumbBrush` property. |
| `TickCountProperty` | `StyledProperty<int>` | Identifies the `TickCount` property. |
| `TrackBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `TrackBrush` property. |
| `ValueBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `ValueBrush` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `FocusBrush` | `IBrush?` | When set, a ring in this brush is drawn round the thumb. |
| `Fraction` | `double` | How much of the arc is filled, from 0 to 1. |
| `StartAngle` | `double` | Where the arc begins, in degrees clockwise from twelve o'clock. The default is `-135`. |
| `SweepAngle` | `double` | How far round the arc runs, in degrees. The default is `270`. |
| `Thickness` | `double` | Stroke width of the arc. The default is `6`. |
| `ThumbBrush` | `IBrush?` | Fill of the thumb. |
| `TickCount` | `int` | How many tick marks are spread along the arc. |
| `TrackBrush` | `IBrush?` | Brush of the unfilled arc and the tick marks. |
| `ValueBrush` | `IBrush?` | Brush of the filled arc and the rim of the thumb. |

## See also

- [Dial component](/components/dial)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
