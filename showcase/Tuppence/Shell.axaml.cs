using Avalonia.Controls;
using Avalonia.Interactivity;
using Millwork.Controls;

namespace Tuppence;

public partial class Shell : UserControl
{
    private readonly Purse _purse = new();
    public Shell() { InitializeComponent(); DataContext = _purse; _purse.Said += text => Toasts.Show(text, AlertSeverity.Neutral); }
    private void GoToJars(object? sender, RoutedEventArgs e) => _purse.Page = 1;
}
