using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mislaid.Data;

namespace Mislaid.ViewModels;

public abstract class PageViewModel(string key, string title, string shortTitle, string picto) : ObservableObject
{
    public string Key { get; } = key;
    public string Title { get; } = title;
    public string Short { get; } = shortTitle;
    public string Picto { get; } = picto;
    public string? Badge { get; init; }
}

public sealed record PhonePage(string Name, string Picto, string? Badge);

public partial class ShellViewModel : ObservableObject
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(PhonePage))] private int _page;
    [ObservableProperty] private bool _isMoreOpen;
    [ObservableProperty] private bool _isBookOpen;
    [ObservableProperty] private bool _isNight;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Direction))] private bool _isMirrored;
    [ObservableProperty] private bool _isTouch;
    [ObservableProperty] private bool _isCalm;
    [ObservableProperty] private string? _findText = "Find  Ctrl K";

    public event Action? FindRequested;
    public FlowDirection Direction => IsMirrored ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
    public CounterViewModel Counter { get; } = new() { Badge = "14" };
    public IReadOnlyList<PageViewModel> Pages { get; }

    public ShellViewModel() => Pages = [Counter, new ShelvesViewModel(), new StoresViewModel(), new ClaimViewModel(), new BenchViewModel(), new LedgerViewModel(), new OfficeViewModel()];

    /// <summary>A phone has room for four pages and a button for the rest.</summary>
    public IReadOnlyList<PhonePage> PhonePages => [.. Pages.Take(4).Select(p => new PhonePage(p.Short, p.Picto, p.Badge)), new("More", "ellipsis-vertical", null)];
    public int PhonePage { get => Math.Min(Page, 4); set { if (value is >= 0 and < 4) Page = value; } }
    /// <summary>More is not a page. Pressing it opens the sheet with the others.</summary>
    public Func<int, bool> CanSelectPhonePage => index => { if (index == 4) IsMoreOpen = true; return index != 4; };

    [RelayCommand] private void SwitchLights() => IsNight = !IsNight;
    public void Open(string key) { for (var i = 0; i < Pages.Count; i++) if (Pages[i].Key == key) Page = i; }
    public void Show(LostItem item) { Open("counter"); Counter.Code = item.Tag; }

    [RelayCommand] private void OpenPage(string key) => Open(key);
    [RelayCommand] private void Find() => FindRequested?.Invoke();
    [RelayCommand] private void ToggleBook() => IsBookOpen = !IsBookOpen;
}
