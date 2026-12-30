# ColorPalette Class

A wrapping grid of color swatches, one of which can be selected.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class ColorPalette : ListBox
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl) → [ListBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ListBox) → [ColorPalette](/csharp/color-palette)

<!-- inherits Avalonia.Controls.ListBox -->

## Remarks

The items are Color values.

## Constructors

| Name | Description |
| --- | --- |
| `ColorPalette()` | Creates a `ColorPalette` offering `DefaultColors`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `SelectedColorProperty` | `StyledProperty<Color?>` | Identifies the `SelectedColor` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `DefaultColors` <span class="kit-access">static</span> | `IReadOnlyList<Color>` | Sixteen colors that cover the wheel, plus black, gray and white. |
| `SelectedColor` | `Color?` | The selected swatch, or null when the current color is not one of them. Binds two-way. |

## See also

- [ColorPicker component](/components/color-picker)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
