# DropdownSelectionEventArgs Class

Carries a committed dropdown selection.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class DropdownSelectionEventArgs : EventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [DropdownSelectionEventArgs](/csharp/dropdown-selection-event-args)

<!-- inherits System.EventArgs -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Dropdown();
control.SelectionCommitted += (sender, e) =>
{
    // e is a DropdownSelectionEventArgs.
};
```

## Constructors

| Name | Description |
| --- | --- |
| `DropdownSelectionEventArgs(object?, object?)` | Carries a committed dropdown selection. |

::: details Declarations
```csharp
public DropdownSelectionEventArgs(object? previousItem, object? item);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Item` | `object?` | The item that was committed, or null when selection was cleared. |
| `PreviousItem` | `object?` | The item selected before the change. |

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
