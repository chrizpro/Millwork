# DateTimeRange Struct

Two moments, each with its own offset from UTC. Either end can be open.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public readonly record struct DateTimeRange
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [DateTimeRange](/csharp/date-time-range)

## Constructors

| Name | Description |
| --- | --- |
| `DateTimeRange(DateTimeOffset?, DateTimeOffset?)` | Two moments, each with its own offset from UTC. Either end can be open. |

::: details Declarations
```csharp
public DateTimeRange(DateTimeOffset? Start, DateTimeOffset? End);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `End` | `DateTimeOffset?` | The last moment, or null when the range has no end. |
| `Start` | `DateTimeOffset?` | The first moment, or null when the range has no start. |

## Used by

- [`DateTimeRangeField.Value`](/csharp/date-time-range-field)

## See also

- [TemporalRanges component](/components/temporal-ranges)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
