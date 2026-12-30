# DataGridQuerySort Record

One column a query is sorted by.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed record DataGridQuerySort
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [DataGridQuerySort](/csharp/data-grid-query-sort)

## Constructors

| Name | Description |
| --- | --- |
| `DataGridQuerySort(string, DataGridSortDirection)` | One column a query is sorted by. |

::: details Declarations
```csharp
public DataGridQuerySort(string ColumnKey, DataGridSortDirection Direction);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ColumnKey` | `string` | The column's `Key`. |
| `Direction` | [`DataGridSortDirection`](/csharp/data-grid-sort-direction) | Which way to sort. |

## Used by

- [`DataCollectionModel.Sorts`](/csharp/data-collection-model)
- [`DataGridQuery.Sorts`](/csharp/data-grid-query)
- [`DataGridViewState.Sorts`](/csharp/data-grid-view-state)

## See also

- [DataGrid component](/components/data-grid)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
