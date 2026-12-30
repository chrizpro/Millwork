# IndexSelectionChangedEventArgs Class

Arguments for an index-based selection commit.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public sealed class IndexSelectionChangedEventArgs : EventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [IndexSelectionChangedEventArgs](/csharp/index-selection-changed-event-args)

<!-- inherits System.EventArgs -->

## Examples

```csharp
using Millwork.Controls;

var control = new BottomNavigation();
control.SelectionCommitted += (sender, e) =>
{
    // e is a IndexSelectionChangedEventArgs.
};
```

## Constructors

| Name | Description |
| --- | --- |
| `IndexSelectionChangedEventArgs(int, int)` | Arguments for an index-based selection commit. |

::: details Declarations
```csharp
public IndexSelectionChangedEventArgs(int previousIndex, int index);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Index` | `int` | The committed index. |
| `PreviousIndex` | `int` | The previous index. |

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
