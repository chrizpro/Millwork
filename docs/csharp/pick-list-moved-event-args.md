# PickListMovedEventArgs Class

Carries what a `PickList` moved.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class PickListMovedEventArgs : EventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [PickListMovedEventArgs](/csharp/pick-list-moved-event-args)

<!-- inherits System.EventArgs -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new PickList();
control.Moved += (sender, e) =>
{
    // e is a PickListMovedEventArgs.
};
```

## Constructors

| Name | Description |
| --- | --- |
| `PickListMovedEventArgs(IReadOnlyList<object>, PickListDirection)` | Carries what a `PickList` moved. |

::: details Declarations
```csharp
public PickListMovedEventArgs(IReadOnlyList<object> items, PickListDirection direction);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Direction` | [`PickListDirection`](/csharp/pick-list-direction) | Where they went. |
| `Items` | `IReadOnlyList<object>` | The items that moved. |

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
