using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using Fairweather.Sky;

namespace Fairweather.Themes;

/// <summary>
/// Dresses Millwork to match the sky. It replaces Millwork's color, radius and spacing tokens in the
/// application's resources while the app runs, which restyles every control at once. The brushes
/// are the same objects throughout, so a change of mood is a fade rather than a jump.
/// </summary>
public sealed partial class Wardrobe : ObservableObject
{
    public static Wardrobe Current { get; } = new();

    [ObservableProperty] private bool _followsSky = true;
    [ObservableProperty] private Color? _accent;
    [ObservableProperty] private double _roundness = 1.35;
    [ObservableProperty] private bool _isDark;

    private readonly Dictionary<string, SolidColorBrush> _brushes = [];
    private readonly Dictionary<string, Color> _from = [], _to = [];
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(40) };
    private double _progress = 1;
    private Mood _mood = Mood.Golden;

    public event EventHandler? Changed;

    private Wardrobe() => _timer.Tick += (_, _) => Advance(.055);

    public Outfit Outfit => Outfit.For(_mood, Accent);

    /// <summary>One of the shared brushes. It changes color with the mood, so it can be kept.</summary>
    public IBrush Brush(string key) => _brushes[key];

    /// <summary>Starts dressing the application. Call once, before the first window.</summary>
    public void Attach(Application application)
    {
        _mood = Weather.Current.Mood;
        foreach (var (key, color) in Outfit.Tokens())
            application.Resources[key] = _brushes[key] = new SolidColorBrush(_to[key] = color);
        ApplyVariant();
        ApplyMetrics();
        Weather.Current.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName != nameof(Weather.Mood) || !FollowsSky) return;
            _mood = Weather.Current.Mood; Change();
        };
    }

    partial void OnFollowsSkyChanged(bool value) { if (value) { _mood = Weather.Current.Mood; Change(); } }
    partial void OnAccentChanged(Color? value) => Change();
    partial void OnRoundnessChanged(double value) => ApplyMetrics();

    private void Change()
    {
        foreach (var (key, color) in Outfit.Tokens()) { _from[key] = _brushes.TryGetValue(key, out var brush) ? brush.Color : color; _to[key] = color; }
        _progress = 0;
        ApplyVariant();
        _timer.Start();
        Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Finishes a fade at once, for still images.</summary>
    public void Settle() => Advance(1);

    private void Advance(double by)
    {
        _progress = Math.Min(1, _progress + by);
        var t = 1 - Math.Pow(1 - _progress, 3);
        foreach (var (key, brush) in _brushes)
            if (_from.TryGetValue(key, out var from) && _to.TryGetValue(key, out var to) && brush.Color != to) brush.Color = Outfit.Mix(from, to, t);
        if (_progress >= 1) _timer.Stop();
    }

    private void ApplyVariant()
    {
        IsDark = Outfit.IsDark;
        // Shadows and the base theme's own controls still come in two versions.
        if (Application.Current is { } app) app.RequestedThemeVariant = IsDark ? ThemeVariant.Dark : ThemeVariant.Light;
    }

    private void ApplyMetrics()
    {
        if (Application.Current is not { } app) return;
        foreach (var (key, size) in new[] { ("MillworkRadiusSm", 4d), ("MillworkRadiusMd", 10d), ("MillworkRadiusLg", 14d), ("MillworkRadiusXl", 20d) })
            app.Resources[key] = new CornerRadius(Math.Round(size * Roundness));
    }
}

/// <summary>One mood's colors. Everything else is mixed from these, so contrast stays predictable.</summary>
public sealed record Outfit(bool IsDark, Color Surface, Color Raised, Color Ink, Color Primary, Color OnPrimary, Color PrimaryText)
{
    private static Color C(uint rgb) => Color.FromUInt32(0xFF000000 | rgb);

    public static Outfit For(Mood mood, Color? accent)
    {
        var outfit = mood switch
        {
            Mood.Night => new Outfit(true, C(0x0C1130), C(0x171E48), C(0xEDF0FF), C(0xF6D568), C(0x1B1A35), C(0xF6D568)),
            Mood.Dawn => new Outfit(false, C(0xFBEFF3), C(0xFFFBFC), C(0x36193F), C(0xC02A64), C(0xFFFFFF), C(0xA81F55)),
            Mood.Day => new Outfit(false, C(0xE9F4FE), C(0xFDFEFF), C(0x0B2747), C(0x0B5FCB), C(0xFFFFFF), C(0x084FAC)),
            Mood.Golden => new Outfit(false, C(0xFDEBE4), C(0xFFFAF7), C(0x351A45), C(0x7A2C97), C(0xFFFFFF), C(0x6D2488)),
            Mood.Dusk => new Outfit(true, C(0x1C1338), C(0x2B1F52), C(0xFFF0F6), C(0xFF93A8), C(0x2D0F31), C(0xFFA3B5)),
            _ => new Outfit(true, C(0x19212C), C(0x25303E), C(0xEDF3F8), C(0xFFD84A), C(0x1C2430), C(0xFFD84A)),
        };
        if (accent is not { } a) return outfit;
        return outfit with { Primary = a, OnPrimary = Contrast(a, Colors.White) >= 4.2 ? Colors.White : C(0x16131F), PrimaryText = Readable(a, outfit.Raised, outfit.Ink) };
    }

    private static Color Readable(Color color, Color on, Color toward)
    {
        for (var i = 0; i < 12 && Contrast(color, on) < 4.6; i++) color = Mix(color, toward, .14);
        return color;
    }

    public static double Contrast(Color a, Color b)
    {
        static double L(Color c) { static double S(byte v) { var x = v / 255d; return x <= .03928 ? x / 12.92 : Math.Pow((x + .055) / 1.055, 2.4); } return .2126 * S(c.R) + .7152 * S(c.G) + .0722 * S(c.B); }
        var (x, y) = (L(a), L(b)); return (Math.Max(x, y) + .05) / (Math.Min(x, y) + .05);
    }

    public static Color Mix(Color a, Color b, double t) => Color.FromArgb(
        (byte)Math.Round(a.A + (b.A - a.A) * t), (byte)Math.Round(a.R + (b.R - a.R) * t), (byte)Math.Round(a.G + (b.G - a.G) * t), (byte)Math.Round(a.B + (b.B - a.B) * t));

    private static bool Apart(Color a, Color b) => Math.Abs(a.R - b.R) + Math.Abs(a.G - b.G) + Math.Abs(a.B - b.B) > 110;

    private static Color Fade(Color c, double alpha) => Color.FromArgb((byte)(alpha * 255), c.R, c.G, c.B);

    /// <summary>Every Millwork color token, in this outfit.</summary>
    public IEnumerable<(string Key, Color Color)> Tokens()
    {
        var step = IsDark ? Colors.White : Ink;
        yield return ("MillworkBrushSurface", Surface);
        yield return ("MillworkBrushSurfaceRaised", Raised);
        yield return ("MillworkBrushSurfaceSunken", Mix(Surface, Ink, .035));
        yield return ("MillworkBrushSurfaceVariant", Mix(Raised, Ink, .12));
        yield return ("MillworkBrushPopupBackground", IsDark ? Mix(Raised, Ink, .04) : Raised);
        yield return ("MillworkBrushOutline", Mix(Raised, Ink, .15));
        yield return ("MillworkBrushOutlineStrong", Mix(Raised, Ink, .32));
        yield return ("MillworkBrushPopupBorder", Mix(Raised, Ink, .14));
        yield return ("MillworkBrushForeground", Ink);
        yield return ("MillworkBrushForegroundMuted", Mix(Ink, Surface, .24));
        yield return ("MillworkBrushForegroundSubtle", Mix(Ink, Surface, .34));
        yield return ("MillworkBrushForegroundOnAccent", OnPrimary);
        yield return ("MillworkBrushPrimary", Primary);
        yield return ("MillworkBrushPrimaryHover", Mix(Primary, step, .12));
        yield return ("MillworkBrushPrimaryPressed", Mix(Primary, step, .24));
        yield return ("MillworkBrushPrimarySubtle", Mix(Raised, Primary, IsDark ? .18 : .12));
        yield return ("MillworkBrushPrimarySubtleHover", Mix(Raised, Primary, IsDark ? .26 : .19));
        yield return ("MillworkBrushPrimarySubtlePressed", Mix(Raised, Primary, IsDark ? .34 : .28));
        yield return ("MillworkBrushPrimaryText", PrimaryText);
        yield return ("MillworkBrushHover", Fade(Ink, .06));
        yield return ("MillworkBrushPressed", Fade(Ink, .12));
        yield return ("MillworkBrushScrim", Fade(Mix(Surface, Colors.Black, IsDark ? .3 : .55), .58));
        yield return ("MillworkBrushFocusRing", Mix(Primary, Raised, .2));
        yield return ("MillworkBrushSelectionRing", Primary);
        yield return ("MillworkBrushDisabledBackground", Mix(Surface, Ink, .08));
        yield return ("MillworkBrushDisabledForeground", Mix(Surface, Ink, .42));
        yield return ("MillworkBrushDisabledOutline", Mix(Surface, Ink, .1));
        yield return ("MillworkBrushSkeletonBase", Mix(Surface, Ink, .08));
        yield return ("MillworkBrushSkeletonHighlight", Mix(Surface, Raised, .8));
        // Not Millwork's: panels that let some sky through, and marks on them.
        yield return ("SkyPanel", Fade(Raised, IsDark ? .84 : .88));
        // Chart inks, chosen to stay apart from each other and from the accent in every mood.
        yield return ("SkyTeal", IsDark ? C(0x4FD1A5) : C(0x0B8A6A));
        // A pink accent, as at dawn and dusk, would swallow the rose, so violet stands in for it.
        var rose = IsDark ? C(0xFF7E9D) : C(0xD0305F);
        yield return ("SkyRose", Apart(rose, Primary) ? rose : IsDark ? C(0xB69CFF) : C(0x6B4FD0));
        yield return ("SkyBlue", IsDark ? C(0x7CB7FF) : C(0x2A78D6));
        yield return ("SkyAmber", IsDark ? C(0xFFB05C) : C(0xB86400));
        yield return ("SkyRail", Fade(Raised, IsDark ? .62 : .72));
    }
}
