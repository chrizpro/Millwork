# CommandEntry Record

An action or navigation entry. Supply Command or ExecuteAsync; hosts choose opening shortcuts.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed record CommandEntry
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [CommandEntry](/csharp/command-entry)

## Constructors

| Name | Description |
| --- | --- |
| `CommandEntry(object, string, ICommand?, object?, string?, string?, Func<object?, CancellationToken, Task>?, Func<bool>?)` | An action or navigation entry. Supply Command or ExecuteAsync; hosts choose opening shortcuts. |

::: details Declarations
```csharp
public CommandEntry(object Key, string Label, ICommand? Command = null, object? Parameter = null, string? Group = null, string? Keywords = null, Func<object?, CancellationToken, Task>? ExecuteAsync = null, Func<bool>? CanExecute = null);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanExecute` | `Func<bool>?` | A further check on whether the entry is available now. |
| `Command` | `ICommand?` | The command to run. Its `CanExecute` decides whether the entry is available. |
| `ExecuteAsync` | `Func<object?, CancellationToken, Task>?` | Work to await instead of a command. The token is canceled when the palette closes. |
| `Group` | `string?` | The heading the entry is listed under. |
| `Key` | `object` | What identifies the entry. Keep it the same when you rebuild the list, so the highlight stays put. |
| `Keywords` | `string?` | Other words that find the entry. |
| `Label` | `string` | What the entry is called. Searching looks here first. |
| `Parameter` | `object?` | What is passed to the command or to `ExecuteAsync`. |

## Used by

- [`CommandEntryEventArgs.Entry`](/csharp/command-entry-event-args)
- [`CommandPalette.Commands`](/csharp/command-palette)
- [`CommandPalette.Score`](/csharp/command-palette)

## See also

- [CommandPalette component](/components/command-palette)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
