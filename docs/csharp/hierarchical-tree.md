# HierarchicalTree Class

A virtualized, searchable presentation of a shared HierarchyModel.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class HierarchicalTree : UserControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [UserControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_UserControl) → [HierarchicalTree](/csharp/hierarchical-tree)

<!-- inherits Avalonia.Controls.UserControl -->

## Constructors

| Name | Description |
| --- | --- |
| `HierarchicalTree()` | Creates a `HierarchicalTree`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ModelProperty` | `StyledProperty<HierarchyModel?>` | Identifies the `Model` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Model` | [`HierarchyModel`](/csharp/hierarchy-model) | The nodes, and which are expanded and selected. A `TreeGrid` or `TreeSelect` can share it. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `FocusSearch()` | `void` | Focus the search field after its popup has opened. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `NodeInvoked` | [`HierarchyNodeEventArgs`](/csharp/hierarchy-node-event-args) | Raised after someone chooses a node. |

## See also

- [TreeSelect component](/components/tree-select)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
