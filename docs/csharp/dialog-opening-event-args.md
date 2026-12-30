# DialogOpeningEventArgs Class

Cancelable arguments for a dialog opening.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class DialogOpeningEventArgs : CancelEventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [CancelEventArgs](https://learn.microsoft.com/dotnet/api/system.componentmodel.canceleventargs) → [DialogOpeningEventArgs](/csharp/dialog-opening-event-args)

<!-- inherits System.ComponentModel.CancelEventArgs -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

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

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
