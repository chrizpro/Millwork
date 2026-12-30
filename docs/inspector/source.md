# Go to source

Right-click a control in the tree to open the code behind it in your editor.

| Command | Opens |
|---|---|
| Go to control class | The C# file of the control's type |
| Go to XAML declaration | The exact line that declared this control, even when many look the same |
| Go to DataContext class | The C# file of its view model |

**Open handler source** in the [Handlers & commands](./controls#handlers-and-commands) tab goes to an event handler.

## Rider

A running Rider is found automatically, and so is one on your PATH. Otherwise say where it is. On Windows use
`rider64.exe`, not the `.cmd` file:

```csharp
builder.UseInspector(new InspectorOptions
{
    RiderExecutablePath = @"C:\Tools\Rider\bin\rider64.exe",
});
```

## Another editor

`OpenSource` receives the file, line and column. This opens Visual Studio Code:

```csharp
using System.Diagnostics;
using AvaloniaControls.Inspector;

builder.UseInspector(new InspectorOptions
{
    OpenSource = location => Process.Start(new ProcessStartInfo("code",
        ["--goto", $"{location.FilePath}:{location.Line}:{location.Column}"]) { UseShellExecute = true }),
});
```

## When it cannot find the file

The reason appears in the status bar at the bottom of the Inspector.

- **No XAML location.** Avalonia records locations in Debug builds. For another configuration, set
  `<AvaloniaXamlCreateSourceInfo>true</AvaloniaXamlCreateSourceInfo>` in the project that has the XAML and rebuild.
  Controls created in code have no XAML line.
- **No C# file.** The type's `.pdb` has to be next to its assembly, or embedded, and the source on this machine.
  Framework controls and packages do not bring their source with them.
- **The repository has moved since it was built.** Translate the old path:

```csharp
builder.UseInspector(new InspectorOptions
{
    ResolveSourcePath = path => path.Replace(@"C:\old-checkout", @"D:\work\app"),
});
```
