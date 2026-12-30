# DialogClosingEventArgs Class

Cancelable arguments for a dialog closing.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public sealed class DialogClosingEventArgs : CancelEventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [CancelEventArgs](https://learn.microsoft.com/dotnet/api/system.componentmodel.canceleventargs) → [DialogClosingEventArgs](/csharp/dialog-closing-event-args)

<!-- inherits System.ComponentModel.CancelEventArgs -->

## Examples

```csharp
using Millwork.Controls;

var control = new Dialog();
control.Closing += (sender, e) =>
{
    // e is a DialogClosingEventArgs.
};
```

## Constructors

| Name | Description |
| --- | --- |
| `DialogClosingEventArgs(DialogCloseReason)` | Cancelable arguments for a dialog closing. |

::: details Declarations
```csharp
public DialogClosingEventArgs(DialogCloseReason reason);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Reason` | [`DialogCloseReason`](/csharp/dialog-close-reason) | Why the close was requested. |

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
