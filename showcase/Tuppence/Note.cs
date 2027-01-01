using System.Globalization;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Millwork;

namespace Tuppence;

/// <summary>
/// Money, drawn the way banknotes are. The rosettes are worked out from the amount, so no two amounts look alike, and a
/// note that is still being saved for is only printed as far as the money goes.
/// </summary>
public sealed class Note : Control
{
    public static readonly StyledProperty<double> AmountProperty = AvaloniaProperty.Register<Note, double>(nameof(Amount));
    public static readonly StyledProperty<double> PrintedProperty = AvaloniaProperty.Register<Note, double>(nameof(Printed), 1);
    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<Note, string>(nameof(Title), "");
    public static readonly StyledProperty<string> LineProperty = AvaloniaProperty.Register<Note, string>(nameof(Line), "");
    public static readonly StyledProperty<IBrush> InkProperty = AvaloniaProperty.Register<Note, IBrush>(nameof(Ink), new ImmutableSolidColorBrush(Color.Parse("#D6337C")));
    public static readonly StyledProperty<IBrush> SecondInkProperty = AvaloniaProperty.Register<Note, IBrush>(nameof(SecondInk), new ImmutableSolidColorBrush(Color.Parse("#0E7C7B")));
    public static readonly StyledProperty<double> GlintProperty = AvaloniaProperty.Register<Note, double>(nameof(Glint), .35);
    static Note() => AffectsRender<Note>(AmountProperty, PrintedProperty, TitleProperty, LineProperty, InkProperty, SecondInkProperty, GlintProperty);

    public double Amount { get => GetValue(AmountProperty); set => SetValue(AmountProperty, value); }
    /// <summary>How much of the note is printed, from 0 to 1.</summary>
    public double Printed { get => GetValue(PrintedProperty); set => SetValue(PrintedProperty, value); }
    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string Line { get => GetValue(LineProperty); set => SetValue(LineProperty, value); }
    public IBrush Ink { get => GetValue(InkProperty); set => SetValue(InkProperty, value); }
    public IBrush SecondInk { get => GetValue(SecondInkProperty); set => SetValue(SecondInkProperty, value); }
    /// <summary>Where the light falls on the foil strip.</summary>
    public double Glint { get => GetValue(GlintProperty); set => SetValue(GlintProperty, value); }

    public Note() => Transitions = [new DoubleTransition { Property = AmountProperty, Duration = TimeSpan.FromSeconds(.9), Easing = new CubicEaseOut() }, new DoubleTransition { Property = PrintedProperty, Duration = TimeSpan.FromSeconds(.9), Easing = new CubicEaseOut() }];
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); if (MillworkPreferences.GetReduceMotion(this)) Transitions = null; }
    protected override void OnPointerMoved(Avalonia.Input.PointerEventArgs e) { base.OnPointerMoved(e); Glint = e.GetPosition(this).X / Math.Max(1, Bounds.Width); }

    private static readonly IBrush Plum = new ImmutableSolidColorBrush(Color.Parse("#35103F")), Blank = new ImmutableSolidColorBrush(Color.Parse("#F1FAF3")), Edge = new ImmutableSolidColorBrush(Color.Parse("#A9CDB6"));
    private static readonly IBrush Paper = new LinearGradientBrush { StartPoint = new(0, 0, RelativeUnit.Relative), EndPoint = new(1, 1, RelativeUnit.Relative), GradientStops = [new(Color.Parse("#F2FBF1"), 0), new(Color.Parse("#FBE3EC"), .42), new(Color.Parse("#E9F3D5"), .72), new(Color.Parse("#CDEBE3"), 1)] }.ToImmutable();
    private readonly Dictionary<string, StreamGeometry> _known = [];

    /// <summary>One closed line that swings round a center many times.</summary>
    private StreamGeometry Rosette(double radius, int petals, double depth, int turns, double lean)
    {
        var key = FormattableString.Invariant($"{radius:0} {petals} {depth:0.00} {turns} {lean:0.00}"); if (_known.TryGetValue(key, out var known)) return known;
        if (_known.Count > 60) _known.Clear();
        var line = new StreamGeometry(); var steps = turns * 120;
        using (var pen = line.Open())
            for (var i = 0; i <= steps; i++)
            {
                var a = i / 120d * Math.PI * 2; var r = radius * (1 - depth + depth * Math.Cos(a * (petals + lean / turns)) * (.72 + .28 * Math.Cos(a * 3 / turns)));
                var p = new Point(Math.Cos(a) * r, Math.Sin(a) * r); if (i == 0) pen.BeginFigure(p, false); else pen.LineTo(p);
            }
        return _known[key] = line;
    }

    private void Rose(DrawingContext c, Point at, double radius, IBrush ink, IBrush second, int seed)
    {
        var petals = 5 + seed % 8; var turns = 9 + seed % 3; using var _ = c.PushTransform(Matrix.CreateTranslation(at.X, at.Y));
        c.DrawGeometry(null, new Pen(second, .7), Rosette(radius, petals, .2, turns, 1)); c.DrawGeometry(null, new Pen(ink, .7), Rosette(radius * .78, petals + 3, .34, turns, 1));
        c.DrawGeometry(null, new Pen(second, .7), Rosette(radius * .42, petals + 1, .5, 7, 1)); c.DrawEllipse(null, new Pen(ink, 1.1), default, radius * 1.03, radius * 1.03);
    }

    private static void Waves(DrawingContext c, Rect box, IBrush ink, int count, double swing, double phase)
    {
        var pen = new Pen(ink, .6);
        for (var k = 0; k < count; k++)
        {
            var line = new StreamGeometry(); var part = k / (double)(count - 1);
            using (var g = line.Open()) for (var x = box.Left; x <= box.Right + 4; x += 5) { var t = (x - box.Left) / box.Width; var y = box.Center.Y + (part - .5) * box.Height * (.55 + .45 * Math.Cos(t * Math.PI * 4 + phase)) + Math.Sin(t * Math.PI * 6 + part * 4 + phase) * swing; if (x == box.Left) g.BeginFigure(new Point(x, y), false); else g.LineTo(new Point(x, y)); }
            c.DrawGeometry(null, pen, line);
        }
    }

    private static FormattedText Words(string text, double size, FontWeight weight, IBrush brush) => new(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(FontFamily.Parse("avares://Tuppence/Assets/Fonts#Gabarito"), weight: weight), size, brush);

    public override void Render(DrawingContext c)
    {
        var all = new Rect(Bounds.Size); if (all.Width <= 0) return; var small = all.Height < 140; var shape = new RoundedRect(all.Deflate(.5), small ? 14 : 18);
        var pence = (int)Math.Round(Amount * 100); var pounds = "£" + (pence / 100).ToString("#,0"); var rest = "." + (pence % 100).ToString("00");
        c.DrawRectangle(Blank, new Pen(Edge, 1, new DashStyle([4, 3], 0)), shape);
        using (c.PushClip(shape)) using (c.PushClip(new Rect(0, 0, all.Width * Math.Clamp(Printed, 0, 1), all.Height)))
        {
            c.FillRectangle(Paper, all);
            using (c.PushOpacity(.5)) { Waves(c, new Rect(0, all.Height * .1, all.Width, all.Height * .8), SecondInk, small ? 16 : 26, all.Height * .05, pence * .001); Waves(c, new Rect(0, all.Height * .3, all.Width, all.Height * .5), Ink, small ? 9 : 14, all.Height * .09, 2 + pence * .0013); }
            var big = small ? all.Height * .56 : all.Height * .5;
            using (c.PushOpacity(.9)) { Rose(c, new Point(small ? all.Width - big * .7 : all.Width * .79, all.Height * (small ? .5 : .46)), big, Ink, SecondInk, pence); if (!small) Rose(c, new Point(all.Width * .5, all.Height * .96), all.Height * .2, SecondInk, Ink, pence / 7 + 3); }
            if (!small)
            {
                // The foil strip. It moves with the pointer, as foil does when you tilt a note.
                var strip = new Rect(all.Width * .565, 0, 15, all.Height); var foil = new LinearGradientBrush { StartPoint = new(0, Glint - .6, RelativeUnit.Relative), EndPoint = new(.6, Glint + .7, RelativeUnit.Relative), GradientStops = [new(Color.Parse("#F7C9DD"), 0), new(Color.Parse("#FFF3B8"), .25), new(Color.Parse("#A7F0DC"), .45), new(Colors.White, .52), new(Color.Parse("#B7CCFF"), .62), new(Color.Parse("#EBB8F2"), 1)] };
                c.FillRectangle(foil, strip); for (var y = 6 + Glint * 12; y < all.Height; y += 26) { var mark = Words("2p", 9.5, FontWeight.ExtraBold, new ImmutableSolidColorBrush(Color.Parse("#35103F"), .45)); c.DrawText(mark, new Point(strip.Center.X - mark.Width / 2, y)); }
            }
        }
        if (small)
        {
            var title = Words(Title, 18.5, FontWeight.ExtraBold, Plum); c.DrawText(title, new Point(18, 16)); c.DrawText(Words(Line, 14, FontWeight.Normal, Plum), new Point(18, 18 + title.Height));
            c.DrawText(Words(pounds + (pence % 100 == 0 ? "" : rest), 25, FontWeight.ExtraBold, Plum), new Point(18, all.Height - 43));
        }
        else
        {
            c.DrawText(Words(Title, 16, FontWeight.SemiBold, Plum), new Point(20, 17));
            var whole = Words(pounds, 66, FontWeight.ExtraBold, Plum); var y = all.Height * .5 - whole.Height * .5; c.DrawText(whole, new Point(18, y)); c.DrawText(Words(rest, 30, FontWeight.ExtraBold, Plum), new Point(19 + whole.WidthIncludingTrailingWhitespace, y + 12));
            c.DrawText(Words(Line, 13.5, FontWeight.Normal, Plum), new Point(20, all.Height - 35)); var serial = Words($"IDA {pence:000 000}", 12.5, FontWeight.SemiBold, Plum); using (c.PushOpacity(.82)) c.DrawRectangle(Blank, null, new RoundedRect(new Rect(all.Width - serial.Width - 25, all.Height - 30, serial.Width + 14, serial.Height + 5), 6)); c.DrawText(serial, new Point(all.Width - serial.Width - 18, all.Height - 27));
        }
        c.DrawRectangle(null, new Pen(Edge, 1), shape);
    }
    protected override Size MeasureOverride(Size available) => new(double.IsInfinity(available.Width) ? 350 : available.Width, 0);
}
