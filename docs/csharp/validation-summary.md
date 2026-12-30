# ValidationSummary Class

The list of a form's problems, each one a link to the field it is about.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class ValidationSummary : TemplatedControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ValidationSummary](/csharp/validation-summary)

<!-- inherits Avalonia.Controls.Primitives.TemplatedControl -->

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var summary = new ValidationSummary
{
    Form = form,
    ShowBeforeSubmit = false,
};
```

## Remarks

Shown once the form has been submitted, so it does not appear while the first field is still being typed.

## Constructors

| Name | Description |
| --- | --- |
| `ValidationSummary()` | Creates a `ValidationSummary`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ErrorsProperty` | `DirectProperty<ValidationSummary, IReadOnlyList<ValidationError>>` | Identifies the `Errors` property. |
| `FormProperty` | `StyledProperty<Form?>` | Identifies the `Form` property. |
| `ShowBeforeSubmitProperty` | `StyledProperty<bool>` | Identifies the `ShowBeforeSubmit` property. |
| `TitleProperty` | `DirectProperty<ValidationSummary, string>` | Identifies the `Title` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Errors` | `IReadOnlyList<ValidationError>` | The problems listed. Read-only. |
| `Form` | [`Form`](/csharp/form)`?` | The form to summarize. Defaults to the one this summary sits in. |
| `ShowBeforeSubmit` | `bool` | Shows problems as they appear rather than only after a submit. |
| `Title` | `string` | The heading: how many things need fixing. Read-only. |

## See also

- [Validation](/validation/)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
