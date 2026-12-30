# RequiredIfRule Class

The field must be filled in, but only when another field says so: a company name when the account is a business, a reason when "Other" is chosen.

**Namespace:** `AvaloniaControls.Kit.Validation`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class RequiredIfRule : ValidationRule
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [ValidationRule](/csharp/validation-rule) → [RequiredIfRule](/csharp/required-if-rule)

<!-- inherits Avalonia.AvaloniaObject -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Validation;

var company = Validation.AddRules(
    new TextField { Label = "Company name" },
    new RequiredIfRule { Other = "AccountType", OtherValue = "Business" });
```

## Remarks

Set Other and OtherValue for the common case, or Condition for any other. With only Other, the field is required once that field has a value.

## Constructors

| Name | Description |
| --- | --- |
| `RequiredIfRule()` | Creates a `RequiredIfRule`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `MessageProperty` | `StyledProperty<string?>` | Identifies the `Message` property. <span class="kit-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `OtherProperty` | `StyledProperty<string?>` | Identifies the `Other` property. |
| `OtherValueProperty` | `StyledProperty<object?>` | Identifies the `OtherValue` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Condition` | `Func<ValidationContext, bool>?` | Decides whether the field is required, instead of `Other` and `OtherValue`. List the fields it reads in `Validation.DependsOn` to have this field checked when they change. |
| `Message` | `string?` | The message shown when the rule fails. `{0}` is the field's name. Leave it unset for the rule's own wording. <span class="kit-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `Other` | `string?` | The name of the field this one depends on. |
| `OtherValue` | `object?` | The value of `Other` that makes this field required. Text is compared without regard to case, so `Business` matches an enum member of that name. Unset, any value in the other field does. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Check(ValidationContext)` | `string?` | Checks a value. <span class="kit-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `DefaultMessage(ValidationContext)` <span class="kit-access">protected</span> | `string` | The wording used when `Message` is not set. `{0}` is the field's name. <span class="kit-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `GetDependencies(Control)` | `IEnumerable<Control>` | The other fields this rule's answer depends on. When one of them changes, the field is checked again, so a message that is no longer true goes away and one that now is true appears. <span class="kit-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `IsValid(ValidationContext)` <span class="kit-access">protected</span> | `bool` | Whether the value passes. <span class="kit-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |

## See also

- [Fields that depend on each other](/validation/cross-field)
- [AvaloniaControls.Kit.Validation namespace](/csharp/namespaces/validation)
