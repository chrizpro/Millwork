# MatchesRule Class

The value must equal another field's: a password and its confirmation.

**Namespace:** `Millwork.Validation`  
**Assembly:** `Millwork.dll`

```csharp
public sealed class MatchesRule : ValidationRule
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [ValidationRule](/csharp/validation-rule) → [MatchesRule](/csharp/matches-rule)

<!-- inherits Avalonia.AvaloniaObject -->

## Constructors

| Name | Description |
| --- | --- |
| `MatchesRule()` | Creates a `MatchesRule`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `MessageProperty` | `StyledProperty<string?>` | Identifies the `Message` property. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `OtherProperty` | `StyledProperty<string?>` | Identifies the `Other` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Message` | `string?` | The message shown when the rule fails. `{0}` is the field's name. Leave it unset for the rule's own wording. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `Other` | `string?` | The `Name` of the other control, found in the same XAML name scope. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Check(ValidationContext)` | `string?` | Checks a value. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `DefaultMessage(ValidationContext)` <span class="millwork-access">protected</span> | `string` | The wording used when `Message` is not set. `{0}` is the field's name. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `FindOther(Control)` | `Control?` | Finds the control this rule compares against, from the one being validated. |
| `GetDependencies(Control)` | `IEnumerable<Control>` | The other fields this rule's answer depends on. When one of them changes, the field is checked again, so a message that is no longer true goes away and one that now is true appears. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `IsValid(ValidationContext)` <span class="millwork-access">protected</span> | `bool` | Whether the value passes. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |

::: details Declarations
```csharp
public Control? FindOther(Control from);
```
:::

## See also

- [Millwork.Validation namespace](/csharp/namespaces/validation)
