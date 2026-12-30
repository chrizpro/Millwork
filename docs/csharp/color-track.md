# ColorTrack Class

A strip with a thumb: the hue and opacity sliders of a ColorPicker.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class ColorTrack : Control
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [ColorTrack](/csharp/color-track)

<!-- inherits Avalonia.Controls.Control -->

## Constructors

| Name | Description |
| --- | --- |
| `ColorTrack()` | Creates a `ColorTrack`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ColorProperty` | `StyledProperty<Color>` | Identifies the `Color` property. |
| `KindProperty` | `StyledProperty<ColorTrackKind>` | Identifies the `Kind` property. |
| `MaximumProperty` | `StyledProperty<double>` | Identifies the `Maximum` property. |
| `ValueProperty` | `StyledProperty<double>` | Identifies the `Value` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Color` | `Color` | The color an opacity strip fades in. |
| `Kind` | [`ColorTrackKind`](/csharp/color-track-kind) | Whether this is a hue strip or an opacity strip. The default is `Hue`. |
| `Maximum` | `double` | The value at the far end: 360 for a hue in degrees, 1 for an opacity. The default is `1`. |
| `Value` | `double` | Position of the thumb, from 0 to `Maximum`. Binds two-way. |

## See also

- [ColorPicker component](/components/color-picker)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
