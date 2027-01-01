# Tree Selection and Hierarchy

## Overview

Three types for choosing from nested data, such as departments, folders or product categories:

- `HierarchyModel` holds the nodes and remembers what is expanded and selected.
- `HierarchicalTree` shows a model as a searchable tree on the page.
- `TreeSelect` is a form field that opens that tree in a popup.

The model is separate so that several controls can share it. A [Tree Grid](/components/tree-grid) can show the same one
with columns.

## Examples

<Example example="hierarchy-examples" poster="/snapshots/fig-tree-select-light.png" posterDark="/snapshots/fig-tree-select-dark.png" :height="800" caption="Open the field, search, tick a parent to include its children, and open Archive to load more." />

```xml
<mw:TreeSelect Model="{Binding Departments}"
               SelectedKey="{Binding DepartmentId, Mode=TwoWay}"
               Placeholder="Choose a department" />
```

```csharp
public HierarchyModel Departments { get; } = new();

public TeamViewModel()
{
    var engineering = new HierarchyNode("eng", "Engineering");
    engineering.Children.Add(new HierarchyNode("eng-platform", "Platform"));
    engineering.Children.Add(new HierarchyNode("eng-apps", "Applications"));
    Departments.Roots.Add(engineering);
    Departments.Roots.Add(new HierarchyNode("design", "Design"));
    Departments.ExpandedKeys.Add("eng");
}
```

A node is a key, a label and, when you want it, your own object in `Data`. Selection and expansion are stored as keys, so
use something that stays the same when you rebuild the tree, such as a database id. Keys must be unique in the
whole tree.

### What choosing a node selects

| `SelectionMode` | Choosing a node |
| --- | --- |
| `Single` | Selects it alone. `TreeSelect.SelectedKey` holds its key. The default. |
| `Independent` | Adds it, without touching its parent or children. |
| `Leaf` | Adds it, if it has no children. |
| `Subtree` | Adds it and everything below it, including children loaded later. |

Outside `Single`, read `Model.SelectedKeys`. In `Subtree` mode, selecting a department and then clearing one team leaves
the department in `SelectedKeys` and the team in `ExcludedKeys`, so save both.

```xml
<mw:TreeSelect Model="{Binding Departments}" SelectionMode="Subtree" SelectionChanged="OnDepartmentsChanged" />
```

A node that cannot be chosen, such as a department in `Leaf` mode, opens and closes when its name is pressed.

### Loading children on demand

Set `HasUnloadedChildren` so the node shows an arrow, and `LoadChildrenAsync` to fetch its children the first time it
opens.

```csharp
var archive = new HierarchyNode("archive", "Archive")
{
    HasUnloadedChildren = true,
    LoadChildrenAsync = async (node, token) =>
    {
        var folders = await api.GetFoldersAsync((string)node.Key, token);
        return folders.Select(folder => new HierarchyNode(folder.Id, folder.Name)).ToList();
    },
};
```

If the load throws, the row shows the message and a **Retry** button. `CancelLoads()` stops every load in progress.

### Searching and filtering

The search box looks at labels and keeps the parents of every match, so a result is never out of context. Clearing it
restores what was open before. `SearchPredicate` replaces the test, for example to search a code as well as a name.
`FilterPredicate` hides nodes whatever is typed. After something those callbacks read has changed, call
`Refresh()`.

Search only sees children that have been loaded.

### The tree on the page

```xml
<mw:HierarchicalTree Model="{Binding Departments}" NodeInvoked="OnNodeInvoked" />
```

Up and Down move between rows. Right opens a branch or steps into it, Left closes it or goes to its parent, and
Space or Enter chooses. Rows are virtualized, so thousands of nodes stay quick.

## Usage notes

For a tree you only browse, with icons, renaming or checkboxes of its own, [Tree](/components/tree) is simpler: you
write the nodes in XAML and need no model. Use `TreeSelect` when the answer goes into a form, and
[Dropdown](/components/dropdown) when the choices are flat.

`SelectedKey` can be set before the nodes are loaded. The field shows the key until a node with that key arrives, then
its label. The model keeps running loads, so call `Dispose()` on it when its page closes for good.

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`TreeSelect`](/csharp/tree-select), [`HierarchicalTree`](/csharp/hierarchical-tree), [`HierarchyModel`](/csharp/hierarchy-model) and [`HierarchyNode`](/csharp/hierarchy-node) list everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ErrorText` | `string?` | `null` | What is wrong with the choice. Shown under the field. |
| `HierarchicalTree.Model` | [`HierarchyModel`](/csharp/hierarchy-model) | `—` | The nodes, and which are expanded and selected. A `TreeGrid` or `TreeSelect` can share it. |
| `HierarchyModel.Comparison` | `Comparison<`[`HierarchyNode`](/csharp/hierarchy-node)`>?` | `null` | Orders the children of each node. Unset, they keep the order they were added in. |
| `HierarchyModel.ExcludedKeys` | `ObservableCollection<object>` | `empty` | The keys of nodes left out of a selected subtree, in `Subtree` mode. |
| `HierarchyModel.ExpandedKeys` | `ObservableCollection<object>` | `empty` | The keys of the expanded nodes. |
| `HierarchyModel.FilterPredicate` | `Func<`[`HierarchyNode`](/csharp/hierarchy-node)`, bool>?` | `null` | Keeps only the nodes it accepts, with the parents that lead to them. Call `Refresh()` when something the callback reads has changed. |
| `HierarchyModel.IsReadOnly` | `bool` | `false` | Whether the selection is locked. Nodes can still be expanded. |
| `HierarchyModel.Roots` | `ObservableCollection<`[`HierarchyNode`](/csharp/hierarchy-node)`>` | `empty` | The nodes at the top level. |
| `HierarchyModel.Rows` | `ObservableCollection<`[`HierarchyRow`](/csharp/hierarchy-row)`>` | `empty` | The nodes that are visible now, in order, with how deep each one is. |
| `HierarchyModel.SearchPredicate` | `Func<`[`HierarchyNode`](/csharp/hierarchy-node)`, string, bool>?` | `null` | Decides whether a node matches `SearchText`. Unset, its label must contain the text. Call `Refresh()` when something the callback reads has changed. |
| `HierarchyModel.SearchText` | `string` | `empty` | What to search for. Matching nodes are shown with the nodes above them. |
| `HierarchyModel.SelectedKeys` | `ObservableCollection<object>` | `empty` | The keys of the selected nodes. |
| `HierarchyModel.SelectionMode` | [`HierarchySelectionMode`](/csharp/hierarchy-selection-mode) | `Single` | What choosing a node selects. Changing it clears the selection. |
| `HierarchyNode.CanExpand` | `bool` | `—` | Whether the node has children, loaded or not. |
| `HierarchyNode.Children` | `ObservableCollection<`[`HierarchyNode`](/csharp/hierarchy-node)`>` | `—` | The nodes below this one. |
| `HierarchyNode.Data` | `object?` | `—` | Your own object behind the node. |
| `HierarchyNode.HasUnloadedChildren` | `bool` | `—` | Whether the node has children that are not loaded yet. It then shows an expander. |
| `HierarchyNode.IsLoading` | `bool` | `—` | Whether the children are being loaded. |
| `HierarchyNode.IsSelectable` | `bool` | `—` | Whether the node can be selected. |
| `HierarchyNode.Key` | `object` | `—` | What identifies the node. Keep it the same when you rebuild the tree, so expansion and selection survive. |
| `HierarchyNode.Label` | `string` | `—` | What the node is called. |
| `HierarchyNode.LoadChildrenAsync` | `Func<`[`HierarchyNode`](/csharp/hierarchy-node)`, CancellationToken, Task<IReadOnlyList<`[`HierarchyNode`](/csharp/hierarchy-node)`>>>?` | `—` | Loads the children when the node is first expanded. |
| `HierarchyNode.LoadError` | `string?` | `—` | Why loading the children failed, or null. |
| `IsReadOnly` | `bool` | `false` | Shows the choice without letting people change it. |
| `Model` | [`HierarchyModel`](/csharp/hierarchy-model) | `—` | The nodes, and which are expanded and selected. |
| `Placeholder` | `string` | `"Choose a node"` | The prompt shown while nothing is chosen. |
| `SelectedKey` | `object?` | `null` | The key of the chosen node, when one is allowed. |
| `SelectionMode` | [`HierarchySelectionMode`](/csharp/hierarchy-selection-mode) | `Single` | What choosing a node selects. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `HierarchicalTree.FocusSearch()` | `void` | Focus the search field after its popup has opened. |
| `HierarchyModel.CancelLoads()` | `void` | Stops loading children. |
| `HierarchyModel.CheckState(HierarchyNode node)` | `bool?` | Whether a node's checkbox is checked. Null means that only part of its subtree is selected. |
| `HierarchyModel.Dispose()` | `void` | Stops loading and stops watching the nodes. |
| `HierarchyModel.Find(object key)` | [`HierarchyNode`](/csharp/hierarchy-node)`?` | Finds a node by its key. |
| `HierarchyModel.IsExpanded(HierarchyNode node)` | `bool` | Whether a node's children are shown, because it was expanded or because a search found something below it. |
| `HierarchyModel.IsSelected(HierarchyNode node)` | `bool` | Whether a node is selected, itself or through a selected node above it. |
| `HierarchyModel.LoadChildrenAsync(HierarchyNode node)` | `Task<bool>` | Loads a node's children. Returns false when that fails, with the reason in `LoadError`. |
| `HierarchyModel.ParentOf(HierarchyNode node)` | [`HierarchyNode`](/csharp/hierarchy-node)`?` | The node above this one, or null at the top level. |
| `HierarchyModel.Refresh()` | `void` | Works out the visible rows again. Call it when a predicate depends on something the model cannot see. |
| `HierarchyModel.Select(HierarchyNode node, bool selected = true)` | `bool` | Selects or clears a node, following the selection mode. Returns false when it cannot be selected. |
| `HierarchyModel.SetExpandedAsync(HierarchyNode node, bool expanded)` | `Task<bool>` | Expands or collapses a node, loading its children first when needed. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `HierarchicalTree.NodeInvoked` | [`HierarchyNodeEventArgs`](/csharp/hierarchy-node-event-args) | Raised after someone chooses a node. |
| `HierarchyModel.Changed` | `EventArgs` | Raised when the visible rows or the loading state change. |
| `HierarchyModel.SelectionChanged` | `EventArgs` | Raised when the selection changes. |
| `SelectionChanged` | `EventArgs` | Raised when the choice changes. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|TreeSelect`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| Native list, button, field and grid themes | Reuse the host theme and existing Millwork tokens. |
| Control classes / external templates | Customize composition through templates and native control styles. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDangerText` | The error message under the field. |
| `MillworkBrushForeground` | The names of the nodes. |
| `MillworkBrushForegroundMuted` | The placeholder, and nodes that cannot be selected; nodes that cannot be selected. |
| `MillworkBrushOutline` | Border of the popup. |
| `MillworkBrushPrimary` | The name of the selected node. |
| `MillworkBrushSurfaceRaised` | Background of the popup. |
