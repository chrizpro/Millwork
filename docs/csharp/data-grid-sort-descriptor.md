# DataGridSortDescriptor Record

One column and direction in a `DataGrid` sort.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed record DataGridSortDescriptor
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [DataGridSortDescriptor](/csharp/data-grid-sort-descriptor)

## Constructors

| Name | Description |
| --- | --- |
| `DataGridSortDescriptor(DataGridColumn, DataGridSortDirection)` | One column and direction in a `DataGrid` sort. |

::: details Declarations
```csharp
public DataGridSortDescriptor(DataGridColumn Column, DataGridSortDirection Direction);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Column` | [`DataGridColumn`](/csharp/data-grid-column) | The column to sort by. |
| `Direction` | [`DataGridSortDirection`](/csharp/data-grid-sort-direction) | Which way to sort. |

## Used by

- [`DataGrid.SortDescriptions`](/csharp/data-grid)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
