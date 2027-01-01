# CommandPalette Class

Search/rank grouped commands, execute with policies, and compose with the existing modal dialog.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class CommandPalette : UserControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [UserControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_UserControl) → [CommandPalette](/csharp/command-palette)

<!-- inherits Avalonia.Controls.UserControl -->

## Constructors

| Name | Description |
| --- | --- |
| `CommandPalette()` | Creates a `CommandPalette`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CommandsProperty` | `DirectProperty<CommandPalette, IList<CommandEntry>>` | Identifies the `Commands` property. |
| `ErrorProperty` | `DirectProperty<CommandPalette, string?>` | Identifies the `Error` property. |
| `IsExecutingProperty` | `DirectProperty<CommandPalette, bool>` | Identifies the `IsExecuting` property. |
| `QueryTextProperty` | `StyledProperty<string>` | Identifies the `QueryText` property. |
| `ScoreProperty` | `StyledProperty<Func<CommandEntry, string, double>?>` | Identifies the `Score` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Commands` | `IList<CommandEntry>` | The commands and pages to choose from. Edit this list, or bind one of your own. |
| `Error` | `string?` | Why the last command failed, or null. Read-only. |
| `IsExecuting` | `bool` | Whether a chosen command is still running. Read-only. |
| `QueryText` | `string` | What is typed in the search field. |
| `Score` | `Func<CommandEntry, string, double>?` | Ranks a command for the typed text. Higher scores come first, and a score of zero or less hides the command. Unset, the palette uses its own matching. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `CancelExecution()` | `void` | Cancels the entry that is running, if it supports that. |
| `CreateDialog(string)` | [`Dialog`](/csharp/dialog) | Add the returned dialog to the host visual tree; Open/Close retain the existing dialog focus contract. |
| `DefaultScore(CommandEntry, string)` <span class="millwork-access">static</span> | `double` | The built-in ranking: 0 for no match, more for a better one. Call it from `Score` to adjust it. |
| `ExecuteAsync(CommandEntry)` | `Task<bool>` | Runs an entry. Returns false when it is unavailable, fails, or is canceled. |
| `FocusQuery()` | `void` | Puts the cursor in the search field. |
| `RefreshResults()` | `void` | Searches again. Call it when whether a command is available depends on something the palette cannot see. |

::: details Declarations
```csharp
public void CancelExecution();
public Dialog CreateDialog(string title = "Commands");
public static double DefaultScore(CommandEntry entry, string query);
public Task<bool> ExecuteAsync(CommandEntry entry);
public void FocusQuery();
public void RefreshResults();
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `CloseRequested` | `EventArgs` | Raised when Escape is pressed, so the host can close the palette. |
| `Executed` | [`CommandEntryEventArgs`](/csharp/command-entry-event-args) | Raised after an entry has run. |

## See also

- [CommandPalette component](/components/command-palette)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
