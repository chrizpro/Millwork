# ActionSheetInvokedEventArgs Class

Arguments raised when an action-sheet item is invoked.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class ActionSheetInvokedEventArgs : EventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [ActionSheetInvokedEventArgs](/csharp/action-sheet-invoked-event-args)

<!-- inherits System.EventArgs -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new ActionSheet();
control.ActionInvoked += (sender, e) =>
{
    // e is a ActionSheetInvokedEventArgs.
};
```

## Constructors

| Name | Description |
| --- | --- |
| `ActionSheetInvokedEventArgs(ActionSheetItem)` | Arguments raised when an action-sheet item is invoked. |

::: details Declarations
```csharp
public ActionSheetInvokedEventArgs(ActionSheetItem item);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Item` | [`ActionSheetItem`](/csharp/action-sheet-item) | The invoked item. |

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
