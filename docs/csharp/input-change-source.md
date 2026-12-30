# InputChangeSource Enum

Origin of an accepted edit.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum InputChangeSource
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [InputChangeSource](/csharp/input-change-source)

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Programmatic` | 0 | Code changed it. |
| `Pointer` | 1 | A mouse, a pen or a finger. |
| `Keyboard` | 2 | A key, such as an arrow. |
| `Wheel` | 3 | A wheel in a picker, or the mouse wheel. |
| `Shortcut` | 4 | A shortcut button in the picker. |
| `Text` | 5 | Typing in the field. |

## Used by

- [`PickerValueEventArgs<T>.Source`](/csharp/picker-value-event-args)
- [`RangeSelectionEventArgs.Source`](/csharp/range-selection-event-args)
- [`RangeValueCommittedEventArgs.Source`](/csharp/range-value-committed-event-args)

## See also

- [DateTimeField component](/components/date-time-field)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
