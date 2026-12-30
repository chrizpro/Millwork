# DataGridCellEditEventArgs Class

Cell edit event. Starting/committing handlers can cancel the operation.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class DataGridCellEditEventArgs : CancelEventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [CancelEventArgs](https://learn.microsoft.com/dotnet/api/system.componentmodel.canceleventargs) → [DataGridCellEditEventArgs](/csharp/data-grid-cell-edit-event-args)

<!-- inherits System.ComponentModel.CancelEventArgs -->

## Constructors

| Name | Description |
| --- | --- |
| `DataGridCellEditEventArgs(DataGridEditContext)` | Cell edit event. Starting/committing handlers can cancel the operation. |

::: details Declarations
```csharp
public DataGridCellEditEventArgs(DataGridEditContext context);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Context` | [`DataGridEditContext`](/csharp/data-grid-edit-context) | The row, column, draft, original value, and error feedback. |

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
