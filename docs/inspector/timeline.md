# Follow what happened

The timeline at the bottom of the Inspector records what the app does while you use it, in order. Select an entry to see
the control as it was at that moment.

<Figure src="/snapshots/inspector-timeline-light.png" dark="/snapshots/inspector-timeline-dark.png"
        alt="The timeline after ticking a check box: the pointer press, the view model properties that changed, and the button becoming enabled, with a snapshot of the button above" />

In this picture somebody ticked **I accept the terms of sale**. You can read the whole chain: the pointer press, the
view model's `TermsAccepted`, then the button's `IsEnabled` going from `False` to `True`.

## What it records

| Kind | Entries |
|---|---|
| Properties | Changes to the selected control and to its view model |
| Animations | Transitions and animations on every control in the window, one entry per run |
| Input | Clicks, pointer presses, keys and focus, with the control they reached and whether they were handled |
| Network | Requests from clients that use the [Inspector's handler](./network) |
| Navigation | Moves within a `NavigationStack` or [your own router](#report-your-own-navigation) |
| Pinned | Values you [pinned](./controls#watch-a-value) |

Choose a kind or type in the filter box to narrow the list. It keeps the last 300 entries. **Pause recording** stops new
ones while you read, and **Clear** empties it.

View-model changes appear when the view model raises `PropertyChanged`. A value that changes without an entry here is a
value the view was never told about.

## Look back in time

Selecting an entry replaces the details above with a snapshot of the control that was selected then, its view model and
your pinned values. A snapshot holds simple values such as text, numbers and enums, and cannot be edited.
**Back to Live** returns to the present. The app keeps running in between.

## Report your own navigation

The Kit's `NavigationStack` reports completed moves, moves a guard refused, cancelled ones, and an attempt to go back
from the first page. If your router uses the Kit, report the same events with one call:

```csharp
NavigationDiagnostics.Report(
    source: "Main router", operation: "Navigate", outcome: "Completed",
    requested: "orders/41", destination: "OrderPage");
```

Without the Kit, write to a `DiagnosticListener` with this name. The Inspector is not needed at build time, and nothing
is written while no Inspector is attached:

```csharp
using System.Diagnostics;
using Avalonia.Controls;

private static readonly DiagnosticListener Navigation = new("AvaloniaControls.Navigation");

private static void Report(Control? origin, string outcome, string? requested, string? current, int? depth)
{
    if (Navigation.IsEnabled("Navigation"))
        Navigation.Write("Navigation", (origin, "Main router", "Navigate", outcome, requested, current, depth));
}
```

The value has to be exactly this tuple:
`(Control? origin, string source, string operation, string outcome, string? requested, string? current, int? depth)`.
