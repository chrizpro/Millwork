# ColumnFilter Record

Empty rule lists match every value. Invalid constraints match no value.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed record ColumnFilter
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ColumnFilter](/csharp/column-filter)

## Constructors

| Name | Description |
| --- | --- |
| `ColumnFilter(FilterJoin, IReadOnlyList<FilterRule>)` | Empty rule lists match every value. Invalid constraints match no value. |

::: details Declarations
```csharp
public ColumnFilter(FilterJoin Join, IReadOnlyList<FilterRule> Rules);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Join` | [`FilterJoin`](/csharp/filter-join) | Whether a cell must pass every rule or any of them. |
| `Rules` | `IReadOnlyList<FilterRule>` | The rules to test a cell against. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Matches(object?)` | `bool` | Tests a cell. An invalid filter matches nothing. |
| `Validate()` | `string?` | Checks that the rules make sense. Returns what is wrong, or null. |

::: details Declarations
```csharp
public bool Matches(object? cell);
public string? Validate();
```
:::

## Used by

- [`DataGridColumn.FilterCriteria`](/csharp/data-grid-column)
- [`DataGridColumnState.Criteria`](/csharp/data-grid-column-state)
- [`DataGridQueryFilter.Criteria`](/csharp/data-grid-query-filter)

## See also

- [DataGrid component](/components/data-grid)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
