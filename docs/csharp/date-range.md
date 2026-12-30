# DateRange Struct

An inclusive date interval with independently nullable endpoints.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public readonly record struct DateRange
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [DateRange](/csharp/date-range)

## Constructors

| Name | Description |
| --- | --- |
| `DateRange(DateTimeOffset?, DateTimeOffset?)` | An inclusive date interval with independently nullable endpoints. |

::: details Declarations
```csharp
public DateRange(DateTimeOffset? Start, DateTimeOffset? End);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `End` | `DateTimeOffset?` | The last day, or null when the range has no end. |
| `Start` | `DateTimeOffset?` | The first day, or null when the range has no start. |

## Used by

- [`DateRangeField.Value`](/csharp/date-range-field)
- [`DateRangeField.IsRangeUnavailable`](/csharp/date-range-field)

## See also

- [TemporalRanges component](/components/temporal-ranges)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
