# Options and limits

## Options

Pass them to `UseInspector`, `AttachInspector` or `OpenInspector`. The options of the first attachment stay in force
until that attachment is disposed.

| Option | Type | Use |
|---|---|---|
| `ComponentAssemblies` | `IReadOnlyList<Assembly>` | More assemblies to look through for **Not in view** and **Assets** |
| `ContextProviders` | `IReadOnlyList<IInspectorContextProvider>` | [Your app's own context](./diagnostics#add-your-app-s-own-context) |
| `EnableMcp` | `bool` | [Lets an agent on this machine read the app](./agents). Off by default |
| `HttpMocks` | `InspectorHttpMocks?` | [Shows and mocks requests](./network) |
| `OpenSource` | `Action<SourceLocation>?` | [Opens source in another editor](./source#another-editor) |
| `PauseDebuggerOnBreakpoint` | `bool` | [Stops an attached debugger](./diagnostics#record-until-it-happens) when a recording's condition is met |
| `ResolveSourcePath` | `Func<string, string?>?` | [Translates source paths](./source#when-it-cannot-find-the-file) after a repository has moved |
| `RiderExecutablePath` | `string?` | [Where Rider is](./source#rider), if it is not found |
| `SettingsPath` | `string?` | Where the window's layout is remembered |

## Keys

| Keys | In | Does |
|---|---|---|
| <kbd>Ctrl</kbd>+<kbd>Shift</kbd>+<kbd>F12</kbd> | Your app | Opens the Inspector |
| <kbd>Ctrl</kbd>+<kbd>Shift</kbd>+<kbd>C</kbd> | Both | Picks a control |
| <kbd>Esc</kbd> | Your app | Stops picking |
| <kbd>Ctrl</kbd>+<kbd>F</kbd> | Inspector | Finds a control in the tree |
| <kbd>Ctrl</kbd>+<kbd>Z</kbd> | Inspector | Takes back the last edit, outside a text box |

## Assets

**Assets** lists everything packed into the app under `avares://`. Search it, narrow it by file type, and copy the
address you need for a `Source` attribute.

## Saved settings

The window size, the tree's width and type, the overlay and the timeline filter are kept in `inspector.json` in your
local application data folder. Set `SettingsPath` or the `AVALONIA_INSPECTOR_SETTINGS` environment variable to use
another file. Setting the variable to `off` saves nothing.

## Limits

- It inspects the process it runs in. It does not attach to another process or a phone.
- It does not measure processor time or memory. Use a profiler.
- The timeline keeps 300 entries. A snapshot keeps simple values, not whole objects.
- Bindings are sampled while recording, so a change that lasts a moment can be missed.
- Some answers use details that Avalonia keeps to itself. Where a version does not offer them, the Inspector says the
  answer is partial.

The Inspector is an independent project, released under the same MIT license as the library and not affiliated with
Avalonia.
