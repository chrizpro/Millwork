# Pull to Refresh

## Overview

Put it around a list, and people can pull the list down to load it again.

There is no pull with a keyboard, and people with a mouse do not expect one, so offer a refresh button on a desktop.

## Examples

### Basic use

<Example example="pull-to-refresh" poster="/snapshots/fig-pull-to-refresh-light.png" posterDark="/snapshots/fig-pull-to-refresh-dark.png" :height="560" phoneOnly />

```xml
<mw:PullToRefresh RefreshCommand="{Binding RefreshCommand}">…</mw:PullToRefresh>
```

`RefreshCommand` runs when people have pulled further than `Threshold`. While the list is
scrolled down, a drag scrolls it as usual. The pull works at its top.

### Finishing

```csharp
[RelayCommand]
private async Task RefreshAsync()
{
    await _inbox.SyncAsync();
    IsRefreshing = false;   // bound two-way to PullToRefresh.IsRefreshing
}
```

`IsRefreshing` turns on by itself when the pull starts the command. Set it to false when the work is done, also after an error.
Until then the indicator stays above the content and another pull does nothing.

## Usage notes

- **To refresh from code**, for example from a button, call `RequestRefresh()`. It shows the same indicator.
- `PullProgress` goes from 0 to 1 during the pull, for an indicator of your own.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`PullToRefresh`](/csharp/pull-to-refresh) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Content` | `object?` | `null` | What is pulled down to refresh. <span class="millwork-from millwork-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `IsRefreshing` | `bool` | `false` | Two-way flag indicating that refresh work is running. |
| `PullProgress` | `double` | `0` | Read-only pull distance as a fraction of Threshold, clamped to 0–1. |
| `RefreshCommand` | `ICommand?` | `null` | Runs when people have pulled far enough, or when `RequestRefresh()` is called. |
| `RefreshCommandParameter` | `object?` | `null` | Value passed to RefreshCommand. |
| `Threshold` | `double` | `72` | Downward distance in device-independent pixels required to request refresh. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `CompleteRefresh()` | `bool` | Ends an active refresh and raises RefreshCompleted. Returns false when no refresh is running. |
| `RequestRefresh()` | `bool` | Starts refresh, raises RefreshRequested, and executes the command when allowed. Returns false while already refreshing or when the command cannot execute. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `RefreshRequested` | `EventArgs` | Raised when RequestRefresh starts refresh work. |
| `RefreshCompleted` | `EventArgs` | Raised when IsRefreshing changes from true to false. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|PullToRefresh`. A name with a colon is a state: add it to the type, as in `mw|PullToRefresh:pulling`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:pulling` | The content is pulled down. |
| `:refreshing` | `IsRefreshing` is true. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushForegroundMuted` | Text of the prompt. |
