# Dialog Class

Represents a themed, in-tree dialog with cancelable opening and closing and explicit close reasons.
It is not a native window and does not return a task containing a result.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class Dialog : ContentControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Dialog](/csharp/dialog)  
**Derived:** [AlertDialog](/csharp/alert-dialog)

<!-- inherits Avalonia.Controls.ContentControl -->

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;
using KitButton = AvaloniaControls.Kit.Controls.Button;

var opener = new KitButton { Content = "Open editor" };
var cancel = new KitButton { Content = "Cancel", Variant = ButtonVariant.Outlined };
var dialog = new Dialog
{
    Title = "Edit profile",
    CloseOnScrim = false,
    IsFullWidth = true,
    SurfaceMaxWidth = 560,
    Content = new TextField { Label = "Display name", Text = "Alex Morgan" },
    Footer = cancel,
};
opener.Click += (_, _) => dialog.Open();
cancel.Click += (_, _) => dialog.Close();

// Put this root in your window or view. The dialog is last, above the page.
var root = new Panel { Children = { opener, dialog } };
```

Cancel a close by reason:

```csharp
dialog.Closing += (_, e) =>
{
    if (e.Reason == DialogCloseReason.ScrimPressed)
        e.Cancel = true;
};
dialog.Closed += (_, e) =>
    System.Diagnostics.Debug.WriteLine($"Closed: {e.Reason}");
```

## Remarks

The dialog is a control you place in the visual tree, above the page it covers. Give its root enough
room to host the scrim and surface. Coordinate background interaction and focus in the containing view;
do not disable the shared root, which would disable the dialog too.

`Open` and `Close` report the requested state, not an application save result. Use your view model's
state for the result of an editor workflow. Hiding the close button does not prevent application code
from closing the dialog.

## Constructors

| Name | Description |
| --- | --- |
| `Dialog()` | Creates a closed dialog. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CloseOnEscapeProperty` | `StyledProperty<bool>` | Identifies the `CloseOnEscape` property. |
| `CloseOnScrimProperty` | `StyledProperty<bool>` | Identifies the `CloseOnScrim` property. |
| `DismissedEvent` | `RoutedEvent<RoutedEventArgs>` | Defines the legacy `Dismissed` event. |
| `EffectiveSurfaceMaxWidthProperty` | `DirectProperty<Dialog, double>` | Identifies the `EffectiveSurfaceMaxWidth` property. |
| `FinalFocusControlProperty` | `StyledProperty<Control?>` | Identifies the `FinalFocusControl` property. |
| `FooterProperty` | `StyledProperty<object?>` | Identifies the `Footer` property. |
| `FooterTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `FooterTemplate` property. |
| `HeaderProperty` | `StyledProperty<object?>` | Identifies the `Header` property. |
| `HeaderTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `HeaderTemplate` property. |
| `InitialFocusControlProperty` | `StyledProperty<Control?>` | Identifies the `InitialFocusControl` property. |
| `IsDismissibleProperty` | `StyledProperty<bool>` | Identifies the `IsDismissible` property. |
| `IsFullScreenProperty` | `StyledProperty<bool>` | Identifies the `IsFullScreen` property. |
| `IsFullWidthProperty` | `StyledProperty<bool>` | Identifies the `IsFullWidth` property. |
| `IsOpenProperty` | `StyledProperty<bool>` | Identifies the `IsOpen` property. |
| `PartCloseButton` | `string` | The close-button template part. |
| `PartScrim` | `string` | The scrim template part. |
| `PlacementProperty` | `StyledProperty<DialogPlacement>` | Identifies the `Placement` property. |
| `RestoreFocusProperty` | `StyledProperty<bool>` | Identifies the `RestoreFocus` property. |
| `ScrimBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `ScrimBrush` property. |
| `ShowCloseButtonProperty` | `StyledProperty<bool>` | Identifies the `ShowCloseButton` property. |
| `SizeProperty` | `StyledProperty<DialogSize>` | Identifies the `Size` property. |
| `SurfaceMaxHeightProperty` | `StyledProperty<double>` | Identifies the `SurfaceMaxHeight` property. |
| `SurfaceMaxWidthProperty` | `StyledProperty<double>` | Identifies the `SurfaceMaxWidth` property. |
| `TitleProperty` | `StyledProperty<string?>` | Identifies the `Title` property. |
| `TrapFocusProperty` | `StyledProperty<bool>` | Identifies the `TrapFocus` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CloseCommand` | `ICommand` | Closes the dialog. Bind a close button of your own to it. |
| `CloseOnEscape` | `bool` | Whether Escape closes the dialog. `IsDismissible` has to be true as well. The default is `true`. |
| `CloseOnScrim` | `bool` | Whether pressing beside the dialog closes it. `IsDismissible` has to be true as well. The default is `true`. |
| `EffectiveSurfaceMaxWidth` | `double` | The widest the surface can be, from `SurfaceMaxWidth` when it is set and from `Size` when it is not. Read-only. |
| `FinalFocusControl` | `Control?` | Optional focus target when the surface closes. |
| `Footer` | `object?` | Gets or sets content rendered below the dialog body. |
| `FooterTemplate` | `IDataTemplate?` | Gets or sets the template used to render `Footer`. |
| `Header` | `object?` | Gets or sets content rendered in the header beside the optional title. |
| `HeaderTemplate` | `IDataTemplate?` | Gets or sets the template used to render `Header`. |
| `InitialFocusControl` | `Control?` | Optional first focus target inside the open surface. |
| `IsDismissible` | `bool` | Gets or sets whether the close button, Escape and the scrim may close the dialog. The default is `true`. |
| `IsFullScreen` | `bool` | Fills the host, ignoring surface size limits and outside margins. |
| `IsFullWidth` | `bool` | Stretches the surface to the available width, capped by SurfaceMaxWidth. |
| `IsOpen` | `bool` | Gets or sets whether the dialog is displayed. Binds two-way. |
| `Placement` | [`DialogPlacement`](/csharp/dialog-placement) | Where the surface sits on the scrim: the center, the default, or against the top or the bottom edge. |
| `RestoreFocus` | `bool` | Returns focus to the trigger or FinalFocusControl when closed. The default is `true`. |
| `ScrimBrush` | `IBrush?` | The overlay brush. Defaults to the theme scrim token. |
| `ShowCloseButton` | `bool` | Whether the close button is shown. `IsDismissible` has to be true as well. The default is `true`. |
| `Size` | [`DialogSize`](/csharp/dialog-size) | How wide the surface can be: small, medium (the default), large or extra large, or the whole screen. A `SurfaceMaxWidth` you set yourself takes precedence. |
| `SurfaceMaxHeight` | `double` | Maximum surface height. The body scrolls while the header and footer remain visible. The default is `∞`. |
| `SurfaceMaxWidth` | `double` | Maximum surface width in device-independent pixels, default 480. Positive infinity removes the cap. |
| `Title` | `string?` | Gets or sets the optional text heading. |
| `TrapFocus` | `bool` | Cycles Tab and Shift+Tab within the open surface. The default is `true`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `CanClose(DialogCloseReason)` <span class="kit-access">protected</span> | `bool` | Evaluates per-reason dismissal settings. Override for a reusable dismissal policy. |
| `Close(DialogCloseReason)` | `bool` | Requests that the dialog close. Returns false when it is closed or closing is canceled. |
| `OnClosed(DialogClosedEventArgs)` <span class="kit-access">protected</span> | `void` | Raises `Closed`. |
| `OnClosing(DialogClosingEventArgs)` <span class="kit-access">protected</span> | `void` | Raises `Closing`. Override to specialize the closing decision. |
| `OnOpened()` <span class="kit-access">protected</span> | `void` | Raises `Opened`. |
| `OnOpening(DialogOpeningEventArgs)` <span class="kit-access">protected</span> | `void` | Raises `Opening`. Override to specialize the opening decision. |
| `Open()` | `bool` | Opens the dialog. Returns false when opening is canceled. |

::: details Declarations
```csharp
protected virtual bool CanClose(DialogCloseReason reason);
public bool Close(DialogCloseReason reason = DialogCloseReason.Programmatic);
protected virtual void OnClosed(DialogClosedEventArgs e);
protected virtual void OnClosing(DialogClosingEventArgs e);
protected virtual void OnOpened();
protected virtual void OnOpening(DialogOpeningEventArgs e);
public bool Open();
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Closed` | [`DialogClosedEventArgs`](/csharp/dialog-closed-event-args) | Raised after the dialog closes. |
| `Closing` | [`DialogClosingEventArgs`](/csharp/dialog-closing-event-args) | Raised before the dialog closes. Set Cancel to keep it open. |
| `Dismissed` | `RoutedEventArgs` | Raised after people close the dialog with the close button, Escape or a press beside it. `Closed` also covers your own code. |
| `Opened` | `EventArgs` | Raised after the dialog opens. |
| `Opening` | [`DialogOpeningEventArgs`](/csharp/dialog-opening-event-args) | Raised before the dialog opens. Set Cancel to keep it closed. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `bool CanClose(DialogCloseReason reason)` | Evaluates per-reason dismissal settings. Override for a reusable dismissal policy. |
| `void OnClosed(DialogClosedEventArgs e)` | Raises `Closed`. |
| `void OnClosing(DialogClosingEventArgs e)` | Raises `Closing`. Override to specialize the closing decision. |
| `void OnOpened()` | Raises `Opened`. |
| `void OnOpening(DialogOpeningEventArgs e)` | Raises `Opening`. Override to specialize the opening decision. |

## Template parts

| Name | Description |
| --- | --- |
| `PART_Scrim` | The backdrop that receives scrim presses. |
| `PART_CloseButton` | The close button. |

## See also

- [Dialog component](/components/dialog)
- [Behavior overrides](/recipes/behavior-overrides)
- [MVVM dialog](/recipes/mvvm-dialog)
- [Class index](/csharp/classes)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
