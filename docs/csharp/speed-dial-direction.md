# SpeedDialDirection Enum

Which way a `SpeedDial` opens its actions.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum SpeedDialDirection
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [SpeedDialDirection](/csharp/speed-dial-direction)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new SpeedDial { Direction = SpeedDialDirection.Up };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Up` | 0 | Above the button. The default, for a button in the bottom corner. |
| `Down` | 1 | Below the button. |
| `Left` | 2 | To the left of the button. |
| `Right` | 3 | To the right of the button. |

## Used by

- [`SpeedDial.Direction`](/csharp/speed-dial)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
