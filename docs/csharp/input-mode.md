# InputMode Enum

What the person is most recently driving the application with.

**Namespace:** `AvaloniaControls.Kit.Adaptive`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum InputMode
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [InputMode](/csharp/input-mode)

## Remarks

Kept for each window, from the last pointer event. A laptop with a touch screen changes between the two as people use it.

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Pointer` | 0 | A mouse, trackpad or pen. Hover exists. |
| `Touch` | 1 | A finger. Hover does not exist, and 44px is the minimum target. |

## See also

- [AvaloniaControls.Kit.Adaptive namespace](/csharp/namespaces/adaptive)
