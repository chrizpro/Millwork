# Compatibility

What the library needs, what it has been built and tested against, and — separately — what has
actually been run where. The distinction matters: a library can *support* a platform without anyone
having watched it work there.

## Versions

| | |
| --- | --- |
| **Package** | `Millwork`, version `0.1.0` |
| **Target framework** | `net10.0` |
| **Avalonia** | 11.3, built and tested against **11.3.20** |
| **Dependencies** | The core `Avalonia` package only |
| **Trimming and AOT** | The library is marked trim- and AOT-compatible (`IsAotCompatible`), and builds with the trim analyzer on and warnings as errors |
| **License** | MIT |

The library references **only** the core `Avalonia` package. It does not reference `Avalonia.Desktop`,
`Avalonia.Browser`, `Avalonia.Android` or `Avalonia.iOS`; your application's head does. That is what
lets one binary load on every target with no platform-specific variant. Avalonia's own base theme
(`FluentTheme` in the usual setup) styles everything the library does not.

## Platforms

| Platform | Supported by design | Verified how |
| --- | --- | --- |
| Windows, macOS, Linux | Yes, through `Avalonia.Desktop` | The test suite runs headless with Skia rendering, and the playground application runs on desktop. |
| WebAssembly | Yes, through `Avalonia.Browser` | The documentation site's playgrounds are the library compiled to WebAssembly and running in your browser. |
| Android | Yes, through `Avalonia.Android` | The head builds. The library's touch code path is exercised in the test suite and in the site's device frames; it has not been run on a physical device by the project. |
| iOS | Yes, through `Avalonia.iOS` | As Android. |

Two limits on that last column are worth stating:

- **Continuous integration builds the library and runs the tests**, not the mobile heads — those need
  workloads that add minutes to every run and prove nothing the library build does not already cover.
  The heads are in the repository so that the same application can be run on a device.
- **The device frames on this site** run the real controls with the touch code path *forced* by
  parameter, because a WebAssembly build reports its platform as the browser however narrow it is.
  That proves the layout and the touch targets; it cannot show a notch, a home indicator or a system
  keyboard, and the library does not yet inset itself for them. See the [roadmap](/releases/roadmap).

## Requirements by feature

Most of the library needs nothing beyond the above. A few controls use a platform service and degrade
if it is missing:

| Control | Needs | If missing |
| --- | --- | --- |
| `FileUpload` | `TopLevel.StorageProvider` with `CanOpen` | The button does nothing; dropping files still works where the platform delivers them. |
| `NavigationStack` | The platform back request | Pops on Alt+Left and the browser-back key instead. |
| `DateTimeField`, `TimeField` | Avalonia's `DatePicker` / `TimePicker` | — they are the framework's. |
| `ContextMenu` | Avalonia's `ContextMenu` placement | — it is the framework's. |

## Coming from another theme

The library themes its own controls and leaves the rest alone, so it drops into an existing
application without taking anything over. Register it **after** whichever base theme styles the
built-in controls:

```xml
<Application.Styles>
    <FluentTheme />
    <mw:MillworkTheme />
</Application.Styles>
```

See [Getting started](/guide/getting-started) and [Theming](/guide/theming).

## Reporting a problem on a platform

If something works on one platform and not another, the useful facts are the head you are using, the
Avalonia version, and — for layout problems — the window width, because the library adapts on
width and input, not on the operating system. [The adaptive axis](/guide/adaptive) explains why.
