# Switch Class

A themed switch for immediately applied binary settings.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class Switch : ToggleSwitch
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button) → [ToggleButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_ToggleButton) → [ToggleSwitch](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ToggleSwitch) → [Switch](/csharp/switch)

<!-- inherits Avalonia.Controls.ToggleSwitch -->

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var notifications = new Switch
{
    Content = "Notifications",
    IsChecked = true,
    Size = ControlSize.Small,
};
```

## Constructors

| Name | Description |
| --- | --- |
| `Switch()` | Creates a medium switch. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `IsRaisedProperty` | `StyledProperty<bool>` | Identifies the `IsRaised` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `IsRaised` | `bool` | Gives the thumb a soft shadow, so it sits above the track instead of flat on it. |
| `IsReadOnly` | `bool` | Prevents user edits while allowing application bindings to update the displayed value. |
| `Size` | [`ControlSize`](/csharp/control-size) | Visible track and thumb size. The default is `Medium`. |

## See also

- [Switch component](/components/switch)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
