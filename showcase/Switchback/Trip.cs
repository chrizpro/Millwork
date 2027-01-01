using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Switchback;

/// <summary>A place worth a pause, somewhere along a trail.</summary>
public sealed record Stop(double At, string Name, string Note, string Icon, Trail? Trail = null)
{
    public string Where => Trail is null ? "" : $"{Trail.Km * At:0.0} km";
    public string Up => Trail is null ? "" : $"{Trail.Profile[(int)Math.Round(At * 120)]:#,0} m";
}

public sealed partial class Trail : ObservableObject
{
    public Trail(string name, string place, string photo, double km, double hours, int blazes, string line, string water, string shade, string dogs, Terrain terrain, params Stop[] stops)
    {
        Name = name; Place = place; Photo = photo + ".jpg"; Km = km; Hours = hours; Blazes = blazes; Line = line; Water = water; Shade = shade; Dogs = dogs; Terrain = terrain; Stops = [.. stops.Select(s => s with { Trail = this })];
    }
    public string Name { get; }
    public string Place { get; }
    public string Photo { get; }
    public double Km { get; }
    public double Hours { get; }
    public int Blazes { get; }
    public string Line { get; }
    public string Water { get; }
    public string Shade { get; }
    public string Dogs { get; }
    public Terrain Terrain { get; }
    public IReadOnlyList<Stop> Stops { get; }
    public IReadOnlyList<double> Profile => Terrain.Profile;
    public string KmText => $"{Km:0.0} km";
    public string HoursText => $"{(int)Hours} h {(Hours % 1 * 60):00}";
    public string ClimbText => $"{Math.Round(Terrain.Climb / 10) * 10:#,0} m";
    public string Grade => Blazes switch { 1 => "Easy", 2 => "Steady", _ => "Hard" };
    public string Summary => $"{KmText}, {HoursText}";
    public double Lowest => Math.Floor(Profile.Min() / 100) * 100;
    public double Highest => Math.Ceiling(Profile.Max() / 100) * 100;
    [ObservableProperty] private bool _isKept;
}

public sealed partial class Thing(string name, int grams, bool isIn = false) : ObservableObject
{
    public string Name { get; } = name;
    public int Grams { get; } = grams;
    public string Weight => Grams >= 1000 ? $"{Grams / 1000d:0.0} kg" : $"{Grams} g";
    [ObservableProperty] private bool _isIn = isIn;
}
public sealed record Pocket(string Name, IReadOnlyList<Thing> Things);
public sealed record Hour(string Time, string Icon, string Warmth);
public sealed record Walked(string Name, string When, string Photo, string Line, double Stars);

public sealed partial class Trip : ObservableObject
{
    private static Point P(double x, double y) => new(x, y);
    public IReadOnlyList<Trail> Trails { get; } =
    [
        new("Marmot Meadows", "Below the glacier", "rainier-meadow", 8.4, 3.25, 2, "Up through the flowers to where the ice begins. In July the marmots whistle at everyone who passes, and they are not being friendly.", "Two streams", "None above the trees", "On a lead",
            new Terrain(4, 1480, 2390, [P(.2, 1.12), P(.32, 1.0), P(.22, .9), P(.38, .82), P(.28, .7), P(.46, .64), P(.4, .5), P(.58, .45), P(.72, .56), P(.7, .74), P(.56, .86), P(.44, 1.0), P(.3, 1.14)], new(.55, .16, 1.5, .34), new(.95, .5, .5, .2), new(.05, .6, .4, .2)),
            new(0, "Trailhead", "Water tap and the last toilet", "signpost"), new(.26, "Fern stream", "Fill your bottle here", "droplets"), new(.52, "Ice viewpoint", "Glacier on the left, lunch on the right", "mountain-snow"), new(.74, "Whistle rocks", "Marmots. Hold on to your sandwich", "eye"), new(1, "Back at the car", "", "flag")),
        new("The Long Way Down", "Canyon rim", "grand-canyon", 14.2, 6.5, 3, "Going down is optional. Coming back up is not. Start before the sun does and turn round when half your water is gone.", "None. Carry four liters", "Until nine", "No",
            new Terrain(9, 780, 2130, [P(.5, .1), P(.42, .22), P(.56, .3), P(.4, .39), P(.55, .48), P(.42, .58), P(.52, .7), P(.62, .84), P(.52, 1.0), P(.64, 1.16)], new(.3, -.1, 1.4, .3), new(.75, -.1, 1.4, .3), new(-.1, .5, .8, .24), new(1.1, .4, .9, .24)),
            new(0, "Rim", "Read the sign. Then read it again", "signpost"), new(.34, "First shade", "Last place to change your mind", "trees"), new(.68, "Red terrace", "Turn round here in summer", "triangle-alert"), new(1, "River", "Do not swim in it", "waves")),
        new("Bell Lakes", "Twin summits", "maroon-bells", 5.8, 2.0, 1, "The one on the postcard. Go early, sit on the far side, and you will have the reflection to yourself.", "The lake", "Aspens half the way", "Yes",
            new Terrain(15, 2910, 3180, [P(.7, 1.16), P(.6, 1.04), P(.66, .92), P(.54, .82), P(.42, .72), P(.32, .8), P(.3, .94), P(.42, 1.02), P(.56, 1.08), P(.68, 1.18)], new(.34, .2, 1.4, .24), new(.66, .24, 1.35, .22), new(.98, .7, .5, .25)),
            new(0, "Car park", "Full by seven", "signpost"), new(.42, "Far shore", "The postcard", "camera"), new(.7, "Beaver dam", "Dusk is best", "eye"), new(1, "Car park", "", "flag")),
        new("Mist Stairs", "Six hundred steps", "yosemite-mist", 9.7, 4.5, 3, "Beside a waterfall, in it for a while, and then above it. Bring a second pair of socks and wear the first.", "All over you", "Most of it", "No",
            new Terrain(22, 1230, 1890, [P(.12, 1.1), P(.24, 1.02), P(.36, 1.04), P(.46, .92), P(.42, .8), P(.56, .74), P(.5, .62), P(.64, .56), P(.6, .42), P(.76, .36)], new(.8, .2, 1.3, .36), new(.2, .3, .9, .24), new(.95, 1.0, .6, .2)),
            new(0, "Bridge", "The easy bit", "signpost"), new(.4, "First spray", "Jacket on", "droplets"), new(.66, "Top of the stairs", "Hold the rail", "footprints"), new(1, "Emerald pool", "Look, do not slide", "waves")),
        new("River Gallery", "Red walls", "zion-river", 6.1, 2.25, 1, "Flat, by the water, under walls as tall as a cathedral on a cathedral. Cottonwoods turn in the last week of October.", "River, treat it", "Until noon", "On a lead",
            new Terrain(31, 1280, 1520, [P(.3, 1.18), P(.38, 1.04), P(.32, .9), P(.42, .78), P(.5, .66), P(.44, .52), P(.52, .4), P(.62, .28)], new(-.05, .5, 1.3, .3), new(1.0, .8, 1.3, .3), new(.95, .1, .8, .2)),
            new(0, "Shuttle stop", "Every ten minutes", "signpost"), new(.45, "Weeping wall", "It has been raining in there since before anyone", "droplets"), new(1, "Where the path ends", "Wade on, if the board says you may", "waves")),
        new("Horseshoe at Dusk", "Desert bend", "horseshoe", 2.4, .75, 1, "Short, sandy and worth being late for dinner. There is a rail for part of the edge and good sense for the rest.", "None", "None", "On a lead",
            new Terrain(38, 1180, 1330, [P(.2, 1.04), P(.32, .94), P(.4, .82), P(.54, .76), P(.62, .64), P(.74, .56)], new(.45, .85, .9, .22), new(.9, .2, .8, .3), new(.1, .2, .6, .3)),
            new(0, "Car park", "", "signpost"), new(.4, "Hut", "Shade for six", "tent"), new(1, "The edge", "Ten steps back is just as good", "sunset")),
    ];
    public Terrain Pattern { get; } = new(77, 0, 900, [P(.1, .1), P(.9, 1.1)], new(.3, .4, 1.2, .3), new(.8, .9, 1, .28), new(.9, .1, .7, .2));

    public IReadOnlyList<Hour> Hours { get; } = [new("07", "sunrise", "6°"), new("09", "cloud-sun", "11°"), new("11", "sun", "15°"), new("13", "sun", "18°"), new("15", "cloud-sun", "17°"), new("17", "cloud-rain", "13°")];

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Shown), nameof(Lead), nameof(Rest))] private int _length;
    public IReadOnlyList<Trail> Shown => [.. Trails.Where(t => Length switch { 1 => t.Hours <= 2.5, 2 => t.Hours > 2.5, _ => true })];
    public Trail Lead => Shown[0];
    public IReadOnlyList<Trail> Rest => [.. Shown.Skip(1)];

    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsFind), nameof(IsPack), nameof(IsWalked))] private int _page;
    public bool IsFind => Page == 0;
    public bool IsPack => Page == 1;
    public bool IsWalked => Page == 2;

    [ObservableProperty] private Trail _open;
    [ObservableProperty] private bool _isOpen;
    [RelayCommand] private void Show(Trail trail) { Open = trail; Peek = double.NaN; IsOpen = true; }
    [RelayCommand] private void Back() => IsOpen = false;
    /// <summary>The place on the profile that a finger is on.</summary>
    [ObservableProperty, NotifyPropertyChangedFor(nameof(PeekText))] private double _peek = double.NaN;
    public string PeekText => double.IsNaN(Peek) ? "Move along the hill" : $"{Open.Km * Peek:0.0} km in, at {Open.Profile[(int)Math.Round(Peek * 120)]:#,0} m";

    // Walking. Half a minute here is an afternoon out there.
    [ObservableProperty] private bool _isWalking;
    [ObservableProperty] private bool _isResting;
    [ObservableProperty] private bool _isDone;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(GoneText), nameof(HeightText), nameof(TimeText), nameof(Next), nameof(NextText), nameof(Gone))] private double _at;
    private Trail On => Open;
    public double Gone => At * 100;
    public string GoneText => $"{On.Km * At:0.0}";
    public string HeightText => $"{On.Profile[(int)Math.Round(At * 120)]:#,0}";
    public string TimeText { get { var time = TimeSpan.FromHours(On.Hours * At); return $"{(int)time.TotalHours}:{time.Minutes:00}"; } }
    public Stop Next => On.Stops.FirstOrDefault(s => s.At > At) ?? On.Stops[^1];
    public string NextText => $"In {Math.Max(0, (Next.At - At) * On.Km):0.0} km";
    private DispatcherTimer? _clock;
    [RelayCommand]
    private void SetOff()
    {
        At = 0; IsDone = IsResting = false; IsWalking = true;
        _clock ??= new DispatcherTimer(TimeSpan.FromMilliseconds(33), DispatcherPriority.Background, (_, _) => { if (IsResting) return; At = Math.Min(1, At + 1 / 30d / 30); if (At >= 1) { _clock!.Stop(); IsDone = true; } });
        _clock.Start();
    }
    [RelayCommand] private void Pause() => IsResting = !IsResting;
    [RelayCommand] private void TurnBack() { _clock?.Stop(); IsWalking = IsDone = false; }
    [ObservableProperty] private double _stars = 4;
    [RelayCommand] private void Keep() { Log.Insert(0, new Walked(On.Name, "Today", On.Photo, On.Summary, Stars)); TurnBack(); IsOpen = false; Page = 2; }

    public IReadOnlyList<Pocket> Pockets { get; } =
    [
        new("So you get back", [new("Map on paper", 80, true), new("Head torch", 86, true), new("First aid", 240), new("Whistle", 12, true), new("Charged phone", 190)]),
        new("So you stay warm", [new("Rain jacket", 340, true), new("Wool layer", 260), new("Second socks", 70, true), new("Hat", 45)]),
        new("So you stay cheerful", [new("Water, two liters", 2000), new("Sandwich", 280), new("The good chocolate", 100, true), new("Sit mat", 60)]),
    ];
    public double Packed => 100d * All.Count(t => t.IsIn) / All.Count;
    public string PackedText => $"{All.Count(t => t.IsIn)} of {All.Count}";
    public string LoadText => $"{All.Where(t => t.IsIn).Sum(t => t.Grams) / 1000d:0.0} kg on your back";
    private IReadOnlyList<Thing> All { get; }
    public Trip()
    {
        All = [.. Pockets.SelectMany(p => p.Things)]; _open = Trails[0]; Trails[0].IsKept = true;
        foreach (var thing in All) thing.PropertyChanged += (_, _) => { OnPropertyChanged(nameof(Packed)); OnPropertyChanged(nameof(PackedText)); OnPropertyChanged(nameof(LoadText)); };
    }

    public ObservableCollection<Walked> Log { get; } = [new("Bell Lakes", "14 September", "maroon-bells.jpg", "5.8 km, 2 h 10", 5), new("Lower Pines", "24 August", "zion-fall.jpg", "11.3 km, 4 h 05", 4), new("Lake Sherrard shore", "2 August", "lake.jpg", "7.6 km, 2 h 20", 3.5), new("Daisy Traverse", "19 July", "rainier-daisies.jpg", "12.9 km, 5 h 30", 4.5)];
    public IReadOnlyList<double> Monthly { get; } = [0, 6, 14, 22, 31, 48, 62, 55, 27];
    public IReadOnlyList<string> Months { get; } = ["J", "F", "M", "A", "M", "J", "J", "A", "S"];
}
