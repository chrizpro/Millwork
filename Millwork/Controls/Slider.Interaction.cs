using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace Millwork.Controls;

/// <summary>When a <see cref="Slider"/> shows its value in a bubble over the thumb.</summary>
public enum SliderValueLabelMode
{
    /// <summary>While the thumb is being dragged.</summary>
    Drag,
    /// <summary>While the pointer is over the slider or it has the keyboard focus.</summary>
    HoverOrFocus,
    /// <summary>All the time.</summary>
    Always,
    /// <summary>Not at all.</summary>
    Never,
}
/// <summary>Which part of a <see cref="Slider"/>'s track is filled.</summary>
public enum SliderTrackMode
{
    /// <summary>The part before the thumb.</summary>
    Normal,
    /// <summary>The part after the thumb.</summary>
    Inverted,
    /// <summary>Neither part.</summary>
    None,
}
/// <summary>A named stop on a <see cref="Slider"/>.</summary>
/// <param name="Value">Where the mark is.</param>
/// <param name="Label">Text under the mark.</param>
public sealed record SliderMark(double Value, string? Label = null)
{
    /// <summary>Creates a mark at zero, for XAML, where the properties are set next.</summary>
    public SliderMark() : this(0) { }
}

public partial class Slider
{
    /// <summary>Identifies the Scale property.</summary>
    public static readonly StyledProperty<Func<double, double>?> ScaleProperty = AvaloniaProperty.Register<Slider, Func<double, double>?>(nameof(Scale));
    /// <summary>Identifies the ValueTextFormatter property.</summary>
    public static readonly StyledProperty<Func<double, string>?> ValueTextFormatterProperty = AvaloniaProperty.Register<Slider, Func<double, string>?>(nameof(ValueTextFormatter));
    /// <summary>Identifies the ValueLabelMode property.</summary>
    public static readonly StyledProperty<SliderValueLabelMode> ValueLabelModeProperty = AvaloniaProperty.Register<Slider, SliderValueLabelMode>(nameof(ValueLabelMode));
    /// <summary>Identifies the TrackMode property.</summary>
    public static readonly StyledProperty<SliderTrackMode> TrackModeProperty = AvaloniaProperty.Register<Slider, SliderTrackMode>(nameof(TrackMode));
    /// <summary>Identifies the SnapToMarksOnly property.</summary>
    public static readonly StyledProperty<bool> SnapToMarksOnlyProperty = AvaloniaProperty.Register<Slider, bool>(nameof(SnapToMarksOnly));
    /// <summary>Transforms the raw value for labels. Does not alter the native track's position mapping.</summary>
    public Func<double, double>? Scale { get => GetValue(ScaleProperty); set => SetValue(ScaleProperty, value); }
    /// <summary>Writes the value as text, in place of <see cref="ValueFormat"/>.</summary>
    public Func<double, string>? ValueTextFormatter { get => GetValue(ValueTextFormatterProperty); set => SetValue(ValueTextFormatterProperty, value); }
    /// <summary>When the bubble over the thumb is shown.</summary>
    public SliderValueLabelMode ValueLabelMode { get => GetValue(ValueLabelModeProperty); set => SetValue(ValueLabelModeProperty, value); }
    /// <summary>Which part of the track is filled.</summary>
    public SliderTrackMode TrackMode { get => GetValue(TrackModeProperty); set => SetValue(TrackModeProperty, value); }
    /// <summary>Lets the thumb stop only at the <see cref="Marks"/>.</summary>
    public bool SnapToMarksOnly { get => GetValue(SnapToMarksOnlyProperty); set => SetValue(SnapToMarksOnlyProperty, value); }
    /// <summary>Named stops along the track.</summary>
    public System.Collections.ObjectModel.ObservableCollection<SliderMark> Marks { get; } = [];
    /// <summary>Raised while the thumb is being dragged, before the value is committed.</summary>
    public event EventHandler<RangeValueCommittedEventArgs>? PreviewChanged;
    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (!e.Handled && StepsByTick && Mapping is null && !IsReadOnly && e.Key is Key.Left or Key.Right or Key.Up or Key.Down)
        {
            var mirroredRow = FlowDirection == Avalonia.Media.FlowDirection.RightToLeft && Orientation == Avalonia.Layout.Orientation.Horizontal;
            var more = e.Key == Key.Up || (e.Key == Key.Right && !mirroredRow) || (e.Key == Key.Left && mirroredRow);
            var ticks = Math.Round((Value - Minimum) / TickFrequency) + (more != IsDirectionReversed ? 1 : -1);
            SetCurrentValue(ValueProperty, Math.Clamp(Math.Round(Minimum + ticks * TickFrequency, 10), Minimum, Maximum));
            e.Handled = true;
            return;
        }

        // Avalonia's slider always takes the right arrow for more. Read from the right, more is on the left.
        if (e.Handled || e.Key is not (Key.Left or Key.Right) || FlowDirection != Avalonia.Media.FlowDirection.RightToLeft || Orientation != Avalonia.Layout.Orientation.Horizontal)
        {
            base.OnKeyDown(e);
            return;
        }

        var mirrored = new KeyEventArgs { RoutedEvent = e.RoutedEvent, Source = e.Source, Key = e.Key == Key.Left ? Key.Right : Key.Left, KeyModifiers = e.KeyModifiers };
        base.OnKeyDown(mirrored);
        e.Handled = mirrored.Handled;
    }

    /// <summary>Raised when a drag is abandoned.</summary>
    public event EventHandler? InteractionCanceled;
    private SliderMarksPresenter? _marksPresenter;
    private double[]? _savedTicks;
    private bool _savedSnap, _marksSnapInstalled;
    private bool _interaction;
    private bool _restoringInteraction;
    private double _interactionStart;
    private InputChangeSource _interactionSource;

    private void InitializeInteraction()
    {
        AddHandler(PointerPressedEvent, (_, e) => { if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) BeginInteraction(InputChangeSource.Pointer); }, RoutingStrategies.Tunnel);
        AddHandler(PointerReleasedEvent, (_, _) => EndInteraction(), RoutingStrategies.Bubble, handledEventsToo: true);
        AddHandler(PointerCaptureLostEvent, (_, _) => EndInteraction(), RoutingStrategies.Bubble, handledEventsToo: true);
        AddHandler(KeyDownEvent, (_, e) =>
        {
            if (e.Key == Key.Escape && _interaction) { CancelInteraction(); e.Handled = true; }
            else if (e.Key is Key.Left or Key.Right or Key.Up or Key.Down or Key.Home or Key.End or Key.PageUp or Key.PageDown) BeginInteraction(InputChangeSource.Keyboard);
        }, RoutingStrategies.Tunnel);
        AddHandler(KeyUpEvent, (_, _) => { if (_interactionSource == InputChangeSource.Keyboard) EndInteraction(); }, RoutingStrategies.Bubble, handledEventsToo: true);
        AddHandler(PointerWheelChangedEvent, (_, _) => { BeginInteraction(InputChangeSource.Wheel); Dispatcher.UIThread.Post(EndInteraction); }, RoutingStrategies.Tunnel);
        LostFocus += (_, _) => { if (_interactionSource == InputChangeSource.Keyboard) EndInteraction(); };
        Marks.CollectionChanged += (_, _) => { RefreshMarks(); UpdateMapping(); InvalidateVisual(); };
        InitializeMapping();
    }

    private void BeginInteraction(InputChangeSource source)
    {
        if (_interaction || IsReadOnly || !IsEffectivelyEnabled) return;
        _interaction = true; _interactionStart = Value; _interactionSource = source;
    }
    private void EndInteraction()
    {
        if (!_interaction) return;
        var previous = _interactionStart; var source = _interactionSource; _interaction = false;
        if (!previous.Equals(Value)) OnValueCommitted(new(previous, Value, source));
    }
    /// <summary>Abandons a drag and goes back to the value it started from.</summary>
    public bool CancelInteraction()
    {
        if (!_interaction) return false;
        _interaction = false; _restoringInteraction = true;
        try { SetCurrentValue(ValueProperty, _interactionStart); }
        finally { _restoringInteraction = false; }
        InteractionCanceled?.Invoke(this, EventArgs.Empty); return true;
    }
    private void UpdateInteractionValue(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == IsReadOnlyProperty && IsReadOnly || change.Property == IsEnabledProperty && !IsEnabled) CancelInteraction();
        if (change.Property == ValueLabelModeProperty || change.Property == TrackModeProperty) UpdateSliderModes();
        if (change.Property != ValueProperty || !_interaction || _restoringInteraction) return;
        var previous = change.GetOldValue<double>();
        if (CanChangeValue?.Invoke(Value) == false)
        {
            _restoringInteraction = true;
            try { SetCurrentValue(ValueProperty, previous); }
            finally { _restoringInteraction = false; }
            return;
        }
        PreviewChanged?.Invoke(this, new(previous, Value, _interactionSource));
    }
    private void RefreshMarks()
    {
        PseudoClasses.Set(":has-mark-labels", Marks.Any(mark => mark.Label is not null));
        _marksPresenter?.InvalidateVisual();
        if (!SnapToMarksOnly)
        {
            if (_marksSnapInstalled) { _marksSnapInstalled = false; SetCurrentValue(TicksProperty, _savedTicks); SetCurrentValue(IsSnapToTickEnabledProperty, _savedSnap); }
            return;
        }
        if (!_marksSnapInstalled) { _savedTicks = Ticks?.ToArray(); _savedSnap = IsSnapToTickEnabled; _marksSnapInstalled = true; }
        SetCurrentValue(TicksProperty, new Avalonia.Collections.AvaloniaList<double>(Marks.Where(mark => mark.Value >= Minimum && mark.Value <= Maximum).Select(mark => mark.Value)));
        SetCurrentValue(IsSnapToTickEnabledProperty, true);
    }
    private void UpdateSliderModes()
    {
        PseudoClasses.Set(":label-always", ValueLabelMode == SliderValueLabelMode.Always);
        PseudoClasses.Set(":label-hover", ValueLabelMode == SliderValueLabelMode.HoverOrFocus);
        PseudoClasses.Set(":label-never", ValueLabelMode == SliderValueLabelMode.Never);
        PseudoClasses.Set(":track-inverted", TrackMode == SliderTrackMode.Inverted);
        PseudoClasses.Set(":track-none", TrackMode == SliderTrackMode.None);
    }
}
