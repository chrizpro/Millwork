# SheetClosedEventArgs Class

Arguments raised after a sheet closes.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class SheetClosedEventArgs : EventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [SheetClosedEventArgs](/csharp/sheet-closed-event-args)

<!-- inherits System.EventArgs -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Sheet();
control.ClosedDetailed += (sender, e) =>
{
    // e is a SheetClosedEventArgs.
};
```

## Constructors

| Name | Description |
| --- | --- |
| `SheetClosedEventArgs(SheetCloseReason)` | Arguments raised after a sheet closes. |

::: details Declarations
```csharp
public SheetClosedEventArgs(SheetCloseReason reason);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Reason` | [`SheetCloseReason`](/csharp/sheet-close-reason) | Why the sheet closed. |

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
