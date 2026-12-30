# NavigationStackEventArgs Class

Arguments for navigation policy and lifecycle events.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class NavigationStackEventArgs : CancelEventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [CancelEventArgs](https://learn.microsoft.com/dotnet/api/system.componentmodel.canceleventargs) → [NavigationStackEventArgs](/csharp/navigation-stack-event-args)

<!-- inherits System.ComponentModel.CancelEventArgs -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new NavigationStack();
control.Navigating += (sender, e) =>
{
    // e is a NavigationStackEventArgs.
};
```

## Constructors

| Name | Description |
| --- | --- |
| `NavigationStackEventArgs(NavigationOperation, object?, object?, int)` | Arguments for navigation policy and lifecycle events. |

::: details Declarations
```csharp
public NavigationStackEventArgs(NavigationOperation operation, object? fromPage, object? toPage, int depth);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Depth` | `int` | The depth before the mutation. |
| `FromPage` | `object?` | The page being left. |
| `Operation` | [`NavigationOperation`](/csharp/navigation-operation) | The kind of stack mutation. |
| `ToPage` | `object?` | The page that would become current. |

## Used by

- [`NavigationStack.NavigationGuard`](/csharp/navigation-stack)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
