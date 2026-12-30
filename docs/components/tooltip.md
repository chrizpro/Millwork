# Tooltip

## Overview

A few words about a control, shown while the pointer rests on it: the name of an icon button, a shortcut, or why something
is not available. Text that people need in order to continue belongs on the page. For content they can interact with, use a
[Popover](/components/popover).

## Examples

### Basic use

```xml
<mw:Button Icon="⧉" Variant="Text">
    <ToolTip.Tip>
        <mw:Tooltip Content="Copy link" />
    </ToolTip.Tip>
</mw:Button>
```

<Figure src="/snapshots/fig-tooltip-light.png" dark="/snapshots/fig-tooltip-dark.png" alt="Tooltips holding a single label, a sentence, and a shortcut with its description" />

`Tooltip` is what the tooltip looks like. Avalonia's [`ToolTip`](https://docs.avaloniaui.net/api/avalonia/controls/tooltip)
decides when and where it appears, so it works on any control. `Content` can be more than text, such as a shortcut with a
description under it.

### Arrow, placement and delay

<Example example="tooltip-options" poster="/snapshots/fig-tooltip-options-light.png" posterDark="/snapshots/fig-tooltip-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<Button Content="Details" ToolTip.Placement="Top" ToolTip.ShowDelay="400">
  <ToolTip.Tip>
    <mw:Tooltip Content="Learn more about this setting." ShowArrow="True" />
  </ToolTip.Tip>
</Button>
```

The arrow of `ShowArrow` points down, so use it only with a tooltip above its control. Placement and delay are set on the
target, with `ToolTip.Placement` and `ToolTip.ShowDelay`.

### From code

`AttachTo(target, showDelay, placement)` does the same as the XAML above. `ShowFor(target)` and `HideFor(target)` open and
close it. Each control needs a tooltip of its own.

## Usage notes

- There is no hover on a touch screen. Never put something in a tooltip that people cannot find elsewhere.
- Your application theme draws its own frame around a tooltip. To see only this surface, remove the background, border and
  padding from `ToolTip` in your styles.
- Give an icon button an `AutomationProperties.Name` as well. A tooltip is not its name for a screen reader.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`Tooltip`](/csharp/tooltip) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AccessibleDescription` | `string?` | `null` | What assistive technology reads for the target. Unset, a tip that is plain text is read as it is. |
| `Content` | `object?` | `null` | The text, or any content. <span class="millwork-from millwork-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `LeaveDelay` | `int` | `150` | How long the tip stays after the pointer leaves, in milliseconds. |
| `RecentOpenDelay` | `int` | `800` | For how long after one tip closes the next one opens without waiting, in milliseconds. |
| `ShowArrow` | `bool` | `false` | Shows a downward-pointing arrow on the tooltip surface. |
| `ShowOnFocus` | `bool` | `true` | Whether the tip shows when its target gets keyboard focus. |
| `TouchEnterDelay` | `int` | `700` | How long a finger must rest on the target before the tip shows, in milliseconds. |
| `TouchLeaveDelay` | `int` | `1500` | How long the tip stays after the finger lifts, in milliseconds. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `AttachTo(Control target, int showDelay = 400, PlacementMode placement = Top)` | `void` | Installs this surface with the native hover service. Default delay: 400ms; placement: Top. |
| `Detach()` | `void` | Takes the tooltip off the control it was attached to. |
| `HideFor(Control target)` | `bool` | Closes this surface without affecting a replacement tooltip. |
| `ShowFor(Control target)` | `bool` | Requests opening for an attached target that owns this surface. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| — | — | No component-specific public events. Standard Avalonia input and lifecycle events remain available. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Tooltip`. A name with a colon is a state: add it to the type, as in `mw|Tooltip:arrow`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:arrow` | `ShowArrow` is true. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushForeground` | Background. |
| `MillworkBrushSurface` | Text. |
| `MillworkRadiusSm` | Corners. |
