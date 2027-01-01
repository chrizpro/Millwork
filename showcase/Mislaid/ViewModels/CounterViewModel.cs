using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mislaid.Data;
using Millwork.Controls;

namespace Mislaid.ViewModels;

public sealed record Happening(string Time, string What, string By, TimelineVariant Kind);
public sealed record Reunion(string Picto, string What, string Words, string Who);
public sealed record RowGroup(string Hour, ObservableCollection<Arrival> Rows);

public partial class Arrival(LostItem item, CounterViewModel owner) : ObservableObject
{
    public LostItem Item { get; } = item;
    [ObservableProperty] private SwipeRevealSide _side;
    [RelayCommand] private void Shelve() => owner.Shelve(this);
    [RelayCommand] private void Auction() => owner.Auction(this);
    partial void OnSideChanged(SwipeRevealSide value) { if (value != SwipeRevealSide.None) owner.OnlyOneOpen(this); }
}

public partial class CounterViewModel() : PageViewModel("counter", "Counter", "Counter", "tag")
{
    [ObservableProperty] private string? _code = "";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasFound))] private LostItem? _found;
    [ObservableProperty] private bool _isUnknown;
    [ObservableProperty] private bool _isLooking;
    [ObservableProperty] private bool _isRefreshing;
    [ObservableProperty] private bool _isLoadingMore;
    [ObservableProperty] private bool _isFeeOpen = true;
    [ObservableProperty] private bool _isShelvedOpen;
    [ObservableProperty] private string _shelvedText = "";
    [ObservableProperty] private Arrival? _shelved;
    [ObservableProperty] private int _step;
    [ObservableProperty] private bool _isHandInOpen;
    [ObservableProperty] private string _handInWhat = "";
    [ObservableProperty] private double? _printing;
    [ObservableProperty] private bool _isPrinting;
    private int _shown;

    public bool HasFound => Found is not null;
    public ObservableCollection<RowGroup> Today { get; } = [];
    public IReadOnlyList<string> Examples { get; } = [Office.Items[1].Tag, Office.Items[4].Tag, Office.Items[12].Tag, "Z0000"];
    public ObservableCollection<Happening> History { get; } = [];
    public IReadOnlyList<Reunion> Reunions { get; } =
    [
        new("music", "The tuba went home", "It had been to Vienna without him. He did not ask how.", "Platform 9, 41 days"),
        new("shirt", "The other glove", "She brought the right one, to prove it. We had never seen a pair before.", "Night train, 3 days"),
        new("fish", "The goldfish", "Fed by three clerks who each thought nobody else was doing it.", "Waiting room, 1 day"),
        new("key-round", "Eleven keys", "None of them fitted. He thanked us and took them anyway.", "Escalator B, 60 days"),
    ];
    public IReadOnlyList<string> Steps { get; } =
        ["Type the number on your tag, or tell us what you lost.", "Prove it is yours. A photo works, and so does knowing what is in the pocket.", "Pay the storage fee: one coin a week, never more than twelve.", "Take it home. Hold on to it this time."];
    public string StepText => Steps[Step];
    partial void OnStepChanged(int value) => OnPropertyChanged(nameof(StepText));

    public void Start() { if (Today.Count == 0) Add(8); }

    partial void OnCodeChanged(string? value)
    {
        if (value?.Length is not 5) { IsUnknown = false; if (string.IsNullOrEmpty(value)) Found = null; return; }
        _ = LookAsync(value);
    }

    private async Task LookAsync(string tag)
    {
        IsLooking = true; await Task.Delay(350); IsLooking = false;
        if (Code != tag) return;
        Found = Office.Find(tag); IsUnknown = Found is null; History.Clear();
        if (Found is not { } item) { DayBook.Write("Tag number", $"{tag} is not one of ours"); return; }
        DayBook.Write("Tag number", $"{item.Tag} is {item.What}");
        History.Add(new(item.Found.ToString("HH:mm"), $"Found at {item.FoundAt}", item.Finder, TimelineVariant.Primary));
        History.Add(new(item.Found.AddMinutes(40).ToString("HH:mm"), $"Put on shelf {item.Shelf}", "Counter", TimelineVariant.Neutral));
        History.Add(new("Now", item.FateText, item.DaysLeft > 0 ? $"{item.DaysLeft} days left" : "Time is up", item.DaysLeft > 14 ? TimelineVariant.Success : TimelineVariant.Warning));
    }

    [RelayCommand] private void Try(string tag) => Code = tag;
    [RelayCommand] private void Clear() => Code = "";
    [RelayCommand]
    private void GiveBack()
    {
        if (Found is null) return;
        Found.Fate = Fate.Returned; Shell.Current?.ToastHost.Show($"{Found.What} went home", AlertSeverity.Success); Code = "";
    }

    [RelayCommand]
    private async Task Refresh() { await Task.Delay(700); DayBook.Write("Pull to refresh", "Nothing new since you looked"); IsRefreshing = false; }

    [RelayCommand]
    private async Task LoadMore() { if (_shown >= 60) return; IsLoadingMore = true; await Task.Delay(500); Add(8); IsLoadingMore = false; }

    private void Add(int count)
    {
        foreach (var item in Office.Items.Skip(_shown).Take(count))
        {
            var hour = item.Found.Date == Office.Today.Date ? $"Today, from {item.Found:HH}:00" : item.Found.ToString("dddd d MMMM");
            if (Today.LastOrDefault() is not { } group || group.Hour != hour) Today.Add(group = new(hour, []));
            group.Rows.Add(new(item, this));
        }
        _shown += count;
    }

    public void OnlyOneOpen(Arrival open) { foreach (var row in Today.SelectMany(g => g.Rows)) if (row != open) row.Side = SwipeRevealSide.None; }

    public void Shelve(Arrival row)
    {
        Remove(row); Shelved = row; ShelvedText = $"{row.Item.What} is on shelf {row.Item.Shelf}"; IsShelvedOpen = true;
    }
    public void Auction(Arrival row) { Remove(row); row.Item.Fate = Fate.Auction; DayBook.Write("Swipe row", $"{row.Item.What} goes to auction"); }
    private void Remove(Arrival row) { foreach (var group in Today.ToArray()) if (group.Rows.Remove(row) && group.Rows.Count == 0) Today.Remove(group); }

    [RelayCommand]
    private void PutBack(Arrival? row)
    {
        if (row is null) return;
        row.Side = SwipeRevealSide.None;
        if (Today.Count == 0) Today.Add(new("Today", [])); Today[0].Rows.Insert(0, row);
        DayBook.Write("Snackbar", $"{row.Item.What} is back on the counter");
    }

    [RelayCommand]
    private async Task HandIn()
    {
        IsPrinting = true;
        for (var i = 0; i <= 100; i += 10) { Printing = i; await Task.Delay(40); }
        var item = new LostItem { Tag = $"N{Office.Items.Count + 1000}", Kind = "Beyond us", Picto = "package-open", What = HandInWhat, FoundAt = "Counter", Found = Office.Today.AddHours(19), Grams = 300, Shelf = "H1" };
        Office.Items.Insert(0, item);
        if (Today.Count == 0) Today.Add(new("Today", [])); Today[0].Rows.Insert(0, new(item, this));
        IsPrinting = false; Printing = null; IsHandInOpen = false; HandInWhat = "";
        Shell.Current?.ToastHost.Show($"Tag {item.Tag} printed", AlertSeverity.Success);
    }
}
