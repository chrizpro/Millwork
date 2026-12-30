# DataGridAggregate Enum

A calculation performed on a column's raw values.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum DataGridAggregate
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [DataGridAggregate](/csharp/data-grid-aggregate)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new DataGridColumn { Aggregate = DataGridAggregate.None };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `None` | 0 | No automatic calculation. |
| `Count` | 1 | The number of non-null values. |
| `Sum` | 2 | The sum of finite numeric values; zero for an empty set. |
| `Average` | 3 | The average of finite numeric values; null for an empty set. |
| `Minimum` | 4 | The smallest non-null value using the column comparer. |
| `Maximum` | 5 | The largest non-null value using the column comparer. |
| `Custom` | 6 | The result of AggregateCalculator. |

## Used by

- [`DataGridColumn.Aggregate`](/csharp/data-grid-column)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
