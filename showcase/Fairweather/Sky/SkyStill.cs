using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;

namespace Fairweather.Sky;

/// <summary>A small photograph of a weather recipe. Painted once, off the UI thread, and then shared.</summary>
public sealed class SkyStill : Control
{
    public static readonly StyledProperty<WeatherRecipe?> RecipeProperty = AvaloniaProperty.Register<SkyStill, WeatherRecipe?>(nameof(Recipe));
    public static readonly StyledProperty<CornerRadius> CornerRadiusProperty = Border.CornerRadiusProperty.AddOwner<SkyStill>();
    /// <summary>Moves the clouds along, so two pictures of one recipe differ.</summary>
    public static readonly StyledProperty<double> SeedProperty = AvaloniaProperty.Register<SkyStill, double>(nameof(Seed), 12);
    // A browser has one slow thread for this, and clouds are soft enough to be stretched.
    private static readonly int PixelWidth = OperatingSystem.IsBrowser() ? 220 : 400, PixelHeight = OperatingSystem.IsBrowser() ? 143 : 260;
    private static readonly Dictionary<(WeatherRecipe, double), Task<Bitmap>> Album = [];
    private Bitmap? _picture;

    static SkyStill() => AffectsRender<SkyStill>(CornerRadiusProperty);

    public WeatherRecipe? Recipe { get => GetValue(RecipeProperty); set => SetValue(RecipeProperty, value); }
    public CornerRadius CornerRadius { get => GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
    public double Seed { get => GetValue(SeedProperty); set => SetValue(SeedProperty, value); }

    /// <summary>Paint on the calling thread. For still images, where nothing waits for a background task.</summary>
    public static bool PaintImmediately { get; set; }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == RecipeProperty || change.Property == SeedProperty) _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        if (Recipe is not { } recipe) { _picture = null; InvalidateVisual(); return; }
        var key = (recipe, Seed);
        if (!Album.TryGetValue(key, out var pending))
            Album[key] = pending = PaintImmediately ? Task.FromResult(Paint(recipe, Seed)) : Task.Factory.StartNew(() => Paint(recipe, key.Seed), CancellationToken.None,
                TaskCreationOptions.PreferFairness, TaskScheduler.Default); // In turn, so the picture asked for first comes first.
        var picture = await pending;
        if (Recipe != recipe) return;
        _picture = picture;
        if (Dispatcher.UIThread.CheckAccess()) InvalidateVisual(); else Dispatcher.UIThread.Post(InvalidateVisual);
    }

    private static Bitmap Paint(WeatherRecipe r, double seed)
    {
        var frame = SkyFrame.For(r, PixelWidth, PixelHeight, (float)seed);
        var back = SkySoftware.Fill(frame, 0, .8f, PixelWidth, PixelHeight, PixelHeight);
        var front = SkySoftware.Fill(frame, 1, .8f, PixelWidth, PixelHeight, PixelHeight);
        for (var i = 0; i < back.Length; i += 4)
        {
            var keep = 255 - front[i + 3];
            for (var c = 0; c < 3; c++) back[i + c] = (byte)(front[i + c] + back[i + c] * keep / 255);
        }
        unsafe
        {
            fixed (byte* pixels = back)
                return new Bitmap(PixelFormat.Rgba8888, AlphaFormat.Opaque, (nint)pixels, new PixelSize(PixelWidth, PixelHeight), new Vector(96, 96), PixelWidth * 4);
        }
    }

    /// <summary>The picture's colors without its clouds, to look at until it is painted.</summary>
    private static LinearGradientBrush PlainSky(WeatherRecipe r)
    {
        var tones = SkyTones.At(r.Hour, Weather.GloomOf(r.Cloud, r.Rain, r.Snow, r.Thunder, r.Rainbow), r.Sunset);
        static Color Tone(Vec3 v) => Color.FromRgb((byte)(Math.Clamp(v.X, 0, 1) * 255), (byte)(Math.Clamp(v.Y, 0, 1) * 255), (byte)(Math.Clamp(v.Z, 0, 1) * 255));
        return new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative), EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
            GradientStops = { new GradientStop(Tone(tones.Zenith), 0), new GradientStop(Tone(tones.Mid), .5), new GradientStop(Tone(tones.Horizon), 1) },
        };
    }

    public override void Render(DrawingContext context)
    {
        var bounds = new Rect(Bounds.Size);
        if (bounds.Width < 1 || bounds.Height < 1) return;
        if (_picture is null) { if (Recipe is { } waiting) context.DrawRectangle(PlainSky(waiting), null, new RoundedRect(bounds, CornerRadius)); return; }
        var size = _picture.Size; var scale = Math.Max(bounds.Width / size.Width, bounds.Height / size.Height);
        var crop = new Rect(size).CenterRect(new Rect(0, 0, bounds.Width / scale, bounds.Height / scale));
        using (context.PushClip(new RoundedRect(bounds, CornerRadius)))
        using (context.PushRenderOptions(new RenderOptions { BitmapInterpolationMode = BitmapInterpolationMode.MediumQuality }))
            context.DrawImage(_picture, crop, bounds);
    }
}
