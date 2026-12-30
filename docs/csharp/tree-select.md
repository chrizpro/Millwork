# TreeSelect Class

A field popup for choosing stable keys from a loaded or lazy hierarchy.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class TreeSelect : UserControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [UserControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_UserControl) → [TreeSelect](/csharp/tree-select)

<!-- inherits Avalonia.Controls.UserControl -->

## Constructors

| Name | Description |
| --- | --- |
| `TreeSelect()` | Creates a `TreeSelect`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `ModelProperty` | `StyledProperty<HierarchyModel?>` | Identifies the `Model` property. |
| `PlaceholderProperty` | `StyledProperty<string>` | Identifies the `Placeholder` property. |
| `SelectedKeyProperty` | `StyledProperty<object?>` | Identifies the `SelectedKey` property. |
| `SelectionModeProperty` | `StyledProperty<HierarchySelectionMode>` | Identifies the `SelectionMode` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ErrorText` | `string?` | What is wrong with the choice. Shown under the field. |
| `IsReadOnly` | `bool` | Shows the choice without letting people change it. |
| `Model` | [`HierarchyModel`](/csharp/hierarchy-model) | The nodes, and which are expanded and selected. |
| `Placeholder` | `string` | The prompt shown while nothing is chosen. The default is `"Choose a node"`. |
| `SelectedKey` | `object?` | The key of the chosen node, when one is allowed. |
| `SelectionMode` | [`HierarchySelectionMode`](/csharp/hierarchy-selection-mode) | What choosing a node selects. The default is `Single`. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `SelectionChanged` | `EventArgs` | Raised when the choice changes. |

## See also

- [TreeSelect component](/components/tree-select)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
