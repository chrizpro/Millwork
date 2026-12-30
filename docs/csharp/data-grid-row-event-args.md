# DataGridRowEventArgs Class

Carries the row an event on a `DataGrid` is about.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class DataGridRowEventArgs : EventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [DataGridRowEventArgs](/csharp/data-grid-row-event-args)

<!-- inherits System.EventArgs -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new DataGrid();
control.RowActivated += (sender, e) =>
{
    // e is a DataGridRowEventArgs.
};
```

## Constructors

| Name | Description |
| --- | --- |
| `DataGridRowEventArgs(object)` | Carries the row an event on a `DataGrid` is about. |

::: details Declarations
```csharp
public DataGridRowEventArgs(object item);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Item` | `object` | The item behind the row. |

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
