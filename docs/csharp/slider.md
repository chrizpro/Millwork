# Slider Class

A themed slider with an optional label, a live value readout, helper and error text, tick marks and a value bubble while dragging.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class Slider : Avalonia.Controls.Slider
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [RangeBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_RangeBase) → [Avalonia.Controls.Slider](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Slider) → [Slider](/csharp/slider)

<!-- inherits Avalonia.Controls.Slider -->

## Examples

```csharp
using Avalonia.Controls;
using Millwork.Controls;
using Slider = Millwork.Controls.Slider; // Avalonia has one too.

var volume = new Slider
{
    Minimum = 0,
    Maximum = 100,
    Value = 40,
    Label = "Volume",
    ShowValue = true,
    ValueSuffix = "%",
};

volume.ValueCommitted += (_, e) => System.Diagnostics.Debug.WriteLine(e.Value);
```

## Remarks

Dragging, keys and snapping come from Avalonia's Slider. Millwork adds the label, the value, marks and a range with two thumbs. A control theme of your own has to cover both orientations.

## Constructors

| Name | Description |
| --- | --- |
| `Slider()` | Creates a `Slider`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AllowThumbSwapProperty` | `StyledProperty<bool>` | Identifies the `AllowThumbSwap` property. |
| `CanChangeRangeProperty` | `StyledProperty<Func<SliderRange, bool>?>` | Identifies the `CanChangeRange` property. |
| `CanChangeValueProperty` | `StyledProperty<Func<double, bool>?>` | Identifies the `CanChangeValue` property. |
| `DisplayValueProperty` | `DirectProperty<Slider, string>` | Identifies the `DisplayValue` property. |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. |
| `HelperTextProperty` | `StyledProperty<string?>` | Identifies the `HelperText` property. |
| `IsRangeProperty` | `StyledProperty<bool>` | Identifies the `IsRange` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |
| `MappingProperty` | `StyledProperty<ISliderScale?>` | Identifies the `Mapping` property. |
| `MinimumDistanceProperty` | `StyledProperty<double>` | Identifies the `MinimumDistance` property. |
| `OriginProperty` | `StyledProperty<SliderOrigin>` | Identifies the `Origin` property. |
| `RangeProperty` | `DirectProperty<Slider, SliderRange>` | Identifies the `Range` property. |
| `ScaleProperty` | `StyledProperty<Func<double, double>?>` | Identifies the `Scale` property. |
| `ShowTicksProperty` | `StyledProperty<bool>` | Identifies the `ShowTicks` property. |
| `ShowValueProperty` | `StyledProperty<bool>` | Identifies the `ShowValue` property. |
| `ShowValueTooltipProperty` | `StyledProperty<bool>` | Identifies the `ShowValueTooltip` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `SnapToMarksOnlyProperty` | `StyledProperty<bool>` | Identifies the `SnapToMarksOnly` property. |
| `TrackModeProperty` | `StyledProperty<SliderTrackMode>` | Identifies the `TrackMode` property. |
| `UpperValueProperty` | `StyledProperty<double>` | Identifies the `UpperValue` property. |
| `ValueFormatProperty` | `StyledProperty<string?>` | Identifies the `ValueFormat` property. |
| `ValueLabelModeProperty` | `StyledProperty<SliderValueLabelMode>` | Identifies the `ValueLabelMode` property. |
| `ValueSuffixProperty` | `StyledProperty<string?>` | Identifies the `ValueSuffix` property. |
| `ValueTextFormatterProperty` | `StyledProperty<Func<double, string>?>` | Identifies the `ValueTextFormatter` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AllowThumbSwap` | `bool` | Lets a thumb be dragged past the other, trading places, when `MinimumDistance` is zero. |
| `CanChangeRange` | `Func<SliderRange, bool>?` | Optional policy evaluated before a range changes. Return false to refuse it. |
| `CanChangeValue` | `Func<double, bool>?` | Decides whether a value can be chosen. |
| `DisplayValue` | `string` | `Value` formatted for display, with `ValueSuffix` appended. Read by the readout and the drag bubble so the two can never disagree. Read-only. |
| `ErrorText` | `string?` | Validation message. Setting it to a non-empty value puts the control into its error appearance and takes the place of `HelperText`. |
| `HelperText` | `string?` | Guidance rendered below the track. Replaced by `ErrorText` when that is set. |
| `IsRange` | `bool` | Turns the slider into a range slider with two thumbs. `Value` is the lower end and `UpperValue` the upper. Everything else, such as the label, the readout, marks, sizes and helper text, works the same. |
| `IsReadOnly` | `bool` | Prevents user edits while allowing application bindings to update the displayed value. |
| `Label` | `string?` | Caption rendered above the track. |
| `Mapping` | [`ISliderScale`](/csharp/i-slider-scale)`?` | How values are spread along the track. Null is even. Use `LogarithmicSliderScale` for a track where each step is a multiple, such as 1 to 10,000. |
| `Marks` | `ObservableCollection<SliderMark>` | Named stops along the track. |
| `MinimumDistance` | `double` | The nearest the two thumbs may come to each other. Zero lets them meet. |
| `Origin` | [`SliderOrigin`](/csharp/slider-origin) | Where the colored fill starts. `Center` suits a value that is a change from the middle, such as a balance from -10 to +10. It does not apply to a range. The default is `Start`. |
| `Range` | [`SliderRange`](/csharp/slider-range) | The two ends as one pair, whichever way they were set. Read-only. |
| `Scale` | `Func<double, double>?` | Transforms the raw value for labels. Does not alter the native track's position mapping. |
| `ShowTicks` | `bool` | Draws tick marks along the track from `TickFrequency` or `Ticks`. It is a display switch only — snapping is `IsSnapToTickEnabled`, and the two are independent on purpose. |
| `ShowValue` | `bool` | Shows the current value at the trailing end of the label row. |
| `ShowValueTooltip` | `bool` | Shows the value in a bubble above the thumb while it is being dragged. On by default: a finger covers the thumb, and the readout it is covering is the one thing you need to see. |
| `Size` | [`ControlSize`](/csharp/control-size) | Height of the track, padding and type size. Defaults to `Medium`. |
| `SnapToMarksOnly` | `bool` | Lets the thumb stop only at the `Marks`. |
| `TrackMode` | [`SliderTrackMode`](/csharp/slider-track-mode) | Which part of the track is filled. The default is `Normal`. |
| `UpperValue` | `double` | The upper end of a range slider, kept between `Value` and `Maximum`. Binds two-way. The default is `100`. |
| `ValueFormat` | `string?` | Standard .NET numeric format string for the readout and the drag bubble. Defaults to `0.##`, which prints whole numbers without a trailing decimal point. |
| `ValueLabelMode` | [`SliderValueLabelMode`](/csharp/slider-value-label-mode) | When the bubble over the thumb is shown. The default is `Drag`. |
| `ValueSuffix` | `string?` | Appended to the formatted value, for a unit that should not go through the format string — `" GB"`, `"°"`, `" ms"`. |
| `ValueTextFormatter` | `Func<double, string>?` | Writes the value as text, in place of `ValueFormat`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `CancelInteraction()` | `bool` | Abandons a drag and goes back to the value it started from. |
| `CancelRangeInteraction()` | `bool` | Abandons a range gesture in progress and restores the range it began with. |
| `Decrease()` | `bool` | Subtracts one step: `SmallChange`, or one tick when the slider snaps and `SmallChange` is not set. |
| `Increase()` | `bool` | Adds one step: `SmallChange`, or one tick when the slider snaps and `SmallChange` is not set. |
| `OnValueCommitted(RangeValueCommittedEventArgs)` <span class="millwork-access">protected</span> | `void` | Raises `ValueCommitted`. |
| `SetSliderValue(double)` | `bool` | Requests a value, clamped and optionally snapped by the control's range model. |

::: details Declarations
```csharp
public bool CancelInteraction();
public bool CancelRangeInteraction();
public bool Decrease();
public bool Increase();
protected virtual void OnValueCommitted(RangeValueCommittedEventArgs e);
public bool SetSliderValue(double value);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `InteractionCanceled` | `EventArgs` | Raised when a drag is abandoned. |
| `PreviewChanged` | [`RangeValueCommittedEventArgs`](/csharp/range-value-committed-event-args) | Raised while the thumb is being dragged, before the value is committed. |
| `RangeCommitted` | [`RangeSelectionEventArgs`](/csharp/range-selection-event-args) | Raised once when a drag, or a run of key presses, finishes and the range has changed. |
| `RangeInteractionCanceled` | `EventArgs` | Raised when Escape or a lost pointer cancels a gesture and the range returns to where it started. |
| `RangePreviewChanged` | [`RangeSelectionEventArgs`](/csharp/range-selection-event-args) | Raised continuously while a thumb is dragged or a key is held, with the range so far. |
| `ValueCommitted` | [`RangeValueCommittedEventArgs`](/csharp/range-value-committed-event-args) | Raised when people let go of the thumb, press a key, or a method changes the value. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnValueCommitted(RangeValueCommittedEventArgs e)` | Raises `ValueCommitted`. |

## See also

- [Slider component](/components/slider)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
