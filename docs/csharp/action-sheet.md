# ActionSheet Class

A Sheet of actions that closes itself when one is chosen: the thumb-reachable answer to a context menu.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class ActionSheet : Sheet
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Sheet](/csharp/sheet) → [ActionSheet](/csharp/action-sheet)

<!-- inherits Avalonia.Controls.ContentControl -->

## Remarks

Fill it with `ActionSheetItem`s. It closes in the same ways as a `Sheet`.

## Constructors

| Name | Description |
| --- | --- |
| `ActionSheet()` | Creates an `ActionSheet`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `DetentProperty` | `StyledProperty<SheetDetent>` | Identifies the `Detent` property. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `FinalFocusControlProperty` | `StyledProperty<Control?>` | Identifies the `FinalFocusControl` property. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `InitialFocusControlProperty` | `StyledProperty<Control?>` | Identifies the `InitialFocusControl` property. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `IsDismissableProperty` | `StyledProperty<bool>` | Identifies the `IsDismissable` property. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `IsOpenProperty` | `StyledProperty<bool>` | Identifies the `IsOpen` property. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `RestoreFocusProperty` | `StyledProperty<bool>` | Identifies the `RestoreFocus` property. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `ShowHandleProperty` | `StyledProperty<bool>` | Identifies the `ShowHandle` property. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `SurfaceMaxWidthProperty` | `StyledProperty<double>` | Identifies the `SurfaceMaxWidth` property. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `TitleProperty` | `StyledProperty<string?>` | Identifies the `Title` property. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `TrapFocusProperty` | `StyledProperty<bool>` | Identifies the `TrapFocus` property. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Detent` | [`SheetDetent`](/csharp/sheet-detent) | How tall the sheet rests. Defaults to `Content`. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `FinalFocusControl` | `Control?` | Optional focus target when the surface closes. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `InitialFocusControl` | `Control?` | Optional first focus target inside the open surface. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `IsDismissable` | `bool` | Whether the scrim, a downward drag and Escape all close the sheet. Turn it off for a sheet the person must answer rather than leave, and give them a button that closes it. The default is `true`. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `IsOpen` | `bool` | Whether the sheet is up. Binds two-way, so dragging it away writes false back. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `RestoreFocus` | `bool` | Returns focus to the trigger or FinalFocusControl when closed. The default is `true`. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `ShowHandle` | `bool` | Whether the handle at the top is shown. People drag the sheet by it. The default is `true`. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `SurfaceMaxWidth` | `double` | How wide the panel may get. A wider window shows it centered at this width, so a row does not run the length of a desktop screen. Set it to infinity to fill the window at any size. The default is `640`. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `Title` | `string?` | Caption above the content. A sheet covers what explained it, so it should say what it is. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `TrapFocus` | `bool` | Cycles Tab and Shift+Tab within the open surface. The default is `true`. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Close(SheetCloseReason)` | `bool` | Closes the sheet, whatever `IsDismissable` says. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `OnActionInvoked(ActionSheetItem)` <span class="millwork-access">protected</span> | `void` | Raises `ActionInvoked`. |
| `OnClosed(SheetClosedEventArgs)` <span class="millwork-access">protected</span> | `void` | Raises both close completion events. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `OnClosing(SheetClosingEventArgs)` <span class="millwork-access">protected</span> | `void` | Raises `Closing`. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `OnOpened()` <span class="millwork-access">protected</span> | `void` | Raises `Opened`. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `OnOpening(CancelEventArgs)` <span class="millwork-access">protected</span> | `void` | Raises `Opening`. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `Open()` | `bool` | Opens the sheet. Returns false when opening is canceled. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |

::: details Declarations
```csharp
protected virtual void OnActionInvoked(ActionSheetItem item);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `ActionInvoked` | [`ActionSheetInvokedEventArgs`](/csharp/action-sheet-invoked-event-args) | Raised after an action item is invoked. |
| `Closed` | `EventArgs` | Raised once the sheet has finished closing. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `ClosedDetailed` | [`SheetClosedEventArgs`](/csharp/sheet-closed-event-args) | Raised after closing with the dismissal reason. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `Closing` | [`SheetClosingEventArgs`](/csharp/sheet-closing-event-args) | Raised before closing. Set Cancel to keep the sheet open. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `Opened` | `EventArgs` | Raised once the sheet is up. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `Opening` | `CancelEventArgs` | Raised before opening. Set Cancel to keep the sheet closed. <span class="millwork-from">(Inherited from [Sheet](/csharp/sheet))</span> |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnActionInvoked(ActionSheetItem item)` | Raises `ActionInvoked`. |
| `void OnClosed(SheetClosedEventArgs e)` | Raises both close completion events. |
| `void OnClosing(SheetClosingEventArgs e)` | Raises `Closing`. |
| `void OnOpened()` | Raises `Opened`. |
| `void OnOpening(CancelEventArgs e)` | Raises `Opening`. |

## See also

- [ActionSheet component](/components/action-sheet)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
