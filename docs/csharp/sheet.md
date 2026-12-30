# Sheet Class

A panel that rises from the bottom edge over a scrim, dismissed by dragging it down, tapping outside it, or pressing Escape.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class Sheet : ContentControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Sheet](/csharp/sheet)  
**Derived:** [ActionSheet](/csharp/action-sheet), [SelectionSheet](/csharp/selection-sheet)

<!-- inherits Avalonia.Controls.ContentControl -->

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var sheet = new Sheet
{
    Title = "Filters",
    Detent = SheetDetent.Half,
    Content = new TextBlock { Text = "Choose filters" },
};

sheet.Closed += (_, _) => System.Diagnostics.Debug.WriteLine("Sheet closed");
sheet.Open();
```

## Remarks

Make it the last child of the Panel that wraps the page, because it fills its parent. People drag it by the handle. A drag on the content scrolls the content.

## Constructors

| Name | Description |
| --- | --- |
| `Sheet()` | Creates a `Sheet`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `DetentProperty` | `StyledProperty<SheetDetent>` | Identifies the `Detent` property. |
| `FinalFocusControlProperty` | `StyledProperty<Control?>` | Identifies the `FinalFocusControl` property. |
| `InitialFocusControlProperty` | `StyledProperty<Control?>` | Identifies the `InitialFocusControl` property. |
| `IsDismissableProperty` | `StyledProperty<bool>` | Identifies the `IsDismissable` property. |
| `IsOpenProperty` | `StyledProperty<bool>` | Identifies the `IsOpen` property. |
| `RestoreFocusProperty` | `StyledProperty<bool>` | Identifies the `RestoreFocus` property. |
| `ShowHandleProperty` | `StyledProperty<bool>` | Identifies the `ShowHandle` property. |
| `SurfaceMaxWidthProperty` | `StyledProperty<double>` | Identifies the `SurfaceMaxWidth` property. |
| `TitleProperty` | `StyledProperty<string?>` | Identifies the `Title` property. |
| `TrapFocusProperty` | `StyledProperty<bool>` | Identifies the `TrapFocus` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Detent` | [`SheetDetent`](/csharp/sheet-detent) | How tall the sheet rests. Defaults to `Content`. |
| `FinalFocusControl` | `Control?` | Optional focus target when the surface closes. |
| `InitialFocusControl` | `Control?` | Optional first focus target inside the open surface. |
| `IsDismissable` | `bool` | Whether the scrim, a downward drag and Escape all close the sheet. Turn it off for a sheet the person must answer rather than leave, and give them a button that closes it. The default is `true`. |
| `IsOpen` | `bool` | Whether the sheet is up. Binds two-way, so dragging it away writes false back. |
| `RestoreFocus` | `bool` | Returns focus to the trigger or FinalFocusControl when closed. The default is `true`. |
| `ShowHandle` | `bool` | Whether the handle at the top is shown. People drag the sheet by it. The default is `true`. |
| `SurfaceMaxWidth` | `double` | How wide the panel may get. A wider window shows it centered at this width, so a row does not run the length of a desktop screen. Set it to infinity to fill the window at any size. The default is `640`. |
| `Title` | `string?` | Caption above the content. A sheet covers what explained it, so it should say what it is. |
| `TrapFocus` | `bool` | Cycles Tab and Shift+Tab within the open surface. The default is `true`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Close(SheetCloseReason)` | `bool` | Closes the sheet, whatever `IsDismissable` says. |
| `OnClosed(SheetClosedEventArgs)` <span class="kit-access">protected</span> | `void` | Raises both close completion events. |
| `OnClosing(SheetClosingEventArgs)` <span class="kit-access">protected</span> | `void` | Raises `Closing`. |
| `OnOpened()` <span class="kit-access">protected</span> | `void` | Raises `Opened`. |
| `OnOpening(CancelEventArgs)` <span class="kit-access">protected</span> | `void` | Raises `Opening`. |
| `Open()` | `bool` | Opens the sheet. Returns false when opening is canceled. |

::: details Declarations
```csharp
public bool Close(SheetCloseReason reason = SheetCloseReason.Programmatic);
protected virtual void OnClosed(SheetClosedEventArgs e);
protected virtual void OnClosing(SheetClosingEventArgs e);
protected virtual void OnOpened();
protected virtual void OnOpening(CancelEventArgs e);
public bool Open();
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Closed` | `EventArgs` | Raised once the sheet has finished closing. |
| `ClosedDetailed` | [`SheetClosedEventArgs`](/csharp/sheet-closed-event-args) | Raised after closing with the dismissal reason. |
| `Closing` | [`SheetClosingEventArgs`](/csharp/sheet-closing-event-args) | Raised before closing. Set Cancel to keep the sheet open. |
| `Opened` | `EventArgs` | Raised once the sheet is up. |
| `Opening` | `CancelEventArgs` | Raised before opening. Set Cancel to keep the sheet closed. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnClosed(SheetClosedEventArgs e)` | Raises both close completion events. |
| `void OnClosing(SheetClosingEventArgs e)` | Raises `Closing`. |
| `void OnOpened()` | Raises `Opened`. |
| `void OnOpening(CancelEventArgs e)` | Raises `Opening`. |

## See also

- [Sheet component](/components/sheet)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
