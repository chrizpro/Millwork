# Popover

## Overview

A popover is a small surface that opens beside a control and closes when someone presses outside it. Use it for a
few related options, or an explanation too long for a [Tooltip](/components/tooltip). `Popover` is Avalonia's
`Flyout` with Millwork's surface and two extra events, so it attaches to a button the same way, stays on screen
the same way, and closes on Escape or a press outside.

## Examples

<Example example="composition-examples" poster="/snapshots/fig-popover-light.png" posterDark="/snapshots/fig-popover-dark.png" :height="760" caption="The live example holds the popover together with the other small composition controls." />

Set it as a button's `Flyout`. Pressing the button opens it.

```xml
<mw:Button Content="Share" Variant="Outlined">
    <mw:Button.Flyout>
        <mw:Popover Placement="BottomEdgeAlignedLeft">
            <StackPanel Spacing="12" Width="260">
                <mw:TextField Label="Invite by email" Watermark="name@example.com" Text="{Binding Invitee}" />
                <mw:Switch Content="Can edit" IsChecked="{Binding CanEdit}" />
                <mw:Button Content="Send invite" Command="{Binding InviteCommand}" />
            </StackPanel>
        </mw:Popover>
    </mw:Button.Flyout>
</mw:Button>
```

The content inherits the button's `DataContext`, so bindings work as they do on the page.

### Opening it from code

`OpenFor` opens the popover beside any control, including one with no `Flyout` property.

```csharp
var help = new Popover { Content = new TextBlock { Text = "The share of records with no missing fields." } };
help.OpenFor(scoreLabel);
```

Call `Hide()` to close it, for example after a button inside it has done its work.

### Placement

`Placement` comes from Avalonia and defaults to `Bottom`, centered under the target. `BottomEdgeAlignedLeft` lines
up with the target's left edge, which suits a toolbar. When there is no room on that side the popover moves to
where it fits.

### Keeping it open

`CloseRequested` fires before the popover closes, for any reason. Cancel it when closing would lose something.

```csharp
popover.CloseRequested += (_, e) => e.Cancel = viewModel.IsSending;
```

### Changing the surface

The surface is a `PopoverPresenter`. Style it to change every popover in the scope of the style.

```xml
<Style Selector="mw|PopoverPresenter">
    <Setter Property="Padding" Value="20" />
    <Setter Property="CornerRadius" Value="16" />
</Style>
```

For one popover, give it classes with `FlyoutPresenterClasses` and select on those.

## Usage notes

| You need | Use |
| --- | --- |
| A few words about a control, on hover or focus | [Tooltip](/components/tooltip) |
| A list of commands | [Context Menu and Menu Flyout](/components/context-menu) |
| A few controls beside what they affect | Popover |
| An answer before anything else can happen | [Dialog](/components/dialog) |
| Options on a phone | [Sheet](/components/sheet), which is easier to reach with a thumb |

One press outside closes a popover, so do not put a long form in it. Use a dialog when a stray press could lose work.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`Popover`](/csharp/popover) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| — | — | — | No additional members. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `OpenFor(Control target)` | `void` | Opens the popover beside a control. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `CloseRequested` | `CancelEventArgs` | Raised before the popover closes. Set `Cancel` to keep it open. |
| `OpenedForTarget` | `EventArgs` | Raised after the popover opens. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|PopoverPresenter`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `PopoverPresenter` | The surface around the content. Set its `Padding`, `CornerRadius`, `Background` or `Width`. |
| Millwork surface, foreground, primary and outline resources | Shared colors used by the composed/native controls. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushForeground` | Text. |
| `MillworkBrushPopupBackground` | Background. |
| `MillworkBrushPopupBorder` | Border. |
| `MillworkBorderThin` | Border thickness. |
| `MillworkFontSizeMd` | Text size. |
| `MillworkRadiusLg` | Corners. |
| `MillworkShadow3` | Shadow of the frame. |
