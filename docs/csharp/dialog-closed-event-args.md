# DialogClosedEventArgs Class

Arguments raised after a dialog closes.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class DialogClosedEventArgs : EventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [DialogClosedEventArgs](/csharp/dialog-closed-event-args)

<!-- inherits System.EventArgs -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Dialog();
control.Closed += (sender, e) =>
{
    // e is a DialogClosedEventArgs.
};
```

## Constructors

| Name | Description |
| --- | --- |
| `DialogClosedEventArgs(DialogCloseReason)` | Arguments raised after a dialog closes. |

::: details Declarations
```csharp
public DialogClosedEventArgs(DialogCloseReason reason);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Reason` | [`DialogCloseReason`](/csharp/dialog-close-reason) | Why the dialog closed. |

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
