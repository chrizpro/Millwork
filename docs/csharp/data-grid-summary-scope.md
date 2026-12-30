# DataGridSummaryScope Enum

The rows included in a table summary.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public enum DataGridSummaryScope
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [DataGridSummaryScope](/csharp/data-grid-summary-scope)

## Examples

```csharp
using Millwork.Controls;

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

- [Millwork.Controls namespace](/csharp/namespaces/controls)
