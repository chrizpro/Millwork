# FilterValueKind Enum

The type of a filter operand; temporal operands use invariant text.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum FilterValueKind
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [FilterValueKind](/csharp/filter-value-kind)

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Text` | 0 | Text with invariant, case-insensitive comparison. |
| `Number` | 1 | A finite numeric value. |
| `Boolean` | 2 | A boolean. |
| `Date` | 3 | A calendar date, without timezone conversion. |
| `Timestamp` | 4 | An instant, compared in UTC. |
| `Time` | 5 | A duration or time of day. |

## Used by

- [`DataGridColumn.FilterValueKind`](/csharp/data-grid-column)
- [`FilterValue.Kind`](/csharp/filter-value)

## See also

- [DataGrid component](/components/data-grid)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
