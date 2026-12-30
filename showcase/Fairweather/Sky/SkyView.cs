using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using AvaloniaControls.Kit;
using SkiaSharp;

namespace Fairweather.Sky;

/// <summary>
/// The live sky. It eases toward <see cref="Weather.Current"/>, draws the current word between two
/// layers of cloud, and lets people drag the sun to change the time of day.
/// </summary>
public sealed class SkyView : Control
{
    public static readonly StyledProperty<string> WordProperty = AvaloniaProperty.Register<SkyView, string>(nameof(Word), "");
    public static readonly StyledProperty<bool> IsHeroProperty = AvaloniaProperty.Register<SkyView, bool>(nameof(IsHero), true);
    /// <summary>Where the word may be drawn. The shell keeps this clear of its own panels.</summary>
    public static readonly StyledProperty<Rect> WordAreaProperty = AvaloniaProperty.Register<SkyView, Rect>(nameof(WordArea));
    /// <summary>Nothing below this is visible, so nothing below it is drawn.</summary>
    public static readonly StyledProperty<double> StripProperty = AvaloniaProperty.Register<SkyView, double>(nameof(Strip));
    public static readonly StyledProperty<double> HorizonProperty = AvaloniaProperty.Register<SkyView, double>(nameof(Horizon), double.PositiveInfinity);

    public string Word { get => GetValue(WordProperty); set => SetValue(WordProperty, value); }
    public bool IsHero { get => GetValue(IsHeroProperty); set => SetValue(IsHeroProperty, value); }
    public Rect WordArea { get => GetValue(WordAreaProperty); set => SetValue(WordAreaProperty, value); }
    /// <summary>A strip at the left, such as a rail, that shows sky all the way down.</summary>
    public double Strip { get => GetValue(StripProperty); set => SetValue(StripProperty, value); }
    public double Horizon { get => GetValue(HorizonProperty); set => SetValue(HorizonProperty, value); }

    private readonly Weather _weather = Weather.Current;
    private readonly SkyPainter _painter = new();
    private readonly Random _random = new(7);
    private TimeSpan? _last;
    private double _time, _drift, _flash, _nextStrike = 2, _wait;
    private int _boltSeed;
    private bool _attached, _draggingSun;
    private double _hour, _cloud, _rain, _snow, _wind, _thunder, _fog, _aurora, _rainbow;
    private double _wordAge = 1;
    private string _shownWord = "";

    static SkyView() => AffectsRender<SkyView>(WordProperty, IsHeroProperty, WordAreaProperty, HorizonProperty, StripProperty);

    public SkyView()
    {
        Snap();
        _weather.Struck += (_, _) => Strike();
    }

    /// <summary>Jumps to the requested weather without easing, for a first frame or a still image.</summary>
    public void Snap()
    {
        (_hour, _cloud, _rain, _snow, _wind) = (_weather.Hour, _weather.Cloud, _weather.Rain, _weather.Snow, _weather.Wind);
        (_thunder, _fog, _aurora, _rainbow) = (_weather.Thunder, _weather.Fog, _weather.Aurora, _weather.Rainbow);
        _shownWord = Word; _wordAge = 1;
        InvalidateVisual();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == WordProperty) { _wordAge = _attached && !IsStill ? 0 : 1; _shownWord = Word; }
    }

    private bool IsStill => _weather.IsPaused || KitPreferences.GetReduceMotion(this);

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _attached = true; _last = null;
        TopLevel.GetTopLevel(this)?.RequestAnimationFrame(OnFrame);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { _attached = false; base.OnDetachedFromVisualTree(e); }

    private void OnFrame(TimeSpan now)
    {
        if (!_attached) return;
        var elapsed = Math.Min(.1, (now - (_last ?? now)).TotalSeconds);
        _last = now;
        _wait += elapsed;
        // Clouds do not need sixty frames a second; the rest of the app does.
        if (_wait >= 1 / 31d) { Step(_wait); _wait = 0; }
        TopLevel.GetTopLevel(this)?.RequestAnimationFrame(OnFrame);
    }

    /// <summary>Moves the sky on by some seconds.</summary>
    public void Step(double seconds)
    {
        var ease = _draggingSun ? 1 : 1 - Math.Exp(-seconds * 2.6);
        double To(double from, double to) => Math.Abs(to - from) < .0005 ? to : from + (to - from) * ease;
        // The short way round the clock, so 23:00 to 01:00 does not replay the day.
        var hours = ((_weather.Hour - _hour + 36) % 24) - 12;
        var before = (_hour, _cloud, _rain, _snow, _thunder, _fog, _aurora, _rainbow);
        _hour = Math.Abs(hours) < .002 ? _weather.Hour : (_hour + hours * ease + 24) % 24;
        _cloud = To(_cloud, _weather.Cloud); _rain = To(_rain, _weather.Rain); _snow = To(_snow, _weather.Snow);
        _wind = To(_wind, _weather.Wind); _thunder = To(_thunder, _weather.Thunder); _fog = To(_fog, _weather.Fog);
        _aurora = To(_aurora, _weather.Aurora); _rainbow = To(_rainbow, _weather.Rainbow);
        var moved = before != (_hour, _cloud, _rain, _snow, _thunder, _fog, _aurora, _rainbow);
        if (IsStill)
        {
            _flash = 0; _wordAge = 1;
            if (moved) InvalidateVisual();
            return;
        }

        _time += seconds;
        _drift += seconds * (.012 + _wind * _wind * .22);
        _flash = Math.Max(0, _flash - seconds * 2.4);
        _wordAge = Math.Min(1, _wordAge + seconds * 1.5);
        if (_thunder > .25 && (_nextStrike -= seconds) < 0) { Strike(); _nextStrike = 1.5 + _random.NextDouble() * (7 - _thunder * 5); }
        if (Horizon > 2) InvalidateVisual();
    }

    private void Strike()
    {
        if (IsStill) return;
        _flash = 1; _boltSeed = _random.Next(); InvalidateVisual();
    }

    public static bool IsNight(double hour) => hour is < 5.4 or > 19.9;

    internal static float StarsAt(double hour, double gloom) => (float)(Math.Clamp((hour < 12 ? 6.4 - hour : hour - 18.8) / 1.6, 0, 1) * (1 - gloom));

    /// <summary>The sun crosses from dawn to dusk; the moon takes the same path overnight.</summary>
    internal static Point SunAt(double hour)
    {
        var t = IsNight(hour) ? ((hour + 24 - 19.9) % 24) / 9.5 : (hour - 5.4) / 14.5;
        return new(.08 + t * .84, .80 - Math.Sin(t * Math.PI) * .64);
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (e.Handled || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        _draggingSun = true; e.Pointer.Capture(this); DragSun(e.GetPosition(this)); e.Handled = true;
    }

    protected override void OnPointerMoved(PointerEventArgs e) { base.OnPointerMoved(e); if (_draggingSun) DragSun(e.GetPosition(this)); }
    protected override void OnPointerReleased(PointerReleasedEventArgs e) { base.OnPointerReleased(e); _draggingSun = false; }
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e) { base.OnPointerCaptureLost(e); _draggingSun = false; }

    private void DragSun(Point at)
    {
        // The left and right edges run into the night, so one drag can reach any hour.
        var x = Math.Clamp(at.X / Math.Max(1, Bounds.Width), 0, 1);
        _weather.Hour = Math.Round((3.5 + x * 18.4) * 20) / 20;
    }

    public override void Render(DrawingContext context)
    {
        // Transparent, so the empty sky takes the drag.
        context.FillRectangle(Brushes.Transparent, new Rect(Bounds.Size));
        var gloom = Weather.GloomOf(_cloud, _rain, _snow, _thunder, _rainbow);
        var height = Math.Max(1, Math.Min(Bounds.Height, Horizon));
        if (Bounds.Width < 2 || (height < 2 && Strip < 1)) return;
        var night = IsNight(_hour);
        context.Custom(new SkyOperation(new Rect(Bounds.Size), _painter, new SkyFrame(
            (float)Bounds.Width, (float)Bounds.Height, (float)height, (float)_time, (float)_drift, (float)_cloud, (float)gloom, (float)_rain, (float)_snow, (float)_wind,
            (float)_fog, (float)_aurora, (float)_rainbow, StarsAt(_hour, gloom),
            (float)_flash, _boltSeed, night, SunAt(_hour), SkyTones.At(_hour, gloom, _weather.Sunset), _shownWord, IsHero, WordArea, (float)_wordAge, _weather.Detail) { Strip = (float)Strip }));
    }
}

/// <summary>Everything the render thread needs for one frame. Never touches the live objects.</summary>
public sealed record SkyFrame(float Width, float Height, float Visible, float Time, float Drift, float Cloud, float Gloom, float Rain, float Snow, float Wind, float Fog,
    float Aurora, float Rainbow, float Stars, float Flash, int BoltSeed, bool IsNight, Point Sun, SkyTones Tones, string Word, bool IsHero, Rect WordArea, float WordAge, SkyDetail Detail)
{
    public float Strip { get; init; }

    /// <summary>A still of a recipe, without a word.</summary>
    public static SkyFrame For(WeatherRecipe r, float width, float height, float seed)
    {
        var gloom = Weather.GloomOf(r.Cloud, r.Rain, r.Snow, r.Thunder, r.Rainbow);
        return new(width, height, height, seed, seed * .37f, (float)r.Cloud, (float)gloom, (float)r.Rain, (float)r.Snow, (float)r.Wind, (float)r.Fog, (float)r.Aurora, (float)r.Rainbow,
            SkyView.StarsAt(r.Hour, gloom), 0, 0, SkyView.IsNight(r.Hour), SkyView.SunAt(r.Hour), SkyTones.At(r.Hour, gloom, r.Sunset), "", true, default, 1, SkyDetail.Full);
    }
}

internal sealed class SkyOperation(Rect bounds, SkyPainter painter, SkyFrame frame) : ICustomDrawOperation
{
    public Rect Bounds => bounds;
    public bool HitTest(Point p) => false;
    public bool Equals(ICustomDrawOperation? other) => false;
    public void Dispose() { }

    public void Render(ImmediateDrawingContext context)
    {
        if (context.TryGetFeature<ISkiaSharpApiLeaseFeature>() is not { } feature) return;
        using var lease = feature.Lease();
        painter.Draw(lease.SkCanvas, lease.GrContext, frame);
    }
}
