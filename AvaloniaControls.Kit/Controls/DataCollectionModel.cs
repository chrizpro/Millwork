using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Shared local/remote queries and incremental loading for cards, lists and grids. UI-thread use.</summary>
public sealed class DataCollectionModel : IDisposable
{
    /// <summary>Raised when the items, the selection or the loading state change.</summary>
    public event EventHandler? Changed;
    /// <summary>The columns to sort by, in order of priority. Changing them loads the first page again.</summary>
    public ObservableCollection<DataGridQuerySort> Sorts { get; } = [];
    /// <summary>The filters in use. Changing them loads the first page again.</summary>
    public ObservableCollection<DataGridQueryFilter> Filters { get; } = [];
    /// <summary>The keys of the selected items, including items on pages that are not loaded.</summary>
    public ObservableCollection<object> SelectedKeys { get; } = [];
    /// <summary>What identifies an item. Used to remember the selection and to drop duplicates between pages. Set before the first load, or call <see cref="ReloadAsync"/> afterward.</summary>
    public Func<object, object> ItemKeySelector { get; set; } = item => item;
    /// <summary>The text a search looks in, for local items. Set before the first load, or call <see cref="ReloadAsync"/> afterward.</summary>
    public Func<object, string> SearchTextSelector { get; set; } = item => item.ToString() ?? "";
    /// <summary>Reads an item's value for a column key, for sorting and filtering local items. Set before the first load, or call <see cref="ReloadAsync"/> afterward.</summary>
    public Func<object, string, object?> ValueSelector { get; set; } = (item, _) => item;
    /// <summary>Uses the same query/page contracts as DataGrid. The loader owns remote query semantics.</summary>
    public Func<DataGridQuery, CancellationToken, Task<DataGridPage>>? DataSource { get; set; }
    /// <summary>Items held in memory. Used when there is no <see cref="DataSource"/>.</summary>
    public IEnumerable? ItemsSource
    {
        get => _source;
        set { if (_source is INotifyCollectionChanged old) old.CollectionChanged -= SourceChanged; _source = value; if (_source is INotifyCollectionChanged current) current.CollectionChanged += SourceChanged; _ = ReloadAsync(); }
    }
    /// <summary>What to search for. Changing it loads the first page again.</summary>
    public string? SearchText { get => _search; set { if (_search == value) return; _search = value; _pageIndex = 0; _ = ReloadAsync(); } }
    /// <summary>The page to show, starting at 0.</summary>
    public int PageIndex { get => _pageIndex; set { value = Math.Max(0, value); if (_pageIndex == value) return; _pageIndex = value; _ = ReloadAsync(); } }
    /// <summary>How many items a page holds. Changing it goes back to the first page.</summary>
    public int PageSize { get => _pageSize; set { value = Math.Max(1, value); if (_pageSize == value) return; _pageSize = value; _pageIndex = 0; _ = ReloadAsync(); } }
    /// <summary>The items loaded so far.</summary>
    public IReadOnlyList<object> Items { get; private set; } = [];
    /// <summary>How many items match, or null when the source does not know.</summary>
    public int? TotalCount { get; private set; }
    /// <summary>Whether there are more items after the last one loaded.</summary>
    public bool HasNextPage { get; private set; }
    /// <summary>Whether there are pages before the first one loaded.</summary>
    public bool HasPreviousPage => _firstPage > 0;
    /// <summary>Whether a page is being loaded.</summary>
    public bool IsLoading { get; private set; }
    /// <summary>Whether everything has been loaded and nothing is left to ask for.</summary>
    public bool IsExhausted => _hasLoaded && !IsLoading && LoadError is null && !HasNextPage;
    /// <summary>What went wrong with the last load, or null.</summary>
    public string? LoadError { get; private set; }
    private IEnumerable? _source;
    private string? _search;
    private int _pageIndex, _pageSize = 10, _firstPage, _lastPage;
    private long _version;
    private CancellationTokenSource? _cancellation;
    private bool _disposed, _hasLoaded;
    private int _retryPage;
    private int _retryDirection;
    /// <summary>Creates a <see cref="DataCollectionModel"/>.</summary>
    public DataCollectionModel()
    {
        Sorts.CollectionChanged += QueryChanged; Filters.CollectionChanged += QueryChanged;
        SelectedKeys.CollectionChanged += (_, _) => Changed?.Invoke(this, EventArgs.Empty);
    }
    private void SourceChanged(object? sender, NotifyCollectionChangedEventArgs e) => _ = ReloadAsync();
    private void QueryChanged(object? sender, NotifyCollectionChangedEventArgs e) { _pageIndex = 0; _ = ReloadAsync(); }
    /// <summary>Loads the current page again.</summary>
    public Task ReloadAsync() => LoadAsync(PageIndex, 0);
    /// <summary>Loads the next page and adds it to the end.</summary>
    public Task LoadNextAsync() => IsLoading || !HasNextPage ? Task.CompletedTask : LoadAsync(_lastPage + 1, 1);
    /// <summary>Loads the previous page and adds it to the start.</summary>
    public Task LoadPreviousAsync() => IsLoading || !HasPreviousPage ? Task.CompletedTask : LoadAsync(_firstPage - 1, -1);
    /// <summary>Tries the last load again after it failed.</summary>
    public Task RetryAsync() => LoadAsync(_retryPage, _retryDirection);
    /// <summary>Stops the load that is running.</summary>
    public void CancelLoad()
    { _cancellation?.Cancel(); ++_version; if (IsLoading) LoadError = "Loading canceled. Retry to resume."; IsLoading = false; Changed?.Invoke(this, EventArgs.Empty); }
    private async Task LoadAsync(int page, int direction)
    {
        if (_disposed) return;
        _cancellation?.Cancel(); _cancellation?.Dispose(); var cancellation = _cancellation = new(); var token = cancellation.Token; var version = ++_version;
        _retryPage = page; _retryDirection = direction; IsLoading = true; LoadError = null; Changed?.Invoke(this, EventArgs.Empty);
        try
        {
            var query = new DataGridQuery(page, PageSize, SearchText, Sorts.ToArray(), Filters.ToArray());
            foreach (var filter in query.Filters) if (filter.Criteria?.Validate() is { } error) throw new ArgumentException(error);
            var result = DataSource is { } loader ? await loader(query, token) : LocalPage(query);
            if (token.IsCancellationRequested || version != _version || _disposed) return;
            if (result.TotalCount < 0) throw new ArgumentException("TotalCount must be nonnegative or null.");
            _hasLoaded = true; TotalCount = result.TotalCount;
            var merged = direction > 0 ? Items.Concat(result.Items) : direction < 0 ? result.Items.Concat(Items) : result.Items;
            Items = merged.DistinctBy(ItemKeySelector).ToArray();
            if (direction == 0) _firstPage = _lastPage = page; else if (direction > 0) _lastPage = page; else _firstPage = page;
            if (direction >= 0) HasNextPage = result.Items.Count > 0 && (result.TotalCount is { } count ? (page + 1L) * PageSize < count : result.HasNextPage);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception error) { if (version == _version && !_disposed) LoadError = error.Message; }
        finally { if (version == _version && !_disposed) { IsLoading = false; Changed?.Invoke(this, EventArgs.Empty); } }
    }
    private DataGridPage LocalPage(DataGridQuery query)
    {
        IEnumerable<object> rows = ItemsSource?.OfType<object>() ?? [];
        if (!string.IsNullOrWhiteSpace(query.Search)) rows = rows.Where(item => SearchTextSelector(item).Contains(query.Search, StringComparison.CurrentCultureIgnoreCase));
        foreach (var filter in query.Filters)
            rows = rows.Where(item => (filter.Criteria?.Matches(ValueSelector(item, filter.ColumnKey)) ?? true) && (string.IsNullOrWhiteSpace(filter.Text) || Convert.ToString(ValueSelector(item, filter.ColumnKey), System.Globalization.CultureInfo.CurrentCulture)?.Contains(filter.Text, StringComparison.CurrentCultureIgnoreCase) == true));
        IOrderedEnumerable<object>? sorted = null;
        foreach (var sort in query.Sorts)
        {
            var comparer = Comparer<object?>.Create((a, b) => DataGridColumn.DefaultComparer.Compare(a, b));
            sorted = sorted is null ? sort.Direction == DataGridSortDirection.Ascending ? rows.OrderBy(item => ValueSelector(item, sort.ColumnKey), comparer) : rows.OrderByDescending(item => ValueSelector(item, sort.ColumnKey), comparer)
                : sort.Direction == DataGridSortDirection.Ascending ? sorted.ThenBy(item => ValueSelector(item, sort.ColumnKey), comparer) : sorted.ThenByDescending(item => ValueSelector(item, sort.ColumnKey), comparer);
        }
        var all = (sorted ?? rows).ToArray();
        return new(all.Skip(checked(query.PageIndex * query.PageSize)).Take(query.PageSize).ToArray(), all.Length);
    }
    /// <summary>Stops loading and lets go of the source.</summary>
    public void Dispose()
    { if (_disposed) return; _disposed = true; CancelLoad(); _cancellation?.Dispose(); if (_source is INotifyCollectionChanged collection) collection.CollectionChanged -= SourceChanged; }
}
