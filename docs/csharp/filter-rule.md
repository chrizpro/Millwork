# FilterRule Record

One test on a cell, such as "greater than 10".

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed record FilterRule
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [FilterRule](/csharp/filter-rule)

## Constructors

| Name | Description |
| --- | --- |
| `FilterRule(FilterOperator, FilterValue?, FilterValue?)` | One test on a cell, such as "greater than 10". |

::: details Declarations
```csharp
public FilterRule(FilterOperator Operator, FilterValue? Value = null, FilterValue? UpperBound = null);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Operator` | [`FilterOperator`](/csharp/filter-operator) | How the cell is compared. |
| `UpperBound` | [`FilterValue`](/csharp/filter-value)`?` | The upper end for `Between`. |
| `Value` | [`FilterValue`](/csharp/filter-value)`?` | What the cell is compared with. Not needed for `IsEmpty` and `IsNotEmpty`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Matches(object?)` | `bool` | Tests a cell. An invalid rule matches nothing. |
| `Validate()` | `string?` | Checks that the rule makes sense. Returns what is wrong, or null. |

::: details Declarations
```csharp
public bool Matches(object? cell);
public string? Validate();
```
:::

## Used by

- [`ColumnFilter.Rules`](/csharp/column-filter)

## See also

- [DataGrid component](/components/data-grid)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
