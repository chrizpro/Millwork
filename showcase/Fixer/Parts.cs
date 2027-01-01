using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Rendering.SceneGraph;
using Avalonia.Skia;
using SkiaSharp;

namespace Fixer;

/// <summary>What the easel shows: the print, the print next to the negative, or a test strip.</summary>
public enum EaselMode { Print, Compare, Strip }

/// <summary>A print on paper. The big one can be split, zoomed and cut into test strips, the small ones are only pictures.</summary>
public sealed class Easel : Control
{
    public static readonly StyledProperty<SKImage?> NegativeProperty = AvaloniaProperty.Register<Easel, SKImage?>(nameof(Negative));
    public static readonly StyledProperty<Recipe> RecipeProperty = AvaloniaProperty.Register<Easel, Recipe>(nameof(Recipe), Recipe.Plain);
    public static readonly StyledProperty<EaselMode> ModeProperty = AvaloniaProperty.Register<Easel, EaselMode>(nameof(Mode));
    public static readonly StyledProperty<IReadOnlyList<Recipe>?> StripsProperty = AvaloniaProperty.Register<Easel, IReadOnlyList<Recipe>?>(nameof(Strips));
    public static readonly StyledProperty<IReadOnlyList<string>?> StripLabelsProperty = AvaloniaProperty.Register<Easel, IReadOnlyList<string>?>(nameof(StripLabels));
    public static readonly StyledProperty<double> PaperProperty = AvaloniaProperty.Register<Easel, double>(nameof(Paper));
    public static readonly StyledProperty<double> ZoomProperty = AvaloniaProperty.Register<Easel, double>(nameof(Zoom), 1, coerce: (_, v) => Math.Clamp(v, 1, 4));
    public static readonly StyledProperty<bool> FillsProperty = AvaloniaProperty.Register<Easel, bool>(nameof(Fills));
    static Easel() => AffectsRender<Easel>(NegativeProperty, RecipeProperty, ModeProperty, StripsProperty, StripLabelsProperty, PaperProperty, ZoomProperty, FillsProperty);

    public SKImage? Negative { get => GetValue(NegativeProperty); set => SetValue(NegativeProperty, value); }
    public Recipe Recipe { get => GetValue(RecipeProperty); set => SetValue(RecipeProperty, value); }
    public EaselMode Mode { get => GetValue(ModeProperty); set => SetValue(ModeProperty, value); }
    public IReadOnlyList<Recipe>? Strips { get => GetValue(StripsProperty); set => SetValue(StripsProperty, value); }
    public IReadOnlyList<string>? StripLabels { get => GetValue(StripLabelsProperty); set => SetValue(StripLabelsProperty, value); }
    /// <summary>The white edge of the paper, in pixels. Zero shows the picture without paper.</summary>
    public double Paper { get => GetValue(PaperProperty); set => SetValue(PaperProperty, value); }
    public double Zoom { get => GetValue(ZoomProperty); set => SetValue(ZoomProperty, value); }
    /// <summary>Fills the box instead of keeping the shape of the photo.</summary>
    public bool Fills { get => GetValue(FillsProperty); set => SetValue(FillsProperty, value); }
    public event Action<int>? StripChosen;

    private (SKImage Of, int W, int H, double Turn, double Zoom, Point At) _key; private SKImage? _enlarged; private double _split = .5; private Point _at = new(.5, .5), _from; private Point? _last; private int _over = -1; private bool _isSplitting;

    private Rect Photo()
    {
        var box = new Rect(Bounds.Size); if (Fills || Negative is null) return box; var room = box.Deflate(Paper); var ratio = Lab.Ratio(Negative, Recipe); var wide = Math.Min(room.Width, room.Height * ratio); if (wide < 1) return default;
        return new Rect(Math.Round(room.Center.X - wide / 2), Math.Round(room.Center.Y - wide / ratio / 2), Math.Round(wide), Math.Round(wide / ratio));
    }

    public override void Render(DrawingContext c)
    {
        if (Negative is not { } negative) return; var photo = Photo(); if (photo.Width < 2) return; c.DrawRectangle(Brushes.Transparent, null, new Rect(Bounds.Size));
        var scale = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1; var key = (negative, (int)Math.Ceiling(photo.Width * scale), (int)Math.Ceiling(photo.Height * scale), Recipe.Turn, Zoom, _at);
        if (_enlarged is null || !_key.Equals(key)) { _key = key; _enlarged = Lab.Enlarge(negative, key.Item2, key.Item3, Recipe.Turn, Zoom, _at.X, _at.Y); }
        if (Paper > 0) c.DrawRectangle(new SolidColorBrush(Color.Parse("#F6F4EE")), null, new RoundedRect(photo.Inflate(Paper), 1.5), new BoxShadows(new BoxShadow { Blur = 34, OffsetY = 12, Color = Color.FromArgb(130, 0, 0, 0) }));
        var strips = Mode == EaselMode.Strip ? Strips : null; List<(Recipe, double, double)> parts = strips is not null ? [.. strips.Select((r, i) => (r, (double)i / strips.Count, (i + 1d) / strips.Count))] : Mode == EaselMode.Compare ? [(Recipe.Plain with { Cut = Recipe.Cut, Turn = Recipe.Turn }, 0, _split), (Recipe, _split, 1)] : [(Recipe, 0, 1)];
        c.Custom(new Exposing(photo, _enlarged, Fills ? [(Recipe with { Grain = Recipe.Grain * .35 }, 0, 1)] : parts, scale));

        if (strips is not null)
            for (var i = 0; i < strips.Count; i++)
            {
                var band = new Rect(photo.X + photo.Width * i / strips.Count, photo.Y, photo.Width / strips.Count, photo.Height); if (i > 0) c.DrawLine(new Pen(new SolidColorBrush(Color.FromArgb(120, 255, 255, 255))), band.TopLeft, band.BottomLeft);
                if (i == _over) c.DrawRectangle(null, new Pen(Brushes.White, 3), band.Deflate(1.5)); if (StripLabels is not { } labels) continue;
                var words = Words(labels[i], 14, Brushes.White); var tag = new Rect(band.Center.X - words.Width / 2 - 8, band.Bottom - 38, words.Width + 16, 25); c.DrawRectangle(new SolidColorBrush(Color.FromArgb(190, 16, 14, 14)), null, new RoundedRect(tag, 4)); c.DrawText(words, tag.Position + new Vector(8, 4));
            }
        if (Mode == EaselMode.Compare)
        {
            var x = photo.X + photo.Width * _split; c.DrawLine(new Pen(Brushes.White, 2), new Point(x, photo.Y), new Point(x, photo.Bottom)); var y = photo.Center.Y; c.DrawEllipse(Brushes.White, null, new Point(x, y), 17, 17);
            var ink = new Pen(new SolidColorBrush(Color.Parse("#2B2B2A")), 2, lineCap: PenLineCap.Round); foreach (var way in new[] { -1, 1 }) { c.DrawLine(ink, new Point(x + way * 9, y), new Point(x + way * 4.5, y - 4.5)); c.DrawLine(ink, new Point(x + way * 9, y), new Point(x + way * 4.5, y + 4.5)); }
            void Tag(string text, bool isRight) { var words = Words(text, 13.5, Brushes.White); var at = new Rect(isRight ? photo.Right - words.Width - 28 : photo.X + 12, photo.Y + 12, words.Width + 16, 24); using var _ = c.PushClip(isRight ? new Rect(x, photo.Y, photo.Right - x, photo.Height) : new Rect(photo.X, photo.Y, x - photo.X, photo.Height)); c.DrawRectangle(new SolidColorBrush(Color.FromArgb(170, 16, 14, 14)), null, new RoundedRect(at, 4)); c.DrawText(words, at.Position + new Vector(8, 4)); }
            Tag("Before", false); Tag("After", true);
        }
    }

    private FormattedText Words(string text, double size, IBrush ink) => new(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(TextElementFont(), weight: FontWeight.SemiBold), size, ink);
    private FontFamily TextElementFont() => Avalonia.Controls.Documents.TextElement.GetFontFamily(this);
    private int Band(Point at) { var photo = Photo(); return Mode == EaselMode.Strip && Strips is { } s && photo.Contains(at) ? Math.Clamp((int)((at.X - photo.X) / photo.Width * s.Count), 0, s.Count - 1) : -1; }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e); if (Paper <= 0) return; var at = e.GetPosition(this); var band = Band(at); if (band >= 0) { StripChosen?.Invoke(band); return; }
        var photo = Photo(); _last = at; _from = _at; _isSplitting = Mode == EaselMode.Compare && (Zoom <= 1 || Math.Abs(at.X - photo.X - photo.Width * _split) < 24); if (_isSplitting) Split(at); e.Pointer.Capture(this);
    }
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e); if (Paper <= 0) return; var at = e.GetPosition(this); var band = Band(at); if (band != _over) { _over = band; InvalidateVisual(); }
        Cursor = new Cursor(band >= 0 ? StandardCursorType.Hand : Mode == EaselMode.Compare ? StandardCursorType.SizeWestEast : Zoom > 1 ? StandardCursorType.SizeAll : StandardCursorType.Arrow);
        if (_last is not { } start) return; if (_isSplitting) { Split(at); return; } if (Zoom <= 1) return;
        var photo = Photo(); var free = .5 - .5 / Zoom; _at = new(Math.Clamp(_from.X - (at.X - start.X) / photo.Width / Zoom, .5 - free, .5 + free), Math.Clamp(_from.Y - (at.Y - start.Y) / photo.Height / Zoom, .5 - free, .5 + free)); InvalidateVisual();
    }
    protected override void OnPointerReleased(PointerReleasedEventArgs e) { base.OnPointerReleased(e); _last = null; }
    protected override void OnPointerExited(PointerEventArgs e) { base.OnPointerExited(e); if (_over < 0) return; _over = -1; InvalidateVisual(); }
    protected override void OnPointerWheelChanged(PointerWheelEventArgs e) { base.OnPointerWheelChanged(e); if (Paper <= 0) return; SetCurrentValue(ZoomProperty, Zoom * Math.Pow(1.18, e.Delta.Y)); e.Handled = true; }
    private void Split(Point at) { var photo = Photo(); _split = Math.Clamp((at.X - photo.X) / photo.Width, 0, 1); InvalidateVisual(); }
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change); if (change.Property == NegativeProperty) { _at = new(.5, .5); SetCurrentValue(ZoomProperty, 1d); }
        if (change.Property == ZoomProperty) { var free = .5 - .5 / Zoom; _at = new(Math.Clamp(_at.X, .5 - free, .5 + free), Math.Clamp(_at.Y, .5 - free, .5 + free)); }
    }

    private sealed class Exposing(Rect photo, SKImage enlarged, List<(Recipe Recipe, double From, double To)> parts, double scale) : ICustomDrawOperation
    {
        public Rect Bounds => photo;
        public bool HitTest(Point p) => photo.Contains(p);
        public bool Equals(ICustomDrawOperation? other) => false;
        public void Dispose() { }
        public void Render(ImmediateDrawingContext context)
        {
            if (context.TryGetFeature<ISkiaSharpApiLeaseFeature>() is not { } feature) return; using var lease = feature.Lease(); var c = lease.SkCanvas; c.Save(); c.Translate((float)photo.X, (float)photo.Y); c.Scale((float)(photo.Width / enlarged.Width), (float)(photo.Height / enlarged.Height));
            foreach (var (recipe, from, to) in parts) { if (to <= from) continue; c.Save(); c.ClipRect(SKRect.Create((float)(from * enlarged.Width), 0, (float)((to - from) * enlarged.Width), enlarged.Height)); Lab.Develop(c, enlarged, recipe, (float)scale); c.Restore(); }
            c.Restore();
        }
    }
}

/// <summary>The graph of light and dark in the print.</summary>
public sealed class Graph : Control
{
    public static readonly StyledProperty<double[][]?> CountsProperty = AvaloniaProperty.Register<Graph, double[][]?>(nameof(Counts));
    static Graph() => AffectsRender<Graph>(CountsProperty);
    public double[][]? Counts { get => GetValue(CountsProperty); set => SetValue(CountsProperty, value); }
    public override void Render(DrawingContext c)
    {
        if (Counts is not { } counts) return; var box = new Rect(Bounds.Size); var most = counts.SelectMany(l => l.Skip(1).Take(62)).OrderDescending().Skip(4).First() * 1.12; string[] inks = ["#E8503F", "#5FB760", "#4F86E8"]; using var _ = c.PushClip(new RoundedRect(box, 6));
        using var blend = c.PushRenderOptions(new RenderOptions { BitmapBlendingMode = Avalonia.Media.Imaging.BitmapBlendingMode.Screen });
        for (var i = 0; i < 3; i++)
        {
            var shape = new StreamGeometry(); using (var g = shape.Open()) { g.BeginFigure(box.BottomLeft, true); for (var x = 0; x < 64; x++) g.LineTo(new Point(box.Width * x / 63, box.Bottom - Math.Min(1, counts[i][x] / Math.Max(1, most)) * (box.Height - 6))); g.LineTo(box.BottomRight); g.EndFigure(true); }
            var ink = Color.Parse(inks[i]); c.DrawGeometry(new SolidColorBrush(ink, .42), new Pen(new SolidColorBrush(ink), 1.2), shape);
        }
    }
}

/// <summary>A strip of film: black, with holes along both edges and the maker's print between them.</summary>
public sealed class Film : Control
{
    public Film() => ActualThemeVariantChanged += (_, _) => InvalidateVisual();
    public override void Render(DrawingContext c)
    {
        var box = new Rect(Bounds.Size); c.FillRectangle(new SolidColorBrush(Color.Parse("#171412")), box); var hole = this.TryFindResource("FilmHoleBrush", ActualThemeVariant, out var found) ? found as IBrush : null;
        for (var x = 7d; x < box.Width; x += 21) { c.DrawRectangle(hole, null, new RoundedRect(new Rect(x, 5, 11, 8), 2)); c.DrawRectangle(hole, null, new RoundedRect(new Rect(x, box.Bottom - 13, 11, 8), 2)); }
    }
}

/// <summary>A ring of grease pencil around the frame that is chosen, as on a contact sheet.</summary>
public sealed class Pencil : Control
{
    public Pencil() => ActualThemeVariantChanged += (_, _) => InvalidateVisual();
    public override void Render(DrawingContext c)
    {
        var b = new Rect(Bounds.Size).Deflate(3); var ink = this.TryFindResource("PencilBrush", ActualThemeVariant, out var found) ? found as IBrush : Brushes.Yellow;
        var line = Geometry.Parse(string.Create(CultureInfo.InvariantCulture, $"M{b.X + 6},{b.Y + 3} C{b.X + b.Width * .4},{b.Y - 2} {b.X + b.Width * .7},{b.Y + 3} {b.Right - 2},{b.Y + 1} C{b.Right + 2},{b.Y + b.Height * .4} {b.Right - 2},{b.Y + b.Height * .7} {b.Right - 1},{b.Bottom - 2} C{b.X + b.Width * .6},{b.Bottom + 2} {b.X + b.Width * .3},{b.Bottom - 3} {b.X + 1},{b.Bottom - 1} C{b.X - 2},{b.Y + b.Height * .6} {b.X + 3},{b.Y + b.Height * .3} {b.X},{b.Y - 3}"));
        c.DrawGeometry(null, new Pen(ink, 3.2, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), line); c.DrawGeometry(null, new Pen(ink, 1, new DashStyle([1, 2.4], 0)), Geometry.Parse(string.Create(CultureInfo.InvariantCulture, $"M{b.X + 9},{b.Y + 5} L{b.Right - 5},{b.Y + 4}")));
    }
}
