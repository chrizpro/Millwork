using System.Collections.ObjectModel;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using System.Text.Json.Serialization;
using Avalonia.Input;
using Avalonia.Input.Platform;

namespace Millwork.Controls;

[JsonSerializable(typeof(DataGridQuery))]
[JsonSerializable(typeof(DataGridViewState))]
internal partial class MillworkGridJsonContext : JsonSerializerContext;

/// <summary>A remote grid query using stable column keys. Total count may be unknown.</summary>
/// <param name="PageIndex">The page to load, starting at 0.</param>
/// <param name="PageSize">How many rows to return.</param>
/// <param name="Search">The quick-search text, or null.</param>
/// <param name="Sorts">The columns to sort by, in order of priority.</param>
/// <param name="Filters">The filters on each column.</param>
public sealed record DataGridQuery(int PageIndex, int PageSize, string? Search, IReadOnlyList<DataGridQuerySort> Sorts, IReadOnlyList<DataGridQueryFilter> Filters);
/// <summary>One column a query is sorted by.</summary>
/// <param name="ColumnKey">The column's <see cref="DataGridColumn.Key"/>.</param>
/// <param name="Direction">Which way to sort.</param>
public sealed record DataGridQuerySort(string ColumnKey, DataGridSortDirection Direction);
/// <summary>The filter on one column of a query.</summary>
/// <param name="ColumnKey">The column's <see cref="DataGridColumn.Key"/>.</param>
/// <param name="Text">Text the cell must contain, or null.</param>
/// <param name="Criteria">Typed rules the cell must pass, or null.</param>
public sealed record DataGridQueryFilter(string ColumnKey, string? Text, ColumnFilter? Criteria = null);
/// <summary>One page of rows, returned by a data source.</summary>
/// <param name="Items">The rows on this page.</param>
/// <param name="TotalCount">How many rows match in all, or null when you do not know.</param>
/// <param name="HasNextPage">Whether another page follows. Only read when the total is unknown.</param>
public sealed record DataGridPage(IReadOnlyList<object> Items, int? TotalCount, bool HasNextPage = false);
/// <summary>What <see cref="DataGrid.SaveViewState"/> remembers about one column.</summary>
/// <param name="Key">The column's <see cref="DataGridColumn.Key"/>.</param>
/// <param name="Width">The column's width, or null when it sizes itself.</param>
/// <param name="IsVisible">Whether the column was shown.</param>
/// <param name="FrozenPosition">Which side the column was pinned to.</param>
/// <param name="FilterText">The text the column was filtered by.</param>
/// <param name="Criteria">The rules the column was filtered by.</param>
public sealed record DataGridColumnState(string Key, double? Width, bool IsVisible, DataGridFrozenPosition FrozenPosition, string? FilterText, ColumnFilter? Criteria = null);
/// <summary>A saved view of a <see cref="DataGrid"/>: its columns, sorts, search and page. It can be stored as JSON.</summary>
/// <param name="Columns">The columns, in display order.</param>
/// <param name="Sorts">The columns sorted by, in order of priority.</param>
/// <param name="Search">The quick-search text.</param>
/// <param name="PageSize">How many rows a page held.</param>
/// <param name="PageIndex">The page that was shown, starting at 0.</param>
public sealed record DataGridViewState(IReadOnlyList<DataGridColumnState> Columns, IReadOnlyList<DataGridQuerySort> Sorts, string? Search, int PageSize, int PageIndex);
/// <summary>The place of a cell in a <see cref="DataGrid"/>.</summary>
/// <param name="Row">The row on the current page, starting at 0.</param>
/// <param name="Column">The column among those shown, starting at 0.</param>
public readonly record struct DataGridCellAddress(int Row, int Column);

public partial class DataGridColumn
{
    /// <summary>A name for the column that does not change, used in queries, saved views and clipboard errors.</summary>
    public string? Key { get; set; }
    /// <summary>Turns pasted text into the column's value. Throw to refuse it.</summary>
    public Func<string, object?>? PasteParser { get; set; }
}

public partial class DataGrid
{
    /// <summary>Identifies the RowHeightSelector property.</summary>
    public static readonly StyledProperty<Func<object, double>?> RowHeightSelectorProperty = AvaloniaProperty.Register<DataGrid, Func<object, double>?>(nameof(RowHeightSelector));
    /// <summary>Optional row height in device independent units; NaN retains automatic measurement.</summary>
    public Func<object, double>? RowHeightSelector { get => GetValue(RowHeightSelectorProperty); set => SetValue(RowHeightSelectorProperty, value); }

    /// <summary>Identifies the DataSource property.</summary>
    public static readonly StyledProperty<Func<DataGridQuery, CancellationToken, Task<DataGridPage>>?> DataSourceProperty = AvaloniaProperty.Register<DataGrid, Func<DataGridQuery, CancellationToken, Task<DataGridPage>>?>(nameof(DataSource));
    /// <summary>Identifies the LoadError property.</summary>
    public static readonly DirectProperty<DataGrid, string?> LoadErrorProperty = AvaloniaProperty.RegisterDirect<DataGrid, string?>(nameof(LoadError), grid => grid.LoadError);
    /// <summary>Identifies the IsSaving property.</summary>
    public static readonly DirectProperty<DataGrid, bool> IsSavingProperty = AvaloniaProperty.RegisterDirect<DataGrid, bool>(nameof(IsSaving), grid => grid.IsSaving);
    /// <summary>Loads one page of rows at a time. The grid calls it with the page, search, sorts and filters to use.</summary>
    public Func<DataGridQuery, CancellationToken, Task<DataGridPage>>? DataSource { get => GetValue(DataSourceProperty); set => SetValue(DataSourceProperty, value); }
    /// <summary>What went wrong with the last load, or null.</summary>
    public string? LoadError => _loadError;
    private void WriteLoadError(string? value) => SetAndRaise(LoadErrorProperty, ref _loadError, value);
    /// <summary>Whether an edit is being saved.</summary>
    public bool IsSaving => _isSaving;
    private void WriteIsSaving(bool value) => SetAndRaise(IsSavingProperty, ref _isSaving, value);
    /// <summary>Defines the <see cref="RowKeySelector"/> property.</summary>
    public static readonly StyledProperty<Func<object, object>?> RowKeySelectorProperty =
        AvaloniaProperty.Register<DataGrid, Func<object, object>?>(nameof(RowKeySelector));
    /// <summary>What identifies a row, such as its id. Selection by key survives paging, sorting and reloading.</summary>
    public Func<object, object>? RowKeySelector { get => GetValue(RowKeySelectorProperty); set => SetValue(RowKeySelectorProperty, value); }
    /// <summary>Defines the <see cref="CanSelectRow"/> property.</summary>
    public static readonly StyledProperty<Func<object, bool>?> CanSelectRowProperty =
        AvaloniaProperty.Register<DataGrid, Func<object, bool>?>(nameof(CanSelectRow));
    /// <summary>Decides whether a row can be selected.</summary>
    public Func<object, bool>? CanSelectRow { get => GetValue(CanSelectRowProperty); set => SetValue(CanSelectRowProperty, value); }
    /// <summary>The keys of the selected rows on every page. Needs <see cref="RowKeySelector"/>.</summary>
    public ObservableCollection<object> SelectedRowKeys { get; } = [];
    /// <summary>The keys of the rows left out after <see cref="SelectAllMatchingRows"/>.</summary>
    public ObservableCollection<object> ExcludedRowKeys { get; } = [];
    /// <summary>Defines the <see cref="AreAllMatchingRowsSelected"/> property.</summary>
    public static readonly DirectProperty<DataGrid, bool> AreAllMatchingRowsSelectedProperty =
        AvaloniaProperty.RegisterDirect<DataGrid, bool>(nameof(AreAllMatchingRowsSelected), owner => owner.AreAllMatchingRowsSelected);
    private bool _areAllMatchingRowsSelected;
    /// <summary>Whether every row that passes the filters is selected, including rows on pages that are not loaded.</summary>
    public bool AreAllMatchingRowsSelected => _areAllMatchingRowsSelected;
    private void WriteAreAllMatchingRowsSelected(bool value) => SetAndRaise(AreAllMatchingRowsSelectedProperty, ref _areAllMatchingRowsSelected, value);
    /// <summary>Defines the <see cref="CacheRemotePages"/> property.</summary>
    public static readonly StyledProperty<bool> CacheRemotePagesProperty =
        AvaloniaProperty.Register<DataGrid, bool>(nameof(CacheRemotePages), true);
    /// <summary>Whether pages already loaded from <see cref="DataSource"/> are kept, so that going back to one does not load it again.</summary>
    public bool CacheRemotePages { get => GetValue(CacheRemotePagesProperty); set => SetValue(CacheRemotePagesProperty, value); }
    /// <summary>Defines the <see cref="SaveEditAsync"/> property.</summary>
    public static readonly StyledProperty<Func<DataGridEditContext, CancellationToken, Task<string?>>?> SaveEditAsyncProperty =
        AvaloniaProperty.Register<DataGrid, Func<DataGridEditContext, CancellationToken, Task<string?>>?>(nameof(SaveEditAsync));
    /// <summary>Saves one edited cell. Return an error message to keep the editor open, or null when the value was saved.</summary>
    public Func<DataGridEditContext, CancellationToken, Task<string?>>? SaveEditAsync { get => GetValue(SaveEditAsyncProperty); set => SetValue(SaveEditAsyncProperty, value); }
    /// <summary>Raised when <see cref="SelectedRowKeys"/> or <see cref="ExcludedRowKeys"/> change.</summary>
    public event EventHandler? PersistentSelectionChanged;
    /// <summary>Defines the <see cref="ActiveCell"/> property.</summary>
    public static readonly DirectProperty<DataGrid, DataGridCellAddress?> ActiveCellProperty =
        AvaloniaProperty.RegisterDirect<DataGrid, DataGridCellAddress?>(nameof(ActiveCell), owner => owner.ActiveCell);
    private DataGridCellAddress? _activeCell;
    /// <summary>The cell the keyboard is on, or null before one is chosen.</summary>
    public DataGridCellAddress? ActiveCell => _activeCell;
    private void WriteActiveCell(DataGridCellAddress? value) => SetAndRaise(ActiveCellProperty, ref _activeCell, value);
    /// <summary>Defines the <see cref="SelectionAnchor"/> property.</summary>
    public static readonly DirectProperty<DataGrid, DataGridCellAddress?> SelectionAnchorProperty =
        AvaloniaProperty.RegisterDirect<DataGrid, DataGridCellAddress?>(nameof(SelectionAnchor), owner => owner.SelectionAnchor);
    private DataGridCellAddress? _selectionAnchor;
    /// <summary>Where a Shift selection started, or null.</summary>
    public DataGridCellAddress? SelectionAnchor => _selectionAnchor;
    private void WriteSelectionAnchor(DataGridCellAddress? value) => SetAndRaise(SelectionAnchorProperty, ref _selectionAnchor, value);
    private string? _loadError, _requestedQuery;
    private bool _isSaving, _applyingServerResult, _synchronizingKeys;
    private CancellationTokenSource? _loadCancellation, _saveCancellation;
    private long _loadVersion;
    private DataGridPage? _serverPage;
    private readonly Dictionary<string, DataGridPage> _pageCache = [];

    private DataGridQuery CreateQuery() => new(PageIndex, PageSize, FilterText,
        SortDescriptions.Select(sort => new DataGridQuerySort(ColumnKey(sort.Column), sort.Direction)).ToArray(),
        Columns.Where(column => !string.IsNullOrEmpty(column.FilterText) || column.FilterCriteria is not null).Select(column => new DataGridQueryFilter(ColumnKey(column), column.FilterText, column.FilterCriteria)).ToArray());
    private string ColumnKey(DataGridColumn column) => column.Key ?? Columns.IndexOf(column).ToString(System.Globalization.CultureInfo.InvariantCulture);
    private bool RequestRemotePage()
    {
        if (DataSource is null || _applyingServerResult) return false;
        var key = System.Text.Json.JsonSerializer.Serialize(CreateQuery(), MillworkGridJsonContext.Default.DataGridQuery);
        if (key == _requestedQuery) return false;
        _ = ReloadAsync(); return true;
    }
    /// <summary>Loads the current page from <see cref="DataSource"/> again, optionally forgetting the pages already loaded.</summary>
    public async Task ReloadAsync(bool invalidateCache = false)
    {
        if (DataSource is not { } loader) return;
        var query = CreateQuery(); var key = System.Text.Json.JsonSerializer.Serialize(query, MillworkGridJsonContext.Default.DataGridQuery);
        _requestedQuery = key; _loadCancellation?.Cancel(); _loadCancellation?.Dispose();
        var token = (_loadCancellation = new CancellationTokenSource()).Token; var version = ++_loadVersion;
        if (invalidateCache) _pageCache.Clear();
        SetCurrentValue(IsLoadingProperty, true); WriteLoadError(null);
        try
        {
            var result = CacheRemotePages && _pageCache.TryGetValue(key, out var cached) ? cached : await loader(query, token);
            if (version != _loadVersion || token.IsCancellationRequested) return;
            if (result.TotalCount < 0) throw new InvalidOperationException("TotalCount must be null or nonnegative.");
            _serverPage = result; if (CacheRemotePages) _pageCache[key] = result;
            _applyingServerResult = true;
            try { Refresh(); } finally { _applyingServerResult = false; }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception error) { if (version == _loadVersion) WriteLoadError(error.Message); }
        finally { if (version == _loadVersion) SetCurrentValue(IsLoadingProperty, false); }
    }
    /// <summary>Forgets the pages already loaded, so they are fetched again when they are next needed.</summary>
    public void InvalidateRemoteCache() { _pageCache.Clear(); _requestedQuery = null; }
    private void UpdateDepth(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == DataSourceProperty)
        {
            _loadCancellation?.Cancel(); ++_loadVersion; _serverPage = null; InvalidateRemoteCache(); Refresh();
        }
    }
    private bool KeySelected(object row) => RowKeySelector is { } key && (AreAllMatchingRowsSelected ? !ExcludedRowKeys.Contains(key(row)) : SelectedRowKeys.Contains(key(row)));
    private void RememberSelection(SelectionChangedEventArgs change)
    {
        if (CanSelectRow is { } policy && !_synchronizingKeys)
        {
            _synchronizingKeys = true;
            try { foreach (var row in change.AddedItems.OfType<object>().Where(row => !policy(row)).ToArray()) _rows?.SelectedItems?.Remove(row); }
            finally { _synchronizingKeys = false; }
        }
        if (RowKeySelector is not { } key || _synchronizingKeys) return;
        foreach (var row in change.RemovedItems.OfType<object>())
        {
            if (AreAllMatchingRowsSelected) { if (!ExcludedRowKeys.Contains(key(row))) ExcludedRowKeys.Add(key(row)); }
            else SelectedRowKeys.Remove(key(row));
        }
        foreach (var row in change.AddedItems.OfType<object>())
        {
            if (CanSelectRow?.Invoke(row) == false) { _rows?.SelectedItems?.Remove(row); continue; }
            if (SelectionMode == DataGridSelectionMode.Single) SelectedRowKeys.Clear();
            if (AreAllMatchingRowsSelected) ExcludedRowKeys.Remove(key(row));
            else if (!SelectedRowKeys.Contains(key(row))) SelectedRowKeys.Add(key(row));
        }
        PersistentSelectionChanged?.Invoke(this, EventArgs.Empty);
    }
    private void RestoreKeySelection()
    {
        if (RowKeySelector is null || _rows is null || SelectionMode == DataGridSelectionMode.None) return;
        _synchronizingKeys = true;
        try { _rows.SelectedItems?.Clear(); foreach (var row in _view.Where(row => KeySelected(row) && CanSelectRow?.Invoke(row) != false)) _rows.SelectedItems?.Add(row); }
        finally { _synchronizingKeys = false; }
    }
    /// <summary>Selects every row that matches the current filters, on every page. Needs <see cref="RowKeySelector"/>.</summary>
    public bool SelectAllMatchingRows()
    {
        if (RowKeySelector is null || !IsEffectivelyEnabled || SelectionMode is not (DataGridSelectionMode.Multiple or DataGridSelectionMode.Toggle)) return false;
        WriteAreAllMatchingRowsSelected(true); SelectedRowKeys.Clear(); ExcludedRowKeys.Clear(); RestoreKeySelection(); NotifyFeatureState(); PersistentSelectionChanged?.Invoke(this, EventArgs.Empty); return true;
    }
    private void ClearPersistentSelection() { WriteAreAllMatchingRowsSelected(false); SelectedRowKeys.Clear(); ExcludedRowKeys.Clear(); PersistentSelectionChanged?.Invoke(this, EventArgs.Empty); }
    /// <summary>Saves the cell being edited, waiting for <see cref="SaveEditAsync"/>. Returns false when it is refused or fails.</summary>
    public async Task<bool> CommitEditAsync(CancellationToken cancellationToken = default)
    {
        if (SaveEditAsync is not { } save) return CommitEdit();
        if (IsSaving || EditContext is not { } context || !CanUserEdit || !IsEffectivelyEnabled || context.Column.IsReadOnly) return false;
        // The editor shows the last refusal as its own error, which would refuse every correction too.
        context.ErrorText = null;
        foreach (var cell in this.GetVisualDescendants().OfType<DataGridCell>()) if (!cell.FlushEditor(context)) return false;
        var args = new DataGridCellEditEventArgs(context); CellEditCommitting?.Invoke(this, args);
        if (args.Cancel || !ReferenceEquals(EditContext, context)) return false;
        context.ErrorText = context.Column.EditValidator?.Invoke(context.Item, context.Value);
        if (!string.IsNullOrEmpty(context.ErrorText)) return false;
        _saveCancellation?.Dispose(); _saveCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        WriteIsSaving(true);
        var draft = context.Value;
        try
        {
            var error = await save(context, _saveCancellation.Token);
            if (!ReferenceEquals(EditContext, context) || _saveCancellation.IsCancellationRequested || !Equals(context.Value, draft)) return false;
            if (!string.IsNullOrEmpty(error)) { context.ErrorText = error; return false; }
            // The callback owns persistence, including updating the row after a successful save.
            WriteEditContext(null); InvalidateRemoteCache(); Refresh(); NotifyFeatureState(); CellEditCommitted?.Invoke(this, args); return true;
        }
        catch (OperationCanceledException) when (_saveCancellation.IsCancellationRequested) { return false; }
        catch (Exception error) { if (ReferenceEquals(EditContext, context)) context.ErrorText = error.Message; return false; }
        finally { WriteIsSaving(false); }
    }
    /// <summary>Captures the columns, sorts, filters and page, so you can store them.</summary>
    public DataGridViewState SaveViewState() => new(Columns.Select(column => new DataGridColumnState(ColumnKey(column), double.IsFinite(column.Width) ? column.Width : null, column.IsVisible, column.FrozenPosition, column.FilterText, column.FilterCriteria)).ToArray(), CreateQuery().Sorts, FilterText, PageSize, PageIndex);
    /// <summary>Serializes view state with trim-safe metadata; null width represents a flexible column.</summary>
    public string ExportViewStateJson() => System.Text.Json.JsonSerializer.Serialize(SaveViewState(), MillworkGridJsonContext.Default.DataGridViewState);
    /// <summary>Restores a serialized layout, ignoring columns which no longer exist.</summary>
    public void ImportViewStateJson(string json) => RestoreViewState(System.Text.Json.JsonSerializer.Deserialize(json, MillworkGridJsonContext.Default.DataGridViewState) ?? throw new ArgumentException("Expected grid view state.", nameof(json)));
    /// <summary>Puts back a view captured by <see cref="SaveViewState"/>.</summary>
    public void RestoreViewState(DataGridViewState state)
    {
        var lookup = Columns.ToDictionary(ColumnKey);
        var order = state.Columns.Where(saved => lookup.ContainsKey(saved.Key)).Select(saved => lookup[saved.Key]).ToList();
        order.AddRange(Columns.Where(column => !order.Contains(column)));
        Columns.Clear(); foreach (var column in order) Columns.Add(column);
        foreach (var saved in state.Columns)
        {
            if (!lookup.TryGetValue(saved.Key, out var column)) continue;
            column.Width = saved.Width ?? double.NaN; column.IsVisible = saved.IsVisible; column.FrozenPosition = saved.FrozenPosition; column.FilterText = saved.FilterText; column.FilterCriteria = saved.Criteria;
        }
        ApplySorts(state.Sorts.Where(sort => lookup.ContainsKey(sort.ColumnKey)).Select(sort => new DataGridSortDescriptor(lookup[sort.ColumnKey], sort.Direction)));
        SetCurrentValue(FilterTextProperty, state.Search); SetCurrentValue(PageSizeProperty, state.PageSize); SetCurrentValue(PageIndexProperty, state.PageIndex);
    }
    /// <summary>Moves a column to another position.</summary>
    public bool MoveColumn(DataGridColumn column, int index)
    { if (!IsEffectivelyEnabled || !Columns.Contains(column) || index < 0 || index >= Columns.Count) return false; Columns.Move(Columns.IndexOf(column), index); return true; }
    /// <summary>Builds an end-user column chooser with visibility and keyboard-operable reorder actions.</summary>
    public Control CreateColumnChooser()
    {
        var panel = new StackPanel { Spacing = 6 };
        void Rebuild()
        {
            panel.Children.Clear();
            foreach (var column in Columns.ToArray())
            {
                var row = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 6 };
                var visible = new Avalonia.Controls.CheckBox { Content = column.Header, IsChecked = column.IsVisible };
                visible.IsCheckedChanged += (_, _) => column.IsVisible = visible.IsChecked == true;
                var before = new Button { FontFamily = Primitives.MillworkSymbols.Font, Content = "↑", IsEnabled = Columns.IndexOf(column) > 0 };
                var after = new Button { FontFamily = Primitives.MillworkSymbols.Font, Content = "↓", IsEnabled = Columns.IndexOf(column) < Columns.Count - 1 };
                Avalonia.Automation.AutomationProperties.SetName(before, $"Move {column.Header} earlier");
                Avalonia.Automation.AutomationProperties.SetName(after, $"Move {column.Header} later");
                before.Click += (_, _) => MoveColumn(column, Columns.IndexOf(column) - 1); after.Click += (_, _) => MoveColumn(column, Columns.IndexOf(column) + 1);
                row.Children.Add(visible); row.Children.Add(before); row.Children.Add(after); panel.Children.Add(row);
            }
        }
        void Changed(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) => Rebuild();
        panel.AttachedToVisualTree += (_, _) => { Columns.CollectionChanged += Changed; Rebuild(); };
        panel.DetachedFromVisualTree += (_, _) => Columns.CollectionChanged -= Changed;
        Rebuild(); return panel;
    }
    /// <summary>Writes the rows as comma-separated text. By default, cells that a spreadsheet would run as a formula are made safe.</summary>
    public string ExportCsv(bool selectedOnly = false, bool includeHeaders = true, bool protectFormulas = true)
    {
        var columns = Columns.Where(column => column.IsVisible).ToArray(); var output = new StringBuilder();
        string Escape(string text)
        {
            if (protectFormulas && text.Length > 0 && "=+-@\t\r".Contains(text[0])) text = "'" + text;
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }
        if (includeHeaders) output.AppendLine(string.Join(",", columns.Select(column => Escape(column.Header?.ToString() ?? ""))));
        foreach (var row in _filteredRows.Where(row => !selectedOnly || (RowKeySelector is not null ? KeySelected(row) : IsRowSelected(row))))
            output.AppendLine(string.Join(",", columns.Select(column => Escape(column.GetCellText(row)))));
        return output.ToString();
    }
    /// <summary>Moves the active cell, optionally selecting every cell from the anchor to it.</summary>
    public bool SetActiveCell(int row, int column, bool extendSelection = false)
    {
        if (!IsEffectivelyEnabled || row < 0 || row >= _view.Count || column < 0 || column >= Columns.Count(column => column.IsVisible)) return false;
        WriteActiveCell(new(row, column)); if (!extendSelection || SelectionAnchor is null) WriteSelectionAnchor(ActiveCell);
        ScrollIntoView(_view[row]); NotifyFeatureState();
        var targetColumn = DisplayColumns()[column];
        var cell = this.GetVisualDescendants().OfType<DataGridCell>().FirstOrDefault(cell => ReferenceEquals(cell.DataContext, _view[row]) && ReferenceEquals(cell.Column, targetColumn));
        cell?.Focus(); return true;
    }
    private DataGridColumn[] DisplayColumns() => Columns.Where(column => column.IsVisible).OrderBy(column => column.FrozenPosition == DataGridFrozenPosition.Left ? 0 : column.FrozenPosition == DataGridFrozenPosition.Right ? 2 : 1).ToArray();
    internal DataGridCellAddress? CellAddress(object item, DataGridColumn column)
    { var row = _view.ToList().FindIndex(row => ReferenceEquals(row, item)); var col = Array.IndexOf(DisplayColumns(), column); return row < 0 || col < 0 ? null : new(row, col); }
    internal bool IsCellSelected(DataGridCellAddress address) => ActiveCell is { } active && SelectionAnchor is { } anchor && address.Row >= Math.Min(active.Row, anchor.Row) && address.Row <= Math.Max(active.Row, anchor.Row) && address.Column >= Math.Min(active.Column, anchor.Column) && address.Column <= Math.Max(active.Column, anchor.Column);
    /// <summary>Feedback from clipboard reads or rejected pasted cells.</summary>
    public string? LastClipboardError => _lastClipboardError;
    private void WriteLastClipboardError(string? value) => SetAndRaise(LastClipboardErrorProperty, ref _lastClipboardError, value);
    /// <summary>Identifies the LastClipboardError property.</summary>
    public static readonly DirectProperty<DataGrid, string?> LastClipboardErrorProperty = AvaloniaProperty.RegisterDirect<DataGrid, string?>(nameof(LastClipboardError), grid => grid.LastClipboardError);
    private string? _lastClipboardError;
    private async void HandleCellKeyDown(object? sender, KeyEventArgs e)
    {
        try { await HandleCellKeyDownAsync(e); }
        catch (Exception error) { WriteLastClipboardError(error.Message); }
    }
    private async Task HandleCellKeyDownAsync(KeyEventArgs e)
    {
        if (e.Handled || IsInteractiveSource(e.Source) || EditContext is not null || ActiveCell is not { } active) return;
        var extend = e.KeyModifiers.HasFlag(KeyModifiers.Shift);
        var primary = (e.KeyModifiers & (KeyModifiers.Control | KeyModifiers.Meta)) != 0;
        if (primary && e.Key == Key.C)
        { e.Handled = true; if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard) await clipboard.SetTextAsync(CopySelectedCells()); }
        else if (primary && e.Key == Key.V)
        { e.Handled = true; if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard && await clipboard.TryGetTextAsync() is { } text && ActiveCell == active) WriteLastClipboardError(await PasteCellsAsync(text)); }
        else if (e.Key is Key.Left or Key.Right or Key.Up or Key.Down or Key.Home or Key.End)
        {
            var row = active.Row + (e.Key == Key.Up ? -1 : e.Key == Key.Down ? 1 : 0);
            var column = e.Key == Key.Home ? 0 : e.Key == Key.End ? DisplayColumns().Length - 1 : active.Column + (e.Key == Key.Left ? -1 : e.Key == Key.Right ? 1 : 0);
            SetActiveCell(Math.Clamp(row, 0, Math.Max(0, _view.Count - 1)), Math.Clamp(column, 0, Math.Max(0, DisplayColumns().Length - 1)), extend); e.Handled = true;
            if (!primary && ActiveCell is { } moved && moved.Row != active.Row) SelectWithKeyboard(moved.Row, extend);
        }
        else if (e.Key == Key.Tab)
        {
            var count = DisplayColumns().Length; if (count == 0) return;
            var index = active.Row * count + active.Column + (extend ? -1 : 1);
            if (index >= 0 && index < _view.Count * count) { SetActiveCell(index / count, index % count); e.Handled = true; }
        }
    }
    // The selection goes along with the arrow keys, as in a list. With Shift it grows from where it started.
    private void SelectWithKeyboard(int row, bool extend)
    {
        if (_rows is null || SelectionMode is not (DataGridSelectionMode.Single or DataGridSelectionMode.Multiple)) return;
        if (!extend || SelectionMode == DataGridSelectionMode.Single || SelectionAnchor is not { } anchor)
        {
            if (CanSelectRow?.Invoke(_view[row]) != false) _rows.SelectedItem = _view[row];
            return;
        }

        for (var index = 0; index < _view.Count; index++)
            SetRowSelected(_view[index], index >= Math.Min(row, anchor.Row) && index <= Math.Max(row, anchor.Row));
    }
    /// <summary>The selected cells as tab-separated text, ready for a spreadsheet.</summary>
    public string CopySelectedCells()
    {
        if (ActiveCell is not { } active || SelectionAnchor is not { } anchor) return "";
        var columns = Columns.Where(column => column.IsVisible).OrderBy(column => column.FrozenPosition == DataGridFrozenPosition.Left ? 0 : column.FrozenPosition == DataGridFrozenPosition.Right ? 2 : 1).ToArray(); var rows = new List<string>();
        for (var row = Math.Min(active.Row, anchor.Row); row <= Math.Max(active.Row, anchor.Row) && row < _view.Count; row++)
            rows.Add(string.Join("\t", Enumerable.Range(Math.Min(active.Column, anchor.Column), Math.Abs(active.Column - anchor.Column) + 1).Where(column => column < columns.Length).Select(column => columns[column].GetCellText(_view[row]).Replace("\t", " ").Replace("\r", " ").Replace("\n", " "))));
        return string.Join(Environment.NewLine, rows);
    }
    /// <summary>Writes tab-separated text into the cells from the active cell on. Returns why it was refused, which
    /// <see cref="LastClipboardError"/> then also reports, or null when every cell was written.</summary>
    public string? PasteCells(string text)
    {
        WriteLastClipboardError(SaveEditAsync is not null ? "Use PasteCellsAsync with an asynchronous persistence callback." : PreparePaste(text, true, out _));
        return LastClipboardError;
    }
    private string? PreparePaste(string text, bool persist, out List<(object Row, DataGridColumn Column, object? Value)> writes)
    {
        writes = [];
        if (!CanUserEdit || !IsEffectivelyEnabled || ActiveCell is not { } active) return "Choose a writable cell.";
        var columns = DisplayColumns();
        var lines = text.Replace("\r\n", "\n").TrimEnd('\n').Split('\n');
        try
        {
            for (var r = 0; r < lines.Length; r++)
            {
                if (active.Row + r >= _view.Count) return "Paste exceeds the loaded rows.";
                var cells = lines[r].Split('\t');
                for (var c = 0; c < cells.Length; c++)
                {
                    if (active.Column + c >= columns.Length) return "Paste exceeds the visible columns.";
                    var column = columns[active.Column + c]; var row = _view[active.Row + r];
                    if (column.IsReadOnly || column.ValueSetter is null) return "Paste contains a read-only cell.";
                    var value = column.PasteParser?.Invoke(cells[c]) ?? cells[c];
                    if (column.EditValidator?.Invoke(row, value) is { Length: > 0 } error) return error;
                    writes.Add((row, column, value));
                }
            }
            if (persist) { foreach (var write in writes) write.Column.ValueSetter!(write.Row, write.Value); Refresh(); }
            return null;
        }
        catch (Exception error) { Refresh(); return error.Message; }
    }
    /// <summary>Validates the entire block before saving cells. Saves are sequential and are not a server transaction.</summary>
    public async Task<string?> PasteCellsAsync(string text, CancellationToken cancellationToken = default)
    {
        WriteLastClipboardError(SaveEditAsync is { } save ? await SavePasteAsync(text, save, cancellationToken) : PasteCells(text));
        return LastClipboardError;
    }

    private async Task<string?> SavePasteAsync(string text, Func<DataGridEditContext, CancellationToken, Task<string?>> save, CancellationToken cancellationToken)
    {
        if (IsSaving) return "A save is already in progress.";
        var error = PreparePaste(text, false, out var writes); if (error is not null) return error;
        _saveCancellation?.Dispose(); _saveCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var token = _saveCancellation.Token; var version = _loadVersion; WriteIsSaving(true);
        try
        {
            foreach (var write in writes)
            {
                token.ThrowIfCancellationRequested();
                if (version != _loadVersion) return "The loaded page changed during paste.";
                var context = new DataGridEditContext(this, write.Row, write.Column, write.Column.GetCellValue(write.Row)) { Value = write.Value };
                error = await save(context, token);
                if (error is not null) return error;
                CellEditCommitted?.Invoke(this, new(context));
            }
            InvalidateRemoteCache(); Refresh(); return null;
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { return "Paste was canceled."; }
        catch (Exception exception) { return exception.Message; }
        finally { WriteIsSaving(false); InvalidateRemoteCache(); Refresh(); NotifyFeatureState(); }
    }

}


