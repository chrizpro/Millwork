using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Gallery;

/// <summary>A picture from the app's own assets. It fills its box and is cut around <see cref="Center"/>.</summary>
public sealed class Photo : Control
{
    public static readonly StyledProperty<string?> SourceProperty = AvaloniaProperty.Register<Photo, string?>(nameof(Source));
    public static readonly StyledProperty<CornerRadius> CornerRadiusProperty = Border.CornerRadiusProperty.AddOwner<Photo>();
    public static readonly StyledProperty<Point> CenterProperty = AvaloniaProperty.Register<Photo, Point>(nameof(Center), new(0.5, 0.5));
    public static readonly StyledProperty<double> ZoomProperty = AvaloniaProperty.Register<Photo, double>(nameof(Zoom), 1);

    private static readonly Dictionary<string, Bitmap> Known = [];

    static Photo() => AffectsRender<Photo>(SourceProperty, CornerRadiusProperty, CenterProperty, ZoomProperty);

    public string? Source { get => GetValue(SourceProperty); set => SetValue(SourceProperty, value); }
    public CornerRadius CornerRadius { get => GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }
    /// <summary>The part of the picture to keep in view, from 0,0 to 1,1.</summary>
    public Point Center { get => GetValue(CenterProperty); set => SetValue(CenterProperty, value); }
    public double Zoom { get => GetValue(ZoomProperty); set => SetValue(ZoomProperty, value); }

    /// <summary>Opens a picture once and keeps it. The name is a file in the Assets folder of the running app.</summary>
    public static Bitmap Open(string name)
    {
        if (Known.TryGetValue(name, out var bitmap)) return bitmap;
        using var stream = AssetLoader.Open(new Uri($"avares://{GalleryApplication.Demo.GetType().Assembly.GetName().Name}/Assets/{name}"));
        return Known[name] = new Bitmap(stream);
    }

    private static double Within(double value, double most) => Math.Max(0, Math.Min(value, most));

    public override void Render(DrawingContext context)
    {
        if (string.IsNullOrEmpty(Source) || Bounds.Width <= 0 || Bounds.Height <= 0) return;
        var bitmap = Open(Source); var size = bitmap.Size;
        var scale = Math.Max(Bounds.Width / size.Width, Bounds.Height / size.Height) * Zoom;
        var part = new Size(Bounds.Width / scale, Bounds.Height / scale);
        var from = new Rect(Within(size.Width * Center.X - part.Width / 2, size.Width - part.Width), Within(size.Height * Center.Y - part.Height / 2, size.Height - part.Height), part.Width, part.Height);
        using var clip = context.PushClip(new RoundedRect(new Rect(Bounds.Size), CornerRadius));
        context.DrawImage(bitmap, from, new Rect(Bounds.Size));
    }
}
