# DataGridViewState Record

A saved view of a `DataGrid`: its columns, sorts, search and page. It can be stored as JSON.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed record DataGridViewState
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [DataGridViewState](/csharp/data-grid-view-state)

## Constructors

| Name | Description |
| --- | --- |
| `DataGridViewState(IReadOnlyList<DataGridColumnState>, IReadOnlyList<DataGridQuerySort>, string?, int, int)` | A saved view of a `DataGrid`: its columns, sorts, search and page. It can be stored as JSON. |

::: details Declarations
```csharp
public DataGridViewState(IReadOnlyList<DataGridColumnState> Columns, IReadOnlyList<DataGridQuerySort> Sorts, string? Search, int PageSize, int PageIndex);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Columns` | `IReadOnlyList<DataGridColumnState>` | The columns, in display order. |
| `PageIndex` | `int` | The page that was shown, starting at 0. |
| `PageSize` | `int` | How many rows a page held. |
| `Search` | `string?` | The quick-search text. |
| `Sorts` | `IReadOnlyList<DataGridQuerySort>` | The columns sorted by, in order of priority. |

## See also

- [DataGrid component](/components/data-grid)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
