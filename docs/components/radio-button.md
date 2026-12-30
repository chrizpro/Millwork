# Radio Button

## Overview

Picks one of a few options that are all visible. For short options side by side, a
[Segmented Control](/components/segmented-control) takes less room. For a long list, use a [Dropdown](/components/dropdown).

## Examples

### Basic use

```xml
<StackPanel>
    <kit:RadioButton GroupName="delivery" Content="Standard delivery" IsChecked="True" />
    <kit:RadioButton GroupName="delivery" Content="Express delivery" />
</StackPanel>
```

<Example
  example="radio-button-states"
  poster="/snapshots/fig-radio-button-states-light.png"
  posterDark="/snapshots/fig-radio-button-states-dark.png"
  :height="480"
  caption="Choose an option, then turn Enabled off to inspect the disabled treatment." />

Radio buttons with the same `GroupName` belong together, and choosing one clears the others.

### Bind a group

<Figure src="/snapshots/fig-radio-button-group-light.png" dark="/snapshots/fig-radio-button-group-dark.png" alt="Three radio buttons under a caption, the middle one selected" />

```xml
<kit:RadioButton Content="Monthly" GroupName="Billing" IsChecked="{Binding IsMonthly}" />
<kit:RadioButton Content="Yearly — two months free" GroupName="Billing" IsChecked="{Binding IsYearly}" />
<kit:RadioButton Content="Lifetime" GroupName="Billing" IsChecked="{Binding IsLifetime}" />
```

### Size

<Example
  example="radio-button-sizing"
  poster="/snapshots/fig-radio-button-sizing-light.png"
  posterDark="/snapshots/fig-radio-button-sizing-dark.png"
  :height="420" />

With touch, every size is at least 44 pixels tall.

### Emphasis

```xml
<kit:RadioButton Content="Monthly" GroupName="plan" Appearance="Subtle" />
```

`Appearance` is `Solid`, `Subtle` or `Outline`, as on a [Checkbox](/components/checkbox#emphasis), where a picture shows all
three.

## Usage notes

- Select the most likely option to begin with. If there is no good default, leave them all empty and make the choice required
  with a [rule](/validation/).
- Put the question above the group, and make each label an answer to it.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`RadioButton`](/csharp/radio-button) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Appearance` | [`Appearance`](/csharp/appearance) | `Solid` | How the selected state is drawn: a solid fill, a subtle tint, or an outline. |
| `Command` | `ICommand?` | `null` | Runs when the control is pressed. The control is disabled while the command cannot run. <span class="kit-from kit-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |
| `CommandParameter` | `object?` | `null` | Passed to `Command`. <span class="kit-from kit-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |
| `Content` | `object?` | `null` | The label, or any content, beside the dot. <span class="kit-from kit-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `GroupName` | `string?` | `null` | Buttons with the same name belong together: selecting one clears the others. <span class="kit-from kit-from--avalonia">(Inherited from [Avalonia.Controls.RadioButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_RadioButton))</span> |
| `IsChecked` | `bool?` | `false` | Whether this option is chosen. Set one in a group to true to begin with. Binds two-way. <span class="kit-from kit-from--avalonia">(Inherited from [ToggleButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_ToggleButton))</span> |
| `IsReadOnly` | `bool` | `false` | Prevents user edits while allowing application bindings to update the displayed value. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Small, Medium or Large. Changes the indicator, label and row height together. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| — | — | No component-specific public methods. Standard Avalonia methods remain available. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Checked` | `RoutedEventArgs` | Raised when it is switched on. <span class="kit-from kit-from--avalonia">(Inherited from [ToggleButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_ToggleButton))</span> |
| `Unchecked` | `RoutedEventArgs` | Raised when it is switched off. <span class="kit-from kit-from--avalonia">(Inherited from [ToggleButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_ToggleButton))</span> |
| `Click` | `RoutedEventArgs` | Raised when the control is pressed, by pointer or keyboard. <span class="kit-from kit-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `kit|RadioButton`. A name with a colon is a state: add it to the type, as in `kit|RadioButton:large`. A name that starts with `Kit` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `:subtle`, `:outline` | Pseudo-classes set from `Appearance`. |
| `KitBrushPrimary` / `PrimaryHover` / `PrimaryPressed` | Selected indicator fill. |
| `KitBrushSurfaceRaised` / `OutlineStrong` | Unselected indicator fill and outline. |
| `KitBrushFocusRing` | Ring around the indicator for keyboard focus. |
| `KitBrushDisabledBackground` / `DisabledForeground` | Disabled indicator and label. |
| `KitControlHeightSm` / `Md` / `Lg` | Pointer row-height ramp. |
| `KitTouchTargetMin` | Minimum row height after touch input. |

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
| `KitBrushDisabledBackground` | Background of the indicator in `:disabled`, `:outline:disabled`, `:outline:disabled:checked` and 2 more states. |
| `KitBrushDisabledForeground` | Text in `:disabled`; fill of the dot in `:outline:disabled`, `:subtle:disabled`. |
| `KitBrushDisabledOutline` | Border of the indicator in `:disabled`, `:outline:disabled`, `:outline:disabled:checked` and 2 more states. |
| `KitBrushFocusRing` | Border of the focus ring in `:focus-visible`. |
| `KitBrushForeground` | Text. |
| `KitBrushForegroundOnAccent` | Fill of the dot. |
| `KitBrushHover` | Background of the indicator in `:pointer:pointerover`, `:pointer:subtle:pointerover`. |
| `KitBrushOutlineStrong` | Border of the indicator. |
| `KitBrushPressed` | Background of the indicator in `:pressed`. |
| `KitBrushPrimary` | Background of the indicator in `:checked`; border of the indicator in `:checked`, `:outline:checked`, `:pointer:outline:checked:pointerover` and 1 more states; fill of the dot in `:outline:checked`. |
| `KitBrushPrimaryHover` | Background of the indicator in `:pointer:checked:pointerover`; border of the indicator in `:pointer:checked:pointerover`. |
| `KitBrushPrimaryPressed` | Background of the indicator in `:checked:pressed`; border of the indicator in `:checked:pressed`. |
| `KitBrushPrimarySubtle` | Background of the indicator in `:pointer:outline:checked:pointerover`, `:subtle:checked`. |
| `KitBrushPrimarySubtleHover` | Background of the indicator in `:pointer:subtle:checked:pointerover`. |
| `KitBrushPrimarySubtlePressed` | Background of the indicator in `:outline:checked:pressed`, `:subtle:checked:pressed`. |
| `KitBrushPrimaryText` | Fill of the dot in `:subtle:checked`. |
| `KitBrushSurfaceRaised` | Background of the indicator. |
| `KitBrushSurfaceVariant` | Background of the indicator in `:subtle`. |
| `KitBorderThin` | Border thickness of the indicator. |
| `KitControlHeightLg` | Minimum height in `:large`. |
| `KitControlHeightMd` | Minimum height. |
| `KitControlHeightSm` | Minimum height in `:small`. |
| `KitFontSizeLg` | Text size in `:large`. |
| `KitFontSizeMd` | Text size. |
| `KitFontSizeSm` | Text size in `:small`. |
| `KitTouchTargetMin` | Minimum height in `:touch`. |
