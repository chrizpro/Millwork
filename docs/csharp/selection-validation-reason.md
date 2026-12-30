# SelectionValidationReason Enum

Machine-readable reason a picker request cannot be accepted.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum SelectionValidationReason
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [SelectionValidationReason](/csharp/selection-validation-reason)

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `None` | 0 | Nothing is wrong. |
| `Incomplete` | 1 | Only part of the value has been typed. |
| `InvalidText` | 2 | What was typed cannot be read as a value. |
| `BeforeMinimum` | 3 | The value is before the earliest one allowed. |
| `AfterMaximum` | 4 | The value is after the latest one allowed. |
| `Excluded` | 5 | The value is within the limits, but it is one of those ruled out. |
| `InvalidRange` | 6 | The value is not a possible date or time. |

## Used by

- [`DateTimeField.ValidationReason`](/csharp/date-time-field)
- [`SelectionValidationEventArgs.Reason`](/csharp/selection-validation-event-args)
- [`TimeField.ValidationReason`](/csharp/time-field)

## See also

- [DateTimeField component](/components/date-time-field)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
