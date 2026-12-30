# Sheet

## Overview

A panel that rises from the bottom over a dimmed page, for a short task on a phone: filters, a choice, a few settings. People
close it by dragging it down, tapping beside it, or pressing <kbd>Esc</kbd>.

In a wide window a [Dialog](/components/dialog) usually fits better. For a list of actions, use an
[Action Sheet](/components/action-sheet).

## Examples

### Basic use

```xml
<Panel>
    <local:PageContent />

    <mw:Sheet IsOpen="{Binding IsFilterOpen}" Title="Filters">
        <StackPanel Spacing="10">
            <mw:Dropdown Label="Region" ItemsSource="{Binding Regions}" />
            <mw:Slider Label="Minimum score" ShowValue="True" ValueSuffix="%" />
            <mw:Button Content="Apply" IsFullWidth="True" Command="{Binding ApplyCommand}" />
        </StackPanel>
    </mw:Sheet>
</Panel>
```

<Example
  example="sheet-basics"
  poster="/snapshots/fig-sheet-anatomy-light.png"
  posterDark="/snapshots/fig-sheet-anatomy-dark.png"
  :height="620"
  caption="Open it, then drag the handle down to close it. Watch the counter — a drag, a tap on the scrim and Escape all arrive the same way." />

`IsOpen` binds two-way, so it turns false in your view model however the sheet was closed. The content scrolls when it is
taller than the sheet.

Give the sheet a `Title`. It covers the button that opened it, so it has to say what it is about.

### Where to put it

A sheet fills its parent. Make it the last child of the `Panel` or `Grid` that holds the page. Do not put it inside a
`ScrollViewer`, or it scrolls away with the content.

### Height

<Example
  example="sheet-detents"
  poster="/snapshots/sheet-detents-light.png"
  posterDark="/snapshots/sheet-detents-dark.png"
  :height="620" />

| Value | Height |
| --- | --- |
| `Content` | As tall as its content, capped so the page stays visible above it. The default. |
| `Half` | Half the available height. |
| `Large` | 92% — not 100%, because a sheet that reaches the top edge stops reading as a sheet and starts reading as a page that failed to navigate. |

These are parts of the available height, so they suit a phone and a tablet alike.

### Dragging

People drag the strip at the top, with a finger or a mouse. The sheet closes when it is dragged down by more than 35% of its
height, or flicked down. Otherwise it returns. The content below the strip scrolls on its own.

### Ask before closing

`Closing` comes before the sheet closes and can be canceled. `ClosedDetailed` says how it was closed: from code, with
<kbd>Esc</kbd>, by a press beside it, or by a drag.

`IsDismissable="False"` turns off all of those ways at once, for a sheet that has to be answered. Then put a button in it that
sets `IsOpen` or calls `Close()`, or people cannot get out.

## Usage notes

- The sheet takes the focus when it opens, so the keyboard works inside it.
- A sheet has one resting height. It cannot be dragged between half and full.
- It does not keep clear of a phone's home indicator. Add a margin at the bottom of the content for such phones.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`Sheet`](/csharp/sheet) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Content` | `object?` | `null` | The body of the sheet. It scrolls when it is taller than the panel. <span class="millwork-from millwork-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `Detent` | [`SheetDetent`](/csharp/sheet-detent) | `Content` | Content, Half or Large — how tall it rests. |
| `FinalFocusControl` | `Control?` | `null` | Optional focus target when the surface closes. |
| `InitialFocusControl` | `Control?` | `null` | Optional first focus target inside the open surface. |
| `IsDismissable` | `bool` | `true` | Whether the scrim, a downward drag and Escape all close it. |
| `IsOpen` | `bool` | `false` | Whether the sheet is up. Binds two-way, so a drag that dismisses it writes false back. |
| `RestoreFocus` | `bool` | `true` | Returns focus to the trigger or FinalFocusControl when closed. |
| `ShowHandle` | `bool` | `true` | Whether the handle at the top is shown. People drag the sheet by it. |
| `SurfaceMaxWidth` | `double` | `640` | The widest the panel gets. A wider window centers it; infinity fills the window. |
| `Title` | `string?` | `null` | Caption above the content. |
| `TrapFocus` | `bool` | `true` | Cycles Tab and Shift+Tab within the open surface. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Close(SheetCloseReason reason = Programmatic)` | `bool` | Requests closing with a reason, whatever IsDismissable says. |
| `Open()` | `bool` | Requests opening and reports whether it committed. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Closed` | `EventArgs` | The sheet finished sliding away. |
| `Opened` | `EventArgs` | The sheet reached its open state. |
| `Opening` | `CancelEventArgs` | Raised before opening. Set Cancel to keep the sheet closed. |
| `Closing` | [`SheetClosingEventArgs`](/csharp/sheet-closing-event-args) | Raised before closing. Set Cancel to keep the sheet open. |
| `ClosedDetailed` | [`SheetClosedEventArgs`](/csharp/sheet-closed-event-args) | The sheet finished closing, including its reason. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Sheet`. A name with a colon is a state: add it to the type, as in `mw|Sheet:detent-content`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `MillworkBrushScrim` | The dimmer over the page. |
| `MillworkBrushPopupBackground` / `PopupBorder` | The panel. |
| `MillworkBrushOutlineStrong` | The grab handle. |
| `MillworkShadow4` | The panel's lift. |
| `MillworkSheetTheme` | The theme the sheet and the action sheet share. Base your own on it. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:detent-content`, `:detent-half`, `:detent-large` | `Detent` has this value. |
| `:dragging` | Someone is dragging it. |
| `:has-title` | `Title` is set. |
| `:open` | `IsOpen` is true. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushForeground` | Text of the title. |
| `MillworkBrushOutlineStrong` | Background of the grip. |
| `MillworkBrushPopupBackground` | Background. |
| `MillworkBrushPopupBorder` | Border. |
| `MillworkBrushScrim` | Background of the scrim. |
| `MillworkFontSizeLg` | Text size of the title. |
| `MillworkRadiusPill` | Corners of the grip. |
| `MillworkShadow4` | Shadow of the panel. |
