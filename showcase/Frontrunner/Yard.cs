using System.Globalization;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Millwork.Controls;

namespace Frontrunner;

/// <summary>A site in the race.</summary>
public sealed class Runner(string name, string site, Pattern pattern, string body, string trim, string sleeve, string line, bool isYou = false)
{
    private static IBrush B(string color) => new SolidColorBrush(Color.Parse(color)).ToImmutable();
    public string Name { get; } = name;
    public string Site { get; } = site;
    public Pattern Pattern { get; } = pattern;
    public IBrush Body { get; } = B(body);
    public IBrush Trim { get; } = B(trim);
    public IBrush Sleeve { get; } = B(sleeve);
    public IBrush Line { get; } = B(line);
    public bool IsYou { get; } = isYou;
    public int[] Ranks { get; set; } = new int[12];
    public IReadOnlyList<double> Visits { get; set; } = [];
    public int Keywords { get; set; }
    public int Links { get; set; }
    public int Now => Ranks[11];
    public double Monthly => Visits[^1];
    public IReadOnlyList<int> Form => Ranks[6..];
    public double RankAt(double week)
    {
        var i = Math.Clamp((int)week, 0, 10); var t = Math.Clamp(week - i, 0, 1); t = t * t * (3 - 2 * t);
        return Ranks[i] + (Ranks[i + 1] - Ranks[i]) * t;
    }
    public static string Ordinal(int n) => n + (n % 100 is 11 or 12 or 13 ? "th" : (n % 10) switch { 1 => "st", 2 => "nd", 3 => "rd", _ => "th" });
    public override string ToString() => Name;
}

public sealed record Course(string Name, string Line, IReadOnlyList<Runner> Runners)
{
    public Runner You => Runners.First(r => r.IsYou);
    public override string ToString() => Name;
}

public sealed record Keyword(string Text, string Intent, int Volume, int Difficulty, int Position, int Was, string Page)
{
    public int Change => Was - Position;
    public bool IsUp => Change > 0;
    public bool IsDown => Change < 0;
    public string ChangeText => Change == 0 ? "" : Math.Abs(Change).ToString();
    public string DifficultyText => Difficulty switch { < 25 => "Flat", < 45 => "Easy", < 65 => "Hard", _ => "Brutal" };
    public double Visits => Math.Round(Volume * (Position switch { 1 => .31, 2 => .16, 3 => .1, <= 5 => .06, <= 10 => .024, _ => .003 }));
    /// <summary>Twelve weeks, upside down, because first place belongs at the top.</summary>
    public IReadOnlyList<double> Path { get; } = Walk(Text, Was, Position);
    public IReadOnlyList<double> Trend => [.. Path.Select(p => -p)];
    private static double[] Walk(string text, int from, int to)
    {
        var dice = new Random(text.Sum(c => c) * 7); var path = new double[12];
        for (var i = 0; i < 12; i++) path[i] = Math.Clamp(Math.Round(from + (to - from) * i / 11d + (dice.NextDouble() - .5) * Math.Min(6, 2 + from * .3)), 1, 60);
        path[0] = from; path[11] = to; return path;
    }
    public IReadOnlyList<Placing> Ahead { get; set; } = [];
}
public sealed record Placing(int Place, Runner Runner, string Title);

public sealed partial class Fence(string name, string why, int points, bool isGrave, params string[] pages) : ObservableObject
{
    public string Name { get; } = name;
    public string Why { get; } = why;
    public int Points { get; } = points;
    public bool IsGrave { get; } = isGrave;
    public IReadOnlyList<string> Pages { get; } = pages;
    public string Count => Pages.Count == 1 ? "1 page" : $"{Pages.Count} pages";
    [ObservableProperty] private bool _isCleared;
}

public sealed partial class Yard : ObservableObject
{
    private static Runner[] Field() =>
    [
        new("Driftwood Kayaks", "driftwood.example", Pattern.Hoops, "#F5B21B", "#2747D9", "#F5B21B", "#FFC533", true),
        new("Slackwater", "slackwater.example", Pattern.Diamonds, "#D3224B", "#FFFFFF", "#D3224B", "#FF5C7C"),
        new("The Wet Hen", "thewethen.example", Pattern.Spots, "#FFFFFF", "#118A5B", "#118A5B", "#FFFFFF"),
        new("Portage & Sons", "portage.example", Pattern.Sash, "#9B7FE0", "#2A1B57", "#2A1B57", "#BBA4F5"),
        new("Blue Heron Boats", "blueheron.example", Pattern.Quarters, "#5CB8F2", "#12305E", "#5CB8F2", "#7CCBFA"),
        new("Rivermouth", "rivermouth.example", Pattern.Chevron, "#F0772B", "#FFFFFF", "#F0772B", "#FF9650"),
        new("Kelpline", "kelpline.example", Pattern.Stars, "#14171F", "#F7A6C4", "#F7A6C4", "#F7A6C4"),
    ];

    /// <summary>Who starts where and who fades. The ranks are worked out from the strength of each week.</summary>
    private static Course Run(string name, string line, int seed, params (double From, double To)[] strength)
    {
        var dice = new Random(seed); var field = Field(); var score = new double[7, 12];
        for (var r = 0; r < 7; r++) { var phase = dice.NextDouble() * 6; for (var w = 0; w < 12; w++) score[r, w] = strength[r].From + (strength[r].To - strength[r].From) * w / 11 + Math.Sin(w * .9 + phase) * 1.1; }
        for (var w = 0; w < 12; w++) { var order = Enumerable.Range(0, 7).OrderByDescending(r => score[r, w]).ToArray(); for (var place = 0; place < 7; place++) field[order[place]].Ranks[w] = place + 1; }
        for (var r = 0; r < 7; r++)
        {
            field[r].Visits = [.. Enumerable.Range(0, 12).Select(w => Math.Round(2200 + score[r, w] * 1450 + dice.NextDouble() * 900))];
            field[r].Keywords = (int)(40 + score[r, 11] * 19); field[r].Links = (int)(120 + strength[r].To * 88 + dice.Next(200));
        }
        return new Course(name, line, field);
    }

    public IReadOnlyList<Course> Courses { get; } =
    [
        Run("Kayaks", "412 keywords about kayaks", 11, (2, 9.6), (9, 10.6), (8, 6.2), (10, 7.5), (5, 5.4), (6.5, 3.2), (3.4, 2)),
        Run("Paddles", "168 keywords about paddles", 5, (8, 10.4), (6, 5), (9.5, 7), (3, 8.8), (7, 3), (4.5, 6), (2, 1.6)),
        Run("Dry bags", "95 keywords about dry bags", 23, (6, 3.4), (3, 7.6), (7.4, 9.8), (5, 5.8), (9, 6.6), (2, 2), (4, 8.6)),
    ];
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Course), nameof(Card), nameof(Headline))] private int _courseIndex;
    public Course Course => Courses[Math.Clamp(CourseIndex, 0, 2)];
    public IReadOnlyList<Runner> Card => [.. Course.Runners.OrderBy(r => r.Now)];
    public string Headline
    {
        get
        {
            var you = Course.You; var gained = you.Ranks[0] - you.Now; var word = new[] { "", "first", "second", "third", "fourth", "fifth", "sixth", "last" }[you.Now];
            return gained switch { > 2 => $"You are {word}, up from {Runner.Ordinal(you.Ranks[0])}", > 0 => $"You are {word}, and gaining", 0 => $"You are {word}, as you were", _ => $"You are {word}, and fading" };
        }
    }

    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsRace), nameof(IsKeywords), nameof(IsCheck))] private int _page;
    public bool IsRace => Page == 0;
    public bool IsKeywords => Page == 1;
    public bool IsCheck => Page == 2;
    [ObservableProperty] private double _at = 11;

    // Visits, this year and last.
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Months))] private int _span = 2;
    private static readonly string[] MonthNames = ["Jul", "Aug", "Sep", "Oct", "Nov", "Dec", "Jan", "Feb", "Mar", "Apr", "May", "Jun"];
    private static readonly double[] ThisYear = [9800, 9100, 7200, 5900, 5100, 5600, 6900, 7800, 10400, 13900, 17800, 21300], LastYear = [8900, 8700, 6400, 5200, 4300, 4100, 4900, 5600, 7300, 9100, 11200, 12600];
    private int First => new[] { 9, 6, 0 }[Math.Clamp(Span, 0, 2)];
    public IReadOnlyList<string> Months => MonthNames[First..];
    public IList<ChartSeries> VisitSeries { get; } = [new ChartSeries { Label = "This year", Values = ThisYear }, new ChartSeries { Label = "Last year", Values = LastYear }];
    partial void OnSpanChanged(int value) { VisitSeries[0].Values = ThisYear[First..]; VisitSeries[1].Values = LastYear[First..]; }
    public IReadOnlyList<MeterItem> Sources { get; } = [new("Search", 21300, new SolidColorBrush(Color.Parse("#2747D9"))), new("Straight to you", 8100, new SolidColorBrush(Color.Parse("#118A5B"))), new("Other sites", 4700, new SolidColorBrush(Color.Parse("#F5B21B"))), new("Social", 2600, new SolidColorBrush(Color.Parse("#D3224B")))];

    // Keywords.
    private static Keyword K(string text, string intent, int volume, int hard, int now, int was, string page) => new(text, intent, volume, hard, now, was, page);
    private static readonly Keyword[] All =
    [
        K("inflatable kayak", "Buying", 74000, 71, 9, 17, "/kayaks/inflatable"), K("sea kayak", "Buying", 18100, 52, 3, 8, "/kayaks/sea"), K("kayak for beginners", "Learning", 14800, 38, 2, 6, "/learn/first-kayak"),
        K("fishing kayak", "Buying", 40500, 66, 12, 11, "/kayaks/fishing"), K("two person kayak", "Buying", 22200, 57, 5, 9, "/kayaks/double"), K("how to roll a kayak", "Learning", 6600, 21, 1, 1, "/learn/roll"),
        K("kayak roof rack", "Buying", 27100, 49, 7, 4, "/racks"), K("folding kayak", "Buying", 9900, 44, 4, 13, "/kayaks/folding"), K("kayak near me", "Visiting", 49500, 63, 15, 22, "/shops"),
        K("what size kayak do i need", "Learning", 5400, 18, 1, 3, "/learn/size"), K("wooden kayak kit", "Buying", 3600, 16, 1, 2, "/kits/wooden"), K("kayak vs canoe", "Learning", 8100, 24, 4, 2, "/learn/kayak-or-canoe"),
        K("kayak repair", "Visiting", 2900, 19, 2, 5, "/workshop"), K("carbon paddle", "Buying", 4400, 41, 3, 3, "/paddles/carbon"), K("greenland paddle", "Buying", 2400, 12, 1, 1, "/paddles/greenland"),
        K("how long should a paddle be", "Learning", 6600, 22, 3, 7, "/learn/paddle-length"), K("dry bag 20 litre", "Buying", 5400, 35, 14, 9, "/bags/20"), K("spray deck", "Buying", 3600, 29, 6, 12, "/decks"),
        K("kayak lessons", "Visiting", 12100, 36, 8, 19, "/lessons"), K("kayak trolley", "Buying", 8100, 33, 5, 5, "/trolleys"), K("can you kayak in the rain", "Learning", 1900, 9, 1, 4, "/learn/rain"),
        K("life jacket for kayaking", "Buying", 14800, 55, 11, 16, "/jackets"), K("kayak storage", "Buying", 9900, 31, 6, 8, "/storage"), K("whitewater kayak", "Buying", 6600, 43, 18, 14, "/kayaks/whitewater"),
        K("used kayaks", "Buying", 33100, 48, 21, 33, "/used"), K("kayak hire", "Visiting", 18100, 51, 10, 12, "/hire"), K("how to get back in a kayak", "Learning", 3600, 14, 2, 2, "/learn/get-back-in"),
        K("kayak with pedals", "Buying", 12100, 59, 24, 27, "/kayaks/pedal"), K("child kayak", "Buying", 4400, 27, 4, 10, "/kayaks/children"), K("kayak paint", "Buying", 1300, 8, 3, 6, "/workshop/paint"),
        K("tide times explained", "Learning", 9900, 46, 13, 20, "/learn/tides"), K("kayak wetsuit", "Buying", 5400, 37, 9, 9, "/clothes/wetsuits"), K("best paddle for sea kayaking", "Learning", 2400, 26, 2, 11, "/learn/sea-paddle"),
        K("kayak camping", "Learning", 4400, 23, 5, 15, "/learn/camping"), K("neoprene gloves", "Buying", 14800, 50, 30, 26, "/clothes/gloves"), K("kayak seat", "Buying", 6600, 30, 8, 13, "/seats"),
    ];
    public Yard()
    {
        var others = Courses[0].Runners.Where(r => !r.IsYou).ToArray(); var you = Courses[0].You;
        foreach (var word in All)
        {
            var dice = new Random(word.Text.Length * 31 + word.Volume); var turn = others.OrderBy(_ => dice.Next()).ToArray(); var next = 0; var top = new List<Placing>();
            for (var place = 1; place <= 5; place++) { var who = place == word.Position ? you : turn[next++ % turn.Length]; top.Add(new Placing(place, who, who.Site)); }
            if (word.Position > 5) top[4] = new Placing(word.Position, you, you.Site);
            word.Ahead = top;
        }
        foreach (var fence in Fences) fence.PropertyChanged += (_, _) => { OnPropertyChanged(nameof(Going)); OnPropertyChanged(nameof(GoingText)); OnPropertyChanged(nameof(LeftText)); };
    }
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Found), nameof(FoundText))] private string _search = "";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Found), nameof(FoundText))] private bool _buying;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Found), nameof(FoundText))] private bool _learning;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Found), nameof(FoundText))] private bool _visiting;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Found), nameof(FoundText))] private double _easiest;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Found), nameof(FoundText))] private double _hardest = 80;
    public IReadOnlyList<Keyword> Found =>
        [.. All.Where(k => k.Text.Contains(Search ?? "", StringComparison.OrdinalIgnoreCase) && k.Difficulty >= Easiest && k.Difficulty <= Hardest && (!(Buying || Learning || Visiting) || k.Intent switch { "Buying" => Buying, "Learning" => Learning, _ => Visiting })).OrderByDescending(k => k.Visits)];
    public string FoundText { get { var found = Found; return $"{found.Count} keywords bring {found.Sum(k => k.Visits):#,0} visits a month"; } }
    [RelayCommand] private void ShowEverything() { Search = ""; Buying = Learning = Visiting = false; Easiest = 0; Hardest = 80; }
    public IReadOnlyList<Keyword> Movers { get; } = [.. All.OrderByDescending(k => k.Change * Math.Sqrt(k.Volume)).Take(4)];
    public IReadOnlyList<Keyword> Fallers { get; } = [.. All.OrderBy(k => k.Change * Math.Sqrt(k.Volume)).Take(3)];

    // The site itself.
    public IReadOnlyList<Fence> Fences { get; } =
    [
        new("Links that lead nowhere", "A visitor who follows one lands on an error page, and so does Google.", 9, true, "/kayaks/fishing links to /guides/bait", "/learn/tides links to /tide-table", "/shops links to /shops/harbour", "/racks links to /fitting"),
        new("Pages that take over four seconds", "Most people have gone by then. The pictures are the heavy part.", 8, true, "/kayaks/inflatable, 6.1 s", "/used, 5.4 s", "/kayaks/pedal, 4.6 s"),
        new("Two pages with the same title", "Google picks one of them for you, and not always the one you would.", 5, false, "/bags/20 and /bags/20-litre", "/hire and /shops/hire"),
        new("Pictures without a description", "People who cannot see them get nothing, and image search cannot find them.", 4, false, "/kits/wooden, 11 pictures", "/kayaks/folding, 6 pictures", "/workshop, 3 pictures"),
        new("A page nothing links to", "It can only be found by someone who already knows it is there.", 3, false, "/clothes/gloves"),
    ];
    public double Going => 71 + Fences.Where(f => f.IsCleared).Sum(f => f.Points);
    public string GoingText => Going switch { < 75 => "good to soft", < 85 => "good", < 95 => "good to firm", _ => "firm" };
    public string LeftText { get { var left = Fences.Count(f => !f.IsCleared); return left switch { 0 => "Nothing left to jump", 1 => "One fence left", _ => $"{left} fences left" }; } }
    public IReadOnlyList<MeterItem> Pages { get; } = [new("Fine", 318, new SolidColorBrush(Color.Parse("#118A5B"))), new("Moved", 27, new SolidColorBrush(Color.Parse("#F5B21B"))), new("Broken", 9, new SolidColorBrush(Color.Parse("#D3224B"))), new("Hidden", 14, new SolidColorBrush(Color.Parse("#9AA1B2")))];
    public IReadOnlyList<HeatMapCell> Crawl { get; } = [.. Enumerable.Range(0, 7).SelectMany(day => Enumerable.Range(0, 24).Select(hour => new HeatMapCell(day, hour, Math.Round(Math.Max(0, 26 * Math.Exp(-Math.Pow((hour - 3.5 - day % 3) / 4.2, 2)) + 13 * Math.Exp(-Math.Pow((hour - 15) / 3.0, 2)) * (day < 5 ? 1 : .3) + new Random(day * 24 + hour).NextDouble() * 6)))))];
}
