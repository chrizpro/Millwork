# Checkbox

## Overview

Turns one option on or off. A third, mixed state is for an option that stands for several others. Use a
[Switch](/components/switch) for a setting that takes effect at once, and [Radio Buttons](/components/radio-button) to pick one
of several.

## Examples

### Basic use

```xml
<mw:CheckBox Content="Receive product updates"
             IsChecked="{Binding ReceivesUpdates}" />
```

### A group

<Figure src="/snapshots/fig-checkbox-group-light.png" dark="/snapshots/fig-checkbox-group-dark.png" alt="A caption above four checkboxes, two of them checked" />

```xml
<StackPanel Spacing="10">
    <TextBlock Text="Notify me about" />
    <mw:CheckBox Content="Mentions" IsChecked="{Binding NotifyMentions}" />
    <mw:CheckBox Content="Replies to my comments" IsChecked="{Binding NotifyReplies}" />
    <mw:CheckBox Content="New followers" IsChecked="{Binding NotifyFollowers}" />
</StackPanel>
```

The boxes are independent. Each binds to a property of its own.

### Mixed

<Example
  example="checkbox-states"
  poster="/snapshots/fig-checkbox-states-light.png"
  posterDark="/snapshots/fig-checkbox-states-dark.png"
  :height="480"
  caption="Enable three-state, then clear IsChecked to display the mixed mark." />

```xml
<!-- A parent checkbox derived from several child selections -->
<mw:CheckBox Content="Select all notifications"
             IsThreeState="True"
             IsChecked="{Binding NotificationSelection}" />
```

With `IsThreeState` on, `IsChecked` can be `null`, which draws the mixed mark. Use it when only some of the options below are
checked. It does not mean *not answered yet*.

### Size

<Example
  example="checkbox-sizing"
  poster="/snapshots/fig-checkbox-sizing-light.png"
  posterDark="/snapshots/fig-checkbox-sizing-dark.png"
  :height="420" />

With touch, every size is at least 44 pixels tall.

### Emphasis

<Figure src="/snapshots/fig-checkbox-appearance-light.png" dark="/snapshots/fig-checkbox-appearance-dark.png" alt="Checkboxes and radio buttons in the solid, subtle and outline appearances, checked and unchecked" />

```xml
<mw:CheckBox Content="Subscribe" Appearance="Subtle" IsChecked="True" />
<mw:CheckBox Content="Subscribe" Appearance="Outline" IsChecked="True" />
```

`Appearance` is how a checked box is drawn: `Solid`, a `Subtle` tint that is quieter in a long list, or an `Outline`.

## Usage notes

- Write the label so that *checked* means yes: *Receive updates*, not *Do not send updates*.
- To require a checked box, such as for accepting terms, use the `required` [rule](/validation/).

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`CheckBox`](/csharp/check-box) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Appearance` | [`Appearance`](/csharp/appearance) | `Solid` | How the checked state is drawn: a solid fill, a subtle tint, or an outline. |
| `Command` | `ICommand?` | `null` | Runs when the control is pressed. The control is disabled while the command cannot run. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |
| `CommandParameter` | `object?` | `null` | Passed to `Command`. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |
| `Content` | `object?` | `null` | The label, or any content, beside the box. <span class="millwork-from millwork-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `IsChecked` | `bool?` | `false` | Whether it is checked. Null is the mixed state. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [ToggleButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_ToggleButton))</span> |
| `IsReadOnly` | `bool` | `false` | Prevents user edits while allowing application bindings to update the displayed value. |
| `IsThreeState` | `bool` | `false` | Adds the mixed state, where `IsChecked` is null, to the cycle. <span class="millwork-from millwork-from--avalonia">(Inherited from [ToggleButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_ToggleButton))</span> |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Small, Medium or Large. Changes the indicator, label and row height together. |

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

Style the control through its type, `mw|CheckBox`. A name with a colon is a state: add it to the type, as in `mw|CheckBox:large`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `:subtle`, `:outline` | Pseudo-classes set from `Appearance`. Target them to restyle one appearance. |
| `MillworkBrushPrimary` / `PrimaryHover` / `PrimaryPressed` | Checked and mixed indicator fill. |
| `MillworkBrushSurfaceRaised` / `OutlineStrong` | Unchecked indicator fill and outline. |
| `MillworkBrushFocusRing` | Ring around the indicator for keyboard focus. |
| `MillworkBrushDisabledBackground` / `DisabledForeground` | Disabled indicator and label. |
| `MillworkControlHeightSm` / `Md` / `Lg` | Pointer row-height ramp. |
| `MillworkTouchTargetMin` | Minimum row height after touch input. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:large`, `:medium`, `:small` | `Size` has this value. |
| `:outline`, `:subtle` | `Appearance` has this value. |
| `:pointer` | The last input was a mouse or a pen. |
| `:touch` | The last input was a finger. |
| `:width-compact` | The window is 600 wide or less. |
| `:width-expanded` | The window is wider than 1024. |
| `:width-medium` | The window is between 600 and 1024 wide. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDanger` | Border of the indicator. |
| `MillworkBrushDisabledBackground` | Background of the indicator in `:disabled`, `:outline:disabled`, `:outline:disabled:checked` and 4 more states. |
| `MillworkBrushDisabledForeground` | Text in `:disabled`; line of the checkmark in `:outline:disabled`, `:subtle:disabled`. |
| `MillworkBrushDisabledOutline` | Border of the indicator in `:disabled`, `:outline:disabled`, `:outline:disabled:checked` and 4 more states. |
| `MillworkBrushFocusRing` | Border of the focus ring in `:focus-visible`. |
| `MillworkBrushForeground` | Text. |
| `MillworkBrushForegroundOnAccent` | Line of the checkmark; background of the indeterminate mark. |
| `MillworkBrushHover` | Background of the indicator in `:pointer:pointerover`, `:pointer:subtle:pointerover`. |
| `MillworkBrushOutlineStrong` | Border of the indicator. |
| `MillworkBrushPressed` | Background of the indicator in `:pressed`. |
| `MillworkBrushPrimary` | Background of the indicator in `:checked`, `:indeterminate`; border of the indicator in `:checked`, `:indeterminate`, `:outline:checked` and 5 more states; line of the checkmark in `:outline:checked`; background of the indeterminate mark in `:outline:indeterminate`. |
| `MillworkBrushPrimaryHover` | Background of the indicator in `:pointer:checked:pointerover`, `:pointer:indeterminate:pointerover`; border of the indicator in `:pointer:checked:pointerover`, `:pointer:indeterminate:pointerover`. |
| `MillworkBrushPrimaryPressed` | Background of the indicator in `:checked:pressed`, `:indeterminate:pressed`; border of the indicator in `:checked:pressed`, `:indeterminate:pressed`. |
| `MillworkBrushPrimarySubtle` | Background of the indicator in `:pointer:outline:checked:pointerover`, `:pointer:outline:indeterminate:pointerover`, `:subtle:checked` and 1 more states. |
| `MillworkBrushPrimarySubtleHover` | Background of the indicator in `:pointer:subtle:checked:pointerover`, `:pointer:subtle:indeterminate:pointerover`. |
| `MillworkBrushPrimarySubtlePressed` | Background of the indicator in `:outline:checked:pressed`, `:outline:indeterminate:pressed`, `:subtle:checked:pressed` and 1 more states. |
| `MillworkBrushPrimaryText` | Line of the checkmark in `:subtle:checked`; background of the indeterminate mark in `:subtle:indeterminate`. |
| `MillworkBrushSurfaceRaised` | Background of the indicator. |
| `MillworkBrushSurfaceVariant` | Background of the indicator in `:subtle`. |
| `MillworkBorderThin` | Border thickness of the indicator. |
| `MillworkControlHeightLg` | Minimum height in `:large`. |
| `MillworkControlHeightMd` | Minimum height. |
| `MillworkControlHeightSm` | Minimum height in `:small`. |
| `MillworkFontSizeLg` | Text size in `:large`. |
| `MillworkFontSizeMd` | Text size. |
| `MillworkFontSizeSm` | Text size in `:small`. |
| `MillworkRadiusSm` | Corners of the indicator. |
| `MillworkTouchTargetMin` | Minimum height in `:touch`. |
