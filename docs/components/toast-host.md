# Toast and Snackbar

## Overview

A toast, also called a snackbar, is a short message that floats over the page to say that something just happened, such as
"Changes saved". It goes away by itself.

There are two ways to show one:

- `ToastHost` takes messages from anywhere in the app, and shows a few at a time.
- An `Alert` with `Presentation="Snackbar"` is one message that you show and hide with a binding.

For something that stays true until people act, such as "This form has errors", use an inline [Alert](/components/alert). A toast is
easily missed, so do not use one for anything important.

## Examples

### Messages from anywhere

<Example
  example="toast-host"
  poster="/snapshots/fig-toast-host-light.png"
  posterDark="/snapshots/fig-toast-host-dark.png"
  :height="600"
  caption="Press the buttons quickly: three show at once and the rest take a place as one leaves."
  phoneOnly />

Put one host over your page:

```xml
<Panel>
    <views:InboxView />
    <mw:ToastHost x:Name="Toasts" />
</Panel>
```

Then call `Show()`:

```csharp
Toasts.Show("Changes saved.", AlertSeverity.Success);

Toasts.Show("Conversation deleted.", AlertSeverity.Error,
    actionText: "Undo", action: () => Restore(conversation));
```

A toast stays for `Duration`, four seconds. The last argument of `Show()` is what the button does, and pressing it closes the toast.
`MaxVisible` toasts show at a time, three by default, and the others wait.

`Show()` returns the toast. Pass it to `Dismiss()` to remove it early, or to `Update()` to change its text. For a message that stays until people close it, use a duration of
`TimeSpan.Zero`.

### One snackbar you bind

<Example
  example="alert-snackbar"
  poster="/snapshots/fig-snackbar-light.png"
  posterDark="/snapshots/fig-snackbar-dark.png"
  :height="640"
  caption="Try automatic closing and the pause options. Best on a phone."
  phoneOnly />

```xml
<mw:Alert x:Name="Archived" Presentation="Snackbar" IsOpen="False"
          AutoHideDuration="0:0:5"
          ActionText="Undo"
          ActionCommand="{Binding UndoCommand}"
          ActionCommandParameter="{Binding ArchivedItem}">
    Message archived
</mw:Alert>
```

Bind `IsOpen`, or call `Open()`:

```csharp
Archived.Open();
```

`AutoHideDuration` is how long it stays. Without it, the snackbar stays until it is closed. `ActionText` and `ActionCommand` add a
button. Using it also closes the snackbar, unless you set `DismissOnAction="False"`. For a control of your own in its place, use `ActionContent`.

The time stops while the pointer is over the snackbar, while focus is inside it, and while the window is in the background.
`PauseOnPointerOver`, `PauseOnFocus` and `PauseWhenWindowInactive` turn that off. `RestartAutoHide()` starts it again.

To know why it closed, read `Reason` in the arguments of `Closing`: `Programmatic`, `Timeout`, `Action`, `EscapeKey` or
`CloseButton`.

## Usage notes

- **To leave out some messages**, such as the same one twice, set `CanShowToast`.
- **To know that a toast has gone**, handle `ToastDismissed`. It also says why.
- `IsFullWidth` makes a snackbar as wide as the page, up to its `MaxWidth` of 560.

### Not in this version

Toasts do not slide in or out, and cannot be swiped away. On a phone with a bar at the bottom of the screen, give the host a
bottom margin.

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`ToastHost`](/csharp/toast-host) and [`Alert`](/csharp/alert) list everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Alert.ActionCommand` | `ICommand?` | `null` | Command run by the action. |
| `Alert.ActionText` | `string?` | `null` | Caption of the built-in action button. |
| `Alert.AutoHideDuration` | `TimeSpan` | `0` | How long it stays. Zero leaves it open until closed. |
| `Alert.CloseOnEscape` | `bool` | `true` | Lets Escape close it. |
| `Alert.DismissOnAction` | `bool` | `true` | Whether using the action closes the snackbar. |
| `Alert.IsFullWidth` | `bool` | `false` | Stretches across the available width, up to `MaxWidth`. |
| `Alert.IsOpen` | `bool` | `true` | Whether the snackbar is shown. Binds two-way. |
| `Alert.PauseOnPointerOver`, `PauseOnFocus`, `PauseWhenWindowInactive` | `bool` | `true` | Pause the timer while the pointer is over it, focus is in it, or the window is in the background. |
| `Alert.Presentation` | [`AlertPresentation`](/csharp/alert-presentation) | `Inline` | Set to `Snackbar` for a floating bar. |
| `CanShowToast` | `Func<`[`ToastItem`](/csharp/toast-item)`, bool>?` | `null` | Decides whether a toast is shown. Use it to leave out a message that is already on the screen. |
| `Duration` | `TimeSpan` | `4 s` | How long a toast stays when Show is not given a duration. |
| `ItemsSource` | `IEnumerable?` | `null` | The collection to show. Use it instead of writing the items in XAML. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `MaxVisible` | `int` | `3` | How many toasts show at once. The rest queue. |
| `PauseOnPointerOver` | `bool` | `true` | Keeps hovered messages available; leaving resumes their remaining lifetime. |
| `PendingCount` | `int` | `—` | How many toasts are waiting for room. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Alert.Close()` | `bool` | Closes it. False if it was already closed or the close was canceled. |
| `Alert.InvokeAction()` | `bool` | Runs the action when it can run and applies `DismissOnAction`. |
| `Alert.Open()` | `bool` | Opens the snackbar, or restarts its timer if it is already open. |
| `Clear()` | `void` | Removes every toast. |
| `Dismiss(ToastItem toast, ToastDismissReason reason = Programmatic)` | `bool` | Removes a visible or queued toast and reports whether it was found. |
| `Pause(ToastItem toast)` | `bool` | Pauses a visible timed toast with its remaining lifetime. |
| `Resume(ToastItem toast)` | `bool` | Resumes a paused toast. |
| `Show(object message, AlertSeverity severity = Info, TimeSpan? duration = null, string? actionText = null, Action? action = null)` | [`ToastItem`](/csharp/toast-item) | Shows a message, or queues it. |
| `Update(ToastItem toast, object message, AlertSeverity? severity = null)` | `bool` | Updates a visible or queued message without restarting its timer. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `ToastQueued` | [`ToastEventArgs`](/csharp/toast-event-args) | A toast is waiting for room. |
| `ToastPresented` | [`ToastEventArgs`](/csharp/toast-event-args) | A toast became visible. |
| `ToastDismissed` | [`ToastDismissedEventArgs`](/csharp/toast-dismissed-event-args) | A toast left the host, including its reason. |
| `Alert.Opening`, `Alert.Closing` | `CancelEventArgs` | Cancelable, before the snackbar opens or closes. |
| `Alert.Opened`, `Alert.Closed` | `EventArgs` | After it opened or closed. |
| `Alert.ActionInvoked` | `RoutedEventArgs` | After the action was used. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|ToastHost`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

Use the properties above for presentation options and [theme tokens](/guide/theming) for application-wide appearance.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `ToastItem:error`, `ToastItem:info`, `ToastItem:success`, `ToastItem:warning` | `Severity` has this value. |
| `ToastItem:has-action` | The toast has an action. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDanger` | Background of the stripe in `ToastItem:error`. |
| `MillworkBrushForeground` | Background of `ToastItem`. |
| `MillworkBrushPrimary` | Background of the stripe in `ToastItem`. |
| `MillworkBrushSuccess` | Background of the stripe in `ToastItem:success`. |
| `MillworkBrushSurface` | Text of `ToastItem`. |
| `MillworkBrushWarning` | Background of the stripe in `ToastItem:warning`. |
| `MillworkRadiusMd` | Corners of `ToastItem`. |
| `MillworkShadow3` | Shadow of the frame in `ToastItem`. |
