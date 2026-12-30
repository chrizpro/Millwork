using Millwork.Playground.Docs;
using Millwork.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Millwork.Playground.ViewModels.Docs;

public partial class AlertPageViewModel : ViewModelBase
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private AlertSeverity _severity = AlertSeverity.Info;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private string _title = "Update available";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private string _message = "A newer version is ready to install.";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _isClosable = true;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(Xaml))] private bool _isOpen = true;

    public AlertSeverity[] Severities { get; } = Enum.GetValues<AlertSeverity>();
    public string Xaml => new XamlSnippet("mw:Alert")
        .Attr("Severity", Severity, AlertSeverity.Info).Attr("Title", Title).Flag("IsClosable", IsClosable)
        .Attr("IsOpen", IsOpen, true).Child(Message).ToString();
}

