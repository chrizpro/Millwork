# Slide to Confirm

## Overview

`SlideToConfirm` is a pill-shaped track with a circle you drag from the left to the right and hold at
the far end before anything happens. Use it for actions that are hard to undo and easy to trigger by
accident on a touch screen: sending a payment, ending a shift, deleting an account, unlocking a door.

## Examples

<Example
  example="slide-to-confirm"
  poster="/snapshots/fig-slide-to-confirm-light.png"
  posterDark="/snapshots/fig-slide-to-confirm-dark.png"
  :height="600"
  caption="Drag the circle to the end and keep it there for a moment. Let go sooner and it springs back." />

```xml
<kit:SlideToConfirm Content="Slide to pay" ConfirmedContent="Paid"
                    Confirmed="OnPaid" />
```

A tap does nothing. A drag that stops short springs back. The action happens only after the circle has
been held at the end for `HoldDuration`, which is 600 milliseconds by default, so a quick flick or a
brush against the edge cannot confirm by accident. Set `HoldDuration` to zero to confirm the moment the
circle arrives.

`Confirmed` fires once. `Command` and `CommandParameter` work as they do on a button and run at the
same moment, so a view model can handle it without code-behind.

```xml
<kit:SlideToConfirm Content="Slide to end shift"
                    Command="{Binding EndShiftCommand}"
                    IsConfirmed="{Binding ShiftEnded}" />
```

### After it confirms

By default the circle stays at the end, shows a check mark and `ConfirmedContent`, and the control stays
confirmed. That tells people the action is done. `IsConfirmed` is two-way: set it to `false`, or call
`Reset()`, to slide the circle back. Set `AutoReset="True"` for an action that can happen again, such as
a door that locks again, and the circle returns to the start on its own a moment after confirming.

### Keyboard and screen readers

Dragging is not possible for everyone, so the control is focusable and **Enter** or **Space** confirms
straight away, the same as a finished drag. **Escape** resets a confirmed control. Because the keyboard
route skips the hold, keep your own safeguard in mind for the most destructive actions, such as a
confirmation dialog or an undo.

### Sizes and read-only

`Size` takes `Small`, `Medium` or `Large` and scales the track and the circle together. `IsReadOnly`
shows the control in its current state but ignores dragging and the keyboard. Under
`KitPreferences.ReduceMotion` the circle jumps instead of sliding.

## Usage notes

Use it sparingly. A slider that must be dragged is slower than a button, and that is the point, so
keep it for the one action on a screen that deserves the friction. For a reversible action, a normal
[Button](/components/button) and an undo are friendlier. For a choice between several things, use a
[Dialog](/components/dialog) or [Action Sheet](/components/action-sheet).

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`SlideToConfirm`](/csharp/slide-to-confirm) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AutoReset` | `bool` | `false` | Slides back to the start shortly after confirming, ready to be used again. |
| `Command` | `ICommand?` | `null` | Executed when the action is confirmed. |
| `CommandParameter` | `object?` | `null` | Passed to `Command`. |
| `ConfirmedContent` | `object?` | `null` | What the track says once confirmed. Unset keeps showing `Content`. |
| `Content` | `object?` | `null` | What the track says before it is confirmed, such as "Slide to pay". <span class="kit-from kit-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `HoldDuration` | `TimeSpan` | `600 ms` | How long the circle must be held at the end before the action fires. Zero fires on arrival. |
| `IsConfirmed` | `bool` | `false` | True once confirmed, with the circle at the end. Binds two-way. |
| `IsReadOnly` | `bool` | `false` | Prevents dragging and keyboard confirmation. |
| `Progress` | `double` | `—` | How far the circle is along the track, from 0 to 1. Read-only. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Height of the track and size of the circle. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Confirm()` | `bool` | Confirms as if the circle had been dragged to the end and held. False if already confirmed, read-only or disabled. |
| `Reset()` | `bool` | Slides the circle back to the start and clears `IsConfirmed`. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Confirmed` | `EventArgs` | Raised once, after the hold, or when confirmed from the keyboard or by `Confirm()`. |
| `ResetCompleted` | `EventArgs` | Raised when the circle has slid back to the start. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `kit|SlideToConfirm`. A name with a colon is a state: add it to the type, as in `kit|SlideToConfirm:confirmed`. A name that starts with `Kit` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `KitBrushSurfaceVariant` | The track. |
| `KitBrushPrimary` | The circle. |
| `KitBrushPrimarySubtle` | The fill behind the circle. |
| `KitBrushSuccess` | The circle once confirmed. |
| `KitBrushSuccessSubtle` | The fill once confirmed. |
| `KitBrushFocusRing` | The track's outline when focused from the keyboard. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:confirmed` | `IsConfirmed` is true. |
| `:dragging` | Someone is dragging it. |
| `:holding` | The handle is held at the end until `HoldDuration` has passed. |
| `:large`, `:medium`, `:small` | `Size` has this value. |
| `:readonly` | `IsReadOnly` is true. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `KitBrushFocusRing` | Border of the track in `:focus-visible`. |
| `KitBrushForegroundMuted` | Text. |
| `KitBrushForegroundOnAccent` | Text of the glyph. |
| `KitBrushPrimary` | Background of the thumb. |
| `KitBrushPrimaryPressed` | Background of the thumb in `:holding`. |
| `KitBrushPrimarySubtle` | Background of the fill. |
| `KitBrushSuccess` | Background of the thumb in `:confirmed`. |
| `KitBrushSuccessSubtle` | Background of the fill in `:confirmed`. |
| `KitBrushSurfaceVariant` | Background. |
