# Tree

## Overview

Items inside items, which people open and close: files and folders, categories, or an outline.

When each row also has columns, use a [Tree Grid](/components/tree-grid). To pick from a tree in a form, use
[Tree Select](/components/tree-select).

## Examples

### Basic use

```xml
<kit:Tree x:Name="Files" SelectedItem="{Binding SelectedNode}">
  <kit:TreeNode Header="src" Icon="▭" IsExpanded="True">
    <kit:TreeNode Header="Program.cs" Icon="▤" />
    <kit:TreeNode Header="Themes" Icon="▭">
      <kit:TreeNode Header="Tokens.axaml" Icon="▤" />
    </kit:TreeNode>
  </kit:TreeNode>
</kit:Tree>
```

<Example example="tree" poster="/snapshots/fig-tree-light.png" posterDark="/snapshots/fig-tree-dark.png" :height="480" caption="Nested nodes plus explicit Expand all and Collapse all behavior." />

`SelectedItem` binds two-way. `Icon` takes a character or a control.

### From your own data

For a hierarchy that comes from a view model, set `ItemsSource` and a `TreeDataTemplate`, which says where the children of an
item are:

```xml
<kit:Tree ItemsSource="{Binding Folders}">
  <kit:Tree.ItemTemplate>
    <TreeDataTemplate ItemsSource="{Binding Children}">
      <TextBlock Text="{Binding Name}" />
    </TreeDataTemplate>
  </kit:Tree.ItemTemplate>
</kit:Tree>
```

## Usage notes

- **To open or close everything**, call `ExpandAll()` or `CollapseAll()`. `ExpandAll()` opens the nodes that exist on screen,
  so it takes a moment on a large tree.
- <kbd>→</kbd> opens a node and <kbd>←</kbd> closes it. <kbd>↑</kbd> and <kbd>↓</kbd> move the selection.

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`Tree`](/csharp/tree) and [`TreeNode`](/csharp/tree-node) list everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ItemsSource` | `IEnumerable?` | `null` | The collection to show. Use it instead of writing the items in XAML. <span class="kit-from kit-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. <span class="kit-from kit-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `SelectedItem` | `object?` | `—` | The selected item, or null. Binds two-way. <span class="kit-from kit-from--avalonia">(Inherited from [TreeView](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TreeView))</span> |
| `SelectedItems` | `IList` | `—` | Every selected item, when more than one can be. <span class="kit-from kit-from--avalonia">(Inherited from [TreeView](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TreeView))</span> |
| `TreeNode.Icon` | `object?` | `null` | A glyph before the header. |
| `TreeNode.Indent` | `Thickness` | `—` | The indent for this node's depth in the tree. |
| `TreeNode.ItemsSource` | `IEnumerable?` | `null` | The collection to show. Use it instead of writing the items in XAML. <span class="kit-from kit-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `TreeNode.ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. <span class="kit-from kit-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `CollapseAll()` | `void` | Recursively closes every TreeNode. |
| `ExpandAll()` | `void` | Recursively opens every realized TreeNode. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `SelectionChanged` | `SelectionChangedEventArgs` | Raised when the selection changes. <span class="kit-from kit-from--avalonia">(Inherited from [TreeView](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TreeView))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `kit|Tree`. A name that starts with `Kit` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `TreeNode:has-icon` | `Icon` is set. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `KitBrushDisabledForeground` | Text of `TreeNode:disabled`. |
| `KitBrushFocusRing` | Border of the layout root in `TreeNode:focus-visible`. |
| `KitBrushForeground` | Text of `TreeNode`. |
| `KitBrushForegroundMuted` | Text of the icon in `TreeNode`. |
| `KitBrushHover` | Background of the layout root in `TreeNode:pointerover`. |
| `KitBrushPrimarySubtle` | Background of the layout root in `TreeNode:selected`. |
| `KitBrushPrimaryText` | Text of the header presenter in `TreeNode:selected`. |
| `KitFontSizeMd` | Text size of `TreeNode`. |
| `KitRadiusSm` | Corners of `TreeNode`. |
