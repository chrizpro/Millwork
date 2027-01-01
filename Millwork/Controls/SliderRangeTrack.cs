using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using System.Collections.ObjectModel;

namespace Millwork.Controls;

/// <summary>A scale maps domain values to normalized track positions and back.</summary>
public interface ISliderScale
{
    /// <summary>Maps a domain value into a position between zero and one.</summary>
    double ToPosition(double value, double minimum, double maximum);
    /// <summary>Maps a normalized position back into the domain.</summary>
    double FromPosition(double position, double minimum, double maximum);
}
/// <summary>A logarithmic domain; minimum and maximum must both be positive.</summary>
public sealed class LogarithmicSliderScale : ISliderScale
{
    private static void Validate(double minimum, double maximum)
    { if (minimum <= 0 || maximum <= minimum) throw new ArgumentOutOfRangeException(nameof(minimum), "A logarithmic range requires 0 < minimum < maximum."); }
    /// <summary>Turns a value into its place along the track, from 0 to 1.</summary>
    public double ToPosition(double value, double minimum, double maximum)
    { Validate(minimum, maximum); return (Math.Log(Math.Clamp(value, minimum, maximum)) - Math.Log(minimum)) / (Math.Log(maximum) - Math.Log(minimum)); }
    /// <summary>Turns a place along the track, from 0 to 1, into a value.</summary>
    public double FromPosition(double position, double minimum, double maximum)
    { Validate(minimum, maximum); return Math.Exp(Math.Log(minimum) + Math.Clamp(position, 0, 1) * (Math.Log(maximum) - Math.Log(minimum))); }
}
/// <summary>An atomic pair of slider endpoints.</summary>
/// <param name="Start">The lower end.</param>
/// <param name="End">The upper end.</param>
public readonly record struct SliderRange(double Start, double End);
/// <summary>
/// The two-thumb track a <see cref="Slider"/> draws when <see cref="Slider.IsRange"/> is on: an interval with
/// keyboard-operable thumbs, atomic values, snapping and cancelable gestures.
/// </summary>
internal sealed partial class SliderRangeTrack : Control
{
    /// <summary>Identifies the Minimum property.</summary>
    public static readonly StyledProperty<double> MinimumProperty = AvaloniaProperty.Register<SliderRangeTrack, double>(nameof(Minimum), 0, validate: double.IsFinite);
    /// <summary>Identifies the Maximum property.</summary>
    public static readonly StyledProperty<double> MaximumProperty = AvaloniaProperty.Register<SliderRangeTrack, double>(nameof(Maximum), 100, validate: double.IsFinite);
    /// <summary>Identifies the Value property.</summary>
    public static readonly StyledProperty<SliderRange> ValueProperty = AvaloniaProperty.Register<SliderRangeTrack, SliderRange>(nameof(Value), new(25, 75), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay, validate: value => double.IsFinite(value.Start) && double.IsFinite(value.End), coerce: (owner, value) => ((SliderRangeTrack)owner).ClampRange(value));
    /// <summary>Identifies the IsReadOnly property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty = AvaloniaProperty.Register<SliderRangeTrack, bool>(nameof(IsReadOnly));
    /// <summary>Identifies the MinimumDistance property.</summary>
    public static readonly StyledProperty<double> MinimumDistanceProperty = AvaloniaProperty.Register<SliderRangeTrack, double>(nameof(MinimumDistance), 0, coerce: (_, value) => double.IsFinite(value) ? Math.Max(0, value) : 0);
    /// <summary>Identifies the Step property.</summary>
    public static readonly StyledProperty<double> StepProperty = AvaloniaProperty.Register<SliderRangeTrack, double>(nameof(Step), 1, validate: value => double.IsFinite(value) && value > 0);
    /// <summary>Identifies the Scale property.</summary>
    public static readonly StyledProperty<ISliderScale?> ScaleProperty = AvaloniaProperty.Register<SliderRangeTrack, ISliderScale?>(nameof(Scale));
    public double Minimum { get => GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    public double Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    public SliderRange Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }
    public double MinimumDistance { get => GetValue(MinimumDistanceProperty); set => SetValue(MinimumDistanceProperty, value); }
    public double Step { get => GetValue(StepProperty); set => SetValue(StepProperty, value); }
    public ISliderScale? Scale { get => GetValue(ScaleProperty); set => SetValue(ScaleProperty, value); }
    public bool SnapToMarksOnly { get; set; }
    public bool AllowThumbSwap { get; set; }
    public ObservableCollection<SliderMark> Marks { get; } = [];
    public Func<SliderRange, bool>? CanChangeValue { get; set; }
    public Func<double, string>? ValueTextFormatter { get; set; }
    public event EventHandler<RangeSelectionEventArgs>? PreviewChanged;
    public event EventHandler<RangeSelectionEventArgs>? ValueCommitted;
    public event EventHandler? InteractionCanceled;
    private SliderRange? _initial;
    private double _trackThickness = 4;
    private double _thumbRadius = 9;

    /// <summary>The thickness of the track and the radius of the thumbs, which the owning slider sets from its size.</summary>
    internal void SetMetrics(double trackThickness, double thumbRadius)
    {
        _trackThickness = trackThickness;
        _thumbRadius = thumbRadius;
        MinHeight = Math.Max(32, thumbRadius * 2 + 22);
        InvalidateMeasure();
        InvalidateVisual();
    }
    private InputChangeSource _source;
    private bool _endActive;
    private bool _dragging;
    /// <summary>Creates a <see cref="SliderRangeTrack"/>.</summary>
    public SliderRangeTrack()
    {
        Focusable = true; MinHeight = 40; MinWidth = 160;
        ActualThemeVariantChanged += (_, _) => InvalidateVisual();
        Marks.CollectionChanged += (_, _) => InvalidateVisual();
    }
    private SliderRange ClampRange(SliderRange value)
    {
        var maximum = Math.Max(Minimum, Maximum); var distance = Math.Min(MinimumDistance, maximum - Minimum);
        var start = Math.Clamp(Math.Min(value.Start, value.End), Minimum, maximum - distance);
        return new(start, Math.Clamp(Math.Max(value.Start, value.End), start + distance, maximum));
    }
    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == MinimumProperty || change.Property == MaximumProperty || change.Property == MinimumDistanceProperty) CoerceValue(ValueProperty);
        if (change.Property == IsReadOnlyProperty && IsReadOnly || change.Property == IsEnabledProperty && !IsEnabled) CancelInteraction();
        InvalidateVisual();
        if (change.Property == ValueProperty) Avalonia.Automation.AutomationProperties.SetHelpText(this, $"{Format(Value.Start)} to {Format(Value.End)}. Left and right change a value; F6 switches endpoint; Escape cancels.");
    }
    private string Format(double value) => ValueTextFormatter?.Invoke(value) ?? value.ToString("0.##", System.Globalization.CultureInfo.CurrentCulture);
    private double Position(double value) => Maximum <= Minimum ? 0 : Math.Clamp(Scale?.ToPosition(value, Minimum, Maximum) ?? (value - Minimum) / (Maximum - Minimum), 0, 1);
    private double Domain(double position) => Scale?.FromPosition(position, Minimum, Math.Max(Minimum, Maximum)) ?? Minimum + position * (Math.Max(Minimum, Maximum) - Minimum);
    private double X(double value) => 12 + Position(value) * Math.Max(0, Bounds.Width - 24);
    private IBrush Brush(string key, IBrush fallback) => this.TryFindResource(key, ActualThemeVariant, out var value) && value is IBrush brush ? brush : fallback;
    /// <inheritdoc/>
    public override void Render(DrawingContext context)
    {
        base.Render(context);
        var y = Bounds.Height / 2;
        var accent = Brush("MillworkBrushPrimary", Brushes.DodgerBlue);
        context.DrawLine(new Pen(Brush("MillworkBrushSurfaceVariant", Brushes.LightGray), _trackThickness, lineCap: PenLineCap.Round), new(_trackThickness / 2, y), new(Math.Max(_trackThickness, Bounds.Width - _trackThickness / 2), y));
        context.DrawLine(new Pen(accent, _trackThickness), new(X(Value.Start), y), new(X(Value.End), y));
        foreach (var mark in Marks.Where(mark => mark.Value >= Minimum && mark.Value <= Maximum))
        {
            context.DrawLine(new Pen(accent, 1), new(X(mark.Value), y + 8), new(X(mark.Value), y + 12));
            if (mark.Label is { } label)
            {
                var text = new FormattedText(label, System.Globalization.CultureInfo.CurrentCulture, FlowDirection.LeftToRight, Typeface.Default, 11, Brush("MillworkBrushForeground", Brushes.Black));
                context.DrawText(text, new(Math.Clamp(X(mark.Value) - text.Width / 2, 0, Math.Max(0, Bounds.Width - text.Width)), y + 14));
            }
        }
        context.DrawEllipse(accent, new Pen(Brush("MillworkBrushSurfaceRaised", Brushes.White), 2), new(X(Value.Start), y), _thumbRadius, _thumbRadius);
        context.DrawEllipse(accent, new Pen(Brush("MillworkBrushSurfaceRaised", Brushes.White), 2), new(X(Value.End), y), _thumbRadius, _thumbRadius);
        if (IsKeyboardFocusWithin) context.DrawEllipse(null, new Pen(accent, 2), new(X(_endActive ? Value.End : Value.Start), y), _thumbRadius + 4, _thumbRadius + 4);
    }
    private void Begin(InputChangeSource source) { _initial ??= Value; _source = source; }
    private void Complete()
    { if (_initial is { } previous) { _initial = null; if (previous != Value) ValueCommitted?.Invoke(this, new(previous, Value, _source)); } }
    public bool CancelInteraction()
    {
        if (_initial is not { } previous) return false;
        _initial = null; _dragging = false; SetCurrentValue(ValueProperty, previous); InteractionCanceled?.Invoke(this, EventArgs.Empty); return true;
    }
    private void Move(double value)
    {
        var marks = Marks.Where(mark => mark.Value >= Minimum && mark.Value <= Maximum).ToArray();
        value = SnapToMarksOnly && marks.Length > 0 ? marks.MinBy(mark => Math.Abs(mark.Value - value))!.Value : Minimum + Math.Round((value - Minimum) / Step) * Step;
        var maximum = Math.Max(Minimum, Maximum); var distance = Math.Min(MinimumDistance, maximum - Minimum);
        value = Math.Clamp(value, Minimum, maximum);
        var previous = Value;
        SliderRange next;
        if (_endActive)
        {
            if (AllowThumbSwap && value < previous.Start && distance == 0) { _endActive = false; next = new(value, previous.Start); }
            else next = new(previous.Start, Math.Max(previous.Start + distance, value));
        }
        else
        {
            if (AllowThumbSwap && value > previous.End && distance == 0) { _endActive = true; next = new(previous.End, value); }
            else next = new(Math.Min(previous.End - distance, value), previous.End);
        }
        if (CanChangeValue?.Invoke(next) == false || next == previous) return;
        SetCurrentValue(ValueProperty, next); PreviewChanged?.Invoke(this, new(previous, Value, _source));
    }
    /// <inheritdoc/>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (IsReadOnly || !IsEffectivelyEnabled || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        Focus(); var x = e.GetPosition(this).X; _endActive = Math.Abs(x - X(Value.End)) < Math.Abs(x - X(Value.Start));
        Begin(InputChangeSource.Pointer); _dragging = true; e.Pointer.Capture(this);
        Move(Domain(Math.Clamp((x - 12) / Math.Max(1, Bounds.Width - 24), 0, 1))); e.Handled = true;
    }
    /// <inheritdoc/>
    protected override void OnPointerMoved(PointerEventArgs e)
    { base.OnPointerMoved(e); if (!_dragging) return; Move(Domain(Math.Clamp((e.GetPosition(this).X - 12) / Math.Max(1, Bounds.Width - 24), 0, 1))); e.Handled = true; }
    /// <inheritdoc/>
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    { base.OnPointerReleased(e); if (_dragging) { _dragging = false; Complete(); e.Pointer.Capture(null); e.Handled = true; } }
    /// <inheritdoc/>
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    { base.OnPointerCaptureLost(e); if (_dragging) CancelInteraction(); }
    /// <inheritdoc/>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key == Key.F6) { _endActive = !_endActive; InvalidateVisual(); e.Handled = true; return; }
        if (e.Key == Key.Escape) { e.Handled = CancelInteraction(); return; }
        if (IsReadOnly || !IsEffectivelyEnabled) return;
        if (e.Key is Key.Left or Key.Right or Key.Down or Key.Up or Key.PageDown or Key.PageUp or Key.Home or Key.End)
        {
            Begin(InputChangeSource.Keyboard);
            var current = _endActive ? Value.End : Value.Start;
            var less = FlowDirection == FlowDirection.RightToLeft ? Key.Right : Key.Left;
            var direction = e.Key == less || e.Key is Key.Down or Key.PageDown ? -1 : 1;
            var target = e.Key == Key.Home ? Minimum : e.Key == Key.End ? Maximum : current + direction * Step * (e.Key is Key.PageDown or Key.PageUp ? 10 : 1);
            if (SnapToMarksOnly && e.Key is not (Key.Home or Key.End))
            {
                var candidates = Marks.Where(mark => mark.Value >= Minimum && mark.Value <= Maximum && (direction > 0 ? mark.Value > current : mark.Value < current));
                if (candidates.MinBy(mark => Math.Abs(mark.Value - current)) is { } mark) target = mark.Value;
            }
            Move(target); e.Handled = true;
        }
    }
    /// <inheritdoc/>
    protected override void OnKeyUp(KeyEventArgs e) { base.OnKeyUp(e); if (_source == InputChangeSource.Keyboard) Complete(); }
    /// <inheritdoc/>
    protected override void OnLostFocus(Avalonia.Interactivity.RoutedEventArgs e) { base.OnLostFocus(e); Complete(); }
}
/// <summary>A preview or committed interval, with its input origin.</summary>
public sealed class RangeSelectionEventArgs(SliderRange previousValue, SliderRange value, InputChangeSource source) : EventArgs
{
    /// <summary>The range before the change.</summary>
    public SliderRange PreviousValue { get; } = previousValue;
    /// <summary>The range after the change.</summary>
    public SliderRange Value { get; } = value;
    /// <summary>How the change was made.</summary>
    public InputChangeSource Source { get; } = source;
}

