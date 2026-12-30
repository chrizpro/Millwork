# MinLengthRule Class

Text must be at least Length characters, or a collection hold at least that many items.

**Namespace:** `Millwork.Validation`  
**Assembly:** `Millwork.dll`

```csharp
public sealed class MinLengthRule : ValidationRule
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [ValidationRule](/csharp/validation-rule) → [MinLengthRule](/csharp/min-length-rule)

<!-- inherits Avalonia.AvaloniaObject -->

## Constructors

| Name | Description |
| --- | --- |
| `MinLengthRule()` | Creates a `MinLengthRule`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `LengthProperty` | `StyledProperty<int>` | Identifies the `Length` property. |
| `MessageProperty` | `StyledProperty<string?>` | Identifies the `Message` property. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Length` | `int` | The fewest characters, or items, allowed. |
| `Message` | `string?` | The message shown when the rule fails. `{0}` is the field's name. Leave it unset for the rule's own wording. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Check(ValidationContext)` | `string?` | Checks a value. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `DefaultMessage(ValidationContext)` <span class="millwork-access">protected</span> | `string` | The wording used when `Message` is not set. `{0}` is the field's name. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `GetDependencies(Control)` | `IEnumerable<Control>` | The other fields this rule's answer depends on. When one of them changes, the field is checked again, so a message that is no longer true goes away and one that now is true appears. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |
| `IsValid(ValidationContext)` <span class="millwork-access">protected</span> | `bool` | Whether the value passes. <span class="millwork-from">(Inherited from [ValidationRule](/csharp/validation-rule))</span> |

## See also

- [Millwork.Validation namespace](/csharp/namespaces/validation)
