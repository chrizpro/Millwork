# Diagnose a problem

Select a control, then open **Diagnostics** for the questions the property list cannot answer: what a binding is doing,
where a resource comes from, and what led up to a change.

<Figure src="/snapshots/inspector-diagnostics-light.png" dark="/snapshots/inspector-diagnostics-dark.png"
        alt="The Diagnostics window after Inspect bindings, reporting the binding behind IsEnabled" />

Each answer is JSON. **Copy** puts it on the clipboard, for a bug report for example, and **Save…** writes it to a file.

## Inspect bindings

Shows the selected control's bindings: the path, the source object, the converter, the part of the path that failed, and
whether the fallback value is in use.

`"errorType": "None"` with an unexpected value means the binding works and the view model holds that value. Look there
next.

## Find a resource

Enter a key such as `KitBrushPrimary` and choose **Find resource**. The answer lists the dictionaries the control
searches, which one supplied the value, the theme variant it came from, and the file it was packaged in when that is
known. Use it when a token you overrode still has its old color.

## Test a click

**Hit-test center** asks Avalonia which control would receive a click in the middle of the selected one, and reports its
bounds, z-index and any parent that clips it. When the answer is another control, that control is covering yours.

## Record until it happens

Some problems are over before you can look. Record them instead:

1. Name a property to watch if you have one in mind.
2. Choose when to stop: **Manual stop**, **Becomes disabled**, or **Binding error**.
3. Press **Start capture** and repeat the steps in the app.

The recording has the input, property and binding changes, navigation and requests that led up to it, with the source
line that caused the change where one is available.

**Export** shows the recording. Save one from a run that worked and one that did not, and **Compare** lists the values
that ended up different and the first point where the two went separate ways.

Order is not proof of cause. Entries that share an input or request number do belong together.

To stop in the debugger at that moment, attach it and set `PauseDebuggerOnBreakpoint`:

```csharp
builder.UseInspector(new InspectorOptions { PauseDebuggerOnBreakpoint = true });
```

## Add your app's own context

**App context** shows what your app knows about the selected control. Implement one method to add a section, such as the
current route or the signed-in role:

```csharp
using Avalonia.Controls;
using AvaloniaControls.Inspector;

internal sealed class RouteContext(Router router) : IInspectorContextProvider
{
    public InspectorContextSection? Describe(Control selected) => new("Navigation",
        new Dictionary<string, string?>
        {
            ["Route"] = router.Current,
            ["Can go back"] = router.CanGoBack.ToString(),
        });
}

builder.UseInspector(new InspectorOptions { ContextProviders = [new RouteContext(router)] });
```

Return `null` when you have nothing to say about that control.

**Recent activity** lists the latest input, navigation and requests in the window, without a recording.
