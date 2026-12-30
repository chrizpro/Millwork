using System.Globalization;
using Avalonia;
using Avalonia.Media;
using Avalonia.Threading;
using Millwork.Controls;
using Fairweather.Controls;
using Fairweather.Sky;
using Fairweather.Themes;

namespace Fairweather.Pages;

public partial class ReadingsPage : SkyPage
{
    private readonly Weather _weather = Weather.Current;
    private readonly DispatcherTimer _tick = new() { Interval = TimeSpan.FromMilliseconds(420) };
    private readonly Random _random = new(8);
    private readonly List<double> _gusts = [];
    private double _phase;

    public ReadingsPage()
    {
        DataContext = _weather;
        InitializeComponent();
        var wardrobe = Wardrobe.Current;
        IBrush Ink(string key) => wardrobe.Brush(key);

        Pressure.ValueAxis = new ChartAxis { Label = "hPa", TickCount = 5, LabelFormatter = v => v.ToString("0", CultureInfo.InvariantCulture) };
        Pressure.Minimum = 980; Pressure.Maximum = 1040;
        Pressure.ReferenceLines.Add(new ChartReferenceLine(1013, "Sea level, on a good day", Ink("MillworkBrushForegroundMuted")));
        Pressure.RegionSelected += (_, e) => PressureNote.Text = $"You measured {(e.EndFraction - e.StartFraction) * 100:0}% of the period, between {e.Minimum:0} and {e.Maximum:0} hPa.";
        ResetZoom.Click += (_, _) => { Pressure.ResetView(); PressureNote.Text = "Scroll to zoom. Hold Shift and drag to measure a stretch."; };
        Span.SelectionChanged += (_, _) => FillPressure(); FillPressure();

        for (var i = 0; i < 60; i++) Gust();
        Gusts.ValueAxis = new ChartAxis { Label = "knots", TickCount = 3 };
        Gusts.ReferenceLines.Add(new ChartReferenceLine(48, "Hats at risk", Ink("SkyRose")));
        _tick.Tick += (_, _) => { Gust(); Dials(); }; Dials();
        Live.IsCheckedChanged += (_, _) => Listen();
        AttachedToVisualTree += (_, _) => Listen(); DetachedFromVisualTree += (_, _) => _tick.Stop();

        Harbor.CategoryLabels = [.. Enumerable.Range(0, 13).Select(i => $"{i * 2:00}:00")];
        Harbor.Values = [4, 8, 12, 15, 22, 28, 35, 44, 55, 47, 30, 18, 2]; Harbor.Directions = [20, 330, 300, 285, 270, 250, 265, 280, 295, 310, 320, 335, 0];
        Harbor.ValueAxis = new ChartAxis { Label = "knots", TickCount = 4, LabelFormatter = v => $"{v:0}" };

        string[] months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
        Climate.CategoryLabels = months;
        Climate.Series =
        [
            new() { Label = "Rain, mm", Kind = ChartSeriesKind.Bar, Values = [82, 64, 58, 44, 39, 31, 28, 42, 61, 88, 97, 91], Brush = Ink("SkyBlue") },
            new() { Label = "Warmth, °C", Kind = ChartSeriesKind.Line, Values = [6, 7, 10, 14, 18, 22, 25, 24, 20, 15, 10, 7], Brush = Ink("SkyRose"), Axis = new ChartAxis { Label = "°C", TickCount = 5 } },
        ];

        Sun.Rows = 12; Sun.Columns = 16; Sun.CategoryLabels = [.. Enumerable.Range(5, 16).Select(h => $"{h}")];
        Sun.LowBrush = Ink("MillworkBrushSurfaceVariant"); Sun.HighBrush = Ink("MillworkBrushPrimary"); Sun.Minimum = 0; Sun.Maximum = 1;
        Sun.SetCells(from month in Enumerable.Range(0, 12) from hour in Enumerable.Range(0, 16)
                     let day = 5.2 + 3 * Math.Sin((month - 2.5) / 12 * Math.PI * 2)
                     let height = 1 - Math.Pow((hour + 5 - 13) / day, 2)
                     select new HeatMapCell(month, hour, Math.Clamp(height * (.7 + .3 * _random.NextDouble()), 0, 1)));

        Sold.CategoryLabels = months[..8];
        Sold.Series =
        [
            new() { Label = "Sun", Values = [22, 26, 38, 52, 66, 84, 91, 77], Brush = Ink("MillworkBrushPrimary") },
            new() { Label = "Rain", Values = [18, 15, 21, 34, 29, 12, 9, 16], Brush = Ink("SkyTeal") },
            new() { Label = "Snow", Values = [41, 33, 12, 2, 0, 1, 0, 0], Brush = Ink("SkyRose") },
        ];
        BarLayout.SelectionChanged += (_, _) => Sold.Layout = BarLayout.SelectedIndex == 0 ? BarChartLayout.Stacked : BarChartLayout.Grouped;

        (string Label, double Value, string Ink)[] grumbles = [("Too wet", 34, "MillworkBrushPrimary"), ("Not wet enough", 27, "SkyTeal"), ("Wrong field", 18, "SkyRose"), ("Beige", 9, "MillworkBrushOutlineStrong")];
        Complaints.CategoryLabels = [.. grumbles.Select(g => g.Label)]; Complaints.Values = [.. grumbles.Select(g => g.Value)]; Complaints.Palette = [.. grumbles.Select(g => Ink(g.Ink))];
        foreach (var g in grumbles) ComplaintKey.Items.Add(new MeterItem(g.Label, g.Value, Ink(g.Ink)));

        Drops.Maximum = 9; Sold.Maximum = 120; Hats.Maximum = 35;
        Drops.CategoryLabels = ["Winter", "Spring", "Summer", "Autumn"]; Drops.BoxFill = Ink("MillworkBrushPrimarySubtle");
        Drops.SetBoxes([new(.4, .9, 1.4, 2.1, 3.2), new(.6, 1.2, 1.9, 2.6, 3.9), new(.8, 1.9, 3.1, 4.4, 6.2), new(1.6, 2.9, 4.2, 5.8, 8.1)]);
        Hats.Values = [3, 9, 17, 26, 31, 24, 19, 12, 8, 5, 3, 1, 1]; Hats.CategoryLabels = [.. Enumerable.Range(0, 13).Select(i => $"{i * 10}")];
        Strikes.SetPoints(Enumerable.Range(0, 22).Select(_ => new BubbleMapPoint(3 + _random.NextDouble() * 34, 2 + _random.NextDouble() * 21, 1 + Math.Pow(_random.NextDouble(), 3) * 30)));
        Strikes.BubbleFill = new SolidColorBrush(wardrobe.Outfit.Primary, .45);
        wardrobe.Changed += (_, _) => Strikes.BubbleFill = new SolidColorBrush(wardrobe.Outfit.Primary, .45);
        Ambition.Points = [.. Enumerable.Range(0, 38).Select(_ => { var x = _random.NextDouble() * 9.4 + .3; return new ChartPoint(x, Math.Clamp(x * .9 + (_random.NextDouble() - .5) * 4.4 + 1, .3, 11.6)); })];
        Ambition.MarkerOutline = Ink("MillworkBrushSurface");
    }

    private void Listen() { if (Live.IsChecked == true && this.IsAttached()) _tick.Start(); else _tick.Stop(); }

    private void Gust()
    {
        _phase += .35;
        var knots = 4 + _weather.Wind * 44 + Math.Sin(_phase) * 5 * (.4 + _weather.Wind) + Math.Sin(_phase * 2.7) * 4 * _weather.Wind + _random.NextDouble() * (3 + _weather.Wind * 12);
        _gusts.Add(Math.Clamp(knots, 0, 70)); if (_gusts.Count > 60) _gusts.RemoveAt(0);
        Gusts.Values = _gusts.ToArray();
    }

    private void Dials()
    {
        Humidity.Value = 38 + _weather.Rain * 45 + _weather.Fog * 55 + _weather.Cloud * 12 > 100 ? 100 : 38 + _weather.Rain * 45 + _weather.Fog * 55 + _weather.Cloud * 12;
        Cover.Value = _weather.Cloud * 100; Bucket.Value = _weather.Rain * 100;
    }

    private void FillPressure()
    {
        var (count, labels) = Span.SelectedIndex switch
        {
            0 => (48, Enumerable.Range(0, 9).Select(i => $"{i * 3:00}:00")),
            1 => (84, new[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" }),
            _ => (120, Enumerable.Range(0, 10).Select(i => $"{1 + i * 3} Jun")),
        };
        double[] Walk(double start, double swing, double offset) => [.. Enumerable.Range(0, count).Select(i => start + swing * Math.Sin(i * 7.2 / count + offset) + swing * .35 * Math.Sin(i * 23.0 / count + offset * 2) + _random.NextDouble() * 1.2)];
        Pressure.CategoryLabels = [.. labels];
        Pressure.Series =
        [
            new() { Id = "bregmoor", Label = "Bregmoor", Values = Walk(1016, 11, .4), Brush = Wardrobe.Current.Brush("MillworkBrushPrimary") },
            new() { Id = "tern", Label = "Mount Tern", Values = Walk(1004, 9, 2.1), Brush = Wardrobe.Current.Brush("SkyTeal") },
            new() { Id = "splinter", Label = "Cape Splinter", Values = Walk(1012, 16, 3.9), Brush = Wardrobe.Current.Brush("SkyRose") },
        ];
    }
}

internal static class VisualTests { public static bool IsAttached(this Avalonia.Visual visual) => Avalonia.VisualTree.VisualExtensions.GetVisualRoot(visual) is not null; }
