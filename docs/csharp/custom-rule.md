# CustomRule Class

A rule written as a function, for the check nothing else covers.

**Namespace:** `Millwork.Validation`  
**Assembly:** `Millwork.dll`

```csharp
public sealed class CustomRule : ValidationRule
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [ValidationRule](/csharp/validation-rule) → [CustomRule](/csharp/custom-rule)

<!-- inherits Avalonia.AvaloniaObject -->

## Constructors

| Name | Description |
| --- | --- |
| `CustomRule()` | Creates an empty rule; set `Predicate`. |
| `CustomRule(Func<object?, bool>, string)` | Creates a rule from a predicate and a message. |

::: details Declarations
```csharp
public CustomRule();
public CustomRule(Func<object?, bool> predicate, string message);
```
:::

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `MessageProperty` | `StyledProperty<string?>` | Identifies the `Message` property. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ContextPredicate` | `Func<ValidationContext, bool>?` | Returns true when the value passes, given the whole context: the value, and a way to read other fields. Used instead of `Predicate` when set. |
| `Message` | `string?` | The message shown when the rule fails. `{0}` is the field's name. Leave it unset for the rule's own wording. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `Predicate` | `Func<object?, bool>?` | Returns true when the value passes. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Check(ValidationContext)` | `string?` | Checks a value. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `DefaultMessage(ValidationContext)` <span class="millwork-access">protected</span> | `string` | The wording used when `Message` is not set. `{0}` is the field's name. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `GetDependencies(Control)` | `IEnumerable<Control>` | The other fields this rule's answer depends on. When one of them changes, the field is checked again, so a message that is no longer true goes away and one that now is true appears. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `IsValid(ValidationContext)` <span class="millwork-access">protected</span> | `bool` | Whether the value passes. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `WithContext(Func<ValidationContext, bool>, string)` <span class="millwork-access">static</span> | [`CustomRule`](/csharp/custom-rule) | Creates a rule that can look at other fields. List them in `Validation.DependsOn` to have this field checked when they change. |

::: details Declarations
```csharp
public static CustomRule WithContext(Func<ValidationContext, bool> predicate, string message);
```
:::

## See also

- [Millwork.Validation namespace](/csharp/namespaces/validation)
