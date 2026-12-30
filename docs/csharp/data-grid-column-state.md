# DataGridColumnState Record

What `SaveViewState()` remembers about one column.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed record DataGridColumnState
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [DataGridColumnState](/csharp/data-grid-column-state)

## Constructors

| Name | Description |
| --- | --- |
| `DataGridColumnState(string, double?, bool, DataGridFrozenPosition, string?, ColumnFilter?)` | What `SaveViewState()` remembers about one column. |

::: details Declarations
```csharp
public DataGridColumnState(string Key, double? Width, bool IsVisible, DataGridFrozenPosition FrozenPosition, string? FilterText, ColumnFilter? Criteria = null);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Criteria` | [`ColumnFilter`](/csharp/column-filter)`?` | The rules the column was filtered by. |
| `FilterText` | `string?` | The text the column was filtered by. |
| `FrozenPosition` | [`DataGridFrozenPosition`](/csharp/data-grid-frozen-position) | Which side the column was pinned to. |
| `IsVisible` | `bool` | Whether the column was shown. |
| `Key` | `string` | The column's `Key`. |
| `Width` | `double?` | The column's width, or null when it sizes itself. |

## Used by

- [`DataGridViewState.Columns`](/csharp/data-grid-view-state)

## See also

- [DataGrid component](/components/data-grid)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
