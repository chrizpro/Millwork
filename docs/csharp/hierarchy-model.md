# HierarchyModel Class

Shared loaded hierarchy, filtering, expansion and key-based selection. Use on the UI thread.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class HierarchyModel : IDisposable
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [HierarchyModel](/csharp/hierarchy-model)  
**Implements:** [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

## Constructors

| Name | Description |
| --- | --- |
| `HierarchyModel()` | Creates a `HierarchyModel`. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Comparison` | `Comparison<HierarchyNode>?` | Orders the children of each node. Unset, they keep the order they were added in. |
| `ExcludedKeys` | `ObservableCollection<object>` | The keys of nodes left out of a selected subtree, in `Subtree` mode. |
| `ExpandedKeys` | `ObservableCollection<object>` | The keys of the expanded nodes. |
| `FilterPredicate` | `Func<HierarchyNode, bool>?` | Keeps only the nodes it accepts, with the parents that lead to them. Call `Refresh()` when something the callback reads has changed. |
| `IsReadOnly` | `bool` | Whether the selection is locked. Nodes can still be expanded. |
| `Roots` | `ObservableCollection<HierarchyNode>` | The nodes at the top level. |
| `Rows` | `ObservableCollection<HierarchyRow>` | The nodes that are visible now, in order, with how deep each one is. |
| `SearchPredicate` | `Func<HierarchyNode, string, bool>?` | Decides whether a node matches `SearchText`. Unset, its label must contain the text. Call `Refresh()` when something the callback reads has changed. |
| `SearchText` | `string` | What to search for. Matching nodes are shown with the nodes above them. |
| `SelectedKeys` | `ObservableCollection<object>` | The keys of the selected nodes. |
| `SelectionMode` | [`HierarchySelectionMode`](/csharp/hierarchy-selection-mode) | What choosing a node selects. Changing it clears the selection. The default is `Single`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `CancelLoads()` | `void` | Stops loading children. |
| `CheckState(HierarchyNode)` | `bool?` | Whether a node's checkbox is checked. Null means that only part of its subtree is selected. |
| `Dispose()` | `void` | Stops loading and stops watching the nodes. |
| `Find(object)` | [`HierarchyNode`](/csharp/hierarchy-node)`?` | Finds a node by its key. |
| `IsExpanded(HierarchyNode)` | `bool` | Whether a node's children are shown, because it was expanded or because a search found something below it. |
| `IsSelected(HierarchyNode)` | `bool` | Whether a node is selected, itself or through a selected node above it. |
| `LoadChildrenAsync(HierarchyNode)` | `Task<bool>` | Loads a node's children. Returns false when that fails, with the reason in `LoadError`. |
| `ParentOf(HierarchyNode)` | [`HierarchyNode`](/csharp/hierarchy-node)`?` | The node above this one, or null at the top level. |
| `Refresh()` | `void` | Works out the visible rows again. Call it when a predicate depends on something the model cannot see. |
| `Select(HierarchyNode, bool)` | `bool` | Selects or clears a node, following the selection mode. Returns false when it cannot be selected. |
| `SetExpandedAsync(HierarchyNode, bool)` | `Task<bool>` | Expands or collapses a node, loading its children first when needed. |

::: details Declarations
```csharp
public void CancelLoads();
public bool? CheckState(HierarchyNode node);
public void Dispose();
public HierarchyNode? Find(object key);
public bool IsExpanded(HierarchyNode node);
public bool IsSelected(HierarchyNode node);
public Task<bool> LoadChildrenAsync(HierarchyNode node);
public HierarchyNode? ParentOf(HierarchyNode node);
public void Refresh();
public bool Select(HierarchyNode node, bool selected = true);
public Task<bool> SetExpandedAsync(HierarchyNode node, bool expanded);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Changed` | `EventArgs` | Raised when the visible rows or the loading state change. |
| `SelectionChanged` | `EventArgs` | Raised when the selection changes. |

## Used by

- [`HierarchicalTree.Model`](/csharp/hierarchical-tree)
- [`TreeGrid.Model`](/csharp/tree-grid)
- [`TreeSelect.Model`](/csharp/tree-select)

## See also

- [TreeSelect component](/components/tree-select)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
