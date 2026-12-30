# CommandEntryEventArgs Class

Which command was run.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class CommandEntryEventArgs : EventArgs
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → [CommandEntryEventArgs](/csharp/command-entry-event-args)

<!-- inherits System.EventArgs -->

## Constructors

| Name | Description |
| --- | --- |
| `CommandEntryEventArgs(CommandEntry)` | Which command was run. |

::: details Declarations
```csharp
public CommandEntryEventArgs(CommandEntry entry);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Entry` | [`CommandEntry`](/csharp/command-entry) | The entry that was run. |

## See also

- [CommandPalette component](/components/command-palette)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
