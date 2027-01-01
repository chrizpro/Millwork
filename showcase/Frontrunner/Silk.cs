using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Frontrunner;

public enum Pattern { Plain, Hoops, Diamonds, Spots, Sash, Quarters, Chevron, Stars }

/// <summary>A jockey's jacket. Every site in the race wears its own, everywhere in the app.</summary>
public sealed class Silk : Control
{
    public static readonly StyledProperty<Runner?> RunnerProperty = AvaloniaProperty.Register<Silk, Runner?>(nameof(Runner));
    static Silk() { AffectsRender<Silk>(RunnerProperty); WidthProperty.OverrideDefaultValue<Silk>(34); HeightProperty.OverrideDefaultValue<Silk>(34); }
    public Runner? Runner { get => GetValue(RunnerProperty); set => SetValue(RunnerProperty, value); }

    // Drawn in a square of 48.
    private static readonly Geometry Body = Geometry.Parse("M17,7 Q24,12.5 31,7 L36,9 L35,43 L13,43 L12,9 Z");
    private static readonly Geometry Sleeves = Geometry.Parse("M12,8.6 L1.5,24 L10,31.5 L13.4,26.5 L14,10 Z M36,8.6 L46.5,24 L38,31.5 L34.6,26.5 L34,10 Z");
    private static readonly Geometry Outline = Geometry.Parse("M17,7 Q24,12.5 31,7 L36,8.6 L46.5,24 L38,31.5 L35,27 L35,43 L13,43 L13,27 L10,31.5 L1.5,24 L12,8.6 Z");
    private static readonly Geometry Star = Geometry.Parse("M0,-5 L1.5,-1.6 L5,-1.4 L2.3,0.9 L3.2,4.4 L0,2.4 L-3.2,4.4 L-2.3,0.9 L-5,-1.4 L-1.5,-1.6 Z");

    public override void Render(DrawingContext context) { if (Runner is { } runner) Draw(context, runner, new Rect(Bounds.Size)); }

    public static void Draw(DrawingContext c, Runner of, Rect box, bool edge = false)
    {
        var scale = Math.Min(box.Width, box.Height) / 48;
        using var _ = c.PushTransform(Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(box.Center.X - 24 * scale, box.Center.Y - 24 * scale));
        if (edge) c.DrawGeometry(null, new Pen(Brushes.White, 6, lineJoin: PenLineJoin.Round), Outline);
        c.DrawGeometry(of.Sleeve, null, Sleeves); c.DrawGeometry(of.Body, null, Body);
        using (c.PushGeometryClip(Body))
            switch (of.Pattern)
            {
                case Pattern.Hoops: for (var y = 14; y < 44; y += 12) c.FillRectangle(of.Trim, new Rect(10, y, 28, 6)); break;
                case Pattern.Sash: c.DrawLine(new Pen(of.Trim, 8), new Point(10, 8), new Point(38, 42)); break;
                case Pattern.Quarters: c.FillRectangle(of.Trim, new Rect(24, 4, 14, 21)); c.FillRectangle(of.Trim, new Rect(10, 25, 14, 20)); break;
                case Pattern.Chevron: for (var y = 14; y < 44; y += 13) c.DrawGeometry(null, new Pen(of.Trim, 5), Geometry.Parse($"M10,{y} L24,{y + 9} L38,{y}")); break;
                case Pattern.Spots: for (var y = 0; y < 4; y++) for (var x = 0; x < 3; x++) c.DrawEllipse(of.Trim, null, new Point(16.5 + x * 7.5 + y % 2 * 3.7, 14 + y * 8.4), 2.5, 2.5); break;
                case Pattern.Diamonds: for (var y = 0; y < 3; y++) for (var x = 0; x < 3; x++) { var (px, py) = (14 + x * 10, 13 + y * 13); c.DrawGeometry(of.Trim, null, Geometry.Parse($"M{px},{py - 6.5} L{px + 5},{py} L{px},{py + 6.5} L{px - 5},{py} Z")); } break;
                case Pattern.Stars: foreach (var (x, y, s) in new[] { (19.0, 19.0, 1.1), (29, 26, 1.3), (19, 35, 1.1) }) using (c.PushTransform(Matrix.CreateScale(s, s) * Matrix.CreateTranslation(x, y))) c.DrawGeometry(of.Trim, null, Star); break;
            }
        c.DrawGeometry(null, new Pen(new SolidColorBrush(Color.FromArgb(70, 10, 20, 30)), 1.4, lineJoin: PenLineJoin.Round), Outline);
    }
}
