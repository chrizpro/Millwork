# SplitButton Class

Represents a button with a primary action and a menu of related actions behind a chevron, such as
Save with Save as and Save a copy beside it.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class SplitButton : Avalonia.Controls.SplitButton
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Avalonia.Controls.SplitButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_SplitButton) → [SplitButton](/csharp/split-button)

<!-- inherits Avalonia.Controls.SplitButton -->

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;
using MenuFlyout = AvaloniaControls.Kit.Controls.MenuFlyout;
using MenuItem = AvaloniaControls.Kit.Controls.MenuItem;
using SplitButton = AvaloniaControls.Kit.Controls.SplitButton;

var save = new SplitButton
{
    Content = "Save",
    Variant = ButtonVariant.Tonal,
    Flyout = new MenuFlyout
    {
        Items =
        {
            new MenuItem { Header = "Save as..." },
            new MenuItem { Header = "Save a copy" },
        },
    },
};
```

## Remarks

`Command`, `Click`, `Flyout` and keyboard handling are Avalonia's. Give the `Flyout` a Kit `MenuFlyout`
for a menu drawn in this library's style. Kit and Avalonia both define `SplitButton`; alias one when
both namespaces are imported.

## Constructors

| Name | Description |
| --- | --- |
| `SplitButton()` | Creates a `SplitButton`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `IconProperty` | `StyledProperty<object?>` | Identifies the `Icon` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `VariantProperty` | `StyledProperty<ButtonVariant>` | Identifies the `Variant` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Icon` | `object?` | Content shown before the label of the primary action. |
| `Size` | [`ControlSize`](/csharp/control-size) | Height, padding and type size. The default is `Medium`. |
| `Variant` | [`ButtonVariant`](/csharp/button-variant) | Emphasis: Filled (the default), Tonal or Outlined. Other button variants draw as Outlined. |

## See also

- [SplitButton component](/components/split-button)
- [Button](/csharp/button)
- [Class index](/csharp/classes)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
