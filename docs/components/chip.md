# Chip

## Overview

A small pill for a filter, a choice or an entered value. It can be switched on and off, removed, or both. To choose exactly
one of a few options, use a [Segmented Control](/components/segmented-control). To mark something without interaction, use a
[Badge](/components/badge).

## Examples

### Basic use

<Example
  example="chip"
  poster="/snapshots/fig-chip-light.png"
  posterDark="/snapshots/fig-chip-dark.png"
  :height="600"
  caption="Filter chips toggle. Input chips do not, and carry a remove button." />

```xml
<!-- A filter: toggles, and binds like a checkbox. -->
<mw:Chip Content="Unread" IsChecked="{Binding ShowUnread}" />

<!-- An entered value: does not toggle, can be removed. -->
<mw:Chip Content="mara@example.com" IsSelectable="False" IsRemovable="True"
         RemoveCommand="{Binding RemoveRecipientCommand}" RemoveCommandParameter="{Binding}" />
```

A chip is a `ToggleButton`, so `IsChecked`, `Command` and `Click` work as they do there. Put several in a `WrapPanel`.

### Remove a chip

`IsRemovable` adds a remove button. Pressing it, or <kbd>Delete</kbd> or <kbd>Backspace</kbd> while the chip has focus, runs
`RemoveCommand` and raises `Removed`. The chip stays until you take its item out of your collection. Removing never
switches the chip on or off.

### Surface, size and icon

```xml
<mw:Chip Content="Recipient" Variant="Filled" Size="Small"
         IsSelectable="False" IsRemovable="True" RemoveIcon="−" />
```

`RemoveIcon` changes the character on the remove button, and `Size` the height. With touch the chip is always at least 44
pixels tall.

### Shape

```xml
<mw:Chip Content="Draft" Shape="Rounded" />
<mw:Chip Content="Draft" Shape="Square" />
```

`Pill` is the default. `Rounded` has the small corners of a field, and `Square` has none. For any other corner, set
`CornerRadius`.

### Stronger surfaces

```xml
<mw:Chip Content="Design" Variant="Tonal" />
<mw:Chip Content="Design" Variant="Solid" IsChecked="True" />
```

From weakest to strongest: `Outlined`, `Filled`, `Tonal`, `Solid`. The [Badge](/components/badge#color-and-emphasis) page
has a picture of them next to each other.

## Usage notes

- For a value that is only shown and removed, set `IsSelectable="False"`, or pressing it will switch it on.
- `Invoke()` and `RequestRemove()` do from code what a press does, and return false when the chip or its command is
  disabled.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`Chip`](/csharp/chip) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Command` | `ICommand?` | `null` | Runs when the control is pressed. The control is disabled while the command cannot run. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |
| `CommandParameter` | `object?` | `null` | Passed to `Command`. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |
| `Content` | `object?` | `null` | The text of the chip. <span class="millwork-from millwork-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `Icon` | `object?` | `null` | Content shown before the label. |
| `IconTemplate` | `IDataTemplate?` | `null` | Custom rendering for Icon. |
| `IsChecked` | `bool?` | `false` | Whether the chip is on. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [ToggleButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_ToggleButton))</span> |
| `IsClickable` | `bool` | `true` | Allows body activation; removal remains independently available. |
| `IsRemovable` | `bool` | `false` | Shows a remove button after the label. |
| `IsSelectable` | `bool` | `true` | Whether a press toggles IsChecked. |
| `RemoveCommand` | `ICommand?` | `null` | Run when the remove button is pressed. |
| `RemoveCommandParameter` | `object?` | `null` | Passed to RemoveCommand. |
| `RemoveIcon` | `object?` | `"×"` | What the remove button shows, × unless you change it. |
| `RemoveIconTemplate` | `IDataTemplate?` | `null` | Template used to render `RemoveIcon`. |
| `Shape` | [`ChipShape`](/csharp/chip-shape) | `Pill` | Pill, Rounded or Square corners. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Small, Medium, or Large. Touch mode preserves a 44px minimum hit target. |
| `Variant` | [`ChipVariant`](/csharp/chip-variant) | `Outlined` | Outlined, Filled, Tonal or Solid surface. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Invoke()` | `bool` | Activates the chip through its normal click/command path. |
| `RequestRemove()` | `bool` | Invokes the remove command and event without removing the control from its parent. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Removed` | `RoutedEventArgs` | The remove button was pressed. |
| `Checked` | `RoutedEventArgs` | Raised when it is switched on. <span class="millwork-from millwork-from--avalonia">(Inherited from [ToggleButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_ToggleButton))</span> |
| `Unchecked` | `RoutedEventArgs` | Raised when it is switched off. <span class="millwork-from millwork-from--avalonia">(Inherited from [ToggleButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_ToggleButton))</span> |
| `Click` | `RoutedEventArgs` | Raised when the control is pressed, by pointer or keyboard. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Chip`. A name with a colon is a state: add it to the type, as in `mw|Chip:clickable`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `:tonal`, `:solid` | Pseudo-classes set from `Variant`. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:clickable` | `IsClickable` is true. |
| `:filled`, `:solid`, `:tonal` | `Variant` has this value. |
| `:has-icon` | `Icon` is set. |
| `:large`, `:small` | `Size` has this value. |
| `:removable` | `IsRemovable` is true. |
| `:rounded`, `:square` | `Shape` has this value. |
| `:touch` | The last input was a finger. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDisabledForeground` | Text in `:disabled`. |
| `MillworkBrushDisabledOutline` | Border in `:disabled`. |
| `MillworkBrushFocusRing` | Border in `:focus-visible`. |
| `MillworkBrushForeground` | Text. |
| `MillworkBrushForegroundOnAccent` | Text in `:solid`, `:solid:checked`. |
| `MillworkBrushHover` | Background of the frame. |
| `MillworkBrushOutlineStrong` | Border. |
| `MillworkBrushPressed` | Background in `:clickable:pressed`. |
| `MillworkBrushPrimary` | Background in `:solid`; border in `:checked`. |
| `MillworkBrushPrimaryPressed` | Background in `:solid:checked`. |
| `MillworkBrushPrimarySubtle` | Background in `:tonal`, `:checked`. |
| `MillworkBrushPrimaryText` | Text in `:tonal`, `:checked`. |
| `MillworkBrushSurfaceVariant` | Background in `:filled`. |
| `MillworkBorderThin` | Border thickness. |
| `MillworkFontSizeMd` | Text size. |
| `MillworkFontSizeSm` | Text size in `:small`. |
| `MillworkRadiusNone` | Corners in `:square`. |
| `MillworkRadiusPill` | Corners. |
| `MillworkRadiusSm` | Corners in `:rounded`. |
| `MillworkTouchTargetMin` | Touch min height; minimum height of the remove button in `:touch`. |
