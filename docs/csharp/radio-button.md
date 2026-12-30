# RadioButton Class

A themed radio button that retains Avalonia's standard group selection behavior.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class RadioButton : Avalonia.Controls.RadioButton
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button) → [ToggleButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_ToggleButton) → [Avalonia.Controls.RadioButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_RadioButton) → [RadioButton](/csharp/radio-button)

<!-- inherits Avalonia.Controls.RadioButton -->

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;
using RadioButton = AvaloniaControls.Kit.Controls.RadioButton; // Avalonia has one too.

var monthly = new RadioButton
{
    Content = "Monthly",
    GroupName = "billing",
    IsChecked = true,
};
```

## Constructors

| Name | Description |
| --- | --- |
| `RadioButton()` | Creates a `RadioButton`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AppearanceProperty` | `StyledProperty<Appearance>` | Identifies the `Appearance` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Appearance` | [`Appearance`](/csharp/appearance) | How the checked state is drawn: `Solid` fills the box, `Subtle` tints it, and `Outline` colors only the border and the mark. The default is `Solid`. |
| `IsReadOnly` | `bool` | Prevents user edits while allowing application bindings to update the displayed value. |
| `Size` | [`ControlSize`](/csharp/control-size) | Size of the indicator and label. Defaults to `Medium`. |

## See also

- [RadioButton component](/components/radio-button)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
