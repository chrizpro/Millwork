using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Millwork.Controls;
using Mislaid.Data;

namespace Mislaid.ViewModels;

/// <summary>The register, which lives on a server across the station. Every page of it takes a moment to arrive.</summary>
public partial class ShelvesViewModel() : PageViewModel("shelves", "Shelves", "Shelves", "boxes")
{
    [ObservableProperty] private string? _search;
    [ObservableProperty] private bool _isLineCut;
    [ObservableProperty] private string? _saved;
    public int Requests { get; private set; }

    public async Task<DataGridPage> LoadAsync(DataGridQuery query, CancellationToken token)
    {
        Requests++;
        await Task.Delay(180, token);
        if (IsLineCut) throw new InvalidOperationException("The line to the register is down.");
        IEnumerable<LostItem> rows = Office.Items;
        foreach (var word in (query.Search ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries))
            rows = rows.Where(item => $"{item.Tag} {item.What} {item.Kind} {item.FoundAt} {item.Shelf} {item.FateText}".Contains(word, StringComparison.OrdinalIgnoreCase));
        foreach (var filter in query.Filters)
        {
            if (filter.Text is { Length: > 0 } text) rows = rows.Where(item => $"{Read(item, filter.ColumnKey)}".Contains(text, StringComparison.OrdinalIgnoreCase));
            if (filter.Criteria is { } rules) rows = rows.Where(item => rules.Matches(Read(item, filter.ColumnKey)));
        }
        IOrderedEnumerable<LostItem>? sorted = null;
        foreach (var sort in query.Sorts)
        {
            var key = sort.ColumnKey; var down = sort.Direction == DataGridSortDirection.Descending;
            sorted = sorted is null ? down ? rows.OrderByDescending(i => Read(i, key)) : rows.OrderBy(i => Read(i, key)) : down ? sorted.ThenByDescending(i => Read(i, key)) : sorted.ThenBy(i => Read(i, key));
        }
        var all = (sorted ?? rows).ToArray();
        return new DataGridPage(all.Skip(query.PageIndex * query.PageSize).Take(query.PageSize).ToArray(), all.Length);
    }

    private static object? Read(LostItem item, string key) => key switch
    {
        "tag" => item.Tag, "what" => item.What, "kind" => item.Kind, "found" => item.Found, "where" => item.FoundAt, "shelf" => item.Shelf, "worth" => item.Worth, "left" => item.DaysLeft, "fate" => item.FateText, _ => null,
    };

    public async Task<string?> SaveAsync(DataGridEditContext edit, CancellationToken token)
    {
        await Task.Delay(260, token);
        if (IsLineCut) return "Not saved: the line is down.";
        edit.Column.ValueSetter?.Invoke(edit.Item, edit.Value);
        DayBook.Write("Cell saved", $"{((LostItem)edit.Item).Tag}: {edit.Value}");
        return null;
    }

    [RelayCommand] private void ClearSearch() => Search = null;
}
