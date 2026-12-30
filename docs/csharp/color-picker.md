# ColorPicker Class

Chooses a color three ways at once: a saturation and brightness square with a hue strip, a hex field, and a palette of swatches. All of them edit the one Color.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class ColorPicker : TemplatedControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ColorPicker](/csharp/color-picker)

<!-- inherits Avalonia.Controls.Primitives.TemplatedControl -->

## Remarks

Built on HsvColor from Avalonia's core package. It is not related to the picker in Avalonia.Controls.ColorPicker.

## Constructors

| Name | Description |
| --- | --- |
| `ColorPicker()` | Creates a `ColorPicker`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AlphaProperty` | `StyledProperty<double>` | Identifies the `Alpha` property. |
| `BrightnessProperty` | `StyledProperty<double>` | Identifies the `Brightness` property. |
| `CanSelectColorProperty` | `StyledProperty<Func<Color, bool>?>` | Identifies the `CanSelectColor` property. |
| `ColorProperty` | `StyledProperty<Color>` | Identifies the `Color` property. |
| `HexTextProperty` | `StyledProperty<string?>` | Identifies the `HexText` property. |
| `HueProperty` | `StyledProperty<double>` | Identifies the `Hue` property. |
| `IsAlphaEnabledProperty` | `StyledProperty<bool>` | Identifies the `IsAlphaEnabled` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `OpaqueColorProperty` | `DirectProperty<ColorPicker, Color>` | Identifies the `OpaqueColor` property. |
| `PaletteProperty` | `StyledProperty<IEnumerable<Color>>` | Identifies the `Palette` property. |
| `PreviewBrushProperty` | `DirectProperty<ColorPicker, IBrush>` | Identifies the `PreviewBrush` property. |
| `SaturationProperty` | `StyledProperty<double>` | Identifies the `Saturation` property. |
| `ShowHexProperty` | `StyledProperty<bool>` | Identifies the `ShowHex` property. |
| `ShowPaletteProperty` | `StyledProperty<bool>` | Identifies the `ShowPalette` property. |
| `ShowSpectrumProperty` | `StyledProperty<bool>` | Identifies the `ShowSpectrum` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Alpha` | `double` | Opacity of the color, from 0 to 1. Stays at 1 unless `IsAlphaEnabled`. The default is `1`. |
| `Brightness` | `double` | Brightness of the color (the V of HSV), from 0 to 1. The default is `0.8392`. |
| `CanSelectColor` | `Func<Color, bool>?` | Decides whether a color can be chosen in the hex field, or set with `SetColor()`. |
| `Color` | `Color` | The chosen color. Binds two-way. |
| `HexText` | `string?` | The color as `#RRGGBB`, or `#AARRGGBB` when alpha is enabled. Editing it edits the color. The default is `"#5B4BD6"`. |
| `Hue` | `double` | Hue of the color, in degrees from 0 to 360. The default is `246.9065`. |
| `IsAlphaEnabled` | `bool` | Adds an opacity strip, and keeps the alpha channel of the color. |
| `IsReadOnly` | `bool` | Prevents user edits while allowing application bindings to update the displayed value. |
| `OpaqueColor` | `Color` | The current color at full opacity: what the opacity strip fades from. Read-only. |
| `Palette` | `IEnumerable<Color>` | The swatches offered. Defaults to `DefaultColors`. |
| `PreviewBrush` | `IBrush` | A brush of the current color, for the preview. Read-only. |
| `Saturation` | `double` | Saturation of the color, from 0 to 1. The default is `0.6495`. |
| `ShowHex` | `bool` | Whether the hex field is shown. The default is `true`. |
| `ShowPalette` | `bool` | Whether the swatches are shown. The default is `true`. |
| `ShowSpectrum` | `bool` | Whether the saturation and brightness square, and the strips beside it, are shown. The default is `true`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `CommitHex(string?)` | `bool` | Parses and commits a hex color. |
| `OnColorCommitted()` <span class="millwork-access">protected</span> | `void` | Raises `ColorCommitted`. |
| `SetColor(Color)` | `bool` | Requests a color while preserving the binding. |
| `ToHex(Color, bool)` <span class="millwork-access">static</span> | `string` | Formats a color the way `HexText` does. |
| `TryParseHex(string?, Color)` <span class="millwork-access">static</span> | `bool` | Reads `RGB`, `RRGGBB` or `AARRGGBB`, with or without the leading hash. |

::: details Declarations
```csharp
public bool CommitHex(string? text);
protected virtual void OnColorCommitted();
public bool SetColor(Color color);
public static string ToHex(Color color, bool withAlpha);
public static bool TryParseHex(string? text, out Color color);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `ColorChanged` | `EventArgs` | Raised when `Color` changes, whichever part of the picker changed it. |
| `ColorCommitted` | `EventArgs` | Raised once when a change is finished: on letting go of the square or a strip, after an arrow key, on Enter or on leaving the hex field, on choosing a swatch, and after `SetColor()` or `CommitHex()`. `ColorChanged` is raised all through a drag. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnColorCommitted()` | Raises `ColorCommitted`. |

## See also

- [ColorPicker component](/components/color-picker)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
