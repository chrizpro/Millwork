# FieldProperties Class

The one definition of the properties every Kit field has: `Label`, `HelperText`, `ErrorText` and
`IsReadOnly`. `TextField`, `Dropdown`, `Slider` and the other fields adopt them, so
`TextField.LabelProperty` and `Dropdown.LabelProperty` are the same property.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class FieldProperties : AvaloniaObject
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [FieldProperties](/csharp/field-properties)

<!-- inherits Avalonia.AvaloniaObject -->

## Remarks

Fields keep the base classes that give them their behavior, such as `TextBox` and `ComboBox`, so the properties are shared here instead of through a base class. To use them on a field of your own, call `AddOwner`; validation then shows its message in that field's `ErrorTextProperty`.

## Use them in your own field

Adopt the shared definition with `AddOwner` instead of registering a new property. Validation then
writes its message to your field's `ErrorText`, exactly as it does for a Kit field:

```csharp
using Avalonia;
using Avalonia.Controls.Primitives;
using AvaloniaControls.Kit.Controls;

public class SignatureField : TemplatedControl
{
    public static readonly StyledProperty<string?> ErrorTextProperty =
        FieldProperties.ErrorTextProperty.AddOwner<SignatureField>();

    public string? ErrorText
    {
        get => GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }
}
```

`FieldProperties` cannot be created; it only holds the definitions.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. |
| `HelperTextProperty` | `StyledProperty<string?>` | Identifies the `HelperText` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |

## See also

- [Validating other controls](/validation/controls)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
