# DataGridRowGroup Class

A filtered-data row group. Groups span pages; headers repeat on each page.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class DataGridRowGroup
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [DataGridRowGroup](/csharp/data-grid-row-group)

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Groups` | `IReadOnlyList<DataGridRowGroup>` | Nested groups. |
| `Header` | `string` | The formatted descriptor/key caption. |
| `Items` | `IReadOnlyList<object>` | All matching group rows before paging, in display order. |
| `Key` | `object?` | The grouping key, possibly null. |
| `Level` | `int` | Zero-based nesting level. |
| `Summary` | [`DataGridSummaryContext`](/csharp/data-grid-summary-context) | Column aggregates across all matching group rows before paging. |

## Used by

- [`DataGrid.RowGroups`](/csharp/data-grid)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
