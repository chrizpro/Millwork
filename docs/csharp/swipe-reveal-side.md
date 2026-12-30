# SwipeRevealSide Enum

SwipeRevealSide.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum SwipeRevealSide
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [SwipeRevealSide](/csharp/swipe-reveal-side)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new SwipeActionRow { RevealSide = SwipeRevealSide.None };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `None` | 0 | Neither side. |
| `Leading` | 1 | The actions at the start of the row. |
| `Trailing` | 2 | The actions at the end of the row. |

## Used by

- [`SwipeActionRow.RevealSide`](/csharp/swipe-action-row)
- [`SwipeActionRow.CanRevealSide`](/csharp/swipe-action-row)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
