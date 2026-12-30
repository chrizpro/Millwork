# SelectionValidationEventArgs Class

Validation feedback, independently of application-provided error text.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class SelectionValidationEventArgs : EventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [SelectionValidationEventArgs](/csharp/selection-validation-event-args)

<!-- inherits System.EventArgs -->

## Constructors

| Name | Description |
| --- | --- |
| `SelectionValidationEventArgs(SelectionValidationReason, string?)` | Validation feedback, independently of application-provided error text. |

::: details Declarations
```csharp
public SelectionValidationEventArgs(SelectionValidationReason reason, string? message);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Message` | `string?` | What the field tells the person, or null. |
| `Reason` | [`SelectionValidationReason`](/csharp/selection-validation-reason) | Which rule the draft breaks, or `None`. |

## See also

- [DateTimeField component](/components/date-time-field)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
