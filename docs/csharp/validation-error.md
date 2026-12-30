# ValidationError Record

A message about one field, as a `Form` lists it.

**Namespace:** `AvaloniaControls.Kit.Validation`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed record ValidationError
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValidationError](/csharp/validation-error)

## Constructors

| Name | Description |
| --- | --- |
| `ValidationError(string, string, Control)` | A message about one field, as a `Form` lists it. |

::: details Declarations
```csharp
public ValidationError(string Field, string Message, Control Control);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Control` | `Control` | The control, to focus. |
| `Field` | `string` | The field's name. |
| `Lead` | `string?` | The field's name and a colon, for a message that does not say which field it is about. Null when it does. |
| `Message` | `string` | What is wrong. |

## Used by

- [`Form.Errors`](/csharp/form)
- [`Form.Problems`](/csharp/form)
- [`ValidationSummary.Errors`](/csharp/validation-summary)

## See also

- [AvaloniaControls.Kit.Validation namespace](/csharp/namespaces/validation)
