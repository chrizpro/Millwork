# ValidationMode Enum

When a field checks itself.

**Namespace:** `AvaloniaControls.Kit.Validation`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum ValidationMode
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [ValidationMode](/csharp/validation-mode)

## Remarks

Chooses when a field checks itself: eagerly, on every change, on commit, or only when asked.

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Eager` | 0 | Quiet while the first value is being entered, checked when it is committed (the field loses focus, or a choice is made), then re-checked on every change until it is valid again. The default, and the one that neither scolds half-typed input nor leaves a fixed error on screen. |
| `Aggressive` | 1 | Checked on every change, from the first keystroke. |
| `Lazy` | 2 | Checked only when a value is committed: on losing focus, or when a choice is made. |
| `Passive` | 3 | Checked only when the form is submitted, or `Validate` is called. |

## See also

- [AvaloniaControls.Kit.Validation namespace](/csharp/namespaces/validation)
