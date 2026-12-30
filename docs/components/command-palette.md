# Command Palette

## Overview

A command palette is a search box over everything your app can do. People open it with a shortcut, type a few letters and
press Enter. It suits apps with more commands than fit in a toolbar, and people who prefer the keyboard.

`CommandPalette` is the list and the search. `CreateDialog()` wraps it in a [Dialog](/components/dialog), which is how
most apps show it.

## Examples

<Example example="command-palette-examples" poster="/snapshots/fig-command-palette-light.png" posterDark="/snapshots/fig-command-palette-dark.png" :height="800" caption="Open the palette, type to search by label or keyword, then use the arrow keys and Enter." />

Build it once, add its dialog to the page, and open it from a shortcut.

```csharp
public partial class MainView : UserControl
{
    private readonly Dialog _commands;

    public MainView()
    {
        InitializeComponent();

        var palette = new CommandPalette();
        palette.Commands.Add(new CommandEntry("projects", "Open projects", Command: ViewModel.OpenProjectsCommand,
            Group: "Go to", Keywords: "workspace home"));
        palette.Commands.Add(new CommandEntry("export", "Export records", Group: "Actions", Keywords: "download csv",
            ExecuteAsync: (_, token) => ViewModel.ExportAsync(token)));

        _commands = palette.CreateDialog("Commands");
        RootPanel.Children.Add(_commands);
        AddHandler(KeyDownEvent, OpenOnShortcut, RoutingStrategies.Tunnel);
    }

    private void OpenOnShortcut(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.K || e.KeyModifiers != KeyModifiers.Control) return;
        _commands.Open();
        e.Handled = true;
    }
}
```

`RootPanel` is the outermost `Panel` of the view. Add the dialog to it last, so that it covers everything else. The dialog
moves focus to the search box when it opens and gives it back when it closes.

### Finding a command

Typing looks at the label first and then at `Keywords`, so put the words people might try there: "csv" for Export,
"dark" for Appearance. Accents are ignored, so "cafe" finds "Café", and letters may be skipped, so "opj" finds "Open
projects". `Group` is the heading a command appears under.

To change the order of results, set `Score`. Start from the built-in score and add to it:

```csharp
palette.Score = (entry, query) =>
{
    var score = CommandPalette.DefaultScore(entry, query);
    return score > 0 && recent.Contains(entry.Key) ? score + 50 : score;
};
```

### Running a command

Enter runs the highlighted command, and so does a double-click. When it has finished, the dialog closes.

Give an entry a `Command`, or an `ExecuteAsync` when the palette should wait for the work and show a failure. While it
runs, `IsExecuting` is true. If it throws, the message shows in the palette and in `Error`, and the palette stays open.
Escape cancels the token.

An entry whose command cannot run is listed but cannot be chosen. That follows `ICommand.CanExecute` and the entry's own
`CanExecute`. When the answer depends on something the palette cannot see, call `RefreshResults()`.

`Executed` fires after a command has run, which is a good place to remember recent ones.

### Commands from your view model

`Commands` is an observable collection. Replace its contents when the page changes and the open palette updates. Keep an
entry's `Key` the same each time so the highlighted row stays put.

## Usage notes

The palette repeats commands, and should not be the only way to reach one. Mention the shortcut somewhere visible, such as
in a menu or a tooltip.

To search records and not commands, use [Autocomplete](/components/autocomplete) or [Search Bar](/components/search-bar).

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`CommandPalette`](/csharp/command-palette) and [`CommandEntry`](/csharp/command-entry) list everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CommandEntry.CanExecute` | `Func<bool>?` | `—` | A further check on whether the entry is available now. |
| `CommandEntry.Command` | `ICommand?` | `—` | The command to run. Its `CanExecute` decides whether the entry is available. |
| `CommandEntry.ExecuteAsync` | `Func<object?, CancellationToken, Task>?` | `—` | Work to await instead of a command. The token is canceled when the palette closes. |
| `CommandEntry.Group` | `string?` | `—` | The heading the entry is listed under. |
| `CommandEntry.Key` | `object` | `—` | What identifies the entry. Keep it the same when you rebuild the list, so the highlight stays put. |
| `CommandEntry.Keywords` | `string?` | `—` | Other words that find the entry. |
| `CommandEntry.Label` | `string` | `—` | What the entry is called. Searching looks here first. |
| `CommandEntry.Parameter` | `object?` | `—` | What is passed to the command or to `ExecuteAsync`. |
| `Commands` | `ObservableCollection<`[`CommandEntry`](/csharp/command-entry)`>` | `empty` | The commands and pages to choose from. |
| `Error` | `string?` | `null` | Why the last command failed, or null. Read-only. |
| `IsExecuting` | `bool` | `false` | Whether a chosen command is still running. Read-only. |
| `QueryText` | `string` | `empty` | What is typed in the search field. |
| `Score` | `Func<`[`CommandEntry`](/csharp/command-entry)`, string, double>?` | `null` | Ranks a command for the typed text. Higher scores come first, and a score of zero or less hides the command. Unset, the palette uses its own matching. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `CancelExecution()` | `void` | Cancels the entry that is running, if it supports that. |
| `CreateDialog(string title = "Commands")` | [`Dialog`](/csharp/dialog) | Add the returned dialog to the host visual tree; Open/Close retain the existing dialog focus contract. |
| `DefaultScore(CommandEntry entry, string query)` | `double` | The built-in ranking: 0 for no match, more for a better one. Call it from `Score` to adjust it. |
| `ExecuteAsync(CommandEntry entry)` | `Task<bool>` | Runs an entry. Returns false when it is unavailable, fails, or is canceled. |
| `FocusQuery()` | `void` | Puts the cursor in the search field. |
| `RefreshResults()` | `void` | Searches again. Call it when whether a command is available depends on something the palette cannot see. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `CloseRequested` | `EventArgs` | Raised when Escape is pressed, so the host can close the palette. |
| `Executed` | [`CommandEntryEventArgs`](/csharp/command-entry-event-args) | Raised after an entry has run. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|CommandPalette`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| Native list, button, field and grid themes | Reuse the host theme and existing Millwork tokens. |
| Control classes / external templates | Customize composition through templates and native control styles. |
