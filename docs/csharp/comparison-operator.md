# ComparisonOperator Enum

How a `CompareRule` compares a field with another.

**Namespace:** `AvaloniaControls.Kit.Validation`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum ComparisonOperator
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [ComparisonOperator](/csharp/comparison-operator)

## Examples

```csharp
using AvaloniaControls.Kit.Validation;

var rule = new CompareRule { Other = "Min", Operator = ComparisonOperator.GreaterOrEqual };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Equal` | 0 | Equal to the other field. |
| `NotEqual` | 1 | Different from the other field. |
| `Greater` | 2 | Greater than, or after, the other field. |
| `GreaterOrEqual` | 3 | Greater than or equal to, or not before, the other field. |
| `Less` | 4 | Less than, or before, the other field. |
| `LessOrEqual` | 5 | Less than or equal to, or not after, the other field. |

## Used by

- [`CompareRule.Operator`](/csharp/compare-rule)

## See also

- [AvaloniaControls.Kit.Validation namespace](/csharp/namespaces/validation)
