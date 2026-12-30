# Dialog

## Overview

A window inside your window, which people must answer or close before they go on. Use it for a short form or a question.

`AlertDialog` is the same control, styled for a question that must be answered, such as whether to delete something. For a message that needs no answer, use a
[Toast](/components/toast-host) or an [Alert](/components/alert). On a phone, a [Sheet](/components/sheet) is often easier to
reach.

## Examples

### Basic use

```xml
<mw:Dialog x:Name="EditorDialog"
           Title="Edit profile"
           IsOpen="{Binding IsEditorOpen, Mode=TwoWay}"
           Closing="OnEditorClosing">
    <views:ProfileEditor />

    <mw:Dialog.Footer>
        <StackPanel Orientation="Horizontal" Spacing="8">
            <mw:Button Content="Cancel" Command="{Binding CancelCommand}" />
            <mw:Button Content="Save" Command="{Binding SaveCommand}" />
        </StackPanel>
    </mw:Dialog.Footer>
</mw:Dialog>
```

<Figure src="/snapshots/fig-dialog-light.png" dark="/snapshots/fig-dialog-dark.png" alt="A rename dialog and a destructive AlertDialog, each over a page behind a scrim" />

Put the dialog last in the outermost `Panel` of your window, so that it covers everything. The content is the body.
`Footer` holds the buttons, and `Header` can take the place of the `Title`.

Bind `IsOpen` two-way, or call `Open()` and `Close()`. Both return false when an event handler refused:

```csharp
if (!EditorDialog.Open())
{
    // An Opening handler or override canceled the transition.
}

EditorDialog.Close();
```

### Keeping it open

```csharp
private void OnEditorClosing(object? sender, DialogClosingEventArgs e)
{
    if (ViewModel.HasUnsavedChanges && e.Reason != DialogCloseReason.Programmatic)
        e.Cancel = true;
}
```

People can close a dialog with the close button, with <kbd>Escape</kbd>, or by pressing beside it. `Closing` is raised first, and
`Reason` says which it was. `Closed` has the reason too.

To turn off all three, set `IsDismissible="False"`. To turn off one, use `ShowCloseButton`, `CloseOnEscape` or `CloseOnScrim`.
Your own code can always close it.

### Size and position

<Example example="dialog" poster="/snapshots/fig-dialog-layouts-light.png" posterDark="/snapshots/fig-dialog-layouts-dark.png" :height="720" />

```xml
<mw:Dialog Title="Edit profile" IsOpen="{Binding IsEditorOpen}"
           IsFullWidth="True" SurfaceMaxWidth="720" SurfaceMaxHeight="560"
           CloseOnScrim="False">
    <views:ProfileEditor />
</mw:Dialog>
```

The body scrolls when it is taller than `SurfaceMaxHeight`, and the title and buttons stay in view. `IsFullWidth` makes the dialog as wide
as `SurfaceMaxWidth` allows, and `IsFullScreen` fills the window.

For common widths, set `Size`:

```xml
<mw:Dialog IsOpen="{Binding ShowTerms}" Size="Large" Placement="Top" Title="Terms">...</mw:Dialog>
```

| `Size` | Meaning |
| --- | --- |
| `Small` | 360 pixels. A short question. |
| `Medium` | 480 pixels. The default. |
| `Large` | 680 pixels. A form. |
| `ExtraLarge` | 880 pixels. A table or a preview. |
| `Full` | The whole screen, with square corners. |

`Placement` is `Center`, `Top` or `Bottom`.

## Usage notes

- **To use the same rules in several dialogs**, derive from `Dialog` and override `OnClosing` or one of the other `On…` methods. Call the base
  method, so that the event is still raised:

```csharp
public class GuardedDialog : Dialog
{
    protected override void OnClosing(DialogClosingEventArgs e)
    {
        if (DataContext is EditorViewModel { HasUnsavedChanges: true })
            e.Cancel = true;

        base.OnClosing(e);
    }
}
```

- **To create a dialog in code**, see the [Dialog class](/csharp/dialog).

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`Dialog`](/csharp/dialog) and [`AlertDialog`](/csharp/alert-dialog) list everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AlertDialog.FinalFocusControl` | `Control?` | `null` | Focus target after closing. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `AlertDialog.InitialFocusControl` | `Control?` | `null` | First focus target inside the open surface. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `AlertDialog.RestoreFocus` | `bool` | `true` | Restores focus after closing. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `AlertDialog.TrapFocus` | `bool` | `true` | Cycles keyboard focus within the open surface. <span class="millwork-from">(Inherited from [Dialog](/csharp/dialog))</span> |
| `CloseCommand` | `ICommand` | `—` | Closes the dialog. Bind a close button of your own to it. |
| `CloseOnEscape` | `bool` | `true` | Whether Escape closes the dialog. `IsDismissible` has to be true as well. |
| `CloseOnScrim` | `bool` | `true` | Whether pressing beside the dialog closes it. `IsDismissible` has to be true as well. |
| `Content` | `object?` | `null` | The body of the dialog. <span class="millwork-from millwork-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `EffectiveSurfaceMaxWidth` | `double` | `480` | The widest the surface can be, from `SurfaceMaxWidth` when it is set and from `Size` when it is not. Read-only. |
| `FinalFocusControl` | `Control?` | `null` | Optional focus target when the surface closes. |
| `Footer` | `object?` | `null` | Content rendered below the dialog body. |
| `FooterTemplate` | `IDataTemplate?` | `null` | The template used to render `Footer`. |
| `Header` | `object?` | `null` | Content rendered in the header beside the optional title. |
| `HeaderTemplate` | `IDataTemplate?` | `null` | The template used to render `Header`. |
| `InitialFocusControl` | `Control?` | `null` | Optional first focus target inside the open surface. |
| `IsDismissible` | `bool` | `true` | Whether the close button, Escape and the scrim may close the dialog. |
| `IsFullScreen` | `bool` | `false` | Fills the host, ignoring surface size limits and outside margins. |
| `IsFullWidth` | `bool` | `false` | Stretches the surface to the available width, capped by SurfaceMaxWidth. |
| `IsOpen` | `bool` | `false` | Whether the dialog is visible. Binds two-way. |
| `Padding` | `Thickness` | `24` (theme) | Space between the surface edge and its content. <span class="millwork-from millwork-from--avalonia">(Inherited from [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl))</span> |
| `Placement` | [`DialogPlacement`](/csharp/dialog-placement) | `Center` | Where the surface sits in the window. |
| `RestoreFocus` | `bool` | `true` | Returns focus to the trigger or FinalFocusControl when closed. |
| `ScrimBrush` | `IBrush?` | `null` | Overlay background brush. |
| `ShowCloseButton` | `bool` | `true` | Whether the close button is shown. `IsDismissible` has to be true as well. |
| `Size` | [`DialogSize`](/csharp/dialog-size) | `Medium` | The width of the surface. |
| `SurfaceMaxHeight` | `double` | `∞` | Maximum surface height. The body scrolls while the header and footer remain visible. |
| `SurfaceMaxWidth` | `double` | `480` | Maximum surface width in device-independent pixels, default 480. Positive infinity removes the cap. |
| `Title` | `string?` | `null` | Optional text heading. |
| `TrapFocus` | `bool` | `true` | Cycles Tab and Shift+Tab within the open surface. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Close(DialogCloseReason reason = Programmatic)` | `bool` | Requests closing with an optional reason. Returns false when closed, disallowed by policy, or canceled. |
| `Open()` | `bool` | Requests opening. Returns false when Opening cancels it. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Opening` | [`DialogOpeningEventArgs`](/csharp/dialog-opening-event-args) | Raised before the dialog opens. Set Cancel to keep it closed. |
| `Opened` | `EventArgs` | Raised after the dialog opens. |
| `Closing` | [`DialogClosingEventArgs`](/csharp/dialog-closing-event-args) | Raised before the dialog closes. Set Cancel to keep it open. |
| `Closed` | [`DialogClosedEventArgs`](/csharp/dialog-closed-event-args) | Raised after the dialog closes. |
| `Dismissed` | `RoutedEventArgs` | Raised after people close the dialog with the close button, Escape or a press beside it. `Closed` also covers your own code. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Dialog`. A name with a colon is a state: add it to the type, as in `mw|Dialog:bottom`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

Override `CanClose(reason)` for a reusable dismissal policy, alongside the lifecycle hooks above.

Custom control templates may provide `PART_Scrim` and `PART_CloseButton`. The default theme also uses
`PART_Surface` and `PART_BodyScroll` for sizing and scrolling. Use the public
`CloseCommand` when a close affordance lives outside those conventional parts. The control exposes
`:open`, `:has-title`, `:has-header`, `:has-footer`, `:dismissible`, `:full-width`, and `:full-screen` pseudo-classes for selectors.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `Dialog:bottom`, `Dialog:top` | `Placement` has this value. |
| `Dialog:dismissible` | `IsDismissible` and `ShowCloseButton` are both true. |
| `Dialog:full-screen` | `IsFullScreen` is true, or `Size` is `Full`. |
| `Dialog:full-width` | `IsFullWidth` is true. |
| `Dialog:has-footer` | `Footer` is set. |
| `Dialog:has-header` | `Header` is set. |
| `Dialog:has-title` | `Title` is set. |
| `Dialog:open` | `IsOpen` is true. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushScrim` | Scrim brush of `Dialog`; scrim brush of `AlertDialog`. |
| `MillworkBrushSurface` | Background of `Dialog`; background of `AlertDialog`. |
| `MillworkFontSizeLg` | Text size of the title in `Dialog`; text size of the title in `AlertDialog`. |
| `MillworkRadiusLg` | Corners of `Dialog`; corners of `AlertDialog`. |
