# Action Sheet

## Overview

A list of actions that slides up from the bottom of the screen and closes when people choose one. On a phone it takes the place of a
menu.

With a mouse, use a [Context Menu](/components/context-menu). For other content in a panel from the bottom, use a
[Sheet](/components/sheet).

## Examples

### Basic use

<Example
  example="action-sheet"
  poster="/snapshots/fig-action-sheet-light.png"
  posterDark="/snapshots/fig-action-sheet-dark.png"
  :height="600"
  caption="Press Show actions, then choose one."
  phoneOnly />

```xml
<kit:ActionSheet Title="Design review.pdf" IsOpen="{Binding IsActionsOpen}">
    <StackPanel>
        <kit:ActionSheetItem Icon="↗" Content="Share" Command="{Binding ShareCommand}" />
        <kit:ActionSheetItem Icon="✎" Content="Rename" Command="{Binding RenameCommand}" />
        <kit:ActionSheetItem Icon="✕" Content="Delete" IsDestructive="True"
                             Command="{Binding DeleteCommand}" />
    </StackPanel>
</kit:ActionSheet>
```

Set `IsOpen` to show it. The command of an item runs first, and then the sheet closes. Give actions that delete something
`IsDestructive="True"`.

## Usage notes

- **To keep the sheet open after an action**, set `StaysOpen="True"` on the item.
- **To handle all actions in one place**, handle `ActionInvoked`. It tells you which item was chosen.
- Dragging it down, pressing beside it and <kbd>Escape</kbd> close it, as they do for a [Sheet](/components/sheet). That page
  also covers its heights and closing events.
- To open it when people press and hold a row, handle that gesture on the row and set `IsOpen`.

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`ActionSheet`](/csharp/action-sheet) and [`ActionSheetItem`](/csharp/action-sheet-item) list everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ActionSheet.FinalFocusControl` | `Control?` | `null` | Focus target after closing. <span class="kit-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `ActionSheet.InitialFocusControl` | `Control?` | `null` | First focus target inside the open surface. <span class="kit-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `ActionSheet.RestoreFocus` | `bool` | `true` | Restores focus after closing. <span class="kit-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `ActionSheet.TrapFocus` | `bool` | `true` | Cycles keyboard focus within the open surface. <span class="kit-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `ActionSheetItem.Command` | `ICommand?` | `null` | Runs when the control is pressed. The control is disabled while the command cannot run. <span class="kit-from kit-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |
| `ActionSheetItem.CommandParameter` | `object?` | `null` | Passed to `Command`. <span class="kit-from kit-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |
| `ActionSheetItem.Content` | `object?` | `null` | The label of the action. <span class="kit-from kit-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `ActionSheetItem.Icon` | `object?` | `null` | Content shown before the label. |
| `ActionSheetItem.IsDestructive` | `bool` | `false` | Marks an action that deletes or cannot be undone. |
| `ActionSheetItem.StaysOpen` | `bool` | `false` | Keeps the sheet open after this action runs. |
| `Content` | `object?` | `null` | The body of the sheet, for a sheet that needs more than actions. <span class="kit-from kit-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `Detent` | [`SheetDetent`](/csharp/sheet-detent) | `Content` | How tall the sheet rests. <span class="kit-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `IsDismissable` | `bool` | `true` | Whether the scrim, a downward drag and Escape all close the sheet. Turn it off for a sheet the person must answer rather than leave, and give them a button that closes it. <span class="kit-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `IsOpen` | `bool` | `false` | Whether the sheet is open. Binds two-way. <span class="kit-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `ShowHandle` | `bool` | `true` | The grab handle at the top. It is the drag affordance, so hide it only with reason. <span class="kit-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `SurfaceMaxWidth` | `double` | `640` | The widest the panel gets. A wider window centers it; infinity fills the window. <span class="kit-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `Title` | `string?` | `null` | The heading above the actions. <span class="kit-from">(Inherited from [Sheet](/csharp/sheet))</span> |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Close(SheetCloseReason reason = Programmatic)` | `bool` | Closes the sheet, whatever IsDismissable says. <span class="kit-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `Open()` | `bool` | Opens the sheet. Returns false when opening is canceled. <span class="kit-from">(Inherited from [Sheet](/csharp/sheet))</span> |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `ActionInvoked` | [`ActionSheetInvokedEventArgs`](/csharp/action-sheet-invoked-event-args) | Raised after an action item is invoked. |
| `Closed` | `EventArgs` | Raised once the sheet has finished closing. <span class="kit-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `Opened` | `EventArgs` | Raised once the sheet is up. <span class="kit-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `Opening` | `CancelEventArgs` | Raised before opening. Set Cancel to keep the sheet closed. <span class="kit-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `Closing` | [`SheetClosingEventArgs`](/csharp/sheet-closing-event-args) | Raised before closing. Set Cancel to keep the sheet open. <span class="kit-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `ClosedDetailed` | [`SheetClosedEventArgs`](/csharp/sheet-closed-event-args) | Raised after closing with the dismissal reason. <span class="kit-from">(Inherited from [Sheet](/csharp/sheet))</span> |
| `ActionSheetItem.Click` | `RoutedEventArgs` | Raised when the control is pressed, by pointer or keyboard. <span class="kit-from kit-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `kit|ActionSheet`. A name with a colon is a state: add it to the type, as in `kit|ActionSheet:detent-content`. A name that starts with `Kit` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `KitBrushForegroundOnStatus` | Text and icons on solid success and danger fills. |
| `KitSheetTheme` | The theme the sheet and the action sheet share. Base your own on it. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `ActionSheet:detent-content`, `ActionSheet:detent-half`, `ActionSheet:detent-large` | `Detent` has this value. |
| `ActionSheet:dragging` | Someone is dragging it. |
| `ActionSheet:has-title` | `Title` is set. |
| `ActionSheet:open` | `IsOpen` is true. |
| `ActionSheetItem:destructive` | `IsDestructive` is true. |
| `ActionSheetItem:has-icon` | `Icon` is set. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `KitBrushDangerText` | Text of `ActionSheetItem:destructive`. |
| `KitBrushDisabledForeground` | Text of `ActionSheetItem:disabled`. |
| `KitBrushForeground` | Text of the title in `ActionSheet`; text of `ActionSheetItem`. |
| `KitBrushHover` | Background of `ActionSheetItem:focus-visible`. |
| `KitBrushOutlineStrong` | Background of the grip in `ActionSheet`. |
| `KitBrushPopupBackground` | Background of `ActionSheet`. |
| `KitBrushPopupBorder` | Border of `ActionSheet`. |
| `KitBrushPressed` | Background of `ActionSheetItem:pressed`. |
| `KitBrushScrim` | Background of the scrim in `ActionSheet`. |
| `KitFontSizeLg` | Text size of the title in `ActionSheet`; text size of `ActionSheetItem`. |
| `KitRadiusMd` | Corners of `ActionSheetItem`. |
| `KitRadiusPill` | Corners of the grip in `ActionSheet`. |
| `KitShadow4` | Shadow of the panel in `ActionSheet`. |
