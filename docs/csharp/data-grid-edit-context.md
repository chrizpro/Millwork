# DataGridEditContext Class

A single-cell draft. Editor templates bind Value rather than mutate the row.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class DataGridEditContext : AvaloniaObject
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [DataGridEditContext](/csharp/data-grid-edit-context)

<!-- inherits Avalonia.AvaloniaObject -->

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. |
| `ValueProperty` | `StyledProperty<object?>` | Identifies the `Value` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Column` | [`DataGridColumn`](/csharp/data-grid-column) | The edited column. |
| `ErrorText` | `string?` | Validation message on a rejected commit. |
| `Item` | `object` | The row item. |
| `OriginalValue` | `object?` | The value before editing. |
| `Value` | `object?` | Staged value; changing it never calls the column setter. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Cancel()` | `bool` | Cancels this context if it is still active. |
| `Commit()` | `bool` | Commits this context if it is still active. |

## Used by

- [`DataGrid.SaveEditAsync`](/csharp/data-grid)
- [`DataGrid.EditContext`](/csharp/data-grid)
- [`DataGridCellEditEventArgs.Context`](/csharp/data-grid-cell-edit-event-args)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
