using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;

namespace Gallery;

/// <summary>
/// The time, the signal and the battery along the top of a phone. The page draws a phone around the app and says so with
/// <c>frame</c> in the address. On a real phone, which has a bar of its own, this is only a little room.
/// </summary>
public sealed class StatusBar : Control
{
    public static readonly StyledProperty<IBrush?> ForegroundProperty = TextElement.ForegroundProperty.AddOwner<StatusBar>();
    static StatusBar() => AffectsRender<StatusBar>(ForegroundProperty);
    public StatusBar() => IsHitTestVisible = false;
    public IBrush? Foreground { get => GetValue(ForegroundProperty); set => SetValue(ForegroundProperty, value); }
    public static bool IsFramed => !OperatingSystem.IsBrowser() || Platform.Query.ContainsKey("frame");

    protected override Size MeasureOverride(Size available) => new(double.IsInfinity(available.Width) ? 390 : available.Width, IsFramed ? 50 : 6);

    public override void Render(DrawingContext c)
    {
        if (!IsFramed) return;
        var time = new FormattedText("9:41", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(GetValue(TextElement.FontFamilyProperty), weight: FontWeight.SemiBold), 16.5, Foreground);
        c.DrawText(time, new Point(58 - time.Width / 2, 27 - time.Height / 2));
        var right = Bounds.Width - 30;
        // Battery.
        c.DrawRectangle(null, new Pen(Foreground, 1.1), new RoundedRect(new Rect(right - 25, 21.5, 23, 11), 3.4)); c.DrawRectangle(Foreground, null, new RoundedRect(new Rect(right - 23, 23.5, 15, 7), 1.6)); c.DrawRectangle(Foreground, null, new RoundedRect(new Rect(right - 0.8, 25, 1.8, 4), 1));
        // Signal.
        for (var bar = 0; bar < 4; bar++) c.DrawRectangle(Foreground, null, new RoundedRect(new Rect(right - 72 + bar * 4.8, 30.5 - bar * 2.6, 3.2, 2.6 + bar * 2.6 - 0.2), 0.8));
        // Wi-Fi.
        var pen = new Pen(Foreground, 2, lineCap: PenLineCap.Flat); var at = new Point(right - 41, 32);
        for (var ring = 1; ring < 3; ring++) { var r = ring * 4.1; c.DrawGeometry(null, pen, Geometry.Parse(FormattableString.Invariant($"M{at.X - r * .72},{at.Y - r * .7} A{r},{r} 0 0 1 {at.X + r * .72},{at.Y - r * .7}"))); }
        c.DrawEllipse(Foreground, null, at - new Vector(0, .7), 1.7, 1.7);
    }
}
