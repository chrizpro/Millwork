# SplitterEventArgs Class

Carries where the divider of a `Splitter` came to rest.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class SplitterEventArgs : EventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [SplitterEventArgs](/csharp/splitter-event-args)

<!-- inherits System.EventArgs -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Splitter();
control.ResizeCompleted += (sender, e) =>
{
    // e is a SplitterEventArgs.
};
```

## Constructors

| Name | Description |
| --- | --- |
| `SplitterEventArgs(double, bool)` | Carries where the divider of a `Splitter` came to rest. |

::: details Declarations
```csharp
public SplitterEventArgs(double firstSize, bool isFirstCollapsed);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `FirstSize` | `double` | The size of the first pane, in pixels. Zero when collapsed. |
| `IsFirstCollapsed` | `bool` | Whether the first pane is collapsed. |

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
