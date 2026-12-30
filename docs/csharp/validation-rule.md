# ValidationRule Class

One check on one field. A rule passes values it has nothing to say about — MinLengthRule passes an empty field — so that whether a field may be empty is RequiredRule's decision alone.

**Namespace:** `AvaloniaControls.Kit.Validation`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public abstract class ValidationRule : AvaloniaObject
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [ValidationRule](/csharp/validation-rule)  
**Derived:** [AsyncValidationRule](/csharp/async-validation-rule), [CompareRule](/csharp/compare-rule), [CustomRule](/csharp/custom-rule), [EmailRule](/csharp/email-rule), [MatchesRule](/csharp/matches-rule), [MaxLengthRule](/csharp/max-length-rule), [MinLengthRule](/csharp/min-length-rule), [PatternRule](/csharp/pattern-rule), [RangeRule](/csharp/range-rule), [RequiredIfRule](/csharp/required-if-rule), [RequiredRule](/csharp/required-rule), [UrlRule](/csharp/url-rule)

<!-- inherits Avalonia.AvaloniaObject -->

## Remarks

Rules are AvaloniaObjects so that Message and their settings can be bound, for a translated message or a limit that comes from the view model.

## Constructors

| Name | Description |
| --- | --- |
| `ValidationRule()` <span class="kit-access">protected</span> | Creates a `ValidationRule`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `MessageProperty` | `StyledProperty<string?>` | Identifies the `Message` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Message` | `string?` | The message shown when the rule fails. `{0}` is the field's name. Leave it unset for the rule's own wording. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Check(ValidationContext)` | `string?` | Checks a value. |
| `DefaultMessage(ValidationContext)` <span class="kit-access">protected</span> | `string` | The wording used when `Message` is not set. `{0}` is the field's name. |
| `GetDependencies(Control)` | `IEnumerable<Control>` | The other fields this rule's answer depends on. When one of them changes, the field is checked again, so a message that is no longer true goes away and one that now is true appears. |
| `IsEmpty(object?)` <span class="kit-access">static</span> | `bool` | Whether a value counts as not filled in: null, blank text, unchecked, NaN or an empty collection. |
| `IsValid(ValidationContext)` <span class="kit-access">protected</span> | `bool` | Whether the value passes. |
| `Text(object?)` <span class="kit-access">static</span> <span class="kit-access">protected</span> | `string` | The value as text, for rules about text. Empty for null. |

::: details Declarations
```csharp
public string? Check(ValidationContext context);
protected abstract string DefaultMessage(ValidationContext context);
public virtual IEnumerable<Control> GetDependencies(Control from);
public static bool IsEmpty(object? value);
protected abstract bool IsValid(ValidationContext context);
protected static string Text(object? value);
```
:::

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `string DefaultMessage(ValidationContext context)` | The wording used when `Message` is not set. `{0}` is the field's name. You have to override it. |
| `IEnumerable<Control> GetDependencies(Control from)` | The other fields this rule's answer depends on. When one of them changes, the field is checked again, so a message that is no longer true goes away and one that now is true appears. |
| `bool IsValid(ValidationContext context)` | Whether the value passes. You have to override it. |

## See also

- [AvaloniaControls.Kit.Validation namespace](/csharp/namespaces/validation)
