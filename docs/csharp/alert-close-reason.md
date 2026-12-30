# AlertCloseReason Enum

Why an alert was asked to close.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum AlertCloseReason
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [AlertCloseReason](/csharp/alert-close-reason)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var alert = new Alert { Title = "Unsaved changes", IsClosable = true };

// Keep the message until someone closes it on purpose.
alert.Closing += (_, e) => e.Cancel = e.Reason == AlertCloseReason.Timeout;
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Programmatic` | 0 | Application code or a binding requested closure. |
| `Timeout` | 1 | The auto-hide interval expired. |
| `Action` | 2 | The action was used and `DismissOnAction` closed the alert. |
| `EscapeKey` | 3 | Escape was pressed inside the alert. |
| `CloseButton` | 4 | The close button was pressed. |

## Used by

- [`Alert.LastCloseReason`](/csharp/alert)
- [`AlertClosingEventArgs.Reason`](/csharp/alert-closing-event-args)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
