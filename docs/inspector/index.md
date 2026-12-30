# Inspector

The Inspector opens beside your running desktop app and shows what is actually there: every control, the value each
property ended up with and where it came from, the state behind the view, and what happened in which order.

<Figure src="/snapshots/inspector-properties-light.png" dark="/snapshots/inspector-properties-dark.png"
        alt="The Inspector: the control tree on the left with a button selected, its properties and the source of IsEnabled on the right, and the event timeline below" />

It works with any Avalonia desktop app. It does not need AvaloniaControls.Kit, and it brings its own theme, so it looks
the same whatever your app looks like.

## Add it to your app

The Inspector is version 0.1.7 and is not on nuget.org yet. Build the package from a checkout of this repository:

```sh
dotnet pack AvaloniaControls.Inspector -c Release -o artifacts/nuget/inspector
dotnet nuget add source ./artifacts/nuget/inspector --name avalonia-inspector
```

Reference it from your **desktop** project, in Debug builds only:

```xml
<ItemGroup Condition="'$(Configuration)' == 'Debug'">
  <PackageReference Include="AvaloniaControls.Inspector" Version="0.1.7" />
</ItemGroup>
```

Then turn it on where the app is built:

```csharp
using Avalonia;
#if DEBUG
using AvaloniaControls.Inspector;
#endif

public static AppBuilder BuildAvaloniaApp()
{
    var builder = AppBuilder.Configure<App>().UsePlatformDetect();
#if DEBUG
    builder = builder.UseInspector();
#endif
    return builder;
}
```

It targets .NET 10 and Avalonia 11.3.20. If your app lives in the same checkout, a project reference to
`AvaloniaControls.Inspector.csproj` works too.

::: tip Keep it in Debug
The Inspector can read and change anything in your process. Both conditions above, the one on the reference and the
`#if DEBUG`, keep it out of the app you ship.
:::

## Open it

Start the app and press one of these in its main window:

| Keys | What happens |
|---|---|
| <kbd>Ctrl</kbd>+<kbd>Shift</kbd>+<kbd>F12</kbd> | Opens the Inspector |
| <kbd>Ctrl</kbd>+<kbd>Shift</kbd>+<kbd>C</kbd> | Opens it and lets you click the control you want to look at |

`UseInspector` covers the main window. For any other window, attach it yourself:

```csharp
// The shortcuts now work in this window too.
var attachment = settingsWindow.AttachInspector();

// Or open it straight away.
settingsWindow.OpenInspector();

// Closes it and removes the shortcuts.
attachment.Dispose();
```

Attaching twice does nothing the second time, and closing the window detaches it.

## Try it without an app

The desktop version of this site's playground has the Inspector built in:

```sh
dotnet run --project AvaloniaControls.Desktop -c Debug
```

## Where to look

| Your question | Go to |
|---|---|
| Which control is this, and what is it inside? | [Pick it in the app](./controls#find-a-control) |
| Why does this property have this value? | [Value sources](./controls#where-a-value-comes-from) |
| What is in the view model right now? | [The DataContext tab](./controls#look-at-the-state-behind-the-view) |
| Which styles match, and what would hover look like? | [The Styles tab](./controls#styles-and-forced-states) |
| Where does this space come from? | [The layout overlay](./controls#see-the-layout) |
| What happened when I clicked? | [The timeline](./timeline) |
| Why is this binding empty? Which resource is this? | [Diagnostics](./diagnostics) |
| How does the app behave when the server fails? | [Network mocks](./network) |
| Where is the code for this? | [Go to source](./source) |

[Track down a problem](./problems) works through the most common ones from beginning to end.

## What it does to your app

- Edits run in your process, through the real property and view-model setters. **Undo** puts the previous value back.
- Opening an object in the DataContext tab calls its getters.
- Nothing is uploaded. Reading from outside the process is [off until you turn it on](./agents).
- Closing the Inspector removes its outline, its subscriptions and its undo history.
