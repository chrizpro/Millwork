using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;

namespace AvaloniaControls.Kit.Controls;

// Mapping for a slider with one thumb. The base Slider and its Track only know an even spread, so the track is
// given bounds that put the thumb where the mapping wants it, and the pointer is translated here instead.
public partial class Slider
{
    private Track? _mappedTrack;
    private TickBar? _tickBar;
    private bool _mappedDrag;

    private bool IsMapped => Mapping is not null && !IsRange && Maximum > Minimum;

    /// <summary>How far along the track a value is, from 0 to 1.</summary>
    internal double PositionOf(double value)
    {
        if (Maximum <= Minimum) return 0;
        value = Math.Clamp(value, Minimum, Maximum);
        var position = Mapping?.ToPosition(value, Minimum, Maximum) ?? (value - Minimum) / (Maximum - Minimum);
        return double.IsFinite(position) ? Math.Clamp(position, 0, 1) : 0;
    }

    private void InitializeMapping()
    {
        // Tunneling and marked as handled, so the base class never sees a press it would read on an even scale.
        AddHandler(PointerPressedEvent, (_, e) =>
        {
            if (!IsMapped || IsReadOnly || !IsEffectivelyEnabled || _mappedTrack is null || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
            _mappedDrag = true;
            PseudoClasses.Set(":dragging", true);
            Focus(NavigationMethod.Pointer);
            e.Pointer.Capture(this);
            MoveMapped(e.GetPosition(_mappedTrack));
            e.Handled = true;
        }, RoutingStrategies.Tunnel);
        AddHandler(PointerMovedEvent, (_, e) => { if (_mappedDrag && _mappedTrack is not null) { MoveMapped(e.GetPosition(_mappedTrack)); e.Handled = true; } }, RoutingStrategies.Tunnel);
        AddHandler(PointerReleasedEvent, (_, _) => EndMappedDrag(), RoutingStrategies.Tunnel, handledEventsToo: true);
        AddHandler(PointerCaptureLostEvent, (_, _) => EndMappedDrag(), RoutingStrategies.Direct | RoutingStrategies.Bubble, handledEventsToo: true);
    }

    private void EndMappedDrag()
    {
        if (!_mappedDrag) return;
        _mappedDrag = false;
        PseudoClasses.Set(":dragging", false);
    }

    private void MoveMapped(Point at)
    {
        if (_mappedTrack is not { } track || Mapping is not { } mapping) return;
        var vertical = Orientation == Orientation.Vertical;
        var thumb = track.Thumb is not { } knob ? 0 : vertical ? knob.Bounds.Height : knob.Bounds.Width;
        var length = (vertical ? track.Bounds.Height : track.Bounds.Width) - thumb;
        var position = length <= 0 ? 0 : Math.Clamp(((vertical ? at.Y : at.X) - thumb / 2) / length, 0, 1);
        if (vertical != IsDirectionReversed) position = 1 - position;
        var value = Math.Clamp(mapping.FromPosition(position, Minimum, Maximum), Minimum, Maximum);
        if (IsSnapToTickEnabled)
        {
            if (Ticks is { Count: > 0 } ticks) value = ticks.Append(Minimum).Append(Maximum).Where(t => !SnapToMarksOnly || Marks.Any(m => m.Value.Equals(t))).DefaultIfEmpty(value).MinBy(t => Math.Abs(PositionOf(t) - position));
            else if (TickFrequency > 0) value = Math.Clamp(Minimum + Math.Round((value - Minimum) / TickFrequency) * TickFrequency, Minimum, Maximum);
        }
        SetCurrentValue(ValueProperty, value);
    }

    private void ApplyMappingTemplate(TemplateAppliedEventArgs e)
    {
        _mappedTrack = e.NameScope.Find<Track>("PART_Track");
        _tickBar = e.NameScope.Find<TickBar>("Ticks");
        UpdateMapping();
    }

    private void UpdateMappingProperty(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == MappingProperty || change.Property == ValueProperty || change.Property == MinimumProperty || change.Property == MaximumProperty ||
            change.Property == IsRangeProperty || change.Property == TicksProperty || change.Property == TickFrequencyProperty)
            UpdateMapping();
        if (change.Property == MappingProperty) _marksPresenter?.InvalidateVisual();
    }

    private void UpdateMapping()
    {
        if (_mappedTrack is { } track)
        {
            if (IsMapped)
            {
                var span = Maximum - Minimum; var position = PositionOf(Value);
                track.Minimum = Value - position * span;
                track.Maximum = Value + (1 - position) * span;
            }
            else
            {
                track.ClearValue(Track.MinimumProperty);
                track.ClearValue(Track.MaximumProperty);
            }
        }

        if (_tickBar is not { } bar) return;
        // Without a frequency or a list of its own, the ticks stand at the marks.
        IEnumerable<double>? at = Ticks is { Count: > 0 } ? Ticks : TickFrequency > 0 || Marks.Count == 0 ? null : Marks.Select(mark => mark.Value);
        if (IsMapped && at is null && TickFrequency > 0)
        {
            var count = Math.Min(1000, (int)Math.Floor((Maximum - Minimum) / TickFrequency));
            at = Enumerable.Range(0, count + 1).Select(i => Minimum + i * TickFrequency);
        }
        if (at is null || IsRange || Maximum <= Minimum)
        {
            foreach (var property in new AvaloniaProperty[] { TickBar.MinimumProperty, TickBar.MaximumProperty, TickBar.TicksProperty, TickBar.TickFrequencyProperty }) bar.ClearValue(property);
            return;
        }
        bar.Minimum = 0; bar.Maximum = 1; bar.TickFrequency = 0;
        bar.Ticks = new AvaloniaList<double>(at.Where(tick => tick >= Minimum && tick <= Maximum).Select(PositionOf));
    }
}
