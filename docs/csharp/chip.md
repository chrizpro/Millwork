# Chip Class

A compact pill for a filter, a choice or an entered value. Toggles like a filter chip by default; turn IsSelectable off and IsRemovable on for an input chip.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class Chip : ToggleButton
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button) → [ToggleButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_ToggleButton) → [Chip](/csharp/chip)

<!-- inherits Avalonia.Controls.Primitives.ToggleButton -->

## Examples

```csharp
using Avalonia.Controls;
using Millwork.Controls;

var chip = new Chip
{
    Content = "Design",
    Variant = ChipVariant.Outlined,
    IsRemovable = true,
};

chip.Removed += (_, _) => System.Diagnostics.Debug.WriteLine("Removed");
```

## Constructors

| Name | Description |
| --- | --- |
| `Chip()` | Creates a `Chip`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `IconProperty` | `StyledProperty<object?>` | Identifies the `Icon` property. |
| `IconTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `IconTemplate` property. |
| `IsClickableProperty` | `StyledProperty<bool>` | Identifies the `IsClickable` property. |
| `IsRemovableProperty` | `StyledProperty<bool>` | Identifies the `IsRemovable` property. |
| `IsSelectableProperty` | `StyledProperty<bool>` | Identifies the `IsSelectable` property. |
| `RemoveCommandParameterProperty` | `StyledProperty<object?>` | Identifies the `RemoveCommandParameter` property. |
| `RemoveCommandProperty` | `StyledProperty<ICommand?>` | Identifies the `RemoveCommand` property. |
| `RemovedEvent` | `RoutedEvent<RoutedEventArgs>` | Defines the `Removed` event. |
| `RemoveIconProperty` | `StyledProperty<object?>` | Identifies the `RemoveIcon` property. |
| `RemoveIconTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `RemoveIconTemplate` property. |
| `ShapeProperty` | `StyledProperty<ChipShape>` | Identifies the `Shape` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `VariantProperty` | `StyledProperty<ChipVariant>` | Identifies the `Variant` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Icon` | `object?` | Content shown before the label. |
| `IconTemplate` | `IDataTemplate?` | Template for the leading icon or avatar content. |
| `IsClickable` | `bool` | Allows body activation and selection. Removal remains independent. The default is `true`. |
| `IsRemovable` | `bool` | Shows a remove button after the label. |
| `IsSelectable` | `bool` | Whether a press toggles `IsChecked`. The default is `true`. |
| `RemoveCommand` | `ICommand?` | Run when the remove button is pressed. |
| `RemoveCommandParameter` | `object?` | Passed to `RemoveCommand`. |
| `RemoveIcon` | `object?` | What the remove button shows, × unless you change it. The default is `"×"`. |
| `RemoveIconTemplate` | `IDataTemplate?` | Template used to render `RemoveIcon`. |
| `Shape` | [`ChipShape`](/csharp/chip-shape) | Corner treatment. Defaults to `Pill`. Set `CornerRadius` for any other corner. |
| `Size` | [`ControlSize`](/csharp/control-size) | Small, medium, or large sizing. Touch targets remain at least 44 pixels. The default is `Medium`. |
| `Variant` | [`ChipVariant`](/csharp/chip-variant) | Outlined or filled treatment. Defaults to Outlined. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Invoke()` | `bool` | Activates the chip through its normal click/command path. |
| `OnRemoved()` <span class="millwork-access">protected</span> | `void` | Raises `Removed`. Override to customize a reusable chip family. |
| `RequestRemove()` | `bool` | Invokes the remove command and event without removing the control from its parent. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Removed` | `RoutedEventArgs` | Raised when the remove button is pressed. The chip does not remove itself. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnRemoved()` | Raises `Removed`. Override to customize a reusable chip family. |

## See also

- [Chip component](/components/chip)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
