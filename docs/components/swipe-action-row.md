# Swipe Action Row

## Overview

A row that people drag sideways to reveal actions behind it, such as Archive and Delete in a list of messages.

People cannot see that a row can be swiped, so offer the same actions somewhere else too, such as in a
[Context Menu](/components/context-menu).

## Examples

### Basic use

<Example example="swipe-action-row" poster="/snapshots/fig-swipe-action-row-light.png" posterDark="/snapshots/fig-swipe-action-row-dark.png" :height="560" phoneOnly />

```xml
<kit:SwipeActionRow RevealSide="Trailing" TrailingActions="Delete">Message preview</kit:SwipeActionRow>
```

### Actions on both sides

```xml
<kit:SwipeActionRow RevealSide="{Binding RevealSide}">
    <kit:SwipeActionRow.LeadingActions>
        <kit:Button Content="Read" Variant="Text" Command="{Binding MarkReadCommand}" />
    </kit:SwipeActionRow.LeadingActions>
    <kit:SwipeActionRow.TrailingActions>
        <kit:Button Content="Delete" Variant="Danger" Command="{Binding DeleteCommand}" />
    </kit:SwipeActionRow.TrailingActions>
    <views:MessagePreview />
</kit:SwipeActionRow>
```

`LeadingActions` appear when people drag to the right, and `TrailingActions` when they drag to the left. Put a harmless action,
such as Mark as read, on the leading side, and Delete on the trailing side, where people expect it.

`RevealSide` binds two-way, so your view model can open a side, or close the row again after an action.

## Usage notes

- **To protect a row**, for example one that cannot be deleted, set `CanRevealSide`.
- **From code**, use `RevealLeading()`, `RevealTrailing()` and `CloseActions()`.
- Opening one row does not close another. To allow one at a time, keep the open item in your view model and handle
  `RevealChanged`.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`SwipeActionRow`](/csharp/swipe-action-row) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CanRevealSide` | `Func<`[`SwipeRevealSide`](/csharp/swipe-reveal-side)`, bool>?` | `null` | Optional policy consulted before an action region is revealed or closed. |
| `Content` | `object?` | `null` | The row itself, which slides aside to show the actions. <span class="kit-from kit-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `LeadingActions` | `object?` | `null` | Content revealed at the leading edge of the row. |
| `RevealSide` | [`SwipeRevealSide`](/csharp/swipe-reveal-side) | `None` | Two-way state: None, Leading, or Trailing. |
| `TrailingActions` | `object?` | `null` | Content revealed at the trailing edge of the row. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `CloseActions()` | `bool` | Requests the closed state through the reveal policy. |
| `Reveal(SwipeRevealSide side)` | `bool` | Requests a reveal side while preserving the binding. Returns false for an unchanged or rejected request. |
| `RevealLeading()` | `bool` | Requests the leading action region through the reveal policy. |
| `RevealTrailing()` | `bool` | Requests the trailing action region through the reveal policy. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `RevealChanged` | `EventArgs` | Raised when RevealSide changes. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `kit|SwipeActionRow`. A name with a colon is a state: add it to the type, as in `kit|SwipeActionRow:leading`. A name that starts with `Kit` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:leading`, `:trailing` | `RevealSide` has this value. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `KitBrushDangerSubtle` | Background of the trailing. |
| `KitBrushSuccessSubtle` | Background of the leading. |
| `KitBrushSurfaceRaised` | Background. |
