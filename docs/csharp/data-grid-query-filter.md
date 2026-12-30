# DataGridQueryFilter Record

The filter on one column of a query.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed record DataGridQueryFilter
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [DataGridQueryFilter](/csharp/data-grid-query-filter)

## Constructors

| Name | Description |
| --- | --- |
| `DataGridQueryFilter(string, string?, ColumnFilter?)` | The filter on one column of a query. |

::: details Declarations
```csharp
public DataGridQueryFilter(string ColumnKey, string? Text, ColumnFilter? Criteria = null);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ColumnKey` | `string` | The column's `Key`. |
| `Criteria` | [`ColumnFilter`](/csharp/column-filter)`?` | Typed rules the cell must pass, or null. |
| `Text` | `string?` | Text the cell must contain, or null. |

## Used by

- [`DataCollectionModel.Filters`](/csharp/data-collection-model)
- [`DataGridQuery.Filters`](/csharp/data-grid-query)

## See also

- [DataGrid component](/components/data-grid)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
