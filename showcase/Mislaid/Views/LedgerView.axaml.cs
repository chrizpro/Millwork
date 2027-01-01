using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Millwork.Controls;
using Mislaid.Data;
using Mislaid.ViewModels;

namespace Mislaid.Views;

public partial class LedgerView : UserControl
{
    private LedgerViewModel? _model;

    public LedgerView()
    {
        InitializeComponent();
        var fragile = Books.Columns.Single(c => c.Key == "fragile"); fragile.AggregateCalculator = items => items.Count(i => ((LostItem)i).IsFragile);
        DataContextChanged += (_, _) =>
        {
            if (DataContext is not LedgerViewModel model || model == _model) return;
            _model = model; Group(); Totals();
            model.PropertyChanged += (_, change) => { if (change.PropertyName == nameof(model.IsNested)) Group(); else if (change.PropertyName == nameof(model.IsOwnSummary)) Totals(); };
        };
    }

    private void Group()
    {
        Books.GroupDescriptions.Clear();
        Books.GroupDescriptions.Add(new DataGridGroupDescriptor { Header = "Kind", KeySelector = item => ((LostItem)item).Kind, SortDirection = DataGridSortDirection.Ascending });
        if (_model!.IsNested) Books.GroupDescriptions.Add(new DataGridGroupDescriptor { Header = "Fate", KeySelector = item => ((LostItem)item).FateText });
    }

    /// <summary>The totals as a sentence, or lined up under the columns as the grid does it.</summary>
    private void Totals() => Books.SummaryTemplate = !_model!.IsOwnSummary ? null : new FuncDataTemplate<DataGridSummaryContext>((sums, _) =>
    {
        if (sums is null) return null;
        var worth = Books.Columns.Single(c => c.Key == "worth"); var days = Books.Columns.Single(c => c.Key == "days");
        var words = sums.Items.Count == 0 ? $"{sums.Header}: nothing yet" : $"{sums.Header}: {sums.Items.Count} things worth {worth.FormatAggregate(sums.GetValue(worth))}, here for {days.FormatAggregate(sums.GetValue(days))} days on average";
        return new TextBlock { Text = words, Classes = { "strong" }, Margin = new(14, 10), VerticalAlignment = VerticalAlignment.Center };
    });

    private void OnViewChanged(object? sender, EventArgs e) => DayBook.Write("Daily chart", "Moved");
    private void OnRegion(object? sender, ChartRegionEventArgs e)
    {
        string Day(double part) => _model!.DayNames[(int)Math.Clamp(Math.Round(part * (LedgerViewModel.Days - 1)), 0, LedgerViewModel.Days - 1)];
        Stretch.Text = $"You measured {Day(e.StartFraction)} to {Day(e.EndFraction)}, from {e.Minimum:0} to {e.Maximum:0} things a day.";
        DayBook.Write("Daily chart", "Measured");
    }
    private void OnDay(object? sender, ChartItemEventArgs e) { Stretch.Text = $"{e.Item?.Label}: {e.Item?.Value:0} things."; DayBook.Write("Daily chart", $"Pressed {e.Item?.Label}"); }
    private void OnCloser(object? sender, RoutedEventArgs e) { Daily.Zoom(2, 1); Stretch.Text = "Twice as close."; }
    private void OnLastWeek(object? sender, RoutedEventArgs e) { Daily.SetView(1 - 14d / LedgerViewModel.Days, 1); Stretch.Text = "The last fortnight."; }
    private void OnWhole(object? sender, RoutedEventArgs e) { Daily.ResetView(); Stretch.Text = "Showing all ninety days."; }
    private void OnSlice(object? sender, ChartItemEventArgs e) => DayBook.Write("Wheel", $"Pressed {e.Item?.Label}");
    private void OnHour(object? sender, ChartItemEventArgs e) => Hour.Text = e.Item is { } item ? $"{item.Label}: {item.Value:0} things" : "Monday to Sunday down, 06:00 to 22:00 across.";
    private void OnPlace(object? sender, ChartItemEventArgs e) => Place.Text = $"{e.Item?.Label}: {e.Item?.Value:0} things in ninety days";
}
