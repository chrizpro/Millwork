# Dial Class

An instrument dial: a bounded value read against a scale and needle.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class Dial : RangeBase
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [RangeBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_RangeBase) → [Dial](/csharp/dial)  
**Derived:** [Knob](/csharp/knob)

<!-- inherits Avalonia.Controls.Primitives.RangeBase -->

## Remarks

The value follows the angle of the pointer around the center.

## Constructors

| Name | Description |
| --- | --- |
| `Dial()` | Creates a `Dial`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CanChangeValueProperty` | `StyledProperty<Func<double, bool>?>` | Identifies the `CanChangeValue` property. |
| `DiameterProperty` | `StyledProperty<double>` | Identifies the `Diameter` property. |
| `FormatStringProperty` | `StyledProperty<string>` | Identifies the `FormatString` property. |
| `FractionProperty` | `DirectProperty<Dial, double>` | Identifies the `Fraction` property. |
| `IsSnapToTickEnabledProperty` | `StyledProperty<bool>` | Identifies the `IsSnapToTickEnabled` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |
| `ShowValueProperty` | `StyledProperty<bool>` | Identifies the `ShowValue` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `StartAngleProperty` | `StyledProperty<double>` | Identifies the `StartAngle` property. |
| `SweepAngleProperty` | `StyledProperty<double>` | Identifies the `SweepAngle` property. |
| `TickCountProperty` | `DirectProperty<Dial, int>` | Identifies the `TickCount` property. |
| `TickFrequencyProperty` | `StyledProperty<double>` | Identifies the `TickFrequency` property. |
| `TrackThicknessProperty` | `StyledProperty<double>` | Identifies the `TrackThickness` property. |
| `ValueTextProperty` | `DirectProperty<Dial, string>` | Identifies the `ValueText` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanChangeValue` | `Func<double, bool>?` | Decides whether the dial can move to a value. |
| `Diameter` | `double` | Width and height of the dial face. Set by `Size` through the theme. The default is `80`. |
| `FormatString` | `string` | Numeric format for the value in the middle. A composite string such as `{0:0}%` works too. The default is `"0.##"`. |
| `Fraction` | `double` | How far along the arc the value is, from 0 to 1. Read-only. |
| `IsSnapToTickEnabled` | `bool` | Makes the value land on tick marks only. |
| `Label` | `string?` | Caption under the dial. |
| `ShowValue` | `bool` | Whether the value is written in the middle of the dial. The default is `true`. |
| `Size` | [`ControlSize`](/csharp/control-size) | Diameter, stroke and type scale. Defaults to `Medium`. |
| `StartAngle` | `double` | Where the arc begins, in degrees clockwise from twelve o'clock. The default is `-135`. |
| `SweepAngle` | `double` | How far round the arc runs, from 30 to 360 degrees. The default is `270`. |
| `TickCount` | `int` | How many tick marks `TickFrequency` produces. Read-only. |
| `TickFrequency` | `double` | Distance between tick marks, in value units. Zero, the default, draws none. |
| `TrackThickness` | `double` | Stroke width of the arc. The default is `6`. |
| `ValueText` | `string` | The value as the dial shows it. Read-only. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Decrease()` | `bool` | Moves one effective step counter-clockwise. |
| `Increase()` | `bool` | Moves one effective step clockwise. |
| `OnValueCommitted(RangeValueCommittedEventArgs)` <span class="millwork-access">protected</span> | `void` | Raises `ValueCommitted`. |
| `SetDialValue(double)` | `bool` | Requests a value through snapping, clamping, and the configured policy. |

::: details Declarations
```csharp
public bool Decrease();
public bool Increase();
protected virtual void OnValueCommitted(RangeValueCommittedEventArgs e);
public bool SetDialValue(double value);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `ValueCommitted` | [`RangeValueCommittedEventArgs`](/csharp/range-value-committed-event-args) | Raised once when people let go after turning the dial, and after a key, the wheel or a method changes the value. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnValueCommitted(RangeValueCommittedEventArgs e)` | Raises `ValueCommitted`. |

## See also

- [Dial component](/components/dial)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
