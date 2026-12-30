# ButtonVariant Enum

Visual emphasis of a `Button`, from most to least prominent.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public enum ButtonVariant
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [ButtonVariant](/csharp/button-variant)

## Examples

```csharp
using Millwork.Controls;

var control = new Button { Variant = ButtonVariant.Filled };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Filled` | 0 | Solid primary fill. The single highest-emphasis action on a screen. |
| `Tonal` | 1 | Soft primary tint. Secondary actions that still need to read as primary-colored. |
| `Outlined` | 2 | Transparent fill with an outline. Neutral secondary actions. |
| `Text` | 3 | No fill, no outline. Tertiary or inline actions. |
| `Danger` | 4 | Solid danger fill, for destructive confirmation. |
| `DangerOutlined` | 5 | Outlined in the danger color, for destructive actions that are not the focus. |

## Used by

- [`Button.Variant`](/csharp/button)
- [`ButtonGroup.Variant`](/csharp/button-group)
- [`SplitButton.Variant`](/csharp/split-button)

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
