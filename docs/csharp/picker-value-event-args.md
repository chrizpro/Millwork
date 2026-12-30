# PickerValueEventArgs&lt;T&gt; Class

Preview or acceptance context for a nullable picker value.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class PickerValueEventArgs<T> : EventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [PickerValueEventArgs&lt;T&gt;](/csharp/picker-value-event-args)

<!-- inherits System.EventArgs -->

## Constructors

| Name | Description |
| --- | --- |
| `PickerValueEventArgs(T?, T?, InputChangeSource, string?)` | Preview or acceptance context for a nullable picker value. |

::: details Declarations
```csharp
public PickerValueEventArgs(T? previousValue, T? value, InputChangeSource source, string? shortcut = null);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `PreviousValue` | `T?` | The value before the change. |
| `Shortcut` | `string?` | The label of the shortcut that was used, or null. |
| `Source` | [`InputChangeSource`](/csharp/input-change-source) | How the change was made. |
| `Value` | `T?` | The value after the change. |

## See also

- [DateTimeField component](/components/date-time-field)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
