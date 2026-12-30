using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Media;

namespace Fairweather;

public class App : Application
{
    /// <summary>The page to open first, by key, such as "orders".</summary>
    public static string? StartPage { get; set; }

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        Themes.Wardrobe.Current.Attach(this);
        var shell = new Shell();
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.MainWindow = new Window { Title = "Fairweather", Width = 1360, Height = 900, MinWidth = 360, MinHeight = 560, Content = shell };
        else if (ApplicationLifetime is ISingleViewApplicationLifetime single)
            single.MainView = shell;
        base.OnFrameworkInitializationCompleted();
    }
}

public static class FairweatherHost
{
    public const string BodyFont = "avares://Fairweather/Assets/Fonts#Hanken Grotesk";

    /// <summary>Makes the app's own typeface the default everywhere, popups included.</summary>
    public static AppBuilder WithFairweatherFonts(this AppBuilder builder) => builder.With(new FontManagerOptions { DefaultFamilyName = BodyFont });
}
