# BreadcrumbEventArgs Class

Carries the breadcrumb that was pressed.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class BreadcrumbEventArgs : EventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [BreadcrumbEventArgs](/csharp/breadcrumb-event-args)

<!-- inherits System.EventArgs -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Breadcrumb();
control.ItemInvoked += (sender, e) =>
{
    // e is a BreadcrumbEventArgs.
};
```

## Constructors

| Name | Description |
| --- | --- |
| `BreadcrumbEventArgs(object?, int)` | Carries the breadcrumb that was pressed. |

::: details Declarations
```csharp
public BreadcrumbEventArgs(object? item, int index);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Index` | `int` | Its position, from the root. |
| `Item` | `object?` | The item behind the crumb. |

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
