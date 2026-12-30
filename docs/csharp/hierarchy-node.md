# HierarchyNode Class

A stable-key hierarchy node. Children and label changes are observed by HierarchyModel.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class HierarchyNode : AvaloniaObject
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [HierarchyNode](/csharp/hierarchy-node)

<!-- inherits Avalonia.AvaloniaObject -->

## Constructors

| Name | Description |
| --- | --- |
| `HierarchyNode(object, string, object?)` | Creates a `HierarchyNode`. |

::: details Declarations
```csharp
public HierarchyNode(object key, string label, object? data = null);
```
:::

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `HasUnloadedChildrenProperty` | `StyledProperty<bool>` | Identifies the `HasUnloadedChildren` property. |
| `IsSelectableProperty` | `StyledProperty<bool>` | Identifies the `IsSelectable` property. |
| `LabelProperty` | `StyledProperty<string>` | Identifies the `Label` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanExpand` | `bool` | Whether the node has children, loaded or not. |
| `Children` | `ObservableCollection<HierarchyNode>` | The nodes below this one. |
| `Data` | `object?` | Your own object behind the node. |
| `HasUnloadedChildren` | `bool` | Whether the node has children that are not loaded yet. It then shows an expander. |
| `IsLoading` | `bool` | Whether the children are being loaded. |
| `IsSelectable` | `bool` | Whether the node can be selected. |
| `Key` | `object` | What identifies the node. Keep it the same when you rebuild the tree, so expansion and selection survive. |
| `Label` | `string` | What the node is called. |
| `LoadChildrenAsync` | `Func<HierarchyNode, CancellationToken, Task<IReadOnlyList<HierarchyNode>>>?` | Loads the children when the node is first expanded. |
| `LoadError` | `string?` | Why loading the children failed, or null. |

## Used by

- [`HierarchyModel.Roots`](/csharp/hierarchy-model)
- [`HierarchyModel.SearchPredicate`](/csharp/hierarchy-model)
- [`HierarchyModel.FilterPredicate`](/csharp/hierarchy-model)
- [`HierarchyModel.Comparison`](/csharp/hierarchy-model)
- [`HierarchyNodeEventArgs.Node`](/csharp/hierarchy-node-event-args)
- [`HierarchyRow.Node`](/csharp/hierarchy-row)

## See also

- [TreeSelect component](/components/tree-select)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
