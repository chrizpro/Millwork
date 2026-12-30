# CustomAsyncRule Class

An asynchronous rule written as a function: the "is this name taken" check.

**Namespace:** `Millwork.Validation`  
**Assembly:** `Millwork.dll`

```csharp
public sealed class CustomAsyncRule : AsyncValidationRule
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [ValidationRule](/csharp/validation-rule) → [AsyncValidationRule](/csharp/async-validation-rule) → [CustomAsyncRule](/csharp/custom-async-rule)

<!-- inherits Avalonia.AvaloniaObject -->

## Constructors

| Name | Description |
| --- | --- |
| `CustomAsyncRule()` | Creates an empty rule; set `Predicate`. |
| `CustomAsyncRule(Func<object?, CancellationToken, Task<bool>>, string)` | Creates a rule from an asynchronous predicate and a message. |

::: details Declarations
```csharp
public CustomAsyncRule();
public CustomAsyncRule(Func<object?, CancellationToken, Task<bool>> predicate, string message);
```
:::

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `DebounceProperty` | `StyledProperty<TimeSpan>` | Identifies the `Debounce` property. <span class="millwork-from">(Inherited from [AsyncValidationRule](/csharp/async-validation-rule))</span> |
| `MessageProperty` | `StyledProperty<string?>` | Identifies the `Message` property. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Debounce` | `TimeSpan` | How long the value has to stop changing before the check runs, so typing a name does not send a request per letter. <span class="millwork-from">(Inherited from [AsyncValidationRule](/csharp/async-validation-rule))</span> |
| `Message` | `string?` | The message shown when the rule fails. `{0}` is the field's name. Leave it unset for the rule's own wording. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `Predicate` | `Func<object?, CancellationToken, Task<bool>>?` | Completes with true when the value passes. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Check(ValidationContext)` | `string?` | Checks a value. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `CheckAsync(ValidationContext, CancellationToken)` | `Task<string?>` | Checks a value. <span class="millwork-from">(Inherited from [AsyncValidationRule](/csharp/async-validation-rule))</span> |
| `DefaultMessage(ValidationContext)` <span class="millwork-access">protected</span> | `string` | The wording used when `Message` is not set. `{0}` is the field's name. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `GetDependencies(Control)` | `IEnumerable<Control>` | The other fields this rule's answer depends on. When one of them changes, the field is checked again, so a message that is no longer true goes away and one that now is true appears. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `IsValid(ValidationContext)` <span class="millwork-access">protected</span> | `bool` | Whether the value passes. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `IsValidAsync(ValidationContext, CancellationToken)` <span class="millwork-access">protected</span> | `Task<bool>` | Whether the value passes. <span class="millwork-from">(Inherited from [AsyncValidationRule](/csharp/async-validation-rule))</span> |

## See also

- [Millwork.Validation namespace](/csharp/namespaces/validation)
