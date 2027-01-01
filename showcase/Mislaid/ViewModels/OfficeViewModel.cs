using System.Collections.ObjectModel;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Millwork.Controls;
using Mislaid.Data;

namespace Mislaid.ViewModels;

/// <summary>A page of the handbook. The ones with a signature line do not let you go before you have ticked it.</summary>
public partial class Chapter(string title, string text, params Chapter[] next) : ObservableObject
{
    public string Title { get; } = title;
    public string Text { get; } = text;
    public IReadOnlyList<Chapter> Next { get; } = next;
    public bool MustSign { get; init; }
    [ObservableProperty] private bool _isSigned;
}

public sealed record Clerk(string Name, string Initials, string Job, AvatarStatus Status, string Phone);

public partial class OfficeViewModel : PageViewModel
{
    [ObservableProperty] private DateTimeOffset? _month = Office.Today;
    [ObservableProperty] private bool _showsOutside = true;
    [ObservableProperty] private bool _showsWeeks;
    [ObservableProperty] private bool _isRoomy;
    [ObservableProperty] private int _dialogSizeAt = 1;
    [ObservableProperty] private int _dialogPlaceAt;
    [ObservableProperty] private bool _isStrict;
    [ObservableProperty] private int _detentAt;
    [ObservableProperty] private bool _isLoading = true;
    [ObservableProperty] private bool _isAuctioned;
    [ObservableProperty] private string? _notice = "## Lost property moves\n\nFrom Monday the counter is **beside platform 4**. The tuba stays where it is.";

    public OfficeViewModel() : base("office", "Back office", "Office", "bell")
    {
        foreach (var day in new[] { 4, 11, 25 }) FullDays.Add(Day(day));
        Shifts.Add(Day(19)); Shifts.Add(Day(20));
        Markers.Add(new CalendarMarker(Day(18), Brush.Parse("#C2134F"), "Auction")); Markers.Add(new CalendarMarker(Day(24), null, "Van")); Markers.Add(new CalendarMarker(Day(24), Brush.Parse("#C2134F"), "Stocktaking"));
    }

    private static DateTimeOffset Day(int day) => Office.Today.AddDays(day - Office.Today.Day);
    public DateTimeOffset First => Day(2);
    public DateTimeOffset Last => Day(1).AddMonths(2);
    public ObservableCollection<DateTimeOffset> FullDays { get; } = [];
    public ObservableCollection<DateTimeOffset> Shifts { get; } = [];
    public ObservableCollection<CalendarMarker> Markers { get; } = [];
    public Func<DateTimeOffset, bool> OpenDays { get; } = day => day.DayOfWeek != DayOfWeek.Sunday;

    public Chapter Handbook { get; } = new("Handbook", "What to do when somebody brings you a tuba, and other questions.",
        new Chapter("Things that move", "Goldfish, clocks and briefcases that hum. Keep them apart.",
            new Chapter("Goldfish", "Feed once a day. Do not name it. The owner has named it.") { MustSign = true },
            new Chapter("Briefcases that hum", "Put it down. Walk, do not run. Call the number on the wall.") { MustSign = true }),
        new Chapter("People who cry", "Tissues are under the counter. Ask what it looked like, not what it was worth."),
        new Chapter("The night train", "It arrives at 05:12 with more umbrellas than passengers."));

    public IReadOnlyList<Clerk> Clerks { get; } =
    [
        new("Ines Aalto", "IA", "Counter", AvatarStatus.Success, "12"), new("Tomas Brandt", "TB", "Basement, east side, umbrellas and anything else with a handle", AvatarStatus.Danger, "14"),
        new("Priya Nair", "PN", "Claims", AvatarStatus.Warning, "15"), new("Oke Adeyemi", "OA", "Van", AvatarStatus.None, "19"), new("Lena Voss", "LV", "Night shift", AvatarStatus.None, "22"),
    ];

    public ObservableCollection<string> Posters { get; } = ["Is this your tuba?", "Eleven keys. One door. Which?", "The duck would like to go home"];
    [RelayCommand] private void Load() => IsLoading = !IsLoading;
}
