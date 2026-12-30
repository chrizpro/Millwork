# FormFactor Enum

How much horizontal room a control has to work with, from the width of the window it is in.

**Namespace:** `AvaloniaControls.Kit.Adaptive`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum FormFactor
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [FormFactor](/csharp/form-factor)

## Remarks

This is about the width of the window, not about the device. A phone, a narrow desktop window and a small browser window are all compact.

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Compact` | 0 | A single-column layout. Phones, snapped windows, narrow frames. |
| `Medium` | 1 | Room for two columns. Tablets in portrait, half-screen windows. |
| `Expanded` | 2 | A full desktop window. The default when there is nothing to measure. |

## See also

- [AvaloniaControls.Kit.Adaptive namespace](/csharp/namespaces/adaptive)
