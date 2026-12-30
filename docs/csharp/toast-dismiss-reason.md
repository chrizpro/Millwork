# ToastDismissReason Enum

Why a toast left its host.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum ToastDismissReason
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [ToastDismissReason](/csharp/toast-dismiss-reason)

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Programmatic` | 0 | Application code dismissed the toast. |
| `TimedOut` | 1 | The toast lifetime elapsed. |
| `ActionInvoked` | 2 | The optional action was invoked. |
| `CloseRequested` | 3 | The toast close affordance was pressed. |
| `HostCleared` | 4 | The host was cleared or detached. |

## Used by

- [`ToastDismissedEventArgs.Reason`](/csharp/toast-dismissed-event-args)

## See also

- [ToastHost component](/components/toast-host)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
