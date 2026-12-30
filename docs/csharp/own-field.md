# Make a field of your own

A field in the Kit has a label above it, helper text or an error below it, a read-only state, and works with
[validation](/validation/). You can give any input the same.

<Figure src="/snapshots/fig-own-field-light.png" dark="/snapshots/fig-own-field-dark.png" alt="A priority field with a label and helper text, and the same field with an error" />

## Derive from PickerField

[`PickerField`](/csharp/picker-field) is the base of the date and time fields. It has `Label`, `HelperText`, `ErrorText`
and `IsReadOnly`, and leaves the input itself to you:

<<< @/../AvaloniaControls.Kit.Tests/Documentation/Examples/PriorityField.cs#field

`Validation.ValueProperty` normally has to be set on a control that the Kit does not know. Overriding its default value
does that once for every `PriorityField`.

## Give it a theme

A field that is not derived from a finished control has no theme yet, so it needs one:

<<< @/../AvaloniaControls.Kit.Tests/Documentation/Examples/PriorityField.axaml{xml}

Add the file to the application's resources with a `ResourceInclude`:

```xml
<Application.Resources>
  <ResourceDictionary>
    <ResourceDictionary.MergedDictionaries>
      <ResourceInclude Source="avares://MyApp/PriorityField.axaml" />
    </ResourceDictionary.MergedDictionaries>
  </ResourceDictionary>
</Application.Resources>
```

`PickerField` keeps the state for the theme to read:

| Name | Set when |
| --- | --- |
| `SupportingText` | Always. It is the error if there is one, and the helper text otherwise |
| `:has-label` | There is a label |
| `:has-helper` | There is supporting text |
| `:error` | There is an error |
| `:readonly` | `IsReadOnly` is on |

## Use it with rules

It now works like any other field:

```xml
<local:PriorityField Label="Priority" HelperText="How soon it is needed"
                     Value="{Binding Priority}"
                     kit:Validation.Rule="required" />
```

## When you need another base class

A control can have only one base class. If yours has to derive from something else, take over the shared property
definitions from [`FieldProperties`](/csharp/field-properties) instead. Validation writes to `ErrorText` on any control
that has it:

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

Your theme then shows `ErrorText` itself, as there is no `SupportingText`.

## See also

- [Validating other controls](/validation/controls)
- [Writing your own rules](/validation/custom-rules)
