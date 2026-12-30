# Alert

## Overview

A message on the page: information, success, a warning or an error. It stays beside what it is about until the situation
changes or someone closes it.

For a message that goes away by itself, use a [Toast](/components/toast-host). To make people answer first, use a
[Dialog](/components/dialog). For an error in one field, set the `ErrorText` of that field.

## Examples

### Basic use

```xml
<kit:Alert Severity="Warning" Title="Storage nearly full" IsClosable="True">
    Free space before uploading more files.
</kit:Alert>
```

<Example example="alert"
  poster="/snapshots/fig-alert-severities-light.png"
  posterDark="/snapshots/fig-alert-severities-dark.png"
  :height="560"
  caption="Change severity, edit the message, or close the live alert." />

`Severity` is `Info`, `Success`, `Warning`, `Error` or `Neutral`, and sets the color and the icon. `Title` is optional.

### An action, and another icon

<Example example="alert-options" poster="/snapshots/fig-alert-options-light.png" posterDark="/snapshots/fig-alert-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:Alert Title="Saved" ShowIcon="False" IsClosable="True" CloseButtonText="Dismiss notification">
  <kit:Alert.ActionContent>
    <kit:Button Content="Undo" Command="{Binding UndoCommand}" />
  </kit:Alert.ActionContent>
  Your changes were saved.
</kit:Alert>
```

`ActionContent` can be any control. `Icon` replaces the icon, and `ShowIcon="False"` removes it. `CloseButtonText` is what a screen
reader says for the close button.

### Opening and closing

```xml
<kit:Alert IsOpen="{Binding ShowBanner, Mode=TwoWay}" IsClosable="True">
    Your trial ends in three days.
</kit:Alert>
```

An alert is open unless you set `IsOpen` to false. Bind it two-way, or use `Open()` and `Close()`. With an `AutoHideDuration` it
closes by itself.

To keep it open, handle `Closing` and set `e.Cancel`. The `Reason` in the arguments says who or what is closing it.

### Stronger, quieter, or busy

<Figure src="/snapshots/fig-alert-appearance-light.png" dark="/snapshots/fig-alert-appearance-dark.png" alt="Alerts in the subtle, solid and outline appearances, a neutral alert, and an alert with a spinner" />

```xml
<kit:Alert Severity="Warning" Appearance="Solid" Title="Maintenance tonight" />
<kit:Alert Severity="Neutral" Title="Draft saved" />
<kit:Alert Severity="Info" IsLoading="True" Title="Importing 1,204 rows…" />
```

`Appearance` is `Subtle`, `Solid` or `Outline`. Keep `Solid` for a message that people must not miss. `IsLoading` shows a spinner in
place of the icon.

### As a snackbar

With `Presentation="Snackbar"`, the alert becomes a bar at the bottom of the page. See
[Toast and Snackbar](/components/toast-host#one-snackbar-you-bind).

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`Alert`](/csharp/alert) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ActionCommand` | `ICommand?` | `null` | Command run by the built-in action. |
| `ActionCommandParameter` | `object?` | `null` | Parameter passed to the command. |
| `ActionContent` | `object?` | `null` | Replaces the built-in action button with any control. |
| `ActionContentTemplate` | `IDataTemplate?` | `null` | Template for action content. |
| `ActionText` | `string?` | `null` | Caption of the built-in action button. Empty hides it. |
| `Appearance` | [`Appearance`](/csharp/appearance) | `Subtle` | Subtle tint, solid fill or outline. |
| `AutoHideDuration` | `TimeSpan` | `0` | Delay before the alert closes itself. Zero disables the timer. |
| `CloseButtonText` | `string` | `"Dismiss"` | Accessible label for the close button. |
| `CloseOnEscape` | `bool` | `true` | Allows Escape inside the alert to close it. |
| `Content` | `object?` | `null` | The message. <span class="kit-from kit-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `DismissOnAction` | `bool` | `true` | Whether using the action closes the alert. |
| `Icon` | `object?` | `null` | Custom icon replacing the severity glyph. |
| `IconTemplate` | `IDataTemplate?` | `null` | Template for custom icon content. |
| `IsClosable` | `bool` | `false` | Shows a close button. |
| `IsFullWidth` | `bool` | `false` | Stretches across the available width, up to the inherited MaxWidth. |
| `IsLoading` | `bool` | `false` | Shows a spinner in place of the icon. |
| `IsOpen` | `bool` | `true` | Whether the message is shown. Binds two-way. |
| `LastCloseReason` | [`AlertCloseReason`](/csharp/alert-close-reason) | `—` | The reason of the most recently committed close. Read-only. |
| `PauseOnFocus` | `bool` | `true` | Pauses auto-hide while keyboard focus is inside the alert. |
| `PauseOnPointerOver` | `bool` | `true` | Pauses auto-hide while the pointer is over the alert. |
| `PauseWhenWindowInactive` | `bool` | `true` | Pauses auto-hide while the window is in the background. |
| `Presentation` | [`AlertPresentation`](/csharp/alert-presentation) | `Inline` | `Inline` in the page, or `Snackbar`, a floating bar. See [Toast and snackbar](/components/toast-host#one-snackbar-you-bind). |
| `ResumeHideDuration` | `TimeSpan` | `0` | Delay after resuming. Zero uses the time remaining when paused. |
| `Severity` | [`AlertSeverity`](/csharp/alert-severity) | `Info` | Info, Success, Warning or Error semantic treatment. |
| `ShowIcon` | `bool` | `true` | Whether severity or custom icons are shown. |
| `Title` | `string?` | `null` | Optional heading above the message. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Close()` | `bool` | Closes the alert. False if already closed or canceled. |
| `Close(AlertCloseReason reason)` | `bool` | Closes the alert with an explicit reason. |
| `InvokeAction()` | `bool` | Runs the action when executable and applies DismissOnAction. |
| `Open()` | `bool` | Opens the alert, or restarts its timer if already open. False if canceled. |
| `PauseAutoHide()` | `void` | Pauses the timer until ResumeAutoHide is called. |
| `RestartAutoHide()` | `void` | Restarts the interval without reopening. |
| `ResumeAutoHide()` | `void` | Resumes timing once other pauses have ended. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Opening` | `CancelEventArgs` | Cancelable, before opening. |
| `Opened` | `EventArgs` | Raised after opening. |
| `Closing` | [`AlertClosingEventArgs`](/csharp/alert-closing-event-args) | Before closing, with the `Reason`. Set `Cancel` to keep the alert open. |
| `Closed` | `EventArgs` | Raised after closing. |
| `ActionInvoked` | `RoutedEventArgs` | Raised after the action is used. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `kit|Alert`. A name with a colon is a state: add it to the type, as in `kit|Alert:closable`. A name that starts with `Kit` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

Info uses the primary subtle surface. Success, warning and error map to `KitBrushSuccessSubtle`, `KitBrushWarningSubtle` and `KitBrushDangerSubtle`; override those semantic tokens to retheme alerts consistently. A snackbar uses `KitBrushForeground` for the bar and `KitBrushSurface` for its text.

| Token or style target | Purpose |
| --- | --- |
| `:neutral`, `:solid`, `:outline`, `:loading` | Pseudo-classes set from `Severity`, `Appearance` and `IsLoading`. |
| `KitBrushForeground` | The snackbar bar. |
| `KitBrushSurface` | The snackbar text. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:closable` | `IsClosable` is true. |
| `:closed` | `IsOpen` is false. |
| `:custom-action` | `ActionContent` is set. |
| `:custom-icon` | `Icon` is set. |
| `:error`, `:info`, `:neutral`, `:success`, `:warning` | `Severity` has this value. |
| `:full-width` | `IsFullWidth` is true. |
| `:has-action` | `ActionText` is set. |
| `:has-title` | `Title` is set. |
| `:loading` | `IsLoading` is true. |
| `:no-icon` | `ShowIcon` is false. |
| `:outline`, `:solid` | `Appearance` has this value. |
| `:snackbar` | `Presentation` has this value. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `KitBrushDanger` | Border in `:error`, `:solid:error`; background in `:solid:error`; text of the error icon in `:snackbar:error`. |
| `KitBrushDangerSubtle` | Background in `:error`. |
| `KitBrushDangerText` | Text in `:error`. |
| `KitBrushForeground` | Text in `:neutral`, `:solid:warning`; background in `:solid:neutral`, `:snackbar`, `:snackbar:success` and 2 more states; border in `:solid:neutral`. |
| `KitBrushForegroundMuted` | Text of the info icon in `:neutral`. |
| `KitBrushForegroundOnAccent` | Text in `:solid`. |
| `KitBrushForegroundOnStatus` | Text in `:solid:success`, `:solid:error`. |
| `KitBrushOutline` | Border in `:neutral`. |
| `KitBrushPrimary` | Border; background in `:solid`. |
| `KitBrushPrimarySubtle` | Background. |
| `KitBrushPrimaryText` | Text. |
| `KitBrushSuccess` | Border in `:success`, `:solid:success`; background in `:solid:success`; text of the success icon in `:snackbar:success`. |
| `KitBrushSuccessSubtle` | Background in `:success`. |
| `KitBrushSuccessText` | Text in `:success`. |
| `KitBrushSurface` | Text in `:solid:neutral`, `:snackbar`, `:snackbar:success` and 2 more states; text of the info icon in `:solid:neutral`. |
| `KitBrushSurfaceVariant` | Background in `:neutral`. |
| `KitBrushWarning` | Border in `:warning`, `:solid:warning`; background in `:solid:warning`; text of the warning icon in `:snackbar:warning`. |
| `KitBrushWarningSubtle` | Background in `:warning`. |
| `KitBrushWarningText` | Text in `:warning`. |
| `KitBorderThin` | Border thickness. |
| `KitFontSizeMd` | Text size. |
| `KitRadiusMd` | Corners. |
| `KitRadiusSm` | Corners of the frame. |
