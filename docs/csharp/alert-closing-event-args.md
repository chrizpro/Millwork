# AlertClosingEventArgs Class

Cancelable closure arguments carrying the reason.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class AlertClosingEventArgs : CancelEventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [CancelEventArgs](https://learn.microsoft.com/dotnet/api/system.componentmodel.canceleventargs) → [AlertClosingEventArgs](/csharp/alert-closing-event-args)

<!-- inherits System.ComponentModel.CancelEventArgs -->

## Constructors

| Name | Description |
| --- | --- |
| `AlertClosingEventArgs(AlertCloseReason)` | Cancelable closure arguments carrying the reason. |

::: details Declarations
```csharp
public AlertClosingEventArgs(AlertCloseReason reason);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Reason` | [`AlertCloseReason`](/csharp/alert-close-reason) | The reason for the request. |

## See also

- [Alert component](/components/alert)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
