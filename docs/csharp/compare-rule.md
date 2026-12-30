# CompareRule Class

The value must stand in a relation to another field's: an end date after the start, a maximum no less than the minimum.

**Namespace:** `AvaloniaControls.Kit.Validation`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class CompareRule : ValidationRule
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [ValidationRule](/csharp/validation-rule) → [CompareRule](/csharp/compare-rule)

<!-- inherits Avalonia.AvaloniaObject -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Validation;

var end = Validation.AddRules(
    new DateTimeField { Label = "End" },
    new CompareRule { Other = "Start", Operator = ComparisonOperator.Greater });
```

## Remarks

Passes when either field is empty, so whether they may be is for RequiredRule to say. Works with numbers, dates, times and text. Two values that cannot be ordered pass.

## Constructors

| Name | Description |
| --- | --- |
| `CompareRule()` | Creates a `CompareRule`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `MessageProperty` | `StyledProperty<string?>` | Identifies the `Message` property. <span class="kit-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `OperatorProperty` | `StyledProperty<ComparisonOperator>` | Identifies the `Operator` property. |
| `OtherProperty` | `StyledProperty<string?>` | Identifies the `Other` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Message` | `string?` | The message shown when the rule fails. `{0}` is the field's name. Leave it unset for the rule's own wording. <span class="kit-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `Operator` | [`ComparisonOperator`](/csharp/comparison-operator) | The relation this field must have to the other: `Greater` means this field is greater than the other. The default is `Greater`. |
| `Other` | `string?` | The name of the field to compare against. |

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
