# SlideToConfirm Class

A pill-shaped track with a circle you drag from the left to the right, and hold at the far end, before the action happens.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class SlideToConfirm : ContentControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [SlideToConfirm](/csharp/slide-to-confirm)

<!-- inherits Avalonia.Controls.ContentControl -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var slider = new SlideToConfirm
{
    Content = "Slide to pay",
    ConfirmedContent = "Paid",
    HoldDuration = TimeSpan.FromMilliseconds(600),
};
slider.Confirmed += (_, _) => Pay();
```

## Remarks

For actions that are hard to undo and easy to trigger by accident on a touch screen. A tap does nothing, a half-finished drag springs back, and `Confirmed` fires only after the circle has been held at the end for `HoldDuration`. Enter or Space confirms from the keyboard.

## Constructors

| Name | Description |
| --- | --- |
| `SlideToConfirm()` | Creates a slide-to-confirm control. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AutoResetProperty` | `StyledProperty<bool>` | Identifies the `AutoReset` property. |
| `CommandParameterProperty` | `StyledProperty<object?>` | Identifies the `CommandParameter` property. |
| `CommandProperty` | `StyledProperty<ICommand?>` | Identifies the `Command` property. |
| `ConfirmedContentProperty` | `StyledProperty<object?>` | Identifies the `ConfirmedContent` property. |
| `HoldDurationProperty` | `StyledProperty<TimeSpan>` | Identifies the `HoldDuration` property. |
| `IsConfirmedProperty` | `StyledProperty<bool>` | Identifies the `IsConfirmed` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `ProgressProperty` | `DirectProperty<SlideToConfirm, double>` | Identifies the `Progress` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AutoReset` | `bool` | Slides back to the start shortly after confirming, ready to be used again. Leave it off for a one-time action, where staying confirmed tells people it is done. |
| `Command` | `ICommand?` | Executed when the action is confirmed. |
| `CommandParameter` | `object?` | Passed to `Command`. |
| `ConfirmedContent` | `object?` | What the track says once confirmed. Leave it unset to keep showing `Content`. |
| `HoldDuration` | `TimeSpan` | How long the circle must be held at the far end before the action fires. Zero fires the moment it arrives. The hold is what stops a quick flick, or a brush with the edge, from confirming. The default is `600 ms`. |
| `IsConfirmed` | `bool` | True once confirmed, with the circle resting at the end. Binds two-way; set it to false, or call `Reset()`, to slide it back. |
| `IsReadOnly` | `bool` | Prevents dragging and keyboard confirmation while still showing the state. |
| `Progress` | `double` | How far the circle is along the track, from 0 at the start to 1 at the end. Read-only. |
| `Size` | [`ControlSize`](/csharp/control-size) | Height of the track and size of the circle. The default is `Medium`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Confirm()` | `bool` | Confirms as if the circle had been dragged to the end and held. Returns false if already confirmed, read-only or disabled. |
| `OnConfirmed()` <span class="kit-access">protected</span> | `void` | Raises `Confirmed`. |
| `Reset()` | `bool` | Slides the circle back to the start and clears `IsConfirmed`. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Confirmed` | `EventArgs` | Raised once, after the circle has been held at the end for `HoldDuration`, or confirmed from the keyboard. |
| `ResetCompleted` | `EventArgs` | Raised when a confirmed control slides back to the start. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnConfirmed()` | Raises `Confirmed`. |

## See also

- [SlideToConfirm component](/components/slide-to-confirm)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
