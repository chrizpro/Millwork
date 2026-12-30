# DataGridSummaryScope Enum

The rows included in a table summary.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum DataGridSummaryScope
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [DataGridSummaryScope](/csharp/data-grid-summary-scope)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new DataGridSummaryRow { Scope = DataGridSummaryScope.FilteredRows };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `FilteredRows` | 0 | All rows remaining after filtering, before paging. |
| `CurrentPage` | 1 | Only the current page. |
| `SelectedRows` | 2 | The selected data rows on the current page. |

## Used by

- [`DataGridSummaryRow.Scope`](/csharp/data-grid-summary-row)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
