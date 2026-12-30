# SheetCloseReason Enum

Why a `Sheet` was asked to close.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum SheetCloseReason
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [SheetCloseReason](/csharp/sheet-close-reason)

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Programmatic` | 0 | Application code requested the close. |
| `ScrimPressed` | 1 | The outside scrim was pressed. |
| `EscapeKey` | 2 | Escape was pressed. |
| `Dragged` | 3 | The handle was dragged beyond the dismissal threshold. |

## Used by

- [`SheetClosedEventArgs.Reason`](/csharp/sheet-closed-event-args)
- [`SheetClosingEventArgs.Reason`](/csharp/sheet-closing-event-args)

## See also

- [Sheet component](/components/sheet)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
