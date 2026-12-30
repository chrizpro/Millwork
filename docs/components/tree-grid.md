# Tree Grid

## Overview

A tree in the first column and ordinary grid columns beside it: departments with budgets, folders with sizes, tasks with
owners. `TreeGrid` puts a [`HierarchyModel`](/components/tree-select) in front of a [Data Grid](/components/data-grid), so the
tree side works as it does in Tree Selection and the columns work as they do in the grid.

## Examples

<Example example="hierarchy-examples" poster="/snapshots/fig-tree-grid-light.png" posterDark="/snapshots/fig-tree-grid-dark.png" :height="800" caption="Expand a branch, search, tick a parent to include its children, and open Archive to load more." />

```xml
<mw:TreeGrid x:Name="Budgets" Model="{Binding Departments}" Height="320" />
```

```csharp
Budgets.Columns.Add(new DataGridColumn
{
    Key = "budget",
    Header = "Budget",
    Width = 140,
    ValueSelector = item => ((HierarchyNode)item).Data is Department department ? department.Budget : null,
});
```

The first column shows the tree and is already there, so add only the ones beside it. Selectors and cell templates
receive the `HierarchyNode`. Your own object is in its `Data`.

See [Tree Selection and Hierarchy](/components/tree-select) for building the model, loading children on demand, searching,
and what each `SelectionMode` selects.

### Sorting

Clicking a header sorts the children of each parent among themselves, so a child never leaves its parent. To
order the nodes from code, set `Model.Comparison`.

### Grid features

`Grid` is the [`DataGrid`](/components/data-grid) inside. Use it for anything a grid can do that the tree does not already
decide: striping, lines, resizing, a column chooser, saved layouts.

```csharp
Budgets.Grid.IsStriped = true;
Budgets.Grid.GridLines = DataGridLines.Horizontal;
```

Leave paging, grouping and the grid's own `ItemsSource` alone. The rows come from the model.

### Sharing a model

Give the same model to a `TreeGrid` and a `TreeSelect` and they share one selection, one search and one set of open
branches. Use two models when the two controls should not follow each other.

## Usage notes

Give the control a height, or put it where it is given one, so that it scrolls and only draws the rows in view. When
the hierarchy is only one level deep, a [Data Grid](/components/data-grid) with grouping reads better.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`TreeGrid`](/csharp/tree-grid) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Columns` | `AvaloniaList<`[`DataGridColumn`](/csharp/data-grid-column)`>` | `—` | The first column presents the hierarchy; other column selectors receive HierarchyNode. |
| `Grid` | [`DataGrid`](/csharp/data-grid) | `—` | The grid that draws the rows. Add columns and set grid options here. |
| `Model` | [`HierarchyModel`](/csharp/hierarchy-model) | `—` | The nodes, and which are expanded and selected. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| — | — | No additional members. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| — | — | No additional members. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|TreeGrid`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| Native list, button, field and grid themes | Reuse the host theme and existing Millwork tokens. |
| Control classes / external templates | Customize composition through templates and native control styles. |
