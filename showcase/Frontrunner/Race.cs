using Avalonia;
using Avalonia.Media;
using Avalonia.Threading;
using Millwork;
using Millwork.Controls;

namespace Frontrunner;

/// <summary>
/// Twelve weeks of search rankings as a race. It is a chart of Millwork's own family: pointing, keyboard, tooltips and
/// what a screen reader hears all come from <see cref="CartesianChartBase"/>. Only the drawing is new.
/// </summary>
public sealed class Race : CartesianChartBase
{
    public static readonly StyledProperty<IReadOnlyList<Runner>?> RunnersProperty = AvaloniaProperty.Register<Race, IReadOnlyList<Runner>?>(nameof(Runners));
    public static readonly StyledProperty<double> AtProperty = AvaloniaProperty.Register<Race, double>(nameof(At), 11, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    public static readonly StyledProperty<bool> ShowNamesProperty = AvaloniaProperty.Register<Race, bool>(nameof(ShowNames), true);
    static Race() => AffectsRender<Race>(RunnersProperty, AtProperty, ShowNamesProperty);

    public IReadOnlyList<Runner>? Runners { get => GetValue(RunnersProperty); set => SetValue(RunnersProperty, value); }
    /// <summary>The week the race has got to, from 0 to 11. Between two weeks the jackets are on their way.</summary>
    public double At { get => GetValue(AtProperty); set => SetValue(AtProperty, value); }
    public bool ShowNames { get => GetValue(ShowNamesProperty); set => SetValue(ShowNamesProperty, value); }

    private static readonly IBrush Turf = new SolidColorBrush(Color.Parse("#17794F")), Mown = new SolidColorBrush(Color.Parse("#1B8558")), Rail = new SolidColorBrush(Color.Parse("#F2F6F3")), Faint = new SolidColorBrush(Color.Parse("#B9DCCB"));

    protected override bool SupportsZoom => false;
    protected override double EffectiveMinimum => 1;
    protected override double EffectiveMaximum => Math.Max(2, Runners?.Count ?? 2);
    protected override string FormatValue(double value) => Runner.Ordinal((int)Math.Round(value));

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ShowNamesProperty || change.Property == BoundsProperty) PlotPadding = ShowNames ? new Thickness(56, 38, 176, 44) : new Thickness(30, 30, 44, 40);
    }

    private Point Place(double week, double rank) { var p = Plot; return new Point(p.X + p.Width * week / 11, p.Y + p.Height * (rank - 1) / (EffectiveMaximum - 1)); }

    protected override IReadOnlyList<ChartDataItem> GetDataItems() =>
        [.. (Runners ?? []).SelectMany(r => r.Ranks.Select((rank, week) => new ChartDataItem(r.Name, week, $"{r.Name}, week {week + 1}", rank, Place(week, rank)))).Where(i => i.Index <= At + 0.01)];

    public override void Render(DrawingContext c)
    {
        var all = new Rect(Bounds.Size); var p = Plot;
        if (p.Width <= 0 || Runners is not { Count: > 0 } runners) return;
        using (c.PushClip(new RoundedRect(all, 16)))
        {
            // Turf, mown in strips one week wide, between two rails.
            c.FillRectangle(Turf, all);
            var strip = p.Width / 11; for (var x = p.X - strip * 1.5; x < all.Width; x += strip * 2) c.FillRectangle(Mown, new Rect(x, 0, strip, all.Height));
            foreach (var y in new[] { 11.0, all.Height - 27 })
            {
                for (var x = p.X % strip; x < all.Width; x += strip) c.DrawLine(new Pen(Rail, 2.5), new Point(x, y), new Point(x, y + 8));
                c.DrawLine(new Pen(Rail, 3.5), new Point(0, y), new Point(all.Width, y));
            }
            for (var week = 0; week < 12; week++)
                if (ShowNames || week % 3 == 2 || week == 0) Write(c, (week == 0 && ShowNames ? "Week " : "") + (week + 1), 12, Faint, new Point(p.X + strip * week, all.Height - 9), 0.5, FontWeight.Normal);
            // The post.
            for (var y = 14.0; y < all.Height - 28; y += 8) { c.FillRectangle((int)(y / 8) % 2 == 0 ? Rail : Brushes.Black, new Rect(p.Right - 2, y, 4, 8)); }

            var chosen = HighlightedItem?.SeriesId; var at = Math.Clamp(At, 0, 11);
            foreach (var runner in runners.OrderBy(r => r.Name == chosen ? 2 : r.IsYou ? 1 : 0))
            {
                var strong = chosen is null ? runner.IsYou : runner.Name == chosen;
                var line = new StreamGeometry();
                using (var pen = line.Open())
                {
                    pen.BeginFigure(Place(0, runner.Ranks[0]), false);
                    for (var step = 0.1; step < at; step += 0.1) pen.LineTo(Place(step, runner.RankAt(step)));
                    pen.LineTo(Place(at, runner.RankAt(at))); pen.EndFigure(false);
                }
                using (c.PushOpacity(chosen is null || strong ? 1 : 0.35))
                {
                    if (strong) c.DrawGeometry(null, new Pen(new SolidColorBrush(Color.Parse("#0C3D28")), 11, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), line);
                    c.DrawGeometry(null, new Pen(runner.Line, strong ? 6.5 : 3.5, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round), line);
                }
            }
            foreach (var runner in runners.OrderBy(r => r.IsYou ? 1 : 0))
            {
                var head = Place(at, runner.RankAt(at)); var size = ShowNames ? runner.IsYou ? 42 : 34 : 28;
                using (c.PushOpacity(chosen is null || runner.Name == chosen ? 1 : 0.5))
                {
                    Silk.Draw(c, runner, new Rect(head.X - size / 2, head.Y - size / 2, size, size), edge: true);
                    if (ShowNames && at > 10.4) Write(c, runner.Name, runner.IsYou ? 15.5 : 14, Rail, head + new Vector(size / 2 + 8, 0), 0, runner.IsYou ? FontWeight.Bold : FontWeight.SemiBold);
                }
            }
        }
        DrawInteractionOverlay(c);
    }

    private void Write(DrawingContext c, string text, double size, IBrush brush, Point at, double anchor, FontWeight weight)
    {
        var words = new FormattedText(text, System.Globalization.CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(FontFamily.Parse("avares://Frontrunner/Assets/Fonts#Archivo"), weight: weight), size, brush);
        c.DrawText(words, new Point(at.X - words.Width * anchor, at.Y - words.Height / 2));
    }

    private DispatcherTimer? _clock;
    public bool IsRunning => _clock is not null;
    /// <summary>Runs the race from the start.</summary>
    public void Run(double seconds)
    {
        _clock?.Stop();
        if (MillworkPreferences.GetReduceMotion(this)) { SetCurrentValue(AtProperty, 11d); return; }
        var start = Environment.TickCount64; SetCurrentValue(AtProperty, 0d);
        _clock = new DispatcherTimer(TimeSpan.FromMilliseconds(16), DispatcherPriority.Render, (_, _) =>
        {
            var part = Math.Min(1, (Environment.TickCount64 - start) / 1000d / seconds); SetCurrentValue(AtProperty, 11 * part);
            if (part >= 1) { _clock?.Stop(); _clock = null; }
        });
        _clock.Start();
    }
}
