# AlertDialog Class

A Dialog used for confirmation and destructive decisions.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class AlertDialog : Dialog
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Dialog](/csharp/dialog) → [AlertDialog](/csharp/alert-dialog)

<!-- inherits Avalonia.Controls.ContentControl -->

## Constructors

| Name | Description |
| --- | --- |
| `AlertDialog()` | Creates a `AlertDialog`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CloseOnEscapeProperty` | `StyledProperty<bool>` | Identifies the `CloseOnEscape` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `CloseOnScrimProperty` | `StyledProperty<bool>` | Identifies the `CloseOnScrim` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `DismissedEvent` | `RoutedEvent<RoutedEventArgs>` | Defines the legacy `Dismissed` event. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `EffectiveSurfaceMaxWidthProperty` | `DirectProperty<Dialog, double>` | Identifies the `EffectiveSurfaceMaxWidth` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `FinalFocusControlProperty` | `StyledProperty<Control?>` | Identifies the `FinalFocusControl` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `FooterProperty` | `StyledProperty<object?>` | Identifies the `Footer` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `FooterTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `FooterTemplate` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `HeaderProperty` | `StyledProperty<object?>` | Identifies the `Header` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `HeaderTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `HeaderTemplate` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `InitialFocusControlProperty` | `StyledProperty<Control?>` | Identifies the `InitialFocusControl` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `IsDismissibleProperty` | `StyledProperty<bool>` | Identifies the `IsDismissible` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `IsFullScreenProperty` | `StyledProperty<bool>` | Identifies the `IsFullScreen` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `IsFullWidthProperty` | `StyledProperty<bool>` | Identifies the `IsFullWidth` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `IsOpenProperty` | `StyledProperty<bool>` | Identifies the `IsOpen` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `PartCloseButton` | `string` | The close-button template part. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `PartScrim` | `string` | The scrim template part. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `PlacementProperty` | `StyledProperty<DialogPlacement>` | Identifies the `Placement` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `RestoreFocusProperty` | `StyledProperty<bool>` | Identifies the `RestoreFocus` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `ScrimBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `ScrimBrush` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `ShowCloseButtonProperty` | `StyledProperty<bool>` | Identifies the `ShowCloseButton` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `SizeProperty` | `StyledProperty<DialogSize>` | Identifies the `Size` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `SurfaceMaxHeightProperty` | `StyledProperty<double>` | Identifies the `SurfaceMaxHeight` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `SurfaceMaxWidthProperty` | `StyledProperty<double>` | Identifies the `SurfaceMaxWidth` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `TitleProperty` | `StyledProperty<string?>` | Identifies the `Title` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `TrapFocusProperty` | `StyledProperty<bool>` | Identifies the `TrapFocus` property. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CloseCommand` | `ICommand` | Closes the dialog. Bind a close button of your own to it. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `CloseOnEscape` | `bool` | Whether Escape closes the dialog. `IsDismissible` has to be true as well. The default is `true`. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `CloseOnScrim` | `bool` | Whether pressing beside the dialog closes it. `IsDismissible` has to be true as well. The default is `true`. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `EffectiveSurfaceMaxWidth` | `double` | The widest the surface can be, from `SurfaceMaxWidth` when it is set and from `Size` when it is not. Read-only. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `FinalFocusControl` | `Control?` | Optional focus target when the surface closes. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `Footer` | `object?` | Gets or sets content rendered below the dialog body. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `FooterTemplate` | `IDataTemplate?` | Gets or sets the template used to render `Footer`. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `Header` | `object?` | Gets or sets content rendered in the header beside the optional title. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `HeaderTemplate` | `IDataTemplate?` | Gets or sets the template used to render `Header`. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `InitialFocusControl` | `Control?` | Optional first focus target inside the open surface. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `IsDismissible` | `bool` | Gets or sets whether the close button, Escape and the scrim may close the dialog. The default is `true`. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `IsFullScreen` | `bool` | Fills the host, ignoring surface size limits and outside margins. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `IsFullWidth` | `bool` | Stretches the surface to the available width, capped by SurfaceMaxWidth. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `IsOpen` | `bool` | Gets or sets whether the dialog is displayed. Binds two-way. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `Placement` | [`DialogPlacement`](/csharp/dialog-placement) | Where the surface sits on the scrim: the center, the default, or against the top or the bottom edge. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `RestoreFocus` | `bool` | Returns focus to the trigger or FinalFocusControl when closed. The default is `true`. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `ScrimBrush` | `IBrush?` | The overlay brush. Defaults to the theme scrim token. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `ShowCloseButton` | `bool` | Whether the close button is shown. `IsDismissible` has to be true as well. The default is `true`. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `Size` | [`DialogSize`](/csharp/dialog-size) | How wide the surface can be: small, medium (the default), large or extra large, or the whole screen. A `SurfaceMaxWidth` you set yourself takes precedence. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `SurfaceMaxHeight` | `double` | Maximum surface height. The body scrolls while the header and footer remain visible. The default is `∞`. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `SurfaceMaxWidth` | `double` | Maximum surface width in device-independent pixels, default 480. Positive infinity removes the cap. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `Title` | `string?` | Gets or sets the optional text heading. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `TrapFocus` | `bool` | Cycles Tab and Shift+Tab within the open surface. The default is `true`. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `CanClose(DialogCloseReason)` <span class="millwork-access">protected</span> | `bool` | Evaluates per-reason dismissal settings. Override for a reusable dismissal policy. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `Close(DialogCloseReason)` | `bool` | Requests that the dialog close. Returns false when it is closed or closing is canceled. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `OnClosed(DialogClosedEventArgs)` <span class="millwork-access">protected</span> | `void` | Raises `Closed`. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `OnClosing(DialogClosingEventArgs)` <span class="millwork-access">protected</span> | `void` | Raises `Closing`. Override to specialize the closing decision. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `OnOpened()` <span class="millwork-access">protected</span> | `void` | Raises `Opened`. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `OnOpening(DialogOpeningEventArgs)` <span class="millwork-access">protected</span> | `void` | Raises `Opening`. Override to specialize the opening decision. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `Open()` | `bool` | Opens the dialog. Returns false when opening is canceled. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Closed` | [`DialogClosedEventArgs`](/csharp/dialog-closed-event-args) | Raised after the dialog closes. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `Closing` | [`DialogClosingEventArgs`](/csharp/dialog-closing-event-args) | Raised before the dialog closes. Set Cancel to keep it open. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `Dismissed` | `RoutedEventArgs` | Raised after people close the dialog with the close button, Escape or a press beside it. `Closed` also covers your own code. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `Opened` | `EventArgs` | Raised after the dialog opens. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `Opening` | [`DialogOpeningEventArgs`](/csharp/dialog-opening-event-args) | Raised before the dialog opens. Set Cancel to keep it closed. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `bool CanClose(DialogCloseReason reason)` | Evaluates per-reason dismissal settings. Override for a reusable dismissal policy. |
| `void OnClosed(DialogClosedEventArgs e)` | Raises `Closed`. |
| `void OnClosing(DialogClosingEventArgs e)` | Raises `Closing`. Override to specialize the closing decision. |
| `void OnOpened()` | Raises `Opened`. |
| `void OnOpening(DialogOpeningEventArgs e)` | Raises `Opening`. Override to specialize the opening decision. |

## See also

- [Dialog component](/components/dialog)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
