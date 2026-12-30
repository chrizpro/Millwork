# AutocompleteSelectionEventArgs Class

Value changes caused by selecting or removing a search option.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class AutocompleteSelectionEventArgs : EventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [AutocompleteSelectionEventArgs](/csharp/autocomplete-selection-event-args)

<!-- inherits System.EventArgs -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Autocomplete();
control.SelectionCommitted += (sender, e) =>
{
    // e is a AutocompleteSelectionEventArgs.
};
```

## Constructors

| Name | Description |
| --- | --- |
| `AutocompleteSelectionEventArgs(object?, object?)` | Value changes caused by selecting or removing a search option. |

::: details Declarations
```csharp
public AutocompleteSelectionEventArgs(object? previousValue, object? value);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `PreviousValue` | `object?` | What was chosen before the change. |
| `Value` | `object?` | What is chosen now. |

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
