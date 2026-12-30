# Knob Class

A physical rotary control with a raised disc and a short indicator on its face.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class Knob : Dial
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [RangeBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_RangeBase) → [Dial](/csharp/dial) → [Knob](/csharp/knob)

<!-- inherits Avalonia.Controls.Primitives.RangeBase -->

## Constructors

| Name | Description |
| --- | --- |
| `Knob()` | Creates a `Knob`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CanChangeValueProperty` | `StyledProperty<Func<double, bool>?>` | Identifies the `CanChangeValue` property. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `DiameterProperty` | `StyledProperty<double>` | Identifies the `Diameter` property. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `FormatStringProperty` | `StyledProperty<string>` | Identifies the `FormatString` property. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `FractionProperty` | `DirectProperty<Dial, double>` | Identifies the `Fraction` property. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `IsSnapToTickEnabledProperty` | `StyledProperty<bool>` | Identifies the `IsSnapToTickEnabled` property. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `ShowValueProperty` | `StyledProperty<bool>` | Identifies the `ShowValue` property. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `StartAngleProperty` | `StyledProperty<double>` | Identifies the `StartAngle` property. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `SweepAngleProperty` | `StyledProperty<double>` | Identifies the `SweepAngle` property. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `TickCountProperty` | `DirectProperty<Dial, int>` | Identifies the `TickCount` property. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `TickFrequencyProperty` | `StyledProperty<double>` | Identifies the `TickFrequency` property. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `TrackThicknessProperty` | `StyledProperty<double>` | Identifies the `TrackThickness` property. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `ValueTextProperty` | `DirectProperty<Dial, string>` | Identifies the `ValueText` property. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanChangeValue` | `Func<double, bool>?` | Decides whether the dial can move to a value. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `Diameter` | `double` | Width and height of the dial face. Set by `Size` through the theme. The default is `80`. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `FormatString` | `string` | Numeric format for the value in the middle. A composite string such as `{0:0}%` works too. The default is `"0.##"`. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `Fraction` | `double` | How far along the arc the value is, from 0 to 1. Read-only. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `IsSnapToTickEnabled` | `bool` | Makes the value land on tick marks only. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `Label` | `string?` | Caption under the dial. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `ShowValue` | `bool` | Whether the value is written in the middle of the dial. The default is `true`. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `Size` | [`ControlSize`](/csharp/control-size) | Diameter, stroke and type scale. Defaults to `Medium`. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `StartAngle` | `double` | Where the arc begins, in degrees clockwise from twelve o'clock. The default is `-135`. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `SweepAngle` | `double` | How far round the arc runs, from 30 to 360 degrees. The default is `270`. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `TickCount` | `int` | How many tick marks `TickFrequency` produces. Read-only. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `TickFrequency` | `double` | Distance between tick marks, in value units. Zero, the default, draws none. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `TrackThickness` | `double` | Stroke width of the arc. The default is `6`. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `ValueText` | `string` | The value as the dial shows it. Read-only. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Decrease()` | `bool` | Moves one effective step counter-clockwise. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `Increase()` | `bool` | Moves one effective step clockwise. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `OnValueCommitted(RangeValueCommittedEventArgs)` <span class="millwork-access">protected</span> | `void` | Raises `ValueCommitted`. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `SetDialValue(double)` | `bool` | Requests a value through snapping, clamping, and the configured policy. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |
| `SetKnobValue(double)` | `bool` | Requests a value through the inherited range, snapping, and policy. |

::: details Declarations
```csharp
public bool SetKnobValue(double value);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `ValueCommitted` | [`RangeValueCommittedEventArgs`](/csharp/range-value-committed-event-args) | Raised once when people let go after turning the dial, and after a key, the wheel or a method changes the value. <span class="millwork-from">(Inherited from [Dial](/csharp/dial))</span> |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnValueCommitted(RangeValueCommittedEventArgs e)` | Raises `ValueCommitted`. |

## See also

- [Knob component](/components/knob)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
