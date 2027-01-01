using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Millwork.Controls;
using Mislaid.Data;

namespace Mislaid.ViewModels;

public partial class LedgerViewModel : PageViewModel
{
    public const int Days = 90;
    private static readonly double Gap = double.NaN;

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Interpolation))] private int _stepsAt;
    [ObservableProperty] private bool _spansGaps;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Dashes))] private bool _isDashed;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Tooltips))] private bool _tellsBoth = true;
    [ObservableProperty] private double _spin = -90;
    [ObservableProperty] private bool _isClockwise = true;
    [ObservableProperty] private bool _isRound;
    [ObservableProperty] private double _level;
    [ObservableProperty] private bool _isNested;
    [ObservableProperty] private bool _isOwnSummary = true;

    public LedgerViewModel() : base("ledger", "Ledger", "Ledger", "chart-column")
    {
        var random = new Random(1911);
        for (var i = 0; i < Days; i++)
        {
            var day = Office.Today.AddDays(i - Days + 1); var weekend = day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
            DayNames.Add(day.ToString("d MMM"));
            // Three days in October without trains, and so without figures.
            var shut = i is >= 52 and <= 54;
            FoundEach.Add(shut ? Gap : (weekend ? 9 : 15) + random.Next(8) + (i > 70 ? 5 : 0));
            GivenEach.Add(shut ? Gap : (weekend ? 3 : 8) + random.Next(5));
        }
        var balance = 0d;
        for (var i = 0; i < Days; i += 7) { var week = Enumerable.Range(i, Math.Min(7, Days - i)).Where(d => !double.IsNaN(FoundEach[d])).ToArray(); balance = week.Sum(d => GivenEach[d] * 1.75 - FoundEach[d]); Balance.Add(Math.Round(balance)); }
        Boxes = [.. Office.Kinds.Select(kind => Box([.. Office.Items.Where(i => i.Kind == kind).Select(i => (double)i.DaysHere).Order()]))];
        Hours = [.. from day in Enumerable.Range(0, 7) from hour in Enumerable.Range(0, 9) select new HeatMapCell(day, hour, Busy(day, hour, random))];
        Spots = [new(1, 3.2, 31), new(4, 3.2, 44), new(9, 3.2, 72), new(3, 1.4, 58), new(6, 1.4, 23), new(8, 1.4, 12), new(6, 2.4, 35)];
        // The chart draws the counts it is given, so the things are counted here, in steps of 25.
        var counts = new double[12]; foreach (var item in Office.Items) counts[Math.Min(11, (int)(item.Worth / 25))]++; Worths = counts;
        WeightWorth = [.. Office.Items.Take(90).Where(i => i.Worth < 400 && i.Grams < 5000).Select(i => new ChartPoint(i.Grams / 1000, (double)i.Worth))];
        KindCounts = [.. Office.Kinds.Select(kind => (double)Office.Items.Count(i => i.Kind == kind))];
        SpaceUsed = [new("Umbrellas", 31), new("Bags", 24), new("Clothing", 14), new("Tuba", 11)];
    }

    // Found and given back
    public List<string> DayNames { get; } = [];
    public List<double> FoundEach { get; } = [];
    public List<double> GivenEach { get; } = [];
    public ChartInterpolation Interpolation => (ChartInterpolation)StepsAt;
    public IReadOnlyList<double> Dashes => IsDashed ? [4, 2] : [];
    public ChartTooltipMode Tooltips => TellsBoth ? ChartTooltipMode.Axis : ChartTooltipMode.Item;
    public Func<ChartDataItem, string> TellDay { get; } = item => $"{item.Label}: {item.Value:0} {(item.SeriesId == "given" ? "given back" : "found")}";
    public Func<ChartDataItem, string> TellPlain { get; } = item => $"{item.Label}, {item.Value:0.#}";
    public Func<double, string> Things { get; } = value => $"{value:0}";

    // The rest
    public List<double> Balance { get; } = [];
    public IReadOnlyList<string> Weeks { get; } = [.. Enumerable.Range(0, 13).Select(i => $"Week {34 + i}")];
    public IReadOnlyList<BoxPlotItem> Boxes { get; }
    public IReadOnlyList<HeatMapCell> Hours { get; }
    public IReadOnlyList<BubbleMapPoint> Spots { get; }
    public IReadOnlyList<double> Worths { get; }
    public IReadOnlyList<string> WorthSteps { get; } = [.. Enumerable.Range(0, 12).Select(i => i == 11 ? "275+" : $"{i * 25}")];
    public IReadOnlyList<IBrush> Wheel { get; } = [.. new[] { "#0B5580", "#FFC917", "#C2134F", "#2E8B7A", "#142834", "#8CC3DE", "#E07B1F", "#8A9BA3" }.Select(Brush.Parse)];
    public IReadOnlyList<ChartPoint> WeightWorth { get; }
    public IReadOnlyList<double> KindCounts { get; }
    public IReadOnlyList<string> Kinds => Office.Kinds;
    public IList<MeterItem> SpaceUsed { get; }
    public IReadOnlyList<LostItem> Rows { get; } = [.. Office.Items.Take(120)];

    [RelayCommand] private void Turn() => Spin = Spin >= 180 ? -90 : Spin + 45;

    private static BoxPlotItem Box(double[] sorted)
    {
        double At(double part) => sorted[(int)Math.Round((sorted.Length - 1) * part)];
        return new(sorted[0], At(.25), At(.5), At(.75), sorted[^1]);
    }

    private static double Busy(int day, int hour, Random random) => Math.Round((day < 5 ? hour is 1 or 5 or 6 ? 14 : 5 : hour > 6 ? 16 : 2) + random.NextDouble() * 5);
}

public static class LedgerNames
{
    private static readonly (string Name, double Count)[] Spots = [("Platform 1", 31), ("Platform 4", 44), ("Platform 9", 72), ("Waiting room", 58), ("Café", 23), ("Taxi rank", 12), ("Escalator B", 35)];

    /// <summary>A bubble has no name of its own, so the chart is told what its bubbles are called.</summary>
    public static Func<IReadOnlyList<ChartDataItem>> Places { get; } = () => [.. Spots.Select((spot, i) => new ChartDataItem("places", i, spot.Name, spot.Count, default))];
}
