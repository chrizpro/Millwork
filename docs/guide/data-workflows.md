# Data workflows

Which control to use for a set of records, how to load them from a server, and how to let people filter and edit them.

## Choose a control

| Your data | Control |
| --- | --- |
| Rows and columns to compare, sort or edit | [Data Grid](/components/data-grid) |
| Cards, tiles or rows with a layout of your own | [Data View](/components/data-view) |
| A tree to choose from | [Tree Select](/components/tree-select) |
| A tree with columns | [Tree Grid](/components/tree-grid) |
| A short list that is already in memory | [List](/components/list) |
| Actions, not records | [Command Palette](/components/command-palette) |

## Load from a server

The data grid and the data view ask for data in the same way, so one loader can serve both. They call it with a
[`DataGridQuery`](/csharp/data-grid-query), and it returns a [`DataGridPage`](/csharp/data-grid-page):

```csharp
grid.RowKeySelector = item => ((Order)item).Id;
grid.DataSource = async (query, cancellation) =>
{
    var result = await api.FindOrdersAsync(
        query.Search, query.Sorts, query.Filters, query.PageIndex, query.PageSize, cancellation);
    return new DataGridPage(result.Orders, result.Total);
};
await grid.ReloadAsync();
```

What your loader is responsible for:

- **Search, sort and filter before paging.** The control shows the page as it arrives and does not sort it again.
- **Return a total, or `null` when you do not know it.** With `null`, also set `HasNextPage`.
- **Throw when it fails.** The control keeps the rows it has and puts the message in `LoadError`. A data view shows it with
  a **Retry** button. For a grid, show it yourself and call `ReloadAsync()` to try again.

What the control is responsible for:

- It cancels a request that is no longer needed, and ignores an answer that arrives too late.
- It remembers the selection by key, so rows stay selected when their page is not loaded. This is why the key matters: it
  must be the same each time a record is loaded.

<Example example="remote-grid" poster="/snapshots/fig-data-grid-paging-light.png" posterDark="/snapshots/fig-data-grid-paging-dark.png" :height="800" caption="A grid that loads one page at a time from a pretend server." />

## Let people filter

A column filter is a list of rules, such as "between 100 and 500", joined by *and* or *or*:

```csharp
var budget = new DataGridColumn
{
    Key = "budget",
    Header = "Budget",
    ValueSelector = item => ((Project)item).Budget,
    FilterValueKind = FilterValueKind.Number,
    FilterCriteria = new ColumnFilter(FilterJoin.And,
    [
        new FilterRule(FilterOperator.Between,
            FilterValue.Parse(FilterValueKind.Number, "100"),
            FilterValue.Parse(FilterValueKind.Number, "500")),
    ]),
};
grid.Columns.Add(budget);

var editor = grid.CreateFilterEditor(budget);   // put this in a popover
```

The editor offers the comparisons that suit `FilterValueKind`, and applies nothing until someone presses **Apply**. All
columns have to match; the join applies to the rules within one column.

For a remote grid the same rules arrive in `query.Filters`, in the `Criteria` of each. Translate them for your server, or
call `Criteria.Matches(value)` if the loader filters in memory. A `Filter` callback is code and cannot be sent, so it only
works on local data.

`ExportViewStateJson()` saves the filters with the column widths, order and sorting. `ImportViewStateJson()` brings them
back.

<Example example="grid-filters" poster="/snapshots/fig-filter-editor-light.png" posterDark="/snapshots/fig-filter-editor-dark.png" :height="800" caption="A filter editor for each kind of column." />

## Edit a record

Editing happens on a copy, called the draft. The record itself changes only after the save has succeeded:

```csharp
var session = new EditSession<Settings>(settings, value => value.DeepCopy())
{
    ValidateAsync = (draft, token) => ValidateSettingsAsync(draft, token),
    SaveDraftAsync = (draft, token) => SaveSettingsAsync(draft, token),
};
var editor = new RecordEditor { Session = session, EditorTemplate = settingsTemplate };
```

`ValidateAsync` and `SaveDraftAsync` return a message when something is wrong, or `null`. After a failure the draft is
still there to correct.

For a row of a grid, `grid.CreateRowEditor(row)` makes a form from the columns that can be edited. Set the grid's
`SaveRowAsync` to save the row in one step; a remote grid requires it. Without it, the editor sets the columns one after
another, and an error halfway leaves the earlier ones changed.

You decide where the editor appears: in a [Dialog](/components/dialog), a [Sheet](/components/sheet), or beside the grid.

<Example example="record-editing" poster="/snapshots/fig-record-editor-light.png" posterDark="/snapshots/fig-record-editor-dark.png" :height="800" caption="Edit a record, let the save fail, and try again." />

## Share a tree

The tree controls draw a [`HierarchyModel`](/csharp/hierarchy-model). Give two of them the same model and they share what is
expanded, selected and searched for:

```csharp
var model = new HierarchyModel { SelectionMode = HierarchySelectionMode.Subtree };
var department = new HierarchyNode("engineering", "Engineering");
department.Children.Add(new HierarchyNode("platform", "Platform"));
model.Roots.Add(department);

var tree = new HierarchicalTree { Model = model };
var grid = new TreeGrid { Model = model };
```

[Tree Select](/components/tree-select) explains the selection modes and how to load branches when they are opened.

## See also

- [Use the models on their own](/csharp/models): the same paging, trees and drafts behind a view of your own.
- [Advanced controls](/guide/advanced-controls): what each control does not do.
