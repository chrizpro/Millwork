# ToastDismissedEventArgs Class

Arguments raised after a toast is dismissed.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class ToastDismissedEventArgs : ToastEventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [ToastEventArgs](/csharp/toast-event-args) → [ToastDismissedEventArgs](/csharp/toast-dismissed-event-args)

<!-- inherits System.EventArgs -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new ToastHost();
control.ToastDismissed += (sender, e) =>
{
    // e is a ToastDismissedEventArgs.
};
```

## Constructors

| Name | Description |
| --- | --- |
| `ToastDismissedEventArgs(ToastItem, ToastDismissReason)` | Arguments raised after a toast is dismissed. |

::: details Declarations
```csharp
public ToastDismissedEventArgs(ToastItem toast, ToastDismissReason reason);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Reason` | [`ToastDismissReason`](/csharp/toast-dismiss-reason) | Why the toast was removed. |
| `Toast` | [`ToastItem`](/csharp/toast-item) | The affected toast. <span class="kit-from">(Inherited from [ToastEventArgs](/csharp/toast-event-args))</span> |

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
