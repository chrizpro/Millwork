# CardVariant Enum

Surface treatment of a `Card`.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum CardVariant
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [CardVariant](/csharp/card-variant)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Card { Variant = CardVariant.Elevated };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Elevated` | 0 | Raised surface with a drop shadow driven by `Elevation`. |
| `Outlined` | 1 | Flat surface with a border and no shadow. |
| `Filled` | 2 | Tinted surface with neither border nor shadow. |

## Used by

- [`Card.Variant`](/csharp/card)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
