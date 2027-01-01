# Switch

## Overview

Turns a setting on or off, at once. If the change only takes effect after pressing *Save*, use a
[Checkbox](/components/checkbox).

## Examples

### Basic use

```xml
<mw:Switch IsChecked="{Binding Notifications}" />
```

<Example example="switch" poster="/snapshots/fig-switch-states-light.png" posterDark="/snapshots/fig-switch-states-dark.png" :height="360" />

### With a label

<Figure src="/snapshots/fig-switch-labeled-light.png" dark="/snapshots/fig-switch-labeled-dark.png" alt="Three labeled switches stacked, their tracks aligned on the right" />

```xml
<mw:Switch Content="Notifications" IsChecked="{Binding Notifications}" HorizontalAlignment="Stretch" />
<mw:Switch Content="Sync over mobile data" IsChecked="{Binding SyncOnCellular}" HorizontalAlignment="Stretch" />
```

`Content` puts the name of the setting on the left and the track on the right. Stretch several and their tracks line up.

### Words for on and off

```xml
<mw:Switch OnContent="Dark" OffContent="Light" IsChecked="{Binding IsDark}" />
```

`OnContent` and `OffContent` are shown to the right of the track, one at a time. Without them, nothing is shown there.

### Size

<Figure src="/snapshots/fig-switch-sizes-light.png" dark="/snapshots/fig-switch-sizes-dark.png" alt="Small, medium and large switches, all on" />

`Size` is `Small`, `Medium` or `Large`.

### Raised thumb

<Figure src="/snapshots/fig-switch-raised-light.png" dark="/snapshots/fig-switch-raised-dark.png" alt="A switch with a flat thumb next to a switch with a raised thumb that casts a soft shadow, on and off" />

```xml
<mw:Switch IsRaised="True" Content="Notifications" />
```

`IsRaised` gives the thumb a soft shadow. The default is flat.

## Usage notes

- It is an Avalonia `ToggleSwitch`, so `IsChecked` binds two-way and `Command` runs with each change.
- A switch without `Content` needs an `AutomationProperties.Name`.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`Switch`](/csharp/switch) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Command` | `ICommand?` | `null` | Runs when the control is pressed. The control is disabled while the command cannot run. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |
| `CommandParameter` | `object?` | `null` | Passed to `Command`. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |
| `Content` | `object?` | `null` | The name of the setting, shown to the left of the track. <span class="millwork-from millwork-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `IsChecked` | `bool?` | `false` | Whether the switch is on. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [ToggleButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_ToggleButton))</span> |
| `IsRaised` | `bool` | `false` | Draws a soft shadow under the thumb. |
| `IsReadOnly` | `bool` | `false` | Prevents user edits while allowing application bindings to update the displayed value. |
| `OffContent` | `object?` | `"Off"` | Shown beside the track while the switch is off, once you set it or `OnContent`. <span class="millwork-from millwork-from--avalonia">(Inherited from [ToggleSwitch](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ToggleSwitch))</span> |
| `OnContent` | `object?` | `"On"` | Shown beside the track while the switch is on, once you set it or `OffContent`. <span class="millwork-from millwork-from--avalonia">(Inherited from [ToggleSwitch](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ToggleSwitch))</span> |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Small, Medium or Large track. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| — | — | No component-specific public methods. Standard Avalonia methods remain available. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Checked` | `RoutedEventArgs` | Raised when it is switched on. <span class="millwork-from millwork-from--avalonia">(Inherited from [ToggleButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_ToggleButton))</span> |
| `Unchecked` | `RoutedEventArgs` | Raised when it is switched off. <span class="millwork-from millwork-from--avalonia">(Inherited from [ToggleButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_ToggleButton))</span> |
| `Click` | `RoutedEventArgs` | Raised when the control is pressed, by pointer or keyboard. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Switch`. A name with a colon is a state: add it to the type, as in `mw|Switch:large`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `:raised` | Pseudo-class set from `IsRaised`. |
| `:state-content` | `OnContent` or `OffContent` is set. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:large`, `:medium`, `:small` | `Size` has this value. |
| `:raised` | `IsRaised` is true. |
| `:state-content` | `OnContent` or `OffContent` is set. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDanger` | Border of the track. |
| `MillworkBrushFocusRing` | Border of the track in `:focus-visible`. |
| `MillworkBrushForeground` | Text. |
| `MillworkBrushOutlineStrong` | Background. |
| `MillworkBrushPrimary` | Background of the track in `:checked`. |
| `MillworkBrushSurfaceRaised` | Fill of the thumb. |
| `MillworkRadiusPill` | Corners. |
| `MillworkTouchTargetMin` | Touch min height. |
