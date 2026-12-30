# MenuItem Class

One entry in a ContextMenu or MenuFlyout. A header of - makes a separator.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class MenuItem : Avalonia.Controls.MenuItem
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl) → [HeaderedSelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_HeaderedSelectingItemsControl) → [Avalonia.Controls.MenuItem](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_MenuItem) → [MenuItem](/csharp/menu-item)

<!-- inherits Avalonia.Controls.MenuItem -->

## Constructors

| Name | Description |
| --- | --- |
| `MenuItem()` | Creates a `MenuItem`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `GestureTextProperty` | `DirectProperty<MenuItem, string?>` | Identifies the `GestureText` property. |
| `IsDestructiveProperty` | `StyledProperty<bool>` | Identifies the `IsDestructive` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `GestureText` | `string?` | `InputGesture` as the menu writes it, such as `Ctrl+S`. Read-only. |
| `IsDestructive` | `bool` | Marks an entry that deletes or cannot be undone. |

## See also

- [ContextMenu component](/components/context-menu)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
