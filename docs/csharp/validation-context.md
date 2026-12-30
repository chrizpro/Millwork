# ValidationContext Record

What a rule is given to judge: the value, the control it came from, and the field's name for messages.

**Namespace:** `AvaloniaControls.Kit.Validation`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed record ValidationContext
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValidationContext](/csharp/validation-context)

## Constructors

| Name | Description |
| --- | --- |
| `ValidationContext(object?, Control, string)` | What a rule is given to judge: the value, the control it came from, and the field's name for messages. |

::: details Declarations
```csharp
public ValidationContext(object? Value, Control Control, string FieldName);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Control` | `Control` | The control being validated, for rules that look at other fields. |
| `FieldName` | `string` | The field's name as messages use it. |
| `Value` | `object?` | The field's current value: text for a text field, the selection for a dropdown, and so on. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `FindField(string)` | `Control?` | Finds another field by its `Name`, `Validation.Name` or label: in this form, or in the same XAML name scope. |
| `GetValue(string)` | `object?` | The value of another field, or null when there is no field by that name. |
| `IsFilled(string)` | `bool` | Whether another field has been filled in. |

::: details Declarations
```csharp
public Control? FindField(string name);
public object? GetValue(string name);
public bool IsFilled(string name);
```
:::

## Used by

- [`CustomRule.ContextPredicate`](/csharp/custom-rule)
- [`RequiredIfRule.Condition`](/csharp/required-if-rule)

## See also

- [AvaloniaControls.Kit.Validation namespace](/csharp/namespaces/validation)
