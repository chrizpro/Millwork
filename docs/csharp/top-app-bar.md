# TopAppBar Class

A mobile screen header with navigation, title, and action slots.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class TopAppBar : ContentControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [TopAppBar](/csharp/top-app-bar)

<!-- inherits Avalonia.Controls.ContentControl -->

## Constructors

| Name | Description |
| --- | --- |
| `TopAppBar()` | Creates a `TopAppBar`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ActionsProperty` | `StyledProperty<object?>` | Identifies the `Actions` property. |
| `ElevateOnScrollProperty` | `StyledProperty<bool>` | Identifies the `ElevateOnScroll` property. |
| `HideOnScrollProperty` | `StyledProperty<bool>` | Identifies the `HideOnScroll` property. |
| `IsElevatedProperty` | `StyledProperty<bool>` | Identifies the `IsElevated` property. |
| `NavigationContentProperty` | `StyledProperty<object?>` | Identifies the `NavigationContent` property. |
| `ScrollSourceProperty` | `StyledProperty<ScrollViewer?>` | Identifies the `ScrollSource` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Actions` | `object?` | What stands after the title, usually icon buttons. |
| `ElevateOnScroll` | `bool` | Draws the shadow only after `ScrollSource` has been scrolled. The default is `true`. |
| `HideOnScroll` | `bool` | Hides the bar while scrolling down and shows it again when scrolling up. Its space stays. |
| `IsElevated` | `bool` | Draws a shadow under the bar. |
| `NavigationContent` | `object?` | What stands before the title, usually a back or menu button. |
| `ScrollSource` | `ScrollViewer?` | The scroll viewer to follow for `ElevateOnScroll` and `HideOnScroll`. |

## See also

- [TopAppBar component](/components/top-app-bar)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
