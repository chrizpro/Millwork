# DialogOpeningEventArgs Class

Cancelable arguments for a dialog opening.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public sealed class DialogOpeningEventArgs : CancelEventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [CancelEventArgs](https://learn.microsoft.com/dotnet/api/system.componentmodel.canceleventargs) → [DialogOpeningEventArgs](/csharp/dialog-opening-event-args)

<!-- inherits System.ComponentModel.CancelEventArgs -->

## Examples

```csharp
using Millwork.Controls;

var control = new Dialog();
control.Opening += (sender, e) =>
{
    // e is a DialogOpeningEventArgs.
};
```

## Constructors

| Name | Description |
| --- | --- |
| `DialogOpeningEventArgs()` | Creates a `DialogOpeningEventArgs`. |

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
