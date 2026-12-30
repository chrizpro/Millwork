# DataGrid Class

A table of rows and columns with sorting, filtering, paging, selection and resizable columns.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class DataGrid : TemplatedControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [DataGrid](/csharp/data-grid)

<!-- inherits Avalonia.Controls.Primitives.TemplatedControl -->

## Remarks

The rows are a ListBox, which handles selection and creates rows as they scroll into view. Rows are filtered, then sorted, then grouped and paged. The grid is not related to Avalonia.Controls.DataGrid.

## Constructors

| Name | Description |
| --- | --- |
| `DataGrid()` | Creates a `DataGrid`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ActiveCellProperty` | `DirectProperty<DataGrid, DataGridCellAddress?>` | Identifies the `ActiveCell` property. |
| `AreAllMatchingRowsSelectedProperty` | `DirectProperty<DataGrid, bool>` | Identifies the `AreAllMatchingRowsSelected` property. |
| `CacheRemotePagesProperty` | `StyledProperty<bool>` | Identifies the `CacheRemotePages` property. |
| `CanSelectRowProperty` | `StyledProperty<Func<object, bool>?>` | Identifies the `CanSelectRow` property. |
| `CanUserEditProperty` | `StyledProperty<bool>` | Identifies the `CanUserEdit` property. |
| `CanUserMultiSortProperty` | `StyledProperty<bool>` | Identifies the `CanUserMultiSort` property. |
| `CanUserResizeColumnsProperty` | `StyledProperty<bool>` | Identifies the `CanUserResizeColumns` property. |
| `CanUserSortProperty` | `StyledProperty<bool>` | Identifies the `CanUserSort` property. |
| `CommitEditOnLostFocusProperty` | `StyledProperty<bool>` | Identifies the `CommitEditOnLostFocus` property. |
| `DataSourceProperty` | `StyledProperty<Func<DataGridQuery, CancellationToken, Task<DataGridPage>>?>` | Identifies the `DataSource` property. |
| `EditContextProperty` | `DirectProperty<DataGrid, DataGridEditContext?>` | Identifies the `EditContext` property. |
| `EmptyContentProperty` | `StyledProperty<object?>` | Identifies the `EmptyContent` property. |
| `FilterProperty` | `StyledProperty<Func<object, bool>?>` | Identifies the `Filter` property. |
| `FilterTextProperty` | `StyledProperty<string?>` | Identifies the `FilterText` property. |
| `GridLinesProperty` | `StyledProperty<DataGridLines>` | Identifies the `GridLines` property. |
| `GroupFooterTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `GroupFooterTemplate` property. |
| `GroupHeaderTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `GroupHeaderTemplate` property. |
| `IsLoadingProperty` | `StyledProperty<bool>` | Identifies the `IsLoading` property. |
| `IsSavingProperty` | `DirectProperty<DataGrid, bool>` | Identifies the `IsSaving` property. |
| `IsStripedProperty` | `StyledProperty<bool>` | Identifies the `IsStriped` property. |
| `ItemCountProperty` | `DirectProperty<DataGrid, int>` | Identifies the `ItemCount` property. |
| `ItemsSourceProperty` | `StyledProperty<IEnumerable?>` | Identifies the `ItemsSource` property. |
| `LastClipboardErrorProperty` | `DirectProperty<DataGrid, string?>` | Identifies the `LastClipboardError` property. |
| `LoadErrorProperty` | `DirectProperty<DataGrid, string?>` | Identifies the `LoadError` property. |
| `PageCountProperty` | `DirectProperty<DataGrid, int>` | Identifies the `PageCount` property. |
| `PageIndexProperty` | `StyledProperty<int>` | Identifies the `PageIndex` property. |
| `PageSizeProperty` | `StyledProperty<int>` | Identifies the `PageSize` property. |
| `PageSummaryProperty` | `DirectProperty<DataGrid, string>` | Identifies the `PageSummary` property. |
| `RowDetailsTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `RowDetailsTemplate` property. |
| `RowGroupsProperty` | `DirectProperty<DataGrid, IReadOnlyList<DataGridRowGroup>>` | Identifies the `RowGroups` property. |
| `RowHeightSelectorProperty` | `StyledProperty<Func<object, double>?>` | Identifies the `RowHeightSelector` property. |
| `RowKeySelectorProperty` | `StyledProperty<Func<object, object>?>` | Identifies the `RowKeySelector` property. |
| `SaveEditAsyncProperty` | `StyledProperty<Func<DataGridEditContext, CancellationToken, Task<string?>>?>` | Identifies the `SaveEditAsync` property. |
| `SaveRowAsyncProperty` | `StyledProperty<Func<DataGridRowDraft, CancellationToken, Task<string?>>?>` | Identifies the `SaveRowAsync` property. |
| `SelectedItemProperty` | `StyledProperty<object?>` | Identifies the `SelectedItem` property. |
| `SelectionAnchorProperty` | `DirectProperty<DataGrid, DataGridCellAddress?>` | Identifies the `SelectionAnchor` property. |
| `SelectionModeProperty` | `StyledProperty<DataGridSelectionMode>` | Identifies the `SelectionMode` property. |
| `ShowGroupFootersProperty` | `StyledProperty<bool>` | Identifies the `ShowGroupFooters` property. |
| `ShowHeaderProperty` | `StyledProperty<bool>` | Identifies the `ShowHeader` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `SummariesProperty` | `DirectProperty<DataGrid, IReadOnlyList<DataGridSummaryContext>>` | Identifies the `Summaries` property. |
| `SummaryTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `SummaryTemplate` property. |
| `UseExternalFilteringProperty` | `StyledProperty<bool>` | Identifies the `UseExternalFiltering` property. |
| `UseExternalSortingProperty` | `StyledProperty<bool>` | Identifies the `UseExternalSorting` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ActiveCell` | [`DataGridCellAddress`](/csharp/data-grid-cell-address)`?` | The cell the keyboard is on, or null before one is chosen. Read-only. |
| `AreAllMatchingRowsSelected` | `bool` | Whether every row that passes the filters is selected, including rows on pages that are not loaded. Read-only. |
| `CacheRemotePages` | `bool` | Whether pages already loaded from `DataSource` are kept, so that going back to one does not load it again. The default is `true`. |
| `CanSelectRow` | `Func<object, bool>?` | Decides whether a row can be selected. |
| `CanUserEdit` | `bool` | Enables editing for writable columns. The default is `true`. |
| `CanUserMultiSort` | `bool` | Whether Ctrl/Command plus a header press adds that column to the current sort. Programmatic multi-sort through `Sort()` and `ApplySorts()` remains available when this is false. The default is `true`. |
| `CanUserResizeColumns` | `bool` | Whether columns can be resized by dragging the edge of their header. The default is `true`. |
| `CanUserSort` | `bool` | Whether pressing a header sorts by it. A column can opt out with `IsSortable`. The default is `true`. |
| `Columns` | `AvaloniaList<DataGridColumn>` | The columns, in display order. This is the control's XAML content. |
| `CommitEditOnLostFocus` | `bool` | Commit when focus leaves an editor. False requires Enter, CommitEdit, or beginning another edit. |
| `DataSource` | `Func<DataGridQuery, CancellationToken, Task<DataGridPage>>?` | Loads one page of rows at a time. The grid calls it with the page, search, sorts and filters to use. |
| `EditContext` | [`DataGridEditContext`](/csharp/data-grid-edit-context)`?` | The active cell draft, or null. Read-only. |
| `EmptyContent` | `object?` | Shown in place of the rows when there are none, including when a filter matches nothing. The default is `"No rows to show"`. |
| `ExcludedRowKeys` | `ObservableCollection<object>` | The keys of the rows left out after `SelectAllMatchingRows()`. |
| `ExpandedItems` | `AvaloniaList<object>` | Expanded items retained across sorting/filtering/paging. Removed source items are pruned. |
| `Filter` | `Func<object, bool>?` | A predicate applied before `FilterText`. Call `Refresh()` if what it closes over changes. |
| `FilterText` | `string?` | Quick search. A row is kept when every whitespace-separated term appears, ignoring case, in the text of at least one searchable column. |
| `GridLines` | [`DataGridLines`](/csharp/data-grid-lines) | Which separators are drawn. Defaults to `Horizontal`. |
| `GroupDescriptions` | `AvaloniaList<DataGridGroupDescriptor>` | Ordered grouping levels; independent of column header groups. |
| `GroupFooterTemplate` | `IDataTemplate?` | Receives DataGridRowGroup; null uses its aligned Summary values. |
| `GroupHeaderTemplate` | `IDataTemplate?` | Receives DataGridRowGroup; null uses a caption and matching row count. |
| `HeaderGroups` | `AvaloniaList<DataGridColumnGroup>` | Spanning headers. Ungrouped columns span remaining header levels. |
| `IsLoading` | `bool` | Covers the rows with a scrim and a progress ring, and stops them taking input. |
| `IsSaving` | `bool` | Whether an edit is being saved. Read-only. |
| `IsStriped` | `bool` | Tints every other row. |
| `ItemCount` | `int` | The number of rows after filtering, across every page. Read-only. |
| `ItemsSource` | `IEnumerable?` | The rows. If the collection raises `INotifyCollectionChanged` the grid follows it. |
| `LastClipboardError` | `string?` | Feedback from clipboard reads or rejected pasted cells. Read-only. |
| `LoadError` | `string?` | What went wrong with the last load, or null. Read-only. |
| `PageCount` | `int` | The number of pages. One when paging is off. Read-only. |
| `PageIndex` | `int` | The zero-based page being shown. Clamped to the last page. |
| `PageSize` | `int` | Rows per page. Zero, the default, turns paging off and shows every row. |
| `PageSummary` | `string` | The range on the current page, as the footer words it: `11–20 of 42`. Read-only. |
| `RowDetailsTemplate` | `IDataTemplate?` | Template with the row item as DataContext; built only for expanded rows. |
| `RowGroups` | `IReadOnlyList<DataGridRowGroup>` | The current group tree across all filtered data. Read-only. |
| `RowHeightSelector` | `Func<object, double>?` | Optional row height in device independent units; NaN retains automatic measurement. |
| `RowKeySelector` | `Func<object, object>?` | What identifies a row, such as its id. Selection by key survives paging, sorting and reloading. |
| `SaveEditAsync` | `Func<DataGridEditContext, CancellationToken, Task<string?>>?` | Saves one edited cell. Return an error message to keep the editor open, or null when the value was saved. |
| `SaveRowAsync` | `Func<DataGridRowDraft, CancellationToken, Task<string?>>?` | Optional whole-row transaction callback. It owns persistence and updating the row model. |
| `SelectedItem` | `object?` | The selected row's item, or the first of them when several are selected. |
| `SelectedItems` | `IList` | Every selected row's item. Empty until the template has been applied. |
| `SelectedRowKeys` | `ObservableCollection<object>` | The keys of the selected rows on every page. Needs `RowKeySelector`. |
| `SelectionAnchor` | [`DataGridCellAddress`](/csharp/data-grid-cell-address)`?` | Where a Shift selection started, or null. Read-only. |
| `SelectionMode` | [`DataGridSelectionMode`](/csharp/data-grid-selection-mode) | How rows respond to selection input. Defaults to `Single`. |
| `ShowGroupFooters` | `bool` | Shows subtotals at the end of each group segment on the current page. |
| `ShowHeader` | `bool` | Whether the header row is shown. The default is `true`. |
| `Size` | [`ControlSize`](/csharp/control-size) | Row density. Rows are raised to the 44px touch floor on touch whatever this says. The default is `Medium`. |
| `SortColumn` | [`DataGridColumn`](/csharp/data-grid-column)`?` | The column the rows are sorted by, if any. |
| `SortDescriptions` | `IReadOnlyList<DataGridSortDescriptor>` | The active sorts in priority order. The first descriptor is applied first. |
| `SortDirection` | [`DataGridSortDirection`](/csharp/data-grid-sort-direction) | The direction of the current sort. |
| `Summaries` | `IReadOnlyList<DataGridSummaryContext>` | Current calculated table summaries, in SummaryRows order. Read-only. |
| `SummaryRows` | `AvaloniaList<DataGridSummaryRow>` | Summary declarations rendered below the scrolling body and above the pager. |
| `SummaryTemplate` | `IDataTemplate?` | Receives DataGridSummaryContext; null uses a caption and aligned column values. |
| `UseExternalFiltering` | `bool` | Leaves filtering to you. The filter settings are still kept and reported. |
| `UseExternalSorting` | `bool` | Leaves sorting to you. The headers still show and report the sort. |
| `View` | `IReadOnlyList<object>` | The rows currently shown: filtered, sorted, and cut to the current page. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `ApplySorts(IEnumerable<DataGridSortDescriptor>)` | `void` | Replaces the active sorts with the supplied descriptors, in priority order. |
| `BeginEdit(object, DataGridColumn)` | `bool` | Begins a current-page cell draft; an existing draft must commit first. |
| `CancelEdit()` | `bool` | Discards the draft without invoking the setter. |
| `ClearFilters()` | `void` | Clears global and column filters while preserving sorting and selection. |
| `ClearRowSelection()` | `void` | Clears current-page selection. |
| `ClearSort()` | `void` | Restores the source order. |
| `CollapseAllRows()` | `void` | Collapses all details. |
| `CollapseRow(object)` | `bool` | Collapses a row by identity. |
| `CommitEdit()` | `bool` | Validates and writes the active draft. Rejection leaves it open with feedback. |
| `CommitEditAsync(CancellationToken)` | `Task<bool>` | Saves the cell being edited, waiting for `SaveEditAsync`. Returns false when it is refused or fails. |
| `CopySelectedCells()` | `string` | The selected cells as tab-separated text, ready for a spreadsheet. |
| `CreateColumnChooser()` | `Control` | Builds an end-user column chooser with visibility and keyboard-operable reorder actions. |
| `CreateFilterEditor(DataGridColumn)` | [`ColumnFilterEditor`](/csharp/column-filter-editor) | Builds a filter editor for a column. |
| `CreateRowEditor(object)` | [`RecordEditor`](/csharp/record-editor) | Builds an editor for a whole row from the columns that can be written to. |
| `ExpandRow(object)` | `bool` | Expands a source row when a details template exists. |
| `ExportCsv(bool, bool, bool)` | `string` | Writes the rows as comma-separated text. By default, cells that a spreadsheet would run as a formula are made safe. |
| `ExportViewStateJson()` | `string` | Serializes view state with trim-safe metadata; null width represents a flexible column. |
| `ImportViewStateJson(string)` | `void` | Restores a serialized layout, ignoring columns which no longer exist. |
| `InvalidateRemoteCache()` | `void` | Forgets the pages already loaded, so they are fetched again when they are next needed. |
| `IsRowExpanded(object)` | `bool` | Whether the specific row item is expanded. |
| `MoveColumn(DataGridColumn, int)` | `bool` | Moves a column to another position. |
| `NextPage()` | `void` | Goes to the next page, if there is one. |
| `PasteCells(string)` | `string?` | Writes tab-separated text into the cells from the active cell on. Returns why it was refused, which `LastClipboardError` then also reports, or null when every cell was written. |
| `PasteCellsAsync(string, CancellationToken)` | `Task<string?>` | Validates the entire block before saving cells. Saves are sequential and are not a server transaction. |
| `PinColumn(DataGridColumn, DataGridFrozenPosition)` | `bool` | Pins or unpins an owned column while preserving its declaration order. |
| `PreviousPage()` | `void` | Goes to the previous page, if there is one. |
| `Refresh()` | `void` | Rebuilds the view from the source: filter, then sort, then page. Runs on its own whenever a property it depends on changes or the source raises a collection change. |
| `ReloadAsync(bool)` | `Task` | Loads the current page from `DataSource` again, optionally forgetting the pages already loaded. |
| `RestoreViewState(DataGridViewState)` | `void` | Puts back a view captured by `SaveViewState()`. |
| `SaveViewState()` | [`DataGridViewState`](/csharp/data-grid-view-state) | Captures the columns, sorts, filters and page, so you can store them. |
| `ScrollIntoView(object)` | `void` | Scrolls a row on the current page into view. |
| `SelectAllMatchingRows()` | `bool` | Selects every row that matches the current filters, on every page. Needs `RowKeySelector`. |
| `SelectAllRows()` | `bool` | Selects the current page in Multiple/Toggle mode; false otherwise. |
| `SetActiveCell(int, int, bool)` | `bool` | Moves the active cell, optionally selecting every cell from the anchor to it. |
| `SetColumnVisibility(DataGridColumn, bool)` | `bool` | Shows/hides an owned column without removing filters, group membership, or aggregate calculations. |
| `SetRowSelected(object, bool)` | `bool` | Selects/deselects a current-page row respecting SelectionMode. |
| `Sort(DataGridColumn?, DataGridSortDirection, bool)` | `void` | Sorts by a column. `None` restores the source order. |
| `ToggleRowExpansion(object)` | `bool` | Toggles a row's details. |

::: details Declarations
```csharp
public void ApplySorts(IEnumerable<DataGridSortDescriptor> sorts);
public bool BeginEdit(object item, DataGridColumn column);
public bool CancelEdit();
public void ClearFilters();
public void ClearRowSelection();
public void ClearSort();
public void CollapseAllRows();
public bool CollapseRow(object item);
public bool CommitEdit();
public Task<bool> CommitEditAsync(CancellationToken cancellationToken = default);
public string CopySelectedCells();
public Control CreateColumnChooser();
public ColumnFilterEditor CreateFilterEditor(DataGridColumn column);
public RecordEditor CreateRowEditor(object item);
public bool ExpandRow(object item);
public string ExportCsv(bool selectedOnly = false, bool includeHeaders = true, bool protectFormulas = true);
public string ExportViewStateJson();
public void ImportViewStateJson(string json);
public void InvalidateRemoteCache();
public bool IsRowExpanded(object item);
public bool MoveColumn(DataGridColumn column, int index);
public void NextPage();
public string? PasteCells(string text);
public Task<string?> PasteCellsAsync(string text, CancellationToken cancellationToken = default);
public bool PinColumn(DataGridColumn column, DataGridFrozenPosition position);
public void PreviousPage();
public void Refresh();
public Task ReloadAsync(bool invalidateCache = false);
public void RestoreViewState(DataGridViewState state);
public DataGridViewState SaveViewState();
public void ScrollIntoView(object item);
public bool SelectAllMatchingRows();
public bool SelectAllRows();
public bool SetActiveCell(int row, int column, bool extendSelection = false);
public bool SetColumnVisibility(DataGridColumn column, bool visible);
public bool SetRowSelected(object item, bool selected = true);
public void Sort(DataGridColumn? column, DataGridSortDirection direction = DataGridSortDirection.Ascending, bool append = false);
public bool ToggleRowExpansion(object item);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `CellEditCanceled` | [`DataGridCellEditEventArgs`](/csharp/data-grid-cell-edit-event-args) | Raised after discarding a draft. |
| `CellEditCommitted` | [`DataGridCellEditEventArgs`](/csharp/data-grid-cell-edit-event-args) | Raised after successfully writing a draft. |
| `CellEditCommitting` | [`DataGridCellEditEventArgs`](/csharp/data-grid-cell-edit-event-args) | Raised before validation and writing; cancelable. |
| `CellEditStarting` | [`DataGridCellEditEventArgs`](/csharp/data-grid-cell-edit-event-args) | Raised before starting an edit; cancelable. |
| `ColumnStateChanged` | `EventArgs` | Raised after a column's visibility or pinning changes. |
| `PersistentSelectionChanged` | `EventArgs` | Raised when `SelectedRowKeys` or `ExcludedRowKeys` change. |
| `RowActivated` | [`DataGridRowEventArgs`](/csharp/data-grid-row-event-args) | Raised when a row is double-tapped, or Enter is pressed on the selected row. |
| `RowCollapsed` | [`DataGridRowEventArgs`](/csharp/data-grid-row-event-args) | Raised when a row collapses. |
| `RowExpanded` | [`DataGridRowEventArgs`](/csharp/data-grid-row-event-args) | Raised when a row expands. |
| `SelectionChanged` | `SelectionChangedEventArgs` | Raised when the selected rows change. |
| `SortChanged` | `EventArgs` | Raised after the ordered set of sort descriptors changes. |
| `SummariesChanged` | `EventArgs` | Raised after grouping and table summaries are recalculated. |

## Used by

- [`TreeGrid.Grid`](/csharp/tree-grid)

## See also

- [DataGrid component](/components/data-grid)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
