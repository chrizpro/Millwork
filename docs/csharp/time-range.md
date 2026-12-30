# TimeRange Struct

Two times of day. Either end can be open.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public readonly record struct TimeRange
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [TimeRange](/csharp/time-range)

## Constructors

| Name | Description |
| --- | --- |
| `TimeRange(TimeSpan?, TimeSpan?)` | Two times of day. Either end can be open. |

::: details Declarations
```csharp
public TimeRange(TimeSpan? Start, TimeSpan? End);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `End` | `TimeSpan?` | The last time, or null when the range has no end. |
| `Start` | `TimeSpan?` | The first time, or null when the range has no start. |

## Used by

- [`TimeRangeField.Value`](/csharp/time-range-field)

## See also

- [TemporalRanges component](/components/temporal-ranges)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
