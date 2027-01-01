using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Millwork.Controls;
using Mislaid.Data;

namespace Mislaid.ViewModels;

public partial class StoresViewModel : PageViewModel
{
    private const int Everything = 48;
    [ObservableProperty] private bool _asTiles = true;
    [ObservableProperty] private bool _asFeed;
    [ObservableProperty] private int _shelfPage;
    [ObservableProperty] private int _shelfSize = 6;
    [ObservableProperty] private LostItem? _held;
    [ObservableProperty] private EditSession<LostItem>? _session;
    [ObservableProperty] private bool _printerJams;
    [ObservableProperty] private object? _destination;

    public DataCollectionModel Cards { get; }
    public ObservableCollection<LostItem> ShelfRow { get; } = [];
    public int ShelfTotal => Everything;
    public ObservableCollection<object> Waiting { get; } = [.. Office.Items.Where(i => i.Fate == Fate.Claimed).Take(9)];
    public ObservableCollection<object> Van { get; } = [.. Office.Items.Where(i => i.Fate == Fate.Claimed).Skip(9).Take(3)];
    public HierarchyModel Destinations { get; } = new();

    public StoresViewModel() : base("stores", "Stores", "Stores", "folder")
    {
        Cards = new DataCollectionModel { PageSize = 8, ItemKeySelector = item => ((LostItem)item).Tag, SearchTextSelector = item => ((LostItem)item).What, DataSource = LoadCardsAsync };
        foreach (var (line, towns) in new[] { ("North line", new[] { "Aldermoor", "Birk", "Cold Ferry" }), ("Coast line", ["Dunmouth", "East Quay"]), ("Night train", ["Everywhere, slowly"]) })
        {
            var node = new HierarchyNode(line, line) { IsSelectable = false }; foreach (var town in towns) node.Children.Add(new HierarchyNode(town, town)); Destinations.Roots.Add(node);
        }
        FillShelf();
    }

    private async Task<DataGridPage> LoadCardsAsync(DataGridQuery query, CancellationToken token)
    {
        await Task.Delay(200, token);
        var found = Office.Items.Where(i => i.Kind is "Music" or "Beyond us" && i.What.Contains(query.Search ?? "", StringComparison.OrdinalIgnoreCase)).ToArray();
        var page = found.Skip(query.PageIndex * query.PageSize).Take(query.PageSize).ToArray();
        return new DataGridPage(page, null, found.Length > (query.PageIndex + 1) * query.PageSize);
    }

    partial void OnShelfPageChanged(int value) => FillShelf();
    partial void OnShelfSizeChanged(int value) => FillShelf();
    private void FillShelf() { ShelfRow.Clear(); foreach (var item in Office.Items.Skip(30 + ShelfPage * ShelfSize).Take(Math.Min(ShelfSize, Everything - ShelfPage * ShelfSize))) ShelfRow.Add(item); }

    [RelayCommand]
    private void Hold(LostItem item)
    {
        Session?.Dispose(); Held = item;
        Session = new EditSession<LostItem>(item, draft => draft.Copy())
        {
            ValidateAsync = (draft, _) => Task.FromResult<string?>(string.IsNullOrWhiteSpace(draft.What) ? "Say what it is." : draft.Shelf.Length != 2 ? "A shelf is a letter and a number, such as B4." : null),
            SaveDraftAsync = async (draft, token) => { await Task.Delay(250, token); if (PrinterJams) return "The label printer has jammed."; item.Take(draft); return null; },
        };
        Session.Accepted += (_, _) => DayBook.Write("Record editor", $"Saved {item.Tag} as {item.What}");
        Session.Canceled += (_, _) => DayBook.Write("Record editor", "Put back as it was");
    }
}
