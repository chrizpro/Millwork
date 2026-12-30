# NumericValueChangingEventArgs Class

Cancelable arguments for a requested numeric value.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class NumericValueChangingEventArgs : CancelEventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [CancelEventArgs](https://learn.microsoft.com/dotnet/api/system.componentmodel.canceleventargs) → [NumericValueChangingEventArgs](/csharp/numeric-value-changing-event-args)

<!-- inherits System.ComponentModel.CancelEventArgs -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new NumericField();
control.ValueChanging += (sender, e) =>
{
    // e is a NumericValueChangingEventArgs.
};
```

## Constructors

| Name | Description |
| --- | --- |
| `NumericValueChangingEventArgs(double, double)` | Cancelable arguments for a requested numeric value. |

::: details Declarations
```csharp
public NumericValueChangingEventArgs(double oldValue, double newValue);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `NewValue` | `double` | The requested value, already clamped to the range. |
| `OldValue` | `double` | The value before the request. |

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
