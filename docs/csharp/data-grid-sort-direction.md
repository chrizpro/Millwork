# DataGridSortDirection Enum

Sort state of a `DataGridColumn`.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public enum DataGridSortDirection
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [DataGridSortDirection](/csharp/data-grid-sort-direction)

## Examples

```csharp
using Millwork.Controls;

var grid = new DataGrid();
var name = new DataGridColumn { Header = "Name" };
grid.Columns.Add(name);

grid.Sort(name, DataGridSortDirection.Descending);
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `None` | 0 | Rows keep the order of the source. |
| `Ascending` | 1 | Smallest first. |
| `Descending` | 2 | Largest first. |

## Used by

- [`DataGrid.SortDirection`](/csharp/data-grid)
- [`DataGridColumn.SortDirection`](/csharp/data-grid-column)
- [`DataGridGroupDescriptor.SortDirection`](/csharp/data-grid-group-descriptor)
- [`DataGridQuerySort.Direction`](/csharp/data-grid-query-sort)
- [`DataGridSortDescriptor.Direction`](/csharp/data-grid-sort-descriptor)

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
