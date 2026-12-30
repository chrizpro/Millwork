# Inspect from an agent or a browser

A coding agent can ask the running app the same questions you can: what state a control is in, which binding failed, what
happened after a click. It only reads. It cannot press anything, change a value or run a command.

## Turn it on

It is off by default. Turn it on in your debug build:

```csharp
builder.UseInspector(new InspectorOptions { EnableMcp = true });
```

The app then listens on this machine for the same user, through the `AvaloniaUI.MCP` server. The playground does this
when you start it with `AVALONIA_INSPECTOR_MCP=1`. One window per process can be inspected, and access ends when that
window closes.

## What it can ask

| Tool | Answers |
|---|---|
| `inspect_live_avalonia_control` | The state of one control: enabled, visible, its parents, where its values come from, its binding |
| `start_live_avalonia_trace` | Starts recording around a control, for 5 to 120 seconds |
| `read_live_avalonia_trace` | Reads that recording, and stops it |
| `explain_live_avalonia_control` | Bindings, resources, hit testing, wiring and app context for a control |
| `read_live_avalonia_activity` | Recent input, navigation and requests |
| `analyze_live_avalonia_traces` | Compares recordings made in this run |
| `compare_avalonia_trace_exports` | Compares saved recordings, for example before and after a fix |
| `inspect_browser_avalonia` | The same for a browser build |

Controls are found with a selector such as `#PlaceOrder`. **Copy selector** in the tree gives you one.

A recording leaves out typed text and the contents of your objects. It reports numbers, booleans and enum values.

## A session that works

1. Give your agent the process ID and the selector, and say what is wrong.
2. Let it start a trace, then do the steps in the app yourself.
3. Ask it to read the trace and point to the first entry that is wrong.
4. After the fix, repeat the steps and compare the two.

## Browser builds

The Inspector window needs a desktop. The WebAssembly playground has a smaller version, in Debug builds and on a local
address only. Add `?inspector=1` to the address and ask from the browser's console:

```js
avaloniaInspector.request({ operation: 'context', selector: 'MainView' })
avaloniaInspector.request({ operation: 'activity' })
```
