# CompareEventArgs Class

Carries where the divider of a `Compare` came to rest.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class CompareEventArgs : EventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [CompareEventArgs](/csharp/compare-event-args)

<!-- inherits System.EventArgs -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Compare();
control.PositionCommitted += (sender, e) =>
{
    // e is a CompareEventArgs.
};
```

## Constructors

| Name | Description |
| --- | --- |
| `CompareEventArgs(double)` | Carries where the divider of a `Compare` came to rest. |

::: details Declarations
```csharp
public CompareEventArgs(double position);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Position` | `double` | The position, from 0 to 1. |

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
