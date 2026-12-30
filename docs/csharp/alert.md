# Alert Class

A message with an optional title, action and close button: inline in a page, or a transient snackbar bar.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class Alert : ContentControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Alert](/csharp/alert)

<!-- inherits Avalonia.Controls.ContentControl -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var alert = new Alert
{
    Severity = AlertSeverity.Warning,
    Title = "Heads up",
    Content = "Your trial ends in 3 days.",
    IsClosable = true,
};

var snackbar = new Alert
{
    Presentation = AlertPresentation.Snackbar,
    IsOpen = false,
    Content = "Message archived",
    ActionText = "Undo",
    AutoHideDuration = TimeSpan.FromSeconds(5),
};
snackbar.ActionInvoked += (_, _) => Restore();
snackbar.Open();
```

## Remarks

With `Presentation` set to `AlertPresentation.Snackbar` the alert becomes a transient bar that hides itself. Timing, pausing, the action and the open and close lifecycle work in either presentation. For many queued messages, use `ToastHost`.

## Constructors

| Name | Description |
| --- | --- |
| `Alert()` | Creates an open, informational, inline alert. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ActionCommandParameterProperty` | `StyledProperty<object?>` | Identifies the `ActionCommandParameter` property. |
| `ActionCommandProperty` | `StyledProperty<ICommand?>` | Identifies the `ActionCommand` property. |
| `ActionContentProperty` | `StyledProperty<object?>` | Identifies the `ActionContent` property. |
| `ActionContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `ActionContentTemplate` property. |
| `ActionInvokedEvent` | `RoutedEvent<RoutedEventArgs>` | Defines the `ActionInvoked` event. |
| `ActionTextProperty` | `StyledProperty<string?>` | Identifies the `ActionText` property. |
| `AppearanceProperty` | `StyledProperty<Appearance>` | Identifies the `Appearance` property. |
| `AutoHideDurationProperty` | `StyledProperty<TimeSpan>` | Identifies the `AutoHideDuration` property. |
| `CloseButtonTextProperty` | `StyledProperty<string>` | Identifies the `CloseButtonText` property. |
| `CloseOnEscapeProperty` | `StyledProperty<bool>` | Identifies the `CloseOnEscape` property. |
| `DismissOnActionProperty` | `StyledProperty<bool>` | Identifies the `DismissOnAction` property. |
| `IconProperty` | `StyledProperty<object?>` | Identifies the `Icon` property. |
| `IconTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `IconTemplate` property. |
| `IsClosableProperty` | `StyledProperty<bool>` | Identifies the `IsClosable` property. |
| `IsFullWidthProperty` | `StyledProperty<bool>` | Identifies the `IsFullWidth` property. |
| `IsLoadingProperty` | `StyledProperty<bool>` | Identifies the `IsLoading` property. |
| `IsOpenProperty` | `StyledProperty<bool>` | Identifies the `IsOpen` property. |
| `LastCloseReasonProperty` | `DirectProperty<Alert, AlertCloseReason>` | Identifies the `LastCloseReason` property. |
| `PauseOnFocusProperty` | `StyledProperty<bool>` | Identifies the `PauseOnFocus` property. |
| `PauseOnPointerOverProperty` | `StyledProperty<bool>` | Identifies the `PauseOnPointerOver` property. |
| `PauseWhenWindowInactiveProperty` | `StyledProperty<bool>` | Identifies the `PauseWhenWindowInactive` property. |
| `PresentationProperty` | `StyledProperty<AlertPresentation>` | Identifies the `Presentation` property. |
| `ResumeHideDurationProperty` | `StyledProperty<TimeSpan>` | Identifies the `ResumeHideDuration` property. |
| `SeverityProperty` | `StyledProperty<AlertSeverity>` | Identifies the `Severity` property. |
| `ShowIconProperty` | `StyledProperty<bool>` | Identifies the `ShowIcon` property. |
| `TitleProperty` | `StyledProperty<string?>` | Identifies the `Title` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ActionCommand` | `ICommand?` | The command run by the built-in action. |
| `ActionCommandParameter` | `object?` | The parameter passed to `ActionCommand`. |
| `ActionContent` | `object?` | Optional replacement for the built-in action button, such as a different control. It owns its own interactions; call `InvokeAction()` to use the standard policy. |
| `ActionContentTemplate` | `IDataTemplate?` | Template for action content. |
| `ActionText` | `string?` | Caption of the built-in action button, such as "Undo". Empty hides it. |
| `Appearance` | [`Appearance`](/csharp/appearance) | How strongly the severity color is used: `Subtle`, the default, tints the surface; `Solid` fills it with the severity color, for a banner that must be seen; and `Outline` draws only the border and the text. |
| `AutoHideDuration` | `TimeSpan` | Delay before the alert closes itself. Zero, the default, leaves it open until closed. |
| `CloseButtonText` | `string` | Accessible label for the close button. The default is `"Dismiss"`. |
| `CloseOnEscape` | `bool` | Allows Escape inside the alert to close it. The default is `true`. |
| `DismissOnAction` | `bool` | Whether using the action closes the alert. Turn it off when the result arrives later. The default is `true`. |
| `Icon` | `object?` | Custom icon replacing the severity glyph. |
| `IconTemplate` | `IDataTemplate?` | Template for custom icon content. |
| `IsClosable` | `bool` | Whether the template exposes a close button. |
| `IsFullWidth` | `bool` | Stretches across the available width, up to the inherited MaxWidth. Mostly for snackbars. |
| `IsLoading` | `bool` | Shows a spinner in place of the icon, for a message about work that is still going on. |
| `IsOpen` | `bool` | Whether the message is shown. True by default, so an inline alert is visible as soon as it exists. Start a snackbar with `IsOpen="False"` and call `Open()` when there is something to say. Binds two-way. |
| `LastCloseReason` | [`AlertCloseReason`](/csharp/alert-close-reason) | The reason of the most recently committed close, available in `Closed`. Read-only. |
| `PauseOnFocus` | `bool` | Pauses auto-hide while keyboard focus is inside the alert. The default is `true`. |
| `PauseOnPointerOver` | `bool` | Pauses auto-hide while the pointer is over the alert. The default is `true`. |
| `PauseWhenWindowInactive` | `bool` | Pauses auto-hide while the window is in the background, so a message is not missed. The default is `true`. |
| `Presentation` | [`AlertPresentation`](/csharp/alert-presentation) | Inline in the page, or a floating snackbar bar. Inline by default. |
| `ResumeHideDuration` | `TimeSpan` | Delay after resuming from a pause. Zero uses the time that was left when it paused. |
| `Severity` | [`AlertSeverity`](/csharp/alert-severity) | Semantic message meaning. Defaults to `Info`. |
| `ShowIcon` | `bool` | Whether severity or custom icons are shown. The default is `true`. |
| `Title` | `string?` | Optional heading displayed before the content. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Close()` | `bool` | Closes the alert, returning false when already closed or closing is canceled. |
| `Close(AlertCloseReason)` | `bool` | Requests closure with an explicit reason, preserving lifecycle cancellation. |
| `InvokeAction()` | `bool` | Runs the action. Returns false when the alert is closed or its command cannot execute. |
| `OnActionInvoked()` <span class="kit-access">protected</span> | `void` | Raises `ActionInvoked`. Override to add reusable action behavior. |
| `OnClosed()` <span class="kit-access">protected</span> | `void` | Raises `Closed`. |
| `OnClosing(AlertClosingEventArgs)` <span class="kit-access">protected</span> | `void` | Raises `Closing`. Override to apply a reusable closing policy. |
| `OnOpened()` <span class="kit-access">protected</span> | `void` | Raises `Opened`. |
| `OnOpening(CancelEventArgs)` <span class="kit-access">protected</span> | `void` | Raises `Opening`. |
| `Open()` | `bool` | Opens the alert, returning false when opening is canceled. Opening an open alert restarts its timer. |
| `PauseAutoHide()` | `void` | Pauses the timer until `ResumeAutoHide()`, independently of hover and focus. |
| `RestartAutoHide()` | `void` | Restarts the interval, as for a new message, without reopening the alert. |
| `ResumeAutoHide()` | `void` | Resumes timing once other pauses have ended. |

::: details Declarations
```csharp
public bool Close();
public bool Close(AlertCloseReason reason);
public bool InvokeAction();
protected virtual void OnActionInvoked();
protected virtual void OnClosed();
protected virtual void OnClosing(AlertClosingEventArgs e);
protected virtual void OnOpened();
protected virtual void OnOpening(CancelEventArgs e);
public bool Open();
public void PauseAutoHide();
public void RestartAutoHide();
public void ResumeAutoHide();
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `ActionInvoked` | `RoutedEventArgs` | Raised after the action is used. |
| `Closed` | `EventArgs` | Raised after closing. |
| `Closing` | [`AlertClosingEventArgs`](/csharp/alert-closing-event-args) | Raised before closing. Its arguments say why. Set `Cancel` to keep the alert open. |
| `Opened` | `EventArgs` | Raised after opening. |
| `Opening` | `CancelEventArgs` | Raised before opening. Set Cancel to keep the alert closed. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnActionInvoked()` | Raises `ActionInvoked`. Override to add reusable action behavior. |
| `void OnClosed()` | Raises `Closed`. |
| `void OnClosing(AlertClosingEventArgs e)` | Raises `Closing`. Override to apply a reusable closing policy. |
| `void OnOpened()` | Raises `Opened`. |
| `void OnOpening(CancelEventArgs e)` | Raises `Opening`. |

## See also

- [Alert component](/components/alert)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
