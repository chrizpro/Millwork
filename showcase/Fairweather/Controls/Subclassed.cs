using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Transformation;
using AvaloniaControls.Kit.Controls;
using KitButton = AvaloniaControls.Kit.Controls.Button;

namespace Fairweather.Controls;

/// <summary>A dial's face drawn as a compass. The Kit's Dial accepts any DialGauge in its template and keeps all of its own behavior.</summary>
public sealed class CompassFace : DialGauge
{
    public override void Render(DrawingContext context)
    {
        var center = new Point(Bounds.Width / 2, Bounds.Height / 2); var radius = Math.Min(Bounds.Width, Bounds.Height) / 2 - 3;
        Point At(double r, double degrees) { var a = degrees * Math.PI / 180; return new(center.X + r * Math.Sin(a), center.Y - r * Math.Cos(a)); }
        context.DrawEllipse(ThumbBrush, new Pen(TrackBrush, 3), center, radius, radius);
        for (var i = 0; i < 32; i++)
            context.DrawLine(new Pen(TrackBrush, i % 8 == 0 ? 3 : 1.5, lineCap: PenLineCap.Round), At(radius - 5, i * 11.25), At(radius - (i % 8 == 0 ? 14 : i % 4 == 0 ? 11 : 8), i * 11.25));
        var heading = StartAngle + SweepAngle * Fraction;
        void Half(double turn, IBrush? brush)
        {
            var shape = new StreamGeometry();
            using (var path = shape.Open()) { path.BeginFigure(At(radius * .72, heading + turn), true); path.LineTo(At(radius * .15, heading + turn + 90)); path.LineTo(At(radius * .15, heading + turn - 90)); path.EndFigure(true); }
            context.DrawGeometry(brush, null, shape);
        }
        Half(180, TrackBrush); Half(0, ValueBrush);
        context.DrawEllipse(ThumbBrush, new Pen(ValueBrush, 2), center, radius * .08, radius * .08);
        if (FocusBrush is { } focus) context.DrawEllipse(null, new Pen(focus, 2), center, radius + 2, radius + 2);
    }
}

/// <summary>A slider scale that gives most of the track to the extremes, because nobody orders medium weather.</summary>
public sealed class DramaticScale : ISliderScale
{
    private const double Taste = 2.4;
    public double ToPosition(double value, double minimum, double maximum) => Bend((value - minimum) / (maximum - minimum), Taste);
    public double FromPosition(double position, double minimum, double maximum) => minimum + Bend(position, 1 / Taste) * (maximum - minimum);
    private static double Bend(double t, double power) { var side = Math.Clamp(t, 0, 1) * 2 - 1; return .5 + Math.Sign(side) * Math.Pow(Math.Abs(side), power) / 2; }
}

/// <summary>A dialog that will not be waved away. It lets go on the third try, or at once if you give in.</summary>
public sealed class StubbornDialog : Dialog
{
    private int _tries;
    protected override Type StyleKeyOverride => typeof(Dialog);
    public event EventHandler<int>? Refused;

    protected override void OnOpening(DialogOpeningEventArgs e) { _tries = 0; base.OnOpening(e); }

    protected override void OnClosing(DialogClosingEventArgs e)
    {
        if (e.Reason != DialogCloseReason.Programmatic && ++_tries < 3) { e.Cancel = true; Refused?.Invoke(this, _tries); }
        base.OnClosing(e);
    }
}

/// <summary>A button that ducks away from the pointer three times. The keyboard always works, because that would just be rude.</summary>
public sealed class ShyButton : KitButton
{
    private int _ducks;
    protected override Type StyleKeyOverride => typeof(KitButton);

    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        if (e.Pointer.Type == PointerType.Touch || _ducks >= 3) return;
        var way = ++_ducks % 2 == 0 ? -1 : 1;
        RenderTransform = TransformOperations.Parse(FormattableString.Invariant($"translate({way * (70 + _ducks * 12)}px, {way * -10}px) rotate({way * 4}deg)"));
        Content = _ducks switch { 1 => "Not yet", 2 => "I have to go", _ => "All right, then" };
    }

    public void Compose() { _ducks = 0; RenderTransform = TransformOperations.Parse("translate(0px, 0px) rotate(0deg)"); }
}
