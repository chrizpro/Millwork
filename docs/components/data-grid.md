# Data Grid

## Overview

A table for rows with the same columns. People can sort, search, filter, page, select and edit, and you can group rows and add
totals.

For one line of text per row, use a [List](/components/list). For cards or tiles, use a [Data View](/components/data-view). For
rows that contain rows, use a [Tree Grid](/components/tree-grid).

## Examples

### Basic use

```xml
<mw:DataGrid ItemsSource="{Binding Orders}"
             SelectedItem="{Binding Selected}"
             FilterText="{Binding Search}"
             PageSize="20"
             IsStriped="True">
    <mw:DataGridColumn Header="Order" Binding="{Binding Id}" Width="96" />
    <mw:DataGridColumn Header="Customer" Binding="{Binding Customer}" Flex="2" />
    <mw:DataGridColumn Header="Placed" Binding="{Binding Placed}" Format="d MMM yyyy" />
    <mw:DataGridColumn Header="Total" Binding="{Binding Total}" Format="C2" Alignment="Right" />
</mw:DataGrid>
```

Add a `DataGridColumn` for each column. `Binding` says which property it shows, and `Format` how to write it. You do not need
`x:DataType` on a column, because the grid takes the type from `ItemsSource`.

`Size` is how tall the rows are, `IsStriped` tints every other row, and `GridLines` draws no lines, a line under each row, or
lines on all sides.

Rows are created as they scroll into view, so a long list stays fast. For that, the grid needs a limited height. Put it in a
`Grid` or `DockPanel`, or set `Height`. In a `StackPanel` or `ScrollViewer` it grows to show every row.

### Sorting and search

<Example
  example="data-grid-basics"
  poster="/snapshots/fig-data-grid-basics-light.png"
  posterDark="/snapshots/fig-data-grid-basics-dark.png"
  :height="620"
  caption="Sorted by Total, descending. Type in the search field to filter across every column." />

Pressing a header sorts by it, pressing again turns the order around, and a third press removes the sort. Holding
<kbd>Ctrl</kbd> (Command on macOS) adds a second column to the sort. Set `CanUserMultiSort="False"` to allow only one.

```xml
<mw:SearchBar Text="{Binding Search, Mode=TwoWay}" />
<mw:DataGrid ItemsSource="{Binding Orders}" FilterText="{Binding Search}" />
```

`FilterText` is a quick search. A row stays when each word is found in at least one of its columns, so `oslo paid` finds rows
with both. It searches the text that people see: a date shown as `3 Mar 2026` is found with `mar`, not with `03`.

In code, `Filter` takes any condition, and `Sort()` sorts:

```csharp
grid.Filter = item => ((Order)item).Total > 1000;
grid.Sort(grid.Columns[3], DataGridSortDirection.Descending);
grid.Sort(grid.Columns[1], DataGridSortDirection.Ascending, append: true);
```

### Columns

<Example
  example="data-grid-columns"
  poster="/snapshots/fig-data-grid-columns-light.png"
  posterDark="/snapshots/fig-data-grid-columns-dark.png"
  :height="620"
  caption="Drag the edge of a header to resize. Status uses a cell template and is not resizable." />

**Width.** A column with a `Width` keeps it. The others share the rest of the room by their `Flex`, between `MinWidth` and
`MaxWidth`. People can drag the edge of a header to change a width. When the columns do not fit, the grid scrolls sideways.

**Content.** For anything other than text, set a `CellTemplate`:

```xml
<mw:DataGridColumn Header="Status" Binding="{Binding Status}" Width="108">
    <mw:DataGridColumn.CellTemplate>
        <DataTemplate>
            <mw:Badge Content="{Binding Status}" />
        </DataTemplate>
    </mw:DataGridColumn.CellTemplate>
</mw:DataGridColumn>
```

Keep the `Binding` on such a column. Sorting and search use it.

**Columns in code.** Use `ValueSelector` in place of a binding:

```csharp
new DataGridColumn { Header = "Total", ValueSelector = item => ((Order)item).Total, Format = "C2" }
```

### Selection

<Example
  example="data-grid-selection"
  poster="/snapshots/fig-data-grid-selection-light.png"
  posterDark="/snapshots/fig-data-grid-selection-dark.png"
  :height="620"
  caption="Double-click a row, or select one and press Enter, to raise RowActivated." />

`SelectedItem` binds two-way, and `SelectedItems` has all selected rows.

| `SelectionMode` | Behavior |
| --- | --- |
| `None` | Rows cannot be selected. |
| `Single` | One row at a time. The default. |
| `Multiple` | Several rows, extended with Ctrl and Shift. |
| `Toggle` | Several rows, each press toggling one. The mode that works with a finger. |

The selection stays with the item when people sort. When a row is filtered out or is on another page, it is deselected. To keep the
selection on all pages, set `RowKeySelector`, which says what identifies a row, and read `SelectedRowKeys`.

To open a row, handle `RowActivated`. It is raised by a double-click, or by <kbd>Enter</kbd> on the selected row.

### Checkboxes and radio buttons

<Example example="data-grid-controls" poster="/snapshots/fig-data-grid-controls-light.png" posterDark="/snapshots/fig-data-grid-controls-dark.png" :height="590" caption="Switch between checkbox and radio selection without other grid features getting in the way." />

```xml
<mw:DataGridColumn Header="Select" Width="58" MinWidth="40"
                   SelectionControl="CheckBox" IsSortable="False" />
```

A column with a `SelectionControl` shows a checkbox or a radio button that selects the row. Set `SelectionMode` to `Multiple` or `Toggle` for checkboxes. The
checkbox in the header then selects every row on the page.

This is for selecting rows. For a yes-or-no value in your data, put a [Checkbox](/components/checkbox) in a `CellTemplate`.

### Pages, loading and no rows

<Example
  example="data-grid-paging"
  poster="/snapshots/fig-data-grid-paging-light.png"
  posterDark="/snapshots/fig-data-grid-paging-dark.png"
  :height="620"
  caption="Set rows per page to 0 to turn paging off. Search for something absent to see the empty state." />

`PageSize` turns on paging and shows a footer. Sorting, or a new filter, goes back to the first page. To build your own footer,
use `PageIndex`, `PageCount` and `ItemCount`, or a [Data Paginator](/components/data-paginator).

<Figure src="/snapshots/fig-data-grid-states-light.png" dark="/snapshots/fig-data-grid-states-dark.png" alt="A grid showing its empty content after a search that matches nothing, beside a grid covered by its loading scrim" />

`IsLoading` covers the rows with a progress ring. `EmptyContent` shows when there are no rows, also when a search finds nothing.

To load one page at a time from a server, set `DataSource`. [Data workflows](/guide/data-workflows#load-from-a-server) shows
how.

### When your data changes

The grid follows an `ObservableCollection`: rows appear and disappear as you add and remove items. A cell follows its property
if the item implements `INotifyPropertyChanged`. Sorting and filtering are not repeated for such a change, so call `Refresh()`
when a row may belong somewhere else.

### Filters on a column

<Example example="data-grid" poster="/snapshots/fig-data-grid-basics-light.png" posterDark="/snapshots/fig-data-grid-basics-dark.png" :height="840" caption="All options: combine column filters, sorting, paging, visibility, and selection." />

A column has a filter of its own. `FilterText` searches the text of its cells, and `Filter` gets the value:

```csharp
grid.Columns[2].FilterText = "Nordics";
grid.Columns[4].Filter = value => value is decimal total && total >= 1000m;
grid.ClearFilters();
```

A row must pass the filters of all columns, and those of the grid. A hidden column still filters. `ClearFilters()` removes them
all.

### A filter people build themselves

<Example example="grid-filters" poster="/snapshots/fig-filter-editor-light.png" posterDark="/snapshots/fig-filter-editor-dark.png" :height="800" caption="A filter on the Budget column: choose AND or OR, a comparison and its values, then apply. Save the layout, change the filter, and restore it." />

`CreateFilterEditor()` gives you an editor for a column, with comparisons such as Between, joined by AND or OR:

```csharp
var amount = new DataGridColumn
{
    Key = "budget", Header = "Budget", FilterValueKind = FilterValueKind.Number,
    FilterCriteria = new(FilterJoin.And,
    [
        new(FilterOperator.Between,
            new(FilterValueKind.Number, Number: 100),
            new(FilterValueKind.Number, Number: 500)),
    ]),
};
grid.Columns.Add(amount);

var editor = grid.CreateFilterEditor(amount);   // a ColumnFilterEditor for this column
```

`FilterValueKind` says what the column holds, which decides the comparisons and the input that people get. Set `FilterChoices` to offer a
list of values.

Nothing changes until people press **Apply**. The filter is then in the column's `FilterCriteria`. It is also sent to a
`DataSource`, and saved with the layout:

```csharp
string saved = grid.ExportViewStateJson();   // the layout and every filter
grid.ImportViewStateJson(saved);             // and bring them back
grid.ClearFilters();
```

### Pinning and hiding columns

<Example example="data-grid-pinning" poster="/snapshots/fig-data-grid-pinning-light.png" posterDark="/snapshots/fig-data-grid-pinning-dark.png" :height="580" caption="Choose one column to pin, unpin, show, or hide, then scroll sideways." />

```csharp
grid.PinColumn(totalColumn, DataGridFrozenPosition.Right);
grid.SetColumnVisibility(customerColumn, false);
grid.PinColumn(totalColumn, DataGridFrozenPosition.None); // Unpin.
```

A pinned column stays in place while the others scroll sideways. In XAML, set `FrozenPosition` and `IsVisible` on the column. A hidden
column keeps its filter, group and pin.

`CreateColumnChooser()` gives you a ready-made list in which people show, hide and reorder the columns.

### Headers over several columns

<Example example="data-grid-headers" poster="/snapshots/fig-data-grid-headers-light.png" posterDark="/snapshots/fig-data-grid-headers-dark.png" :height="600" caption="Nested spanning headers adjust when you resize or hide their columns." />

```csharp
grid.Columns[0].FrozenPosition = DataGridFrozenPosition.Left;
grid.Columns[^1].FrozenPosition = DataGridFrozenPosition.Right;
grid.HeaderGroups.Add(new DataGridColumnGroup
{
    Header = "Customer",
    Columns = { grid.Columns[0], grid.Columns[1] },
});
grid.HeaderGroups.Add(new DataGridColumnGroup
{
    Header = "Sales",
    Groups = { new() { Header = "Amounts", Columns = { grid.Columns[2], grid.Columns[3] } } },
});
```

A group lists the columns it covers, and it can hold other groups. When its columns are pinned to different sides or are not next to each other, the
label appears once over each part. Set `HeaderTemplate` for a header that is not text.

### Details under a row

<Example example="data-grid-details" poster="/snapshots/fig-data-grid-details-light.png" posterDark="/snapshots/fig-data-grid-details-dark.png" :height="660" caption="Open an order's details and change its notification setting." />

```xml
<mw:DataGridColumn Header="" Width="48" MinWidth="40" IsRowExpander="True" />
```

Add a column with `IsRowExpander="True"` and set `RowDetailsTemplate` on the grid. The template gets the item of the row, and is
created when someone opens it.

From code, use `ExpandRow()`, `CollapseRow()` and `ToggleRowExpansion()`. An open row stays open when people sort, filter or change the page.

### Editing a cell

<Example example="data-grid-editing" poster="/snapshots/fig-data-grid-editing-light.png" posterDark="/snapshots/fig-data-grid-editing-dark.png" :height="630" caption="Text, numeric, and dropdown editors with commit, cancel, and validation." />

```csharp
var customer = grid.Columns[1];
customer.IsReadOnly = false;
customer.ValueSetter = (row, draft) => ((Order)row).Customer = (string)draft!;
customer.EditValidator = (_, draft) =>
    string.IsNullOrWhiteSpace(draft as string) ? "Customer is required" : null;
```

People double-click a cell or press <kbd>F2</kbd>. <kbd>Enter</kbd> saves and <kbd>Escape</kbd> cancels. `ValueSetter`
writes the new value to your item, and `EditValidator` returns an error message, or null when the value is fine. With an error, the editor stays open and shows
it.

A text field is the default editor. For another one, set `EditTemplate`, and bind to `Value` and `ErrorText`:

```xml
<mw:DataGridColumn.EditTemplate>
  <DataTemplate x:DataType="mw:DataGridEditContext">
    <mw:NumericField Maximum="10000" Value="{Binding Value, Mode=TwoWay}"
                     ErrorText="{Binding ErrorText}" />
  </DataTemplate>
</mw:DataGridColumn.EditTemplate>
```

- To save when people leave the cell, set `CommitEditOnLostFocus="True"`. Leave it off for editors that open a popup.
- To save to a server, set `SaveEditAsync`. The editor stays open until the server has answered.
- To refuse an edit, handle `CellEditStarting` or `CellEditCommitting` and set `e.Cancel`.
- Filtering the row out, or changing the page, cancels the edit.

A control in a `CellTemplate`, such as a switch, changes your item directly, without these steps.

### Editing a whole row

<Example example="record-editing" poster="/snapshots/fig-record-editor-light.png" posterDark="/snapshots/fig-record-editor-dark.png" :height="800" caption="Edit the record and Save, tick the failing save to keep your draft, or Cancel to restore it. Below it, a grid row edited the same way." />

Use this when the fields of a row belong together and must be checked and saved at once. Nothing changes in your data until
the save succeeds.

```csharp
grid.CanUserEdit = true;
grid.SaveRowAsync = async (draft, token) =>
{
    await api.SaveAsync(draft, token);   // validate and persist the whole record
    return null;                          // or return a message to keep the draft open
};

var editor = grid.CreateRowEditor(selectedPerson);   // fields for the writable columns
```

`CreateRowEditor()` builds a form from the columns that can be edited, with their editors and checks. When `SaveRowAsync` returns a message, the
form shows it and keeps what people typed. With a `DataSource`, `SaveRowAsync` is required.

#### The same form without a grid

A `RecordEditor` works with any object. `EditSession<T>` holds the saved value and the draft:

```csharp
var session = new EditSession<Person>(person, draft => new(draft.Name, draft.Age))
{
    ValidateAsync = (draft, _) => Task.FromResult<string?>(
        string.IsNullOrWhiteSpace(draft.Name) ? "A name is required." : null),
    SaveDraftAsync = async (draft, token) => { await api.SaveAsync(draft, token); return null; },
};
var editor = new RecordEditor { Session = session, EditorTemplate = personTemplate };
```

The second argument copies the object, so that the draft can change without changing the original. Copy the lists and objects
inside it too, if people can edit them. If your class does not implement `INotifyPropertyChanged`, call `MarkChanged()` after a
change.

### Groups and totals

<Example example="data-grid-grouping" poster="/snapshots/fig-data-grid-groups-focused-light.png" posterDark="/snapshots/fig-data-grid-groups-focused-dark.png" :height="860" caption="Status groups and subtotals, with matching-data and selected-row totals below a scrolling body." />

```csharp
grid.GroupDescriptions.Add(new DataGridGroupDescriptor
{
    Header = "Status",
    KeySelector = item => ((Order)item).Status,
    SortDirection = DataGridSortDirection.Ascending,
});
// Add another descriptor for a nested grouping level.
grid.ShowGroupFooters = true;

totalColumn.Aggregate = DataGridAggregate.Sum;
totalColumn.AggregateFormat = "C2";
grid.SummaryRows.Add(new DataGridSummaryRow { Header = "All matching orders" });
grid.SummaryRows.Add(new DataGridSummaryRow
{
    Header = "This page", Scope = DataGridSummaryScope.CurrentPage,
});
grid.SummaryRows.Add(new DataGridSummaryRow
{
    Header = "Selected orders", Scope = DataGridSummaryScope.SelectedRows,
});
```

Each `GroupDescriptions` entry is a level of groups. `ShowGroupFooters` adds a total under each group, and `SummaryRows` adds
totals below the table that stay in place while the rows scroll.

A summary row counts all rows that pass the filters, the current page, or the selected rows, depending on its `Scope`. The
total of a group always covers the whole group, also when it continues on the next page.

`Aggregate` on a column is `Count`, `Sum`, `Average`, `Minimum`, `Maximum` or `Custom`:

```csharp
approvedColumn.Aggregate = DataGridAggregate.Custom;
approvedColumn.AggregateCalculator = items => items.Count(item => ((Order)item).Approved);
approvedColumn.AggregateFormat = "{0} approved";
```

Empty cells are not counted. For another look, set `GroupHeaderTemplate`, `GroupFooterTemplate` or `SummaryTemplate`.

## Usage notes

- **To save how people arranged the grid**, call `ExportViewStateJson()`, and `ImportViewStateJson()` to put it back.
- **To export the rows**, call `ExportCsv()`. `CopySelectedCells()` gives you text that can be pasted into a spreadsheet.
- **With a server, a filter editor or a shared tree**, see [Data workflows](/guide/data-workflows).

### Not in this version

- **Dragging columns.** People reorder columns in the column chooser, and your code with `MoveColumn()`.
- **Folding groups of rows.** For rows with children that open and close, use the [Tree Grid](/components/tree-grid).
- **Cells across several rows or columns, formulas, and export to Excel or a printer.**

### Platform notes

<div class="millwork-platforms">
  <div class="millwork-platform">
    <span class="millwork-platform__name">Desktop</span>
    <span>Arrow keys move from cell to cell and take the selected row along; Home and End go to the first and last column. Shift extends the selection, and Ctrl leaves it as it is. Enter activates. Sortable headers are focusable and sort on Enter or Space.</span>
  </div>
  <div class="millwork-platform">
    <span class="millwork-platform__name">Mobile</span>
    <span>Rows and headers rise to the 44px touch floor whatever <code>Size</code> says, and hover tints are not applied. Use <code>SelectionMode="Toggle"</code> for multi-select, and keep to the columns that fit: a grid that scrolls both ways is hard work with a thumb.</span>
  </div>
</div>

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`DataGrid`](/csharp/data-grid), [`ColumnFilterEditor`](/csharp/column-filter-editor), [`DataGridColumn`](/csharp/data-grid-column), [`DataGridColumnGroup`](/csharp/data-grid-column-group), [`DataGridEditContext`](/csharp/data-grid-edit-context), [`DataGridGroupDescriptor`](/csharp/data-grid-group-descriptor), [`DataGridRowGroup`](/csharp/data-grid-row-group), [`DataGridSummaryContext`](/csharp/data-grid-summary-context), [`DataGridSummaryRow`](/csharp/data-grid-summary-row) and [`RecordEditor`](/csharp/record-editor) list everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ActiveCell` | [`DataGridCellAddress`](/csharp/data-grid-cell-address)`?` | `null` | The cell the keyboard is on, or null before one is chosen. Read-only. |
| `AreAllMatchingRowsSelected` | `bool` | `false` | Whether every row that passes the filters is selected, including rows on pages that are not loaded. Read-only. |
| `CacheRemotePages` | `bool` | `true` | Whether pages already loaded from `DataSource` are kept, so that going back to one does not load it again. |
| `CanSelectRow` | `Func<object, bool>?` | `null` | Decides whether a row can be selected. |
| `CanUserEdit` | `bool` | `true` | Allows cell draft editing in writable columns. |
| `CanUserMultiSort` | `bool` | `true` | Whether Ctrl/Command plus a header press appends a sort. |
| `CanUserResizeColumns` | `bool` | `true` | Whether header edges can be dragged. |
| `CanUserSort` | `bool` | `true` | Whether pressing a header sorts. |
| `ColumnFilterEditor.Column` | `DataGridColumn?` | `null` | The column whose criteria the editor edits. |
| `Columns` | `AvaloniaList<`[`DataGridColumn`](/csharp/data-grid-column)`>` | `—` | The columns, in display order. They are the XAML content of the control. |
| `CommitEditOnLostFocus` | `bool` | `false` | Optional commit when focus leaves an editor. |
| `DataGrid.SaveRowAsync` | `Func<DataGridRowDraft, CancellationToken, Task<string?>>?` | `null` | Validates and saves a whole-row draft in one transaction. Return a message to keep the draft open. |
| `DataGridColumn.ActualWidth` | `double` | `—` | The width the grid settled on. |
| `DataGridColumn.Aggregate` | [`DataGridAggregate`](/csharp/data-grid-aggregate) | `None` | None, Count, Sum, Average, Minimum, Maximum, or Custom. |
| `DataGridColumn.AggregateCalculator` | `Func<IReadOnlyList<object>, object?>?` | `null` | Original-data-row callback when Aggregate is Custom. |
| `DataGridColumn.AggregateFormat` | `string?` | `null` | Format specifier or composite string; null uses ordinary column Format. |
| `DataGridColumn.Alignment` | `HorizontalAlignment` | `Left` | Aligns the header and the cells. |
| `DataGridColumn.Binding` | `IBinding?` | `null` | Produces the cell value. Compiled against the item type of ItemsSource. |
| `DataGridColumn.CellTemplate` | `IDataTemplate?` | `null` | Builds the cell from the item of the row, in place of text. |
| `DataGridColumn.Comparer` | `IComparer?` | `null` | Custom ordering for the values of this column. |
| `DataGridColumn.EditTemplate` | `IDataTemplate?` | `null` | Editor with DataGridEditContext as DataContext; null uses a text field. |
| `DataGridColumn.EditValidator` | `Func<object, object?, string?>?` | `null` | Returns an error message or null to accept a draft. |
| `DataGridColumn.EditValueCopy` | `Func<object?, object?>?` | `null` | Copies a mutable cell value into a row draft. |
| `DataGridColumn.Filter` | `Func<object?, bool>?` | `null` | Raw cell-value predicate combined with all other filters. |
| `DataGridColumn.FilterChoices` | `IReadOnlyList<FilterChoice>?` | `null` | Optional typed choices, with display labels, for the filter editor. |
| `DataGridColumn.FilterCriteria` | `ColumnFilter?` | `null` | Accepted typed constraints. Included in the query and in the saved view state. |
| `DataGridColumn.FilterText` | `string?` | `null` | Substring filter on formatted cell text, including hidden columns. |
| `DataGridColumn.FilterValueKind` | `FilterValueKind` | `Text` | What the column holds: text, number, boolean, date, timestamp or time. |
| `DataGridColumn.Flex` | `double` | `1` | Share of the leftover width. |
| `DataGridColumn.Format` | `string?` | `null` | A format specifier or a composite format string. |
| `DataGridColumn.FrozenPosition` | [`DataGridFrozenPosition`](/csharp/data-grid-frozen-position) | `None` | None, Left, or Right; stable ordering within each region. |
| `DataGridColumn.Header` | `object?` | `null` | What the header shows. |
| `DataGridColumn.HeaderTemplate` | `IDataTemplate?` | `null` | Custom leaf-header content built from Header data. |
| `DataGridColumn.IsReadOnly` | `bool` | `true` | Blocks cell draft editing. Set false and provide ValueSetter to enable editing. |
| `DataGridColumn.IsResizable` | `bool` | `true` | Whether the header edge can be dragged. |
| `DataGridColumn.IsRowExpander` | `bool` | `false` | Displays a row-details toggle instead of ordinary content. |
| `DataGridColumn.IsSearchable` | `bool` | `true` | Whether FilterText looks in this column. |
| `DataGridColumn.IsSortable` | `bool` | `true` | Whether pressing the header sorts by this column. |
| `DataGridColumn.IsVisible` | `bool` | `true` | Whether the column is shown. |
| `DataGridColumn.MaxWidth` | `double` | `∞` | The widest the column gets. |
| `DataGridColumn.MinWidth` | `double` | `64` | The narrowest the column gets, by layout or by dragging. |
| `DataGridColumn.SelectionControl` | [`DataGridSelectionControl`](/csharp/data-grid-selection-control) | `None` | Checkbox or radio selection controls; checkbox headers select the current page. |
| `DataGridColumn.SortDirection` | [`DataGridSortDirection`](/csharp/data-grid-sort-direction) | `—` | None, Ascending or Descending. Set through DataGrid.Sort. |
| `DataGridColumn.ValueSelector` | `Func<object, object?>?` | `null` | The code-side alternative to Binding. Wins when both are set. |
| `DataGridColumn.ValueSetter` | `Action<object, object?>?` | `null` | Explicit callback writing a validated draft to the model. |
| `DataGridColumn.Width` | `double` | `NaN` | Fixed width. NaN shares the leftover room by Flex. |
| `DataGridColumnGroup.Columns` | `AvaloniaList<`[`DataGridColumn`](/csharp/data-grid-column)`>` | `empty` | References to columns immediately below this group. |
| `DataGridColumnGroup.Groups` | `AvaloniaList<`[`DataGridColumnGroup`](/csharp/data-grid-column-group)`>` | `empty` | Nested header groups. |
| `DataGridColumnGroup.Header` | `object?` | `null` | Group caption or header data. |
| `DataGridColumnGroup.HeaderTemplate` | `IDataTemplate?` | `null` | Builds custom controls separately for each group span. |
| `DataGridEditContext.Column` | [`DataGridColumn`](/csharp/data-grid-column) | `—` | Edited column. |
| `DataGridEditContext.ErrorText` | `string?` | `null` | Validation feedback on a rejected commit. |
| `DataGridEditContext.Item` | `object` | `—` | Edited row item. |
| `DataGridEditContext.OriginalValue` | `object?` | `—` | Value before editing. |
| `DataGridEditContext.Value` | `object?` | `—` | Two-way staged value; does not write the model until commit. |
| `DataGridGroupDescriptor.Comparer` | `IComparer?` | `null` | Custom group-key ordering, independent of key equality. |
| `DataGridGroupDescriptor.Header` | `string?` | `null` | Group caption prefix. |
| `DataGridGroupDescriptor.KeySelector` | `Func<object, object?>?` | `null` | Stable row key; null disables this level. |
| `DataGridGroupDescriptor.SortDirection` | [`DataGridSortDirection`](/csharp/data-grid-sort-direction) | `None` | First occurrence, ascending, or descending group-key ordering. |
| `DataGridRowGroup.Groups` | `IReadOnlyList<`[`DataGridRowGroup`](/csharp/data-grid-row-group)`>` | `—` | Nested groups. |
| `DataGridRowGroup.Header` | `string` | `—` | The formatted descriptor/key caption. |
| `DataGridRowGroup.Items` | `IReadOnlyList<object>` | `—` | All matching group rows before paging, in display order. |
| `DataGridRowGroup.Key` | `object?` | `—` | The grouping key, possibly null. |
| `DataGridRowGroup.Level` | `int` | `—` | Zero-based nesting level. |
| `DataGridRowGroup.Summary` | [`DataGridSummaryContext`](/csharp/data-grid-summary-context) | `—` | Column aggregates across all matching group rows before paging. |
| `DataGridSummaryContext.Header` | `string?` | `—` | The summary caption. |
| `DataGridSummaryContext.Items` | `IReadOnlyList<object>` | `—` | The data rows included in this calculation. |
| `DataGridSummaryContext.Values` | `IReadOnlyDictionary<`[`DataGridColumn`](/csharp/data-grid-column)`, object?>` | `—` | Results keyed by actual column instances, including hidden columns. |
| `DataGridSummaryRow.Header` | `string?` | `"Total"` | Caption above the aligned aggregate cells. |
| `DataGridSummaryRow.Scope` | [`DataGridSummaryScope`](/csharp/data-grid-summary-scope) | `FilteredRows` | FilteredRows, CurrentPage, or SelectedRows. |
| `DataGridSummaryRow.ValueSelector` | `Func<`[`DataGridColumn`](/csharp/data-grid-column)`, IReadOnlyList<object>, object?>?` | `null` | Per-summary calculation override; null uses each column's aggregate. |
| `DataSource` | `Func<`[`DataGridQuery`](/csharp/data-grid-query)`, CancellationToken, Task<`[`DataGridPage`](/csharp/data-grid-page)`>>?` | `null` | Loads one page of rows at a time. The grid calls it with the page, search, sorts and filters to use. |
| `EditContext` | [`DataGridEditContext`](/csharp/data-grid-edit-context)`?` | `null` | Active staged cell value and validation feedback. |
| `EditSession<T>.AreEqual` | `Func<T, T, bool>?` | `null` | Detects a return to the original values. |
| `EditSession<T>.Draft` | `T` | a copy of the input | The isolated, editable draft. |
| `EditSession<T>.Error` | `string?` | `null` | The validation or save failure. |
| `EditSession<T>.IsDirty` | `bool` | `—` | Whether the draft differs from the accepted value. |
| `EditSession<T>.IsEditing` | `bool` | `—` | Whether the draft is being edited. |
| `EditSession<T>.IsReadOnly` | `bool` | `—` | Stops the draft from being edited or saved. |
| `EditSession<T>.IsSaving` | `bool` | `—` | Whether the draft is being saved. |
| `EditSession<T>.SaveDraftAsync` | `Func<T, CancellationToken, Task<string?>>?` | `null` | Saves the draft. A returned message keeps the draft. |
| `EditSession<T>.ValidateAsync` | `Func<T, CancellationToken, Task<string?>>?` | `null` | Returns an error before anything is saved. |
| `EditSession<T>.Value` | `T` | the copied input | The last accepted record. |
| `EmptyContent` | `object?` | `"No rows to show"` | Shown when there are no rows. |
| `ExcludedRowKeys` | `ObservableCollection<object>` | `empty` | The keys of the rows left out after `SelectAllMatchingRows()`. |
| `ExpandedItems` | `AvaloniaList<object>` | `empty` | Expanded row identities; retained across sort/filter/page changes. |
| `Filter` | `Func<object, bool>?` | `null` | Predicate applied before FilterText. |
| `FilterText` | `string?` | `null` | Quick search. Every term must appear in some searchable column. |
| `GridLines` | [`DataGridLines`](/csharp/data-grid-lines) | `Horizontal` | None, Horizontal or All. |
| `GroupDescriptions` | `AvaloniaList<`[`DataGridGroupDescriptor`](/csharp/data-grid-group-descriptor)`>` | `empty` | Ordered data-row grouping levels, after filtering/sorting and before paging. |
| `GroupFooterTemplate` | `IDataTemplate?` | `null` | Custom subtotal with DataGridRowGroup as context. |
| `GroupHeaderTemplate` | `IDataTemplate?` | `null` | Custom subheader with DataGridRowGroup as context. |
| `HeaderGroups` | `AvaloniaList<`[`DataGridColumnGroup`](/csharp/data-grid-column-group)`>` | `empty` | Nested spanning headers referencing columns. |
| `IsLoading` | `bool` | `false` | Scrim and progress ring over the rows. |
| `IsStriped` | `bool` | `false` | Tints every other row. |
| `ItemCount` | `int` | `—` | How many rows pass the filters, on all pages. |
| `ItemsSource` | `IEnumerable?` | `null` | The rows. Followed live if it raises INotifyCollectionChanged. |
| `LastClipboardError` | `string?` | `null` | Feedback from clipboard reads or rejected pasted cells. Read-only. |
| `LoadError` | `string?` | `null` | What went wrong with the last load, or null. Read-only. |
| `PageCount` | `int` | `—` | How many pages there are. |
| `PageIndex` | `int` | `0` | The zero-based page shown. Two-way, clamped to the last page. |
| `PageSize` | `int` | `0` | Rows per page. Zero turns paging off. |
| `PageSummary` | `string` | `—` | The range on the current page, as the footer words it. |
| `RecordEditor.EditorTemplate` | `IDataTemplate?` | `null` | The fields, built with the draft as their data context. |
| `RecordEditor.Session` | `IEditSession?` | `null` | The draft the editor shows. |
| `RowDetailsTemplate` | `IDataTemplate?` | `null` | Lazy expanded content with the row item as DataContext. |
| `RowGroups` | `IReadOnlyList<`[`DataGridRowGroup`](/csharp/data-grid-row-group)`>` | `—` | Complete filtered group tree before paging. |
| `RowHeightSelector` | `Func<object, double>?` | `null` | Optional row height in device independent units; NaN retains automatic measurement. |
| `RowKeySelector` | `Func<object, object>?` | `null` | What identifies a row, such as its id. Selection by key survives paging, sorting and reloading. |
| `SaveEditAsync` | `Func<`[`DataGridEditContext`](/csharp/data-grid-edit-context)`, CancellationToken, Task<string?>>?` | `null` | Saves one edited cell. Return an error message to keep the editor open, or null when the value was saved. |
| `SelectedItem` | `object?` | `null` | The item of the selected row. Binds two-way. |
| `SelectedItems` | `IList` | `—` | The item of every selected row. |
| `SelectedRowKeys` | `ObservableCollection<object>` | `empty` | The keys of the selected rows on every page. Needs `RowKeySelector`. |
| `SelectionAnchor` | [`DataGridCellAddress`](/csharp/data-grid-cell-address)`?` | `null` | Where a Shift selection started, or null. Read-only. |
| `SelectionMode` | [`DataGridSelectionMode`](/csharp/data-grid-selection-mode) | `Single` | None, Single, Multiple or Toggle. |
| `ShowGroupFooters` | `bool` | `false` | Subtotals at each current-page group segment's end, calculated across the full matching group. |
| `ShowHeader` | `bool` | `true` | Whether the header row is shown. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Row density. Raised to the 44px floor on touch. |
| `SortColumn` | [`DataGridColumn`](/csharp/data-grid-column)`?` | `—` | The column sorted last, or null. |
| `SortDescriptions` | `IReadOnlyList<`[`DataGridSortDescriptor`](/csharp/data-grid-sort-descriptor)`>` | `—` | Active sorts in priority order. |
| `SortDirection` | [`DataGridSortDirection`](/csharp/data-grid-sort-direction) | `—` | The direction of the column sorted last. |
| `Summaries` | `IReadOnlyList<`[`DataGridSummaryContext`](/csharp/data-grid-summary-context)`>` | `—` | Calculated table summaries in declaration order. |
| `SummaryRows` | `AvaloniaList<`[`DataGridSummaryRow`](/csharp/data-grid-summary-row)`>` | `empty` | Fixed table summary declarations above the pager. |
| `SummaryTemplate` | `IDataTemplate?` | `null` | Custom fixed summary with DataGridSummaryContext as context. |
| `UseExternalFiltering` | `bool` | `false` | Leaves filtering to you. The filter settings are still kept and reported. |
| `UseExternalSorting` | `bool` | `false` | Leaves sorting to you. The headers still show and report the sort. |
| `View` | `IReadOnlyList<object>` | `—` | The rows currently shown: filtered, sorted and paged. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ApplySorts(IEnumerable<DataGridSortDescriptor> sorts)` | `void` | Replaces the active sorts with an ordered descriptor sequence. |
| `BeginEdit(object item, DataGridColumn column)` | `bool` | Creates a current-page draft; an existing draft must commit first. |
| `CancelEdit()` | `bool` | Discards the draft without invoking the setter. |
| `ClearFilters()` | `void` | Clears global and column filters while preserving sort and selection. |
| `ClearRowSelection()` | `void` | Clears current-page selection. |
| `ClearSort()` | `void` | Restores the source order. |
| `CollapseAllRows()` | `void` | Clears expanded row state. |
| `CollapseRow(object item)` | `bool` | Collapses a row by item identity. |
| `ColumnFilterEditor.Apply()` | `bool` | Checks the draft and, if it is valid, replaces the column's accepted criteria. |
| `ColumnFilterEditor.Clear()` | `void` | Removes the structured criteria and resets the editor. |
| `CommitEdit()` | `bool` | Flushes input, validates, writes via ValueSetter, and refreshes the view. Rejection keeps the draft open. |
| `CommitEditAsync(CancellationToken cancellationToken = default)` | `Task<bool>` | Saves the cell being edited, waiting for `SaveEditAsync`. Returns false when it is refused or fails. |
| `CopySelectedCells()` | `string` | The selected cells as tab-separated text, ready for a spreadsheet. |
| `CreateColumnChooser()` | `Control` | Builds an end-user column chooser with visibility and keyboard-operable reorder actions. |
| `DataGrid.CreateFilterEditor(DataGridColumn column)` | `ColumnFilterEditor` | Builds a typed filter editor for a column. |
| `DataGrid.CreateRowEditor(object item)` | `RecordEditor` | Builds an editor for a row from the writable columns. |
| `DataGrid.ExportViewStateJson()` | `string` | The layout and every filter, as JSON. |
| `DataGrid.ImportViewStateJson(string json)` | `void` | Restores a layout and its filters from JSON. |
| `DataGridColumn.CalculateAggregate(IReadOnlyList<object> items)` | `object?` | Calculates the configured aggregate over original data rows. |
| `DataGridColumn.ClearFilter()` | `void` | Clears this column’s text and predicate filters. |
| `DataGridColumn.FormatAggregate(object? value)` | `string` | Formats a summary result with AggregateFormat or ordinary Format. |
| `DataGridColumn.FormatValue(object? value)` | `string` | Turns a value into the cell's text, through Format. |
| `DataGridColumn.GetCellText(object item)` | `string` | The text this column shows for an item: what quick search looks in. |
| `DataGridColumn.GetCellValue(object item)` | `object` | The value this column shows for an item: what sorting compares. |
| `DataGridEditContext.Cancel()` | `bool` | Cancels this context only while it is active. |
| `DataGridEditContext.Commit()` | `bool` | Commits this context only while it is active. |
| `DataGridSummaryContext.GetValue(DataGridColumn column)` | `object?` | Gets the result keyed by the actual column instance. |
| `EditSession<T>.BeginEdit()` | `bool` | Copies the accepted value into a fresh draft. |
| `EditSession<T>.Cancel()` | `void` | Restores the accepted values and ignores a save in progress. |
| `EditSession<T>.MarkChanged()` | `void` | Tells the session a draft that does not notify has changed. |
| `EditSession<T>.ResetValue(T value)` | `void` | Replaces the accepted value, for example after a reload. |
| `EditSession<T>.SaveAsync(CancellationToken token)` | `Task<bool>` | Validates, saves, and accepts the draft on success. |
| `ExpandRow(object item)` | `bool` | Expands a source row when a details template exists. |
| `ExportCsv(bool selectedOnly = false, bool includeHeaders = true, bool protectFormulas = true)` | `string` | Writes the rows as comma-separated text. By default, cells that a spreadsheet would run as a formula are made safe. |
| `InvalidateRemoteCache()` | `void` | Forgets the pages already loaded, so they are fetched again when they are next needed. |
| `IsRowExpanded(object item)` | `bool` | Whether a row item is expanded. |
| `MoveColumn(DataGridColumn column, int index)` | `bool` | Moves a column to another position. |
| `NextPage()` | `void` | Goes to the next page, if there is one. |
| `PasteCells(string text)` | `string?` | Writes tab-separated text into the cells from the active cell on. Returns why it was refused, which `LastClipboardError` then also reports, or null when every cell was written. |
| `PasteCellsAsync(string text, CancellationToken cancellationToken = default)` | `Task<string?>` | Validates the entire block before saving cells. Saves are sequential and are not a server transaction. |
| `PinColumn(DataGridColumn column, DataGridFrozenPosition position)` | `bool` | Pins/unpins an owned column and preserves its binding. |
| `PreviousPage()` | `void` | Goes to the previous page, if there is one. |
| `Refresh()` | `void` | Rebuilds the view. Needed only when state captured by Filter, or the sort key of a row, changes. |
| `ReloadAsync(bool invalidateCache = false)` | `Task` | Loads the current page from `DataSource` again, optionally forgetting the pages already loaded. |
| `RestoreViewState(DataGridViewState state)` | `void` | Puts back a view captured by `SaveViewState()`. |
| `SaveViewState()` | [`DataGridViewState`](/csharp/data-grid-view-state) | Captures the columns, sorts, filters and page, so you can store them. |
| `ScrollIntoView(object item)` | `void` | Scrolls a row on the current page into view. |
| `SelectAllMatchingRows()` | `bool` | Selects every row that matches the current filters, on every page. Needs `RowKeySelector`. |
| `SelectAllRows()` | `bool` | Selects the current page in Multiple or Toggle mode. |
| `SetActiveCell(int row, int column, bool extendSelection = false)` | `bool` | Moves the active cell, optionally selecting every cell from the anchor to it. |
| `SetColumnVisibility(DataGridColumn column, bool visible)` | `bool` | Shows/hides an owned column without discarding its configuration. |
| `SetRowSelected(object item, bool selected = true)` | `bool` | Changes current-page row selection, respecting SelectionMode. |
| `Sort(DataGridColumn? column, DataGridSortDirection direction = Ascending, bool append = false)` | `void` | Sorts from code; append adds a secondary sort. ClearSort() restores source order. |
| `ToggleRowExpansion(object item)` | `bool` | Expands or collapses one row. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `RowActivated` | [`DataGridRowEventArgs`](/csharp/data-grid-row-event-args) | A row was double-tapped, or Enter pressed on the selected row. |
| `SelectionChanged` | `SelectionChangedEventArgs` | The selected rows changed. |
| `SortChanged` | `EventArgs` | The ordered set of active sorts changed. |
| `ColumnStateChanged` | `EventArgs` | A column's pinning or visibility changed. |
| `SummariesChanged` | `EventArgs` | Grouping and table summaries were recalculated, including selection changes. |
| `RowExpanded` | [`DataGridRowEventArgs`](/csharp/data-grid-row-event-args) | A row became expanded. |
| `RowCollapsed` | [`DataGridRowEventArgs`](/csharp/data-grid-row-event-args) | A row became collapsed, including when removed from the source. |
| `CellEditStarting` | [`DataGridCellEditEventArgs`](/csharp/data-grid-cell-edit-event-args) | Before creating an editor; set Cancel to veto. |
| `CellEditCommitting` | [`DataGridCellEditEventArgs`](/csharp/data-grid-cell-edit-event-args) | Before column validation and model write; set Cancel to reject. |
| `CellEditCommitted` | [`DataGridCellEditEventArgs`](/csharp/data-grid-cell-edit-event-args) | After a successful model write. |
| `CellEditCanceled` | [`DataGridCellEditEventArgs`](/csharp/data-grid-cell-edit-event-args) | After discarding the draft. |
| `ColumnFilterEditor.Applied` | `EventArgs` | Valid staged criteria were accepted. |
| `ColumnFilterEditor.Cleared` | `EventArgs` | Structured criteria were removed. |
| `EditSession<T>.Accepted` | `EventArgs` | A saved draft became the accepted value. |
| `EditSession<T>.Canceled` | `EventArgs` | The draft was canceled. |
| `PersistentSelectionChanged` | `EventArgs` | Raised when `SelectedRowKeys` or `ExcludedRowKeys` change. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|DataGrid`. A name with a colon is a state: add it to the type, as in `mw|DataGrid:empty`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `DataGrid` | Apply styles or replace the grid ControlTheme. Customize column content through DataGridColumn.CellTemplate. |
| `DataGridCell` | Style cell surfaces; CellTemplate and EditTemplate control display/editor content. |
| `DataGridColumnHeader` | Styles both leaf and group header cells; HeaderTemplate customizes content. |
| `DataGridRowDetailsPresenter` | Styles expanded content; RowDetailsTemplate controls its content. |
| `DataGridGroupBoundaryPresenter` | Styles group subheaders and subtotals adjoining data rows; GroupHeaderTemplate/GroupFooterTemplate customize content. |
| `DataGridSummaryPresenter` | Fixed table summary area; SummaryTemplate customizes content. |
| `DataGridSummaryCellsPresenter` | Aligned aggregate cells using the existing DataGridCell theme. |
| `DataGridViewportPresenter` | Keeps captions/custom group and summary content inside the horizontal viewport. |
| `PART_GroupHeaders / PART_GroupFooters` | Row template parts surrounding cells and details with group content. |
| `PART_Summaries` | Grid template part below the body and above the pager. |
| `PART_HorizontalScroll` | Grid template part used to coordinate sticky cells and header spans. |
| `PART_Details` | Row template part presenting lazy details below its cells. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `DataGrid:empty` | There are no rows to show. |
| `DataGrid:loading` | `IsLoading` is true. |
| `DataGrid:no-header` | `ShowHeader` is false. |
| `DataGrid:paged` | `PageSize` is more than zero. |
| `DataGridCell:active-cell` | It is the cell the keyboard is on. |
| `DataGridCell:cell-selected` | It is in the selected range of cells. |
| `DataGridCell:divided` | The grid draws lines between columns. |
| `DataGridCell:row-control` | It holds the checkbox or the radio button that selects the row. |
| `DataGridCell:row-expander` | It holds the arrow that opens the details of the row. |
| `DataGridColumnHeader:asc`, `DataGridColumnHeader:desc` | The rows are sorted by this column. |
| `DataGridColumnHeader:divided` | The grid draws lines between columns. |
| `DataGridColumnHeader:grip-left` | The column stays at the right, so it is resized by its left edge. |
| `DataGridColumnHeader:resizable` | The column can be resized. |
| `DataGridColumnHeader:sortable` | The column can be sorted. |
| `DataGridColumnHeader:touch` | The last input was a finger. |
| `DataGridRow:alt` | It is every other row, when the grid shades them. |
| `DataGridRow:large`, `DataGridRow:small` | The grid's `Size` has this value. |
| `DataGridRow:lines` | The grid draws lines between rows. |
| `DataGridRow:touch` | The last input was a finger. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushFocusRing` | Border of `DataGridCell:active-cell`; border of the focus ring in `DataGridColumnHeader:focus-visible`; border of the state in `DataGridRow:focus-visible`. |
| `MillworkBrushForeground` | Text of `DataGrid`; text of `DataGridColumnHeader:asc`, `DataGridColumnHeader:desc`. |
| `MillworkBrushForegroundMuted` | Text of the empty in `DataGrid`; text of the page summary in `DataGrid`; text of `DataGridColumnHeader`. |
| `MillworkBrushHover` | Background of `DataGridColumnHeader:sortable:pointerover`; background of the state in `DataGridRow:pointerover`. |
| `MillworkBrushOutline` | Border of `DataGrid`; border of the header row in `DataGrid`; border of the footer in `DataGrid`; border of `DataGridCell`; and 2 more. |
| `MillworkBrushOutlineStrong` | Background of the frame in `DataGridColumnHeader`. |
| `MillworkBrushPrimary` | Fill of the sort glyph in `DataGridColumnHeader`. |
| `MillworkBrushPrimarySubtle` | Background of `DataGridCell:cell-selected`; background of the state in `DataGridRow:selected`. |
| `MillworkBrushScrim` | Background of the busy in `DataGrid`. |
| `MillworkBrushSurfaceRaised` | Background of `DataGrid`. |
| `MillworkBrushSurfaceSunken` | Background of the header row in `DataGrid`; background of `DataGridRow:alt`; background of the summary rows. |
| `MillworkBorderThin` | Border thickness of `DataGrid`. |
| `MillworkFontSizeMd` | Text size of `DataGrid`. |
| `MillworkFontSizeSm` | Text size of the page summary in `DataGrid`; text size of `DataGridColumnHeader`. |
| `MillworkRadiusLg` | Corners of `DataGrid`. |
| `MillworkTouchTargetMin` | Minimum height of `DataGridColumnHeader:touch`; minimum height of `DataGridRow:touch`. |
