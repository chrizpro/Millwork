# ValidationRuleCollection Class

The rules on one field, in the order they are checked. The first to fail supplies the message.

**Namespace:** `AvaloniaControls.Kit.Validation`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class ValidationRuleCollection : AvaloniaList<ValidationRule>
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaList&lt;ValidationRule&gt;](https://api-docs.avaloniaui.net/docs/T_Avalonia_Collections_AvaloniaList_1) → [ValidationRuleCollection](/csharp/validation-rule-collection)

<!-- inherits Avalonia.Collections.AvaloniaList`1 -->

## Constructors

| Name | Description |
| --- | --- |
| `ValidationRuleCollection()` | Creates a `ValidationRuleCollection`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Parse(string?)` <span class="kit-access">static</span> | `IReadOnlyList<ValidationRule>` | Reads the short form used by `Validation.Rule`: rules separated by `\|`, arguments after a colon. `required\|email\|min:8\|max:40\|range:1,10\|matches:Password\|url\|pattern:\d{5}`, and the rules that look at another field: `requiredif:Type,Business`, `after:Start` (also `gt`, `gte`, `lt`, `lte`, `before`). |

::: details Declarations
```csharp
public static IReadOnlyList<ValidationRule> Parse(string? text);
```
:::

## See also

- [AvaloniaControls.Kit.Validation namespace](/csharp/namespaces/validation)
