# TimeChoice Record

A digital appointment choice, with its availability.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed record TimeChoice
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [TimeChoice](/csharp/time-choice)

## Constructors

| Name | Description |
| --- | --- |
| `TimeChoice(TimeSpan, string, bool)` | A digital appointment choice, with its availability. |

::: details Declarations
```csharp
public TimeChoice(TimeSpan Value, string Label, bool IsEnabled);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `IsEnabled` | `bool` | Whether the time can be chosen. |
| `Label` | `string` | The time as it is written in the list. |
| `Value` | `TimeSpan` | The time of day. |

## See also

- [TimeField component](/components/time-field)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
