using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Mislaid.ViewModels;

namespace Mislaid;

public class App : Application
{
    /// <summary>The page to open first, by key, such as "shelves".</summary>
    public static string? StartPage { get; set; }

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        var model = new ShellViewModel();
        if (StartPage is { } page) model.Open(page);
        var shell = new Shell { DataContext = model };
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.MainWindow = new Window { Title = "Mislaid", Width = 1360, Height = 900, MinWidth = 340, MinHeight = 520, Content = shell };
        else if (ApplicationLifetime is ISingleViewApplicationLifetime single)
            single.MainView = shell;
        base.OnFrameworkInitializationCompleted();
    }
}

public static class MislaidHost
{
    public static AppBuilder WithMislaidFonts(this AppBuilder builder) =>
        builder.With(new FontManagerOptions { DefaultFamilyName = "avares://Mislaid/Assets/Fonts#Overpass" });
}
