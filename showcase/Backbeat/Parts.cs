using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Millwork.Controls;

namespace Backbeat;

/// <summary>The face of a knob: a ribbed cap with a painted line. It replaces the one in the theme of Millwork's Knob.</summary>
public sealed class Cap : DialGauge
{
    private static readonly IBrush Rim = new LinearGradientBrush { StartPoint = new(0, 0, RelativeUnit.Relative), EndPoint = new(0, 1, RelativeUnit.Relative), GradientStops = [new(Color.Parse("#4C4B47"), 0), new(Color.Parse("#1D1C1A"), 1)] };
    private static readonly IBrush Top = new LinearGradientBrush { StartPoint = new(.2, 0, RelativeUnit.Relative), EndPoint = new(.8, 1, RelativeUnit.Relative), GradientStops = [new(Color.Parse("#5B5A55"), 0), new(Color.Parse("#2E2D2A"), 1)] };
    private static readonly IBrush Shade = new SolidColorBrush(Color.FromArgb(48, 30, 28, 20)), Mark = new SolidColorBrush(Color.Parse("#77746B"));

    public override void Render(DrawingContext c)
    {
        var box = new Rect(Bounds.Size); c.DrawRectangle(Brushes.Transparent, null, box); var center = box.Center; var r = Math.Min(box.Width, box.Height) / 2; var cap = r * .72;
        Point At(double radius, double degrees) { var a = (degrees - 90) * Math.PI / 180; return new Point(center.X + Math.Cos(a) * radius, center.Y + Math.Sin(a) * radius); }
        for (var i = 0; i <= 10; i++) c.DrawLine(new Pen(i <= Fraction * 10 + .01 ? ValueBrush : Mark, i % 5 == 0 ? 2 : 1.3), At(r * .86, StartAngle + SweepAngle * i / 10), At(r * .99, StartAngle + SweepAngle * i / 10));
        c.DrawEllipse(Shade, null, center + new Vector(0, r * .12), cap * 1.02, cap * 1.02); c.DrawEllipse(Rim, null, center, cap, cap);
        var angle = StartAngle + SweepAngle * Fraction; for (var i = 0; i < 24; i++) c.DrawLine(new Pen(Shade, 1.6), At(cap * .84, angle + i * 15), At(cap, angle + i * 15));
        c.DrawEllipse(Top, null, center, cap * .8, cap * .8); c.DrawLine(new Pen(Brushes.White, Math.Max(2, r * .09), lineCap: PenLineCap.Round), At(cap * .32, angle), At(cap * .9, angle));
        if (FocusBrush is { } focus) c.DrawEllipse(null, new Pen(focus, 1.5), center, cap + 1.5, cap + 1.5);
    }
}

/// <summary>The display: tempo, name and the place in the bar.</summary>
public sealed class Display : Control
{
    private static readonly IBrush Glass = new SolidColorBrush(Color.Parse("#BCC9A4")), Ghost = new SolidColorBrush(Color.FromArgb(24, 25, 38, 20)), Ink = new SolidColorBrush(Color.Parse("#1C2A18"));
    private Machine? _machine;
    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e); if (_machine is not null) { _machine.Drawn -= InvalidateVisual; _machine.PropertyChanged -= Changed; }
        _machine = DataContext as Machine; if (_machine is not null) { _machine.Drawn += InvalidateVisual; _machine.PropertyChanged += Changed; }
    }
    private void Changed(object? sender, System.ComponentModel.PropertyChangedEventArgs e) => InvalidateVisual();

    private static void Write(DrawingContext c, string text, double size, Point at, IBrush ink, bool right = false)
    {
        var words = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(FontFamily.Parse("avares://Backbeat/Assets/Fonts#Doto"), weight: FontWeight.Black), size, ink); c.DrawText(words, new Point(right ? at.X - words.Width : at.X, at.Y));
    }

    public override void Render(DrawingContext c)
    {
        if (_machine is not { } m) return; var all = new Rect(Bounds.Size); c.DrawRectangle(new SolidColorBrush(Color.Parse("#2A2926")), null, new RoundedRect(all, 8)); var glass = all.Deflate(7); c.DrawRectangle(Glass, null, new RoundedRect(glass, 3));
        using var _ = c.PushClip(glass);
        Write(c, "888", 62, new Point(18, 6), Ghost); Write(c, m.TempoText.PadLeft(3), 62, new Point(18, 6), Ink); Write(c, "beats a min", 16, new Point(21, 72), Ink);
        Write(c, m.Message, 23, new Point(160, 16), Ink);
        for (var i = 0; i < 16; i++) { var box = new Rect(161 + i * 15 + i / 4 * 7, 53, 11, 11); c.FillRectangle(Ghost, box); if (m.Now == i) c.FillRectangle(Ink, box); else if (m.Tracks[0].Steps[i].IsOn) c.FillRectangle(Ink, box.Deflate(3.5)); }
        Write(c, $"{"ABCD"[Math.Max(0, m.Slot)]}  swing {m.Swing:0}  {m.Chosen.Name.ToLowerInvariant()}", 16, new Point(160, 72), Ink);
    }
}

/// <summary>
/// The last seconds of sound on the display. It is drawn thirty times a second, so the squares are one shape and not a
/// thousand: gray, then the black columns, then the lines between the squares.
/// </summary>
public sealed class Scope : Control
{
    private static readonly IBrush Glass = new SolidColorBrush(Color.Parse("#BCC9A4")), Ghost = new SolidColorBrush(Color.Parse("#ADBA96")), Ink = new SolidColorBrush(Color.Parse("#1C2A18"));
    private const double Cell = 4; private const int Half = 9;
    private Machine? _machine; private Geometry? _lines; private Size _size;
    public Scope() => IsHitTestVisible = false;
    protected override void OnDataContextChanged(EventArgs e) { base.OnDataContextChanged(e); if (_machine is not null) _machine.Moved -= InvalidateVisual; _machine = DataContext as Machine; if (_machine is not null) _machine.Moved += InvalidateVisual; }

    public override void Render(DrawingContext c)
    {
        if (_machine is not { } m || (int)Math.Min(64, Bounds.Width / Cell) is var many && many < 8) return; var row = Bounds.Height / (Half * 2 + 1); var wide = many * Cell; var left = Bounds.Width - wide; var middle = Bounds.Height / 2;
        c.FillRectangle(Ghost, new Rect(left, 0, wide, Bounds.Height)); var bars = new StreamGeometry();
        using (var g = bars.Open()) for (var i = 0; i < many; i++) { var tall = ((int)Math.Round(m.Wave[64 - many + i] * Half) + .5) * row; Box(g, new Rect(left + i * Cell, middle - tall, Cell, tall * 2)); }
        c.DrawGeometry(Ink, null, bars);
        if (_lines is null || _size != Bounds.Size)
        {
            _size = Bounds.Size; var lines = new StreamGeometry(); using (var g = lines.Open()) { for (var i = 1; i <= many; i++) Box(g, new Rect(left + i * Cell - 1, 0, 1, Bounds.Height)); }
            var across = new StreamGeometry(); using (var g = across.Open()) for (var y = 1; y <= Half * 2 + 1; y++) Box(g, new Rect(left, y * row - 1, wide, 1)); _lines = new GeometryGroup { Children = [lines, across], FillRule = FillRule.NonZero };
        }
        c.DrawGeometry(Glass, null, _lines);
    }
    private static void Box(StreamGeometryContext g, Rect r) { g.BeginFigure(r.TopLeft, true); g.LineTo(r.TopRight); g.LineTo(r.BottomRight); g.LineTo(r.BottomLeft); g.EndFigure(true); }
}
