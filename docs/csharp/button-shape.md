# ButtonShape Enum

Corner treatment for a `Button`.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public enum ButtonShape
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [ButtonShape](/csharp/button-shape)

## Examples

```csharp
using Millwork.Controls;

var control = new Button { Shape = ButtonShape.Rounded };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Rounded` | 0 | Rounded corners from the `MillworkRadiusMd` token. |
| `Pill` | 1 | Fully rounded ends. |
| `Square` | 2 | Square corners. |

## Used by

- [`Button.Shape`](/csharp/button)

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
