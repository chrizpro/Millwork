# FieldVariant Enum

Field treatment for a `TextField`, `Dropdown` and the controls built on them.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum FieldVariant
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [FieldVariant](/csharp/field-variant)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Dropdown { Variant = FieldVariant.Outlined };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Outlined` | 0 | Transparent fill with an outline. |
| `Filled` | 1 | Tinted fill with no outline until focused. |
| `Flushed` | 2 | Only a line under the text, flush with the surface: no fill, no side or top outline and no side padding. The line thickens and takes the focus color when the field is focused, and turns red for an error. |

## Used by

- [`Autocomplete.Variant`](/csharp/autocomplete)
- [`Dropdown.Variant`](/csharp/dropdown)
- [`OtpField.Variant`](/csharp/otp-field)
- [`TextField.Variant`](/csharp/text-field)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
