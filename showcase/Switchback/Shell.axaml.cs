using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Millwork;
using Millwork.Controls;

namespace Switchback;

public partial class Shell : UserControl
{
    public static readonly ChartAxis Kilometers = new() { Ticks = [0, 30, 60], LabelFormatter = value => value.ToString("0") };
    private readonly Trip _trip = new();

    public Shell()
    {
        InitializeComponent();
        DataContext = _trip;
        // A finger on the profile is a walker on the map.
        Hill.HighlightChanged += (_, e) => _trip.Peek = e.Item is { } item ? item.Index / 120d : double.NaN;
        Hill.TooltipFormatter = item => $"{item.Value:#,0} m";
        _trip.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(Trip.At)) Mark.Margin = new Thickness(_trip.At * Math.Max(0, Walk.Bounds.Width - 4), 0, 0, 0);
            if (e.PropertyName == nameof(Trip.IsOpen) && _trip.IsOpen) TrailScroll.ScrollToHome();
            if (e.PropertyName == nameof(Trip.IsResting)) { PauseButton.Icon = _trip.IsResting ? "play" : "pause"; PauseButton.Content = _trip.IsResting ? "Walk on" : "Rest a while"; }
        };
    }
}
