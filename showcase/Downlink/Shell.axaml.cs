using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Gallery;
using Millwork.Controls;

namespace Downlink;

public static class Pictures
{
    public static readonly IValueConverter Open = new FuncValueConverter<string?, Bitmap?>(name => name is null ? null : Photo.Open(name));
}

public partial class Shell : UserControl
{
    private readonly Feed _feed = new();

    public Shell()
    {
        InitializeComponent();
        DataContext = _feed;
        _feed.Said += text => Toasts.Show(text, AlertSeverity.Neutral);
        _feed.Moved += () => Scroller.ScrollToHome();
        // The column on the right needs room of its own.
        SizeChanged += (_, e) => Aside.IsVisible = e.NewSize.Width > 1120;
        if (Platform.Query.ContainsKey("dark")) _feed.IsDark = true;
    }

    private void FlipSides(object? sender, RoutedEventArgs e) => _feed.IsDark = !_feed.IsDark;
    private void StopLooking(object? sender, RoutedEventArgs e) => _feed.IsLooking = false;
    private void StartWriting(object? sender, RoutedEventArgs e) { _feed.Page = 0; Scroller.ScrollToHome(); Draft.Focus(); }
}
