using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using Millwork;

namespace Downlink;

/// <summary>The way from a spacecraft to Earth, with a pulse travelling along it. Farther away means a slower pulse.</summary>
public sealed class SignalPath : Control
{
    public static readonly StyledProperty<TimeSpan> LightProperty = AvaloniaProperty.Register<SignalPath, TimeSpan>(nameof(Light));
    public static readonly StyledProperty<IBrush?> TrackProperty = AvaloniaProperty.Register<SignalPath, IBrush?>(nameof(Track));
    public static readonly StyledProperty<IBrush?> PulseProperty = AvaloniaProperty.Register<SignalPath, IBrush?>(nameof(Pulse));
    public static readonly StyledProperty<IBrush?> EarthProperty = AvaloniaProperty.Register<SignalPath, IBrush?>(nameof(Earth));
    static SignalPath() => AffectsRender<SignalPath>(LightProperty, TrackProperty, PulseProperty, EarthProperty);

    public TimeSpan Light { get => GetValue(LightProperty); set => SetValue(LightProperty, value); }
    public IBrush? Track { get => GetValue(TrackProperty); set => SetValue(TrackProperty, value); }
    public IBrush? Pulse { get => GetValue(PulseProperty); set => SetValue(PulseProperty, value); }
    public IBrush? Earth { get => GetValue(EarthProperty); set => SetValue(EarthProperty, value); }

    // One clock for all of them.
    private static event Action? Beat;
    private static readonly DispatcherTimer Clock = new(TimeSpan.FromMilliseconds(40), DispatcherPriority.Background, (_, _) => Beat?.Invoke());
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); if (!MillworkPreferences.GetReduceMotion(this)) Beat += InvalidateVisual; Clock.Start(); }
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { Beat -= InvalidateVisual; if (Beat is null) Clock.Stop(); base.OnDetachedFromVisualTree(e); }

    protected override Size MeasureOverride(Size available) => new(double.IsInfinity(available.Width) ? 200 : available.Width, 14);

    public override void Render(DrawingContext context)
    {
        // From next door to interstellar space is nine orders of magnitude, so the scale is logarithmic.
        var far = Math.Clamp(Math.Log10(Math.Max(0.01, Light.TotalSeconds) * 100) / 7, 0.06, 1); var y = Bounds.Height / 2;
        var right = Bounds.Width - 5; var left = right - (Bounds.Width - 12) * far; var track = new Pen(Track, 1.5, new DashStyle([1, 3], 0), PenLineCap.Round);
        context.DrawLine(track, new(left, y), new(right, y));
        var seconds = 1.6 + far * 5; var at = Environment.TickCount64 / 1000d % seconds / seconds; var x = left + (right - left) * at;
        for (var i = 0; i < 5; i++) if (x - i * 5 > left) using (context.PushOpacity(1 - i * 0.2)) context.DrawEllipse(Pulse, null, new Point(x - i * 5, y), 3.4 - i * 0.5, 3.4 - i * 0.5);
        context.DrawEllipse(Pulse, null, new Point(left, y), 4, 4); context.DrawEllipse(Earth, null, new Point(right, y), 5, 5);
    }
}
