# AsyncValidationRule Class

A rule that may need to wait: a server to say whether a name is taken, say.

**Namespace:** `Millwork.Validation`  
**Assembly:** `Millwork.dll`

```csharp
public abstract class AsyncValidationRule : ValidationRule
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [ValidationRule](/csharp/validation-rule) → [AsyncValidationRule](/csharp/async-validation-rule)  
**Derived:** [CustomAsyncRule](/csharp/custom-async-rule)

<!-- inherits Avalonia.AvaloniaObject -->

## Remarks

Runs only once the field's other rules pass, and a newer value cancels a check still waiting on an older one.

## Constructors

| Name | Description |
| --- | --- |
| `AsyncValidationRule()` <span class="millwork-access">protected</span> | Creates a `AsyncValidationRule`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `DebounceProperty` | `StyledProperty<TimeSpan>` | Identifies the `Debounce` property. |
| `MessageProperty` | `StyledProperty<string?>` | Identifies the `Message` property. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Debounce` | `TimeSpan` | How long the value has to stop changing before the check runs, so typing a name does not send a request per letter. |
| `Message` | `string?` | The message shown when the rule fails. `{0}` is the field's name. Leave it unset for the rule's own wording. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Check(ValidationContext)` | `string?` | Checks a value. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `CheckAsync(ValidationContext, CancellationToken)` | `Task<string?>` | Checks a value. |
| `DefaultMessage(ValidationContext)` <span class="millwork-access">protected</span> | `string` | The wording used when `Message` is not set. `{0}` is the field's name. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `GetDependencies(Control)` | `IEnumerable<Control>` | The other fields this rule's answer depends on. When one of them changes, the field is checked again, so a message that is no longer true goes away and one that now is true appears. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `IsValid(ValidationContext)` <span class="millwork-access">protected</span> | `bool` | Whether the value passes. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `IsValidAsync(ValidationContext, CancellationToken)` <span class="millwork-access">protected</span> | `Task<bool>` | Whether the value passes. |

::: details Declarations
```csharp
public Task<string?> CheckAsync(ValidationContext context, CancellationToken cancellation);
protected abstract Task<bool> IsValidAsync(ValidationContext context, CancellationToken cancellation);
```
:::

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `string DefaultMessage(ValidationContext context)` | The wording used when `Message` is not set. `{0}` is the field's name. You have to override it. |
| `IEnumerable<Control> GetDependencies(Control from)` | The other fields this rule's answer depends on. When one of them changes, the field is checked again, so a message that is no longer true goes away and one that now is true appears. |
| `bool IsValid(ValidationContext context)` | Whether the value passes. You have to override it. |
| `Task<bool> IsValidAsync(ValidationContext context, CancellationToken cancellation)` | Whether the value passes. You have to override it. |

## See also

- [Millwork.Validation namespace](/csharp/namespaces/validation)
