# DialogCloseReason Enum

Why a `Dialog` was asked to close.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum DialogCloseReason
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [DialogCloseReason](/csharp/dialog-close-reason)

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Programmatic` | 0 | Application code requested the close. |
| `CloseButton` | 1 | The close button was pressed. |
| `EscapeKey` | 2 | Escape was pressed. |
| `ScrimPressed` | 3 | The scrim outside the surface was pressed. |

## Used by

- [`DialogClosedEventArgs.Reason`](/csharp/dialog-closed-event-args)
- [`DialogClosingEventArgs.Reason`](/csharp/dialog-closing-event-args)

## See also

- [Dialog component](/components/dialog)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
