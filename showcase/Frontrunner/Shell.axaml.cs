using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Millwork.Controls;

namespace Frontrunner;

public partial class Shell : UserControl
{
    /// <summary>An axis for places in a race: first is at the top, and nobody is "minus three".</summary>
    public static readonly ChartAxis Upward = new() { LabelFormatter = value => Math.Abs(value).ToString("0"), TickCount = 3 };
    public static readonly ChartAxis Thousands = new() { LabelFormatter = value => value.ToString("#,0"), TickCount = 5 };
    private static readonly string[] Days = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];
    private readonly Yard _yard = new();

    public Shell()
    {
        InitializeComponent();
        _yard.VisitSeries[0].Brush = new SolidColorBrush(Color.Parse("#2747D9")); _yard.VisitSeries[1].Brush = new SolidColorBrush(Color.Parse("#9AA6BF"));
        DataContext = _yard;
        Week.ValueTextFormatter = week => $"Week {Math.Round(week) + 1}";
        Crawl.TooltipFormatter = item => $"{item.Value:0} pages on {Days[item.Index / 24]} at {item.Index % 24:00}:00";
        _yard.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(Yard.CourseIndex)) Track.Run(2.4); };
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); Track.Run(3.4); }
    private void RunAgain(object? sender, RoutedEventArgs e) => Track.Run(6);
    private void OpenRow(object? sender, DataGridRowEventArgs e) { if (!Words.ExpandedItems.Remove(e.Item!)) Words.ExpandedItems.Add(e.Item!); }
}
