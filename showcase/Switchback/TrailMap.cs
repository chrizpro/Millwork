using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;

namespace Switchback;

/// <summary>The map of a trail, with the walker on it.</summary>
public sealed class TrailMap : Control
{
    public static readonly StyledProperty<Trail?> TrailProperty = AvaloniaProperty.Register<TrailMap, Trail?>(nameof(Trail));
    public static readonly StyledProperty<double> AtProperty = AvaloniaProperty.Register<TrailMap, double>(nameof(At), double.NaN);
    public static readonly StyledProperty<bool> FollowsProperty = AvaloniaProperty.Register<TrailMap, bool>(nameof(Follows));
    public static readonly StyledProperty<CornerRadius> CornerRadiusProperty = Border.CornerRadiusProperty.AddOwner<TrailMap>();
    static TrailMap() => AffectsRender<TrailMap>(TrailProperty, AtProperty, FollowsProperty, CornerRadiusProperty);

    public Trail? Trail { get => GetValue(TrailProperty); set => SetValue(TrailProperty, value); }
    /// <summary>Where the walker is, from 0 to 1. <see cref="double.NaN"/> when nobody is walking.</summary>
    public double At { get => GetValue(AtProperty); set => SetValue(AtProperty, value); }
    /// <summary>Comes closer and keeps the walker in the middle.</summary>
    public bool Follows { get => GetValue(FollowsProperty); set => SetValue(FollowsProperty, value); }
    public CornerRadius CornerRadius { get => GetValue(CornerRadiusProperty); set => SetValue(CornerRadiusProperty, value); }

    private static readonly IBrush Blaze = new SolidColorBrush(Color.Parse("#FFC72C")), Ink = new SolidColorBrush(Color.Parse("#12372A")), Brown = new SolidColorBrush(Color.Parse("#9A7443"));

    public override void Render(DrawingContext c)
    {
        if (Trail is not { } trail || Bounds.Width <= 0) return;
        var land = trail.Terrain; var size = Math.Max(Bounds.Width, Bounds.Height / Terrain.Tall) * (Follows ? 2.1 : 1);
        Point middle;
        if (Follows && !double.IsNaN(At)) middle = land.At(At); else { var box = Around(land.Way); middle = box.Center; if (!Follows) size = Math.Max(size, Math.Min(Bounds.Width * .74 / box.Width, Bounds.Height * .66 / box.Height)); }
        double Keep(double at, double view, double all) => Math.Clamp(at * size - view / 2, 0, Math.Max(0, all * size - view));
        var shift = new Vector(Keep(middle.X, Bounds.Width, 1), Keep(middle.Y, Bounds.Height, Terrain.Tall)); Point On(Point p) => new Point(p.X * size, p.Y * size) - shift;
        using var _ = c.PushClip(new RoundedRect(new Rect(Bounds.Size), CornerRadius));
        using (c.PushRenderOptions(new RenderOptions { BitmapInterpolationMode = BitmapInterpolationMode.HighQuality })) c.DrawImage(land.Ground, new Rect(new Point(-shift.X, -shift.Y), new Size(size, size * Terrain.Tall)));
        var unit = 1000 / size; var (thin, thick) = land.Lines;
        using (c.PushTransform(Matrix.CreateScale(size / 1000, size / 1000) * Matrix.CreateTranslation(-shift.X, -shift.Y)))
        {
            using (c.PushOpacity(.5)) c.DrawGeometry(null, new Pen(Brown, .8 * unit), thin);
            using (c.PushOpacity(.75)) c.DrawGeometry(null, new Pen(Brown, 1.5 * unit), thick);
        }
        StreamGeometry Path(double from, double to) { var line = new StreamGeometry(); using var pen = line.Open(); pen.BeginFigure(On(land.At(from)), false); for (var t = from + .004; t < to; t += .004) pen.LineTo(On(land.At(t))); pen.LineTo(On(land.At(to))); pen.EndFigure(false); return line; }
        var whole = Path(0, 1); c.DrawGeometry(null, new Pen(Ink, 8, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), whole); c.DrawGeometry(null, new Pen(Blaze, 4.5, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), whole);
        if (Follows && At > .005) c.DrawGeometry(null, new Pen(Brushes.White, 4.5, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), Path(0, At));
        foreach (var stop in trail.Stops) { var p = On(land.At(stop.At)); c.DrawEllipse(Brushes.White, new Pen(Ink, 3), p, 6.5, 6.5); }
        if (!double.IsNaN(At)) { var p = On(land.At(At)); using (c.PushOpacity(.25)) c.DrawEllipse(Ink, null, p, 22, 22); c.DrawEllipse(Blaze, new Pen(Ink, 4), p, 11, 11); }
    }

    private static Rect Around(Point[] way) { var (l, t, r, b) = (way.Min(p => p.X), way.Min(p => p.Y), way.Max(p => p.X), way.Max(p => p.Y)); return new Rect(l, t, Math.Max(.05, r - l), Math.Max(.05, b - t)); }
}

/// <summary>Contour lines alone, as a pattern for the green parts of the app.</summary>
public sealed class Contours : Control
{
    public static readonly StyledProperty<Terrain?> TerrainProperty = AvaloniaProperty.Register<Contours, Terrain?>(nameof(Terrain));
    public static readonly StyledProperty<IBrush?> StrokeProperty = AvaloniaProperty.Register<Contours, IBrush?>(nameof(Stroke));
    static Contours() { AffectsRender<Contours>(TerrainProperty, StrokeProperty); ClipToBoundsProperty.OverrideDefaultValue<Contours>(true); IsHitTestVisibleProperty.OverrideDefaultValue<Contours>(false); }
    public Terrain? Terrain { get => GetValue(TerrainProperty); set => SetValue(TerrainProperty, value); }
    public IBrush? Stroke { get => GetValue(StrokeProperty); set => SetValue(StrokeProperty, value); }
    public override void Render(DrawingContext c)
    {
        if (Terrain is null) return; var scale = Math.Max(Bounds.Width, Bounds.Height / Terrain.Tall) / 1000 * 1.25;
        using var _ = c.PushTransform(Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(-Bounds.Width * .2, -Bounds.Height * .3)); c.DrawGeometry(null, new Pen(Stroke, 1.1 / scale), Terrain.Lines.Thin); c.DrawGeometry(null, new Pen(Stroke, 2 / scale), Terrain.Lines.Thick);
    }
}

/// <summary>Painted marks on a tree. One is an easy walk and three are a hard one.</summary>
public sealed class Blazes : Control
{
    public static readonly StyledProperty<int> CountProperty = AvaloniaProperty.Register<Blazes, int>(nameof(Count), 1);
    static Blazes() => AffectsRender<Blazes>(CountProperty);
    public int Count { get => GetValue(CountProperty); set => SetValue(CountProperty, value); }
    protected override Size MeasureOverride(Size available) => new(26, 16);
    public override void Render(DrawingContext c) { for (var i = 0; i < 3; i++) using (c.PushOpacity(i < Count ? 1 : .28)) c.DrawRectangle(i < Count ? new SolidColorBrush(Color.Parse("#FFC72C")) : Brushes.Gray, null, new RoundedRect(new Rect(i * 9, 0, 6.5, 16), 1.5)); }
}
