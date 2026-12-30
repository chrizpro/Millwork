# ToastHost Class

Where toasts appear. Put one last in the root panel of a screen and call Show; it queues what does not fit and dismisses each after its time.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class ToastHost : ItemsControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [ToastHost](/csharp/toast-host)

<!-- inherits Avalonia.Controls.ItemsControl -->

## Remarks

For many messages, from anywhere in the app. For one message with a bound open state, use an `Alert` with its snackbar presentation.

## Constructors

| Name | Description |
| --- | --- |
| `ToastHost()` | Creates a `ToastHost`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CanShowToastProperty` | `StyledProperty<Func<ToastItem, bool>?>` | Identifies the `CanShowToast` property. |
| `DurationProperty` | `StyledProperty<TimeSpan>` | Identifies the `Duration` property. |
| `MaxVisibleProperty` | `StyledProperty<int>` | Identifies the `MaxVisible` property. |
| `PauseOnPointerOverProperty` | `StyledProperty<bool>` | Identifies the `PauseOnPointerOver` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanShowToast` | `Func<ToastItem, bool>?` | Decides whether a toast is shown. Use it to leave out a message that is already on the screen. |
| `Duration` | `TimeSpan` | How long a toast stays when `Show()` is not given a duration. The default is `4 s`. |
| `MaxVisible` | `int` | How many toasts show at once. The rest wait their turn. The default is `3`. |
| `PauseOnPointerOver` | `bool` | Keeps hovered messages available; leaving resumes their remaining lifetime. The default is `true`. |
| `PendingCount` | `int` | How many toasts are waiting for room. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Clear()` | `void` | Removes every toast, showing and queued. |
| `CreateToast(object, AlertSeverity, TimeSpan, string?)` <span class="kit-access">protected</span> | [`ToastItem`](/csharp/toast-item) | Creates the item used by `Show()`. Override for a custom toast subtype. |
| `Dismiss(ToastItem, ToastDismissReason)` | `bool` | Removes a toast now, whether it is showing or still queued. |
| `OnToastDismissed(ToastDismissedEventArgs)` <span class="kit-access">protected</span> | `void` | Raises `ToastDismissed`. |
| `OnToastPresented(ToastEventArgs)` <span class="kit-access">protected</span> | `void` | Raises `ToastPresented`. |
| `OnToastQueued(ToastEventArgs)` <span class="kit-access">protected</span> | `void` | Raises `ToastQueued`. |
| `Pause(ToastItem)` | `bool` | Pauses a visible toast while retaining its remaining lifetime. |
| `Resume(ToastItem)` | `bool` | Resumes a paused toast with its remaining lifetime. |
| `Show(object, AlertSeverity, TimeSpan?, string?, Action?)` | [`ToastItem`](/csharp/toast-item) | Shows a message, or queues it if `MaxVisible` are already up. |
| `Update(ToastItem, object, AlertSeverity?)` | `bool` | Updates a visible or queued message and optionally its severity, preserving its timer. |

::: details Declarations
```csharp
public void Clear();
protected virtual ToastItem CreateToast(object message, AlertSeverity severity, TimeSpan lifetime, string? actionText);
public bool Dismiss(ToastItem toast, ToastDismissReason reason = ToastDismissReason.Programmatic);
protected virtual void OnToastDismissed(ToastDismissedEventArgs e);
protected virtual void OnToastPresented(ToastEventArgs e);
protected virtual void OnToastQueued(ToastEventArgs e);
public bool Pause(ToastItem toast);
public bool Resume(ToastItem toast);
public ToastItem Show(object message, AlertSeverity severity = AlertSeverity.Info, TimeSpan? duration = null, string? actionText = null, Action? action = null);
public bool Update(ToastItem toast, object message, AlertSeverity? severity = null);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `ToastDismissed` | [`ToastDismissedEventArgs`](/csharp/toast-dismissed-event-args) | Raised after a visible or queued toast is removed. |
| `ToastPresented` | [`ToastEventArgs`](/csharp/toast-event-args) | Raised when a toast becomes visible. |
| `ToastQueued` | [`ToastEventArgs`](/csharp/toast-event-args) | Raised when a toast is waiting for room. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `ToastItem CreateToast(object message, AlertSeverity severity, TimeSpan lifetime, string? actionText)` | Creates the item used by `Show()`. Override for a custom toast subtype. |
| `void OnToastDismissed(ToastDismissedEventArgs e)` | Raises `ToastDismissed`. |
| `void OnToastPresented(ToastEventArgs e)` | Raises `ToastPresented`. |
| `void OnToastQueued(ToastEventArgs e)` | Raises `ToastQueued`. |

## See also

- [ToastHost component](/components/toast-host)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
