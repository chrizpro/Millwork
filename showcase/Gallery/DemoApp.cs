using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Millwork.Themes;

namespace Gallery;

/// <summary>
/// One app of the showcase. Each is a library of its own with a <c>Demo</c> class, so the browser downloads only the
/// app that is opened.
/// </summary>
public abstract class DemoApp
{
    public static readonly string[] Names = ["Provenance", "Downlink", "Frontrunner", "Switchback", "Tuppence", "Backbeat", "Fixer"];

    /// <summary>The font of the whole app.</summary>
    public abstract string Font { get; }

    /// <summary>The app's own tokens and styles. They are added after Millwork's theme, so they win.</summary>
    public abstract IStyle CreateLook();

    public abstract Control CreateView();

    /// <summary>The size of the window when the app runs on a desktop.</summary>
    public virtual Size WindowSize => new(1280, 820);

    /// <summary>True for an app that draws its own title bar.</summary>
    public virtual bool HasTitleBar => false;

    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The apps are not trimmed.")]
    [UnconditionalSuppressMessage("Trimming", "IL2072", Justification = "The apps are not trimmed.")]
    public static DemoApp Load(string? name)
    {
        name = Names.FirstOrDefault(known => string.Equals(known, name, StringComparison.OrdinalIgnoreCase)) ?? Names[0];
        return (DemoApp)Activator.CreateInstance(Assembly.Load(name).GetType($"{name}.Demo", true)!)!;
    }
}

/// <summary>What a platform can do for an app. Only the browser plays sound.</summary>
public static class Platform
{
    /// <summary>Plays one drum: its name, how loud, how high, how long, and how many seconds from now.</summary>
    public static Action<string, double, double, double, double>? PlayDrum { get; set; }

    /// <summary>The words after the question mark in the address, such as <c>page=basket</c>.</summary>
    public static Dictionary<string, string> Query { get; } = [];
}

public sealed class GalleryApplication : Application
{
    public static DemoApp Demo { get; set; } = null!;

    public override void Initialize()
    {
        RequestedThemeVariant = ThemeVariant.Light;
        Styles.Add(new FluentTheme());
        Styles.Add(new MillworkTheme());
        Styles.Add(Demo.CreateLook());
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = new Window { Title = Demo.GetType().Namespace, Width = Demo.WindowSize.Width, Height = Demo.WindowSize.Height, Content = Demo.CreateView() };
            if (Demo.HasTitleBar) { window.ExtendClientAreaToDecorationsHint = true; window.ExtendClientAreaChromeHints = Avalonia.Platform.ExtendClientAreaChromeHints.NoChrome; }
            desktop.MainWindow = window;
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime single) single.MainView = Demo.CreateView();
        base.OnFrameworkInitializationCompleted();
    }

    public static AppBuilder Configure(string? name)
    {
        Demo = DemoApp.Load(name);
        return AppBuilder.Configure<GalleryApplication>().With(new FontManagerOptions { DefaultFamilyName = Demo.Font });
    }
}
