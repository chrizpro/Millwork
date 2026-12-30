# ChipVariant Enum

The surface treatment of a chip.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum ChipVariant
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [ChipVariant](/csharp/chip-variant)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Chip { Variant = ChipVariant.Outlined };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Outlined` | 0 | A transparent surface with an outline. |
| `Filled` | 1 | A solid neutral surface. |
| `Tonal` | 2 | A soft primary tint, with the text in the primary color. |
| `Solid` | 3 | A solid primary fill. The strongest chip. |

## Used by

- [`Chip.Variant`](/csharp/chip)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
