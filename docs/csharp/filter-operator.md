# FilterOperator Enum

How a `FilterRule` compares a cell with a value.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum FilterOperator
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [FilterOperator](/csharp/filter-operator)

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Equal` | 0 | Equal to the operand. |
| `NotEqual` | 1 | Different from the operand; null is not equal to a nonnull operand. |
| `Contains` | 2 | Text contains the operand. |
| `StartsWith` | 3 | Text starts with the operand. |
| `EndsWith` | 4 | Text ends with the operand. |
| `Greater` | 5 | Greater than the operand. |
| `GreaterOrEqual` | 6 | Greater than or equal to the operand. |
| `Less` | 7 | Less than the operand. |
| `LessOrEqual` | 8 | Less than or equal to the operand. |
| `Between` | 9 | Between two inclusive bounds. |
| `IsEmpty` | 10 | Null or an empty string. |
| `IsNotEmpty` | 11 | Neither null nor an empty string. |

## Used by

- [`FilterRule.Operator`](/csharp/filter-rule)

## See also

- [DataGrid component](/components/data-grid)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
