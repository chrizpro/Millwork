# ToastEventArgs Class

Arguments for toast host lifecycle events.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class ToastEventArgs : EventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [ToastEventArgs](/csharp/toast-event-args)  
**Derived:** [ToastDismissedEventArgs](/csharp/toast-dismissed-event-args)

<!-- inherits System.EventArgs -->

## Examples

```csharp
using Millwork.Controls;

var control = new ToastHost();
control.ToastQueued += (sender, e) =>
{
    // e is a ToastEventArgs.
};
```

## Constructors

| Name | Description |
| --- | --- |
| `ToastEventArgs(ToastItem)` | Arguments for toast host lifecycle events. |

::: details Declarations
```csharp
public ToastEventArgs(ToastItem toast);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Toast` | [`ToastItem`](/csharp/toast-item) | The affected toast. |

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
