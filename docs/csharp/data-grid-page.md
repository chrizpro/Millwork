# DataGridPage Record

One page of rows, returned by a data source.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed record DataGridPage
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [DataGridPage](/csharp/data-grid-page)

## Constructors

| Name | Description |
| --- | --- |
| `DataGridPage(IReadOnlyList<object>, int?, bool)` | One page of rows, returned by a data source. |

::: details Declarations
```csharp
public DataGridPage(IReadOnlyList<object> Items, int? TotalCount, bool HasNextPage = false);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `HasNextPage` | `bool` | Whether another page follows. Only read when the total is unknown. |
| `Items` | `IReadOnlyList<object>` | The rows on this page. |
| `TotalCount` | `int?` | How many rows match in all, or null when you do not know. |

## Used by

- [`DataCollectionModel.DataSource`](/csharp/data-collection-model)
- [`DataGrid.DataSource`](/csharp/data-grid)

## See also

- [DataGrid component](/components/data-grid)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
