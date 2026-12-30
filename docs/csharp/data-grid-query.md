# DataGridQuery Record

A remote grid query using stable column keys. Total count may be unknown.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed record DataGridQuery
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [DataGridQuery](/csharp/data-grid-query)

## Constructors

| Name | Description |
| --- | --- |
| `DataGridQuery(int, int, string?, IReadOnlyList<DataGridQuerySort>, IReadOnlyList<DataGridQueryFilter>)` | A remote grid query using stable column keys. Total count may be unknown. |

::: details Declarations
```csharp
public DataGridQuery(int PageIndex, int PageSize, string? Search, IReadOnlyList<DataGridQuerySort> Sorts, IReadOnlyList<DataGridQueryFilter> Filters);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Filters` | `IReadOnlyList<DataGridQueryFilter>` | The filters on each column. |
| `PageIndex` | `int` | The page to load, starting at 0. |
| `PageSize` | `int` | How many rows to return. |
| `Search` | `string?` | The quick-search text, or null. |
| `Sorts` | `IReadOnlyList<DataGridQuerySort>` | The columns to sort by, in order of priority. |

## Used by

- [`DataCollectionModel.DataSource`](/csharp/data-collection-model)
- [`DataGrid.DataSource`](/csharp/data-grid)

## See also

- [DataGrid component](/components/data-grid)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
