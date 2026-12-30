# ColorSpectrum Class

The saturation and brightness square of a ColorPicker, for one hue.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class ColorSpectrum : Control
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [ColorSpectrum](/csharp/color-spectrum)

<!-- inherits Avalonia.Controls.Control -->

## Constructors

| Name | Description |
| --- | --- |
| `ColorSpectrum()` | Creates a `ColorSpectrum`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `BrightnessProperty` | `StyledProperty<double>` | Identifies the `Brightness` property. |
| `HueProperty` | `StyledProperty<double>` | Identifies the `Hue` property. |
| `SaturationProperty` | `StyledProperty<double>` | Identifies the `Saturation` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Brightness` | `double` | Vertical position of the thumb, 1 at the top. Binds two-way. The default is `1`. |
| `Hue` | `double` | The hue the square is drawn for, in degrees. |
| `Saturation` | `double` | Horizontal position of the thumb, from 0 to 1. Binds two-way. |

## See also

- [ColorPicker component](/components/color-picker)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
