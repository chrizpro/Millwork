# Tree

## Overview

Items inside items, which people open and close: files and folders, categories, or an outline.

When each row also has columns, use a [Tree Grid](/components/tree-grid). To pick from a tree in a form, use
[Tree Select](/components/tree-select).

## Examples

### Basic use

```xml
<mw:Tree x:Name="Files" SelectedItem="{Binding SelectedNode}">
  <mw:TreeNode Header="src" Icon="▭" IsExpanded="True">
    <mw:TreeNode Header="Program.cs" Icon="▤" />
    <mw:TreeNode Header="Themes" Icon="▭">
      <mw:TreeNode Header="Tokens.axaml" Icon="▤" />
    </mw:TreeNode>
  </mw:TreeNode>
</mw:Tree>
```

<Example example="tree" poster="/snapshots/fig-tree-light.png" posterDark="/snapshots/fig-tree-dark.png" :height="480" caption="Nested nodes plus explicit Expand all and Collapse all behavior." />

`SelectedItem` binds two-way. `Icon` takes a character or a control.

### From your own data

For a hierarchy that comes from a view model, set `ItemsSource` and a `TreeDataTemplate`, which says where the children of an
item are:

```xml
<mw:Tree ItemsSource="{Binding Folders}">
  <mw:Tree.ItemTemplate>
    <TreeDataTemplate ItemsSource="{Binding Children}">
      <TextBlock Text="{Binding Name}" />
    </TreeDataTemplate>
  </mw:Tree.ItemTemplate>
</mw:Tree>
```

### Loading children when a node is opened

Set `LoadChildrenAsync` on a node and leave it empty. The node can be opened at once, and shows a placeholder until the children
are there:

```csharp
var orders = new TreeNode
{
    Header = "Orders",
    LoadChildrenAsync = async (node, cancel) =>
    {
        await Task.Delay(300, cancel);
        return new object[] { new TreeNode { Header = "2026" }, new TreeNode { Header = "2025" } };
    },
};
```

If it throws, the node shows the message of the exception with a button to try again. `LoadError` holds the same message, and
`LoadChildren(reload: true)` loads the children anew.

### Checkboxes

```xml
<mw:TreeNode Header="Everything" ShowCheckBox="True" IsExpanded="True">
  <mw:TreeNode Header="Photos" IsChecked="True" />
  <mw:TreeNode Header="Music" />
</mw:TreeNode>
```

`ShowCheckBox` also applies to the nodes below. Checking a node checks everything in it, and a node with only some of its children checked shows
a dash. Set `PropagateChecks="False"` to keep the nodes independent.

### Renaming

With `CanRename="True"`, <kbd>F2</kbd> turns the label into a text field. <kbd>Enter</kbd> keeps the new name and <kbd>Esc</kbd> the
old one. `RenameValidator` refuses a name with a message, and `SaveLabelAsync` saves it before the field closes.

## Usage notes

- **To open or close everything**, call `ExpandAll()` or `CollapseAll()`. `ExpandAll()` opens the nodes that exist on screen,
  so it takes a moment on a large tree.
- **For more than about a thousand nodes**, use a [Tree Grid](/components/tree-grid) or the `HierarchicalTree` on the
  [Tree Select](/components/tree-select) page. A `Tree` builds every open node, also those out of view, so a long one is slow to open.
- <kbd>→</kbd> opens a node and <kbd>←</kbd> closes it. <kbd>↑</kbd> and <kbd>↓</kbd> move the selection.

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`Tree`](/csharp/tree) and [`TreeNode`](/csharp/tree-node) list everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ItemsSource` | `IEnumerable?` | `null` | The collection to show. Use it instead of writing the items in XAML. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `SelectedItem` | `object?` | `—` | The selected item, or null. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [TreeView](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TreeView))</span> |
| `SelectedItems` | `IList` | `—` | Every selected item, when more than one can be. <span class="millwork-from millwork-from--avalonia">(Inherited from [TreeView](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TreeView))</span> |
| `TreeNode.CanReceiveNode` | `Func<TreeNode, int, bool>?` | `null` | Decides whether a dragged or moved node can be placed in this one, at the given position. |
| `TreeNode.CanRename` | `bool` | `false` | Lets the label be edited, with F2 or `BeginRename()`. |
| `TreeNode.Icon` | `object?` | `null` | A glyph before the header. |
| `TreeNode.Indent` | `Thickness` | `—` | The indent for this node's depth in the tree. |
| `TreeNode.IsChecked` | `bool?` | `false` | Whether the checkbox is checked. Null means that only some of the nodes below it are. Binds two-way. |
| `TreeNode.IsLoading` | `bool` | `false` | Whether the children are being loaded. Read-only. |
| `TreeNode.IsRenaming` | `bool` | `false` | Whether the label is being edited. Read-only. |
| `TreeNode.ItemsSource` | `IEnumerable?` | `null` | The collection to show. Use it instead of writing the items in XAML. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `TreeNode.ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `TreeNode.Key` | `object?` | `null` | What identifies the node to your code, such as a record's id. |
| `TreeNode.LoadChildrenAsync` | `Func<TreeNode, CancellationToken, Task<IReadOnlyList<object>>>?` | `null` | Loads the children when the node is first opened. |
| `TreeNode.LoadError` | `string?` | `null` | Why loading the children failed, or null. Read-only. |
| `TreeNode.PropagateChecks` | `bool` | `true` | Makes checking a node check the nodes below it, and keeps the nodes above it in step. |
| `TreeNode.RenameValidator` | `Func<string, string?>?` | `null` | Checks a new label. Return an error message to refuse it, or null to accept it. |
| `TreeNode.SaveLabelAsync` | `Func<string, CancellationToken, Task<string?>>?` | `null` | Saves a new label. Return an error message to keep the editor open, or null when it was saved. |
| `TreeNode.ShowCheckBox` | `bool` | `false` | Shows a checkbox before the label, here and on the nodes below. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `CollapseAll()` | `void` | Recursively closes every TreeNode. |
| `ExpandAll()` | `void` | Recursively opens every realized TreeNode. |
| `TreeNode.BeginRename()` | `bool` | Turns the label into a text field. Returns false when the node cannot be renamed. |
| `TreeNode.CancelRename()` | `void` | Puts the old label back. |
| `TreeNode.CommitRename(CancellationToken cancellationToken = default)` | `Task<bool>` | Keeps the new label. Returns false when it is refused. |
| `TreeNode.LoadChildren(bool reload = false)` | `Task` | Loads the children, again if asked to. It happens by itself when the node is first opened. |
| `TreeNode.MoveTo(TreeNode newParent, int index)` | `bool` | Moves the node under another one. Returns false when that would put it inside itself. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `SelectionChanged` | `SelectionChangedEventArgs` | Raised when the selection changes. <span class="millwork-from millwork-from--avalonia">(Inherited from [TreeView](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TreeView))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Tree`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `TreeNode:checkable` | `ShowCheckBox` is true. |
| `TreeNode:has-icon` | `Icon` is set. |
| `TreeNode:load-failed` | `LoadError` is set. |
| `TreeNode:renaming` | `IsRenaming` is true. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDangerText` | Text of the load error in `TreeNode`. |
| `MillworkBrushDisabledForeground` | Text of `TreeNode:disabled`. |
| `MillworkBrushForeground` | Text of `TreeNode`. |
| `MillworkBrushForegroundMuted` | Text of the icon in `TreeNode`. |
| `MillworkBrushHover` | Background of the layout root in `TreeNode:pointerover`. |
| `MillworkBrushPrimarySubtle` | Background of the layout root in `TreeNode:selected`. |
| `MillworkBrushPrimaryText` | Text of the header presenter in `TreeNode:selected`. |
| `MillworkFontSizeMd` | Text size of `TreeNode`. |
| `MillworkFontSizeSm` | Text size of the load error in `TreeNode`. |
| `MillworkRadiusSm` | Corners of `TreeNode`. |
| `MillworkTouchTargetMin` | Touch min height of `TreeNode`. |
