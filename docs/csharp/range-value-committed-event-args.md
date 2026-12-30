# RangeValueCommittedEventArgs Class

Arguments raised after an imperative range value commits.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class RangeValueCommittedEventArgs : EventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [RangeValueCommittedEventArgs](/csharp/range-value-committed-event-args)

<!-- inherits System.EventArgs -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Dial();
control.ValueCommitted += (sender, e) =>
{
    // e is a RangeValueCommittedEventArgs.
};
```

## Constructors

| Name | Description |
| --- | --- |
| `RangeValueCommittedEventArgs(double, double, InputChangeSource)` | Arguments raised after an imperative range value commits. |

::: details Declarations
```csharp
public RangeValueCommittedEventArgs(double previousValue, double value, InputChangeSource source = InputChangeSource.Programmatic);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `PreviousValue` | `double` | The previous value. |
| `Source` | [`InputChangeSource`](/csharp/input-change-source) | Origin of the accepted edit. |
| `Value` | `double` | The committed value. |

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
