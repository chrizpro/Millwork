using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using AvaloniaControls.Kit.Controls;
using Slider = AvaloniaControls.Kit.Controls.Slider;

namespace AvaloniaControls.Verification.Effects;

public static partial class Proofs
{
    private static IEnumerable<Proof> Gauges() =>
    [
        P<Dial>("CanChangeValue", c => c.CanChangeValue = v => v < 50, c => { c.Maximum = 100; c.Value = 49; }, s => s.Focus().Press(Key.Up, Key.Up), s => s.Control.Value),
        R<Dial>("Fraction", c => c.Fraction, s => s.Control.Value = 40, c => c.Maximum = 100),
        P<Dial>("IsSnapToTickEnabled", c => c.IsSnapToTickEnabled = true, c => { c.Maximum = 100; c.TickFrequency = 25; }, s => s.Control.SetDialValue(40), s => s.Control.Value),
        P<Dial>("SweepAngle", c => c.SweepAngle = 120, c => { c.Maximum = 100; c.Value = 60; }),
        P<Dial>("StartAngle", c => c.StartAngle = 40, c => { c.Maximum = 100; c.Value = 60; }),
        P<Dial>("TickFrequency", c => c.TickFrequency = 5, c => { c.Maximum = 100; }),
        R<Dial>("TickCount", c => c.TickCount, s => s.Control.TickFrequency = 10, c => c.Maximum = 100),
        R<Dial>("ValueText", c => c.ValueText, s => s.Control.Value = 40, c => c.Maximum = 100),

        P<DialGauge>("Fraction", c => c.Fraction = .5, Gauge),
        P<DialGauge>("StartAngle", c => c.StartAngle = 30, Gauge),
        P<DialGauge>("SweepAngle", c => c.SweepAngle = 90, Gauge),
        P<DialGauge>("Thickness", c => c.Thickness = 26, Gauge),
        P<DialGauge>("TickCount", c => c.TickCount = 12, Gauge),

        P<Progress>("BufferBrush", c => c.BufferBrush = Brushes.Magenta, c => c.BufferValue = 80),
        P<Progress>("BufferValue", c => c.BufferValue = 90),
        R<Progress>("BufferFraction", c => c.BufferFraction, s => s.Control.BufferValue = 90),
        P<Progress>("Diameter", c => c.Diameter = 160, Ring),
        P<Progress>("IsAnimationEnabled", c => c.IsAnimationEnabled = false, c => c.IsIndeterminate = true, s => s.Wait(60),
            s => { var a = s.Snap(); s.Wait(350); return a.LooksLike(s.Snap()) ? "still" : "moving"; }, motion: true),
        P<Progress>("Minimum", c => c.Minimum = 40),
        P<Progress>("SegmentCount", c => c.SegmentCount = 9, c => c.Variant = ProgressVariant.Segmented),
        R<Progress>("Segments", c => c.Segments.Count(s => s.IsFilled), s => s.Control.Value = 95, c => c.Variant = ProgressVariant.Segmented),
        P<Progress>("ShowTrack", c => c.ShowTrack = false, Ring),
        P<Progress>("StrokeThickness", c => c.StrokeThickness = 20, Ring),
        P<Progress>("ValueFormat", c => c.ValueFormat = "{0:0} points", c => c.ShowValue = true),
        P<Progress>("Variant", c => c.Variant = ProgressVariant.Gauge, see: s => s.Text() + s.All<Avalonia.Controls.Shapes.Arc>().Count()),
        R<Progress>("ArcStartAngle", c => c.ArcStartAngle, s => s.Control.Variant = ProgressVariant.Gauge, Ring),
        R<Progress>("ArcTrackSweep", c => c.ArcTrackSweep, s => s.Control.Variant = ProgressVariant.Gauge, Ring),
        R<Progress>("CenterFontSize", c => c.CenterFontSize, s => s.Control.Diameter = 200, Ring),
        R<Progress>("EffectiveStrokeThickness", c => c.EffectiveStrokeThickness, s => s.Control.Diameter = 200, Ring),
        R<Progress>("Fraction", c => c.Fraction, s => s.Control.Value = 95),
        R<Progress>("SweepAngle", c => c.SweepAngle, s => s.Control.Value = 95, Ring),
        R<Progress>("ValueText", c => c.ValueText, s => s.Control.Value = 95),

        R<MeterGroup>("Items", c => c.Items.Count, s => s.Control.Items.Add(new MeterItem("Extra", 10, Brushes.Lime))),
        R<MeterGroup>("Total", c => c.Total, s => s.Control.Items.Add(new MeterItem("Extra", 10, Brushes.Lime))),

        P<Rating>("AllowClear", c => c.AllowClear = !c.AllowClear, c => c.ToggleOnClick = true, TapThird, s => s.Control.Value),
        P<Rating>("ToggleOnClick", c => c.ToggleOnClick = !c.ToggleOnClick, c => c.AllowClear = true, TapThird, s => s.Control.Value),
        P<Rating>("AllowHalf", c => c.AllowHalf = true, when: s => s.Click(Star(s, 3), .2), see: s => s.Control.Value),
        P<Rating>("Precision", c => c.Precision = .25, when: s => s.Click(Star(s, 3), .2), see: s => s.Control.Value),
        P<Rating>("CanRate", c => c.CanRate = v => v < 4, when: s => s.Click(Star(s, 4), .8), see: s => s.Control.Value),
        P<Rating>("IsReadOnly", c => c.IsReadOnly = true, when: s => s.Click(Star(s, 4), .8), see: s => s.Control.Value),
        R<Rating>("HoverValue", c => c.HoverValue, s => s.Hover(Star(s, 4), .8)),
        R<Rating>("ValueText", c => c.ValueText, s => s.Control.Value = 5),
        P<Rating>("ValueTextFormatter", c => c.ValueTextFormatter = v => v + " of my stars", see: s => s.Control.ValueText + Avalonia.Automation.Peers.ControlAutomationPeer.CreatePeerForElement(s.Control).GetProvider<Avalonia.Automation.Provider.IValueProvider>()?.Value),

        P<Slider>("AllowThumbSwap", c => c.AllowThumbSwap = true, Ranged, s => s.Drag(OnTrack(s, 30), OnTrack(s, 90)), s => s.Control.Range),
        P<Slider>("CanChangeRange", c => c.CanChangeRange = r => r.Start >= 25, Ranged, s => s.Drag(OnTrack(s, 30), OnTrack(s, 5)), s => s.Control.Range),
        P<Slider>("CanChangeValue", c => c.CanChangeValue = v => v < 50, when: s => s.Control.SetSliderValue(80), see: s => s.Control.Value),
        R<Slider>("DisplayValue", c => c.DisplayValue, s => s.Control.Value = 80),
        P<Slider>("IsReadOnly", c => c.IsReadOnly = true, when: s => s.Focus().Press(Key.Right, Key.Right), see: s => s.Control.Value),
        P<Slider>("Marks", c => { c.Marks.Add(new SliderMark(20, "Low")); c.Marks.Add(new SliderMark(80, "High")); }),
        P<Slider>("MinimumDistance", c => c.MinimumDistance = 30, Ranged, s => s.Drag(OnTrack(s, 30), OnTrack(s, 69)), s => s.Control.Range),
        R<Slider>("Range", c => c.Range, s => s.Control.UpperValue = 90, Ranged),
        P<Slider>("UpperValue", c => c.UpperValue = 90, Ranged),
        P<Slider>("Scale", c => c.Scale = v => v * 10, c => c.ShowValue = true),
        P<Slider>("ShowValueTooltip", c => c.ShowValueTooltip = !c.ShowValueTooltip, when: s => { s.Down(s.Find<Avalonia.Controls.Primitives.Thumb>()); s.Settle(); }, see: s => { var p = s.Picture(); s.Up(s.Control); return p; }),
        P<Slider>("SnapToMarksOnly", c => c.SnapToMarksOnly = true, c => { Ranged(c); c.Marks.Add(new SliderMark(0, "0")); c.Marks.Add(new SliderMark(50, "50")); c.Marks.Add(new SliderMark(100, "100")); }, s => s.Drag(OnTrack(s, 30), OnTrack(s, 40)), s => s.Control.Range),
        P<Slider>("ValueFormat", c => c.ValueFormat = "0.00", c => c.ShowValue = true),
        P<Slider>("ValueSuffix", c => c.ValueSuffix = " GB", c => c.ShowValue = true),
        P<Slider>("ValueTextFormatter", c => c.ValueTextFormatter = v => "level " + v, c => c.ShowValue = true),

        P<ColorPalette>("SelectedColor", c => c.SelectedColor = Colors.Lime, c => c.ItemsSource = new[] { Colors.Red, Colors.Lime, Colors.Blue }),
        P<ColorPicker>("Alpha", c => c.Alpha = .3, c => { c.IsAlphaEnabled = true; c.Color = Colors.Red; }),
        P<ColorPicker>("CanSelectColor", c => c.CanSelectColor = color => color.R == 0, when: s => s.Control.SetColor(Colors.Red), see: s => s.Control.Color),
        P<ColorPicker>("IsReadOnly", c => c.IsReadOnly = true, c => c.Color = Colors.Red, s => s.Click(s.Find<ColorSpectrum>(), .3, .7), s => s.Control.Color),
        R<ColorPicker>("OpaqueColor", c => c.OpaqueColor, s => s.Control.Color = Colors.Lime),
        R<ColorPicker>("PreviewBrush", c => c.PreviewBrush, s => s.Control.Color = Colors.Lime),
        P<ColorSpectrum>("Brightness", c => c.Brightness = .3, Square),
        P<ColorSpectrum>("Hue", c => c.Hue = 120, Square),
        R<ColorSwatch>("Fill", c => c.Fill, s => s.Control.Color = Colors.Lime),
        P<ColorTrack>("Color", c => c.Color = Colors.Red, c => { c.Kind = ColorTrackKind.Alpha; c.Maximum = 1; }),
        P<ColorTrack>("Maximum", c => c.Maximum = 100, c => c.Value = 40),
    ];

    private static void Gauge(DialGauge gauge) { gauge.Width = gauge.Height = 200; gauge.Fraction = .3; gauge.Thickness = 12; gauge.SweepAngle = 270; gauge.StartAngle = 225; gauge.TickCount = 6; gauge.TrackBrush = Brushes.LightGray; gauge.ValueBrush = Brushes.RoyalBlue; gauge.ThumbBrush = Brushes.White; }
    private static void Ring(Progress progress) { progress.Variant = ProgressVariant.Circular; progress.ShowValue = true; progress.Diameter = 100; }
    private static void Ranged(Slider slider) { slider.IsRange = true; slider.Value = 30; slider.UpperValue = 70; }
    private static void Square(ColorSpectrum square) => square.Width = square.Height = 200;
    private static void TapThird(Scene<Rating> s) { s.Control.Value = 3; s.Settle(); s.Click(Star(s, 2), .9); s.Leave(); }
    private static Visual Star(Scene<Rating> scene, int index) => scene.Find<StackPanel>("PART_Stars").Children[index];

    /// <summary>Where a value sits on a range slider's track.</summary>
    private static Point OnTrack(Scene<Slider> scene, double value)
    {
        var track = scene.Visuals().First(v => v.GetType().Name == "SliderRangeTrack");
        var box = scene.BoundsOf(track);
        return new Point(box.X + 10 + (box.Width - 20) * value / 100, box.Center.Y);
    }
}
