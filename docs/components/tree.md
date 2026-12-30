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
| `TreeNode.Icon` | `object?` | `null` | A glyph before the header. |
| `TreeNode.Indent` | `Thickness` | `—` | The indent for this node's depth in the tree. |
| `TreeNode.ItemsSource` | `IEnumerable?` | `null` | The collection to show. Use it instead of writing the items in XAML. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `TreeNode.ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `CollapseAll()` | `void` | Recursively closes every TreeNode. |
| `ExpandAll()` | `void` | Recursively opens every realized TreeNode. |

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
| `TreeNode:has-icon` | `Icon` is set. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDisabledForeground` | Text of `TreeNode:disabled`. |
| `MillworkBrushFocusRing` | Border of the layout root in `TreeNode:focus-visible`. |
| `MillworkBrushForeground` | Text of `TreeNode`. |
| `MillworkBrushForegroundMuted` | Text of the icon in `TreeNode`. |
| `MillworkBrushHover` | Background of the layout root in `TreeNode:pointerover`. |
| `MillworkBrushPrimarySubtle` | Background of the layout root in `TreeNode:selected`. |
| `MillworkBrushPrimaryText` | Text of the header presenter in `TreeNode:selected`. |
| `MillworkFontSizeMd` | Text size of `TreeNode`. |
| `MillworkRadiusSm` | Corners of `TreeNode`. |
