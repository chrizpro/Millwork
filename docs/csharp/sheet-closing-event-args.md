# SheetClosingEventArgs Class

Cancelable arguments for sheet closing.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class SheetClosingEventArgs : CancelEventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [CancelEventArgs](https://learn.microsoft.com/dotnet/api/system.componentmodel.canceleventargs) → [SheetClosingEventArgs](/csharp/sheet-closing-event-args)

<!-- inherits System.ComponentModel.CancelEventArgs -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Sheet();
control.Closing += (sender, e) =>
{
    // e is a SheetClosingEventArgs.
};
```

## Constructors

| Name | Description |
| --- | --- |
| `SheetClosingEventArgs(SheetCloseReason)` | Cancelable arguments for sheet closing. |

::: details Declarations
```csharp
public SheetClosingEventArgs(SheetCloseReason reason);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Reason` | [`SheetCloseReason`](/csharp/sheet-close-reason) | Why closing was requested. |

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
