# Floating Action Button

## Overview

The main action of a phone screen, floating above the content where a thumb can reach it: Compose, Add, New.

Use one per screen. On a desktop, a normal [Button](/components/button) in the page or toolbar is easier to find. For several
related actions behind one button, use a [Speed Dial](/components/speed-dial).

## Examples

### Basic use

<Example example="floating-action-button" poster="/snapshots/fig-floating-action-button-light.png" posterDark="/snapshots/fig-floating-action-button-dark.png" :height="560" phoneOnly />

```xml
<kit:FloatingActionButton Icon="+" Content="Compose" IsExtended="True" />
```

### Only the icon

```xml
<kit:FloatingActionButton Icon="+" Content="Compose"
                          IsExtended="{Binding IsAtTop}"
                          Command="{Binding ComposeCommand}"
                          HorizontalAlignment="Right" VerticalAlignment="Bottom" Margin="20" />
```

With `IsExtended="False"` the label goes away and the round button stays. A common pattern is to show the label at the top of
a list and hide it once people scroll, so that it covers less.

## Usage notes

- It is a [Button](/components/button), so it also has `Command`, `Variant`, `IsLoading` and `LoadingProgress`.
- Leave room at the end of a list, so that the button does not cover the last row.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`FloatingActionButton`](/csharp/floating-action-button) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CanInvoke` | `bool` | `—` | Whether Invoke can activate the button right now. <span class="kit-from">(Inherited from [Button](/csharp/button))</span> |
| `Command` | `ICommand?` | `null` | Runs when the control is pressed. The control is disabled while the command cannot run. <span class="kit-from kit-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |
| `CommandParameter` | `object?` | `null` | Passed to `Command`. <span class="kit-from kit-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |
| `Content` | `object?` | `null` | The label beside the icon. <span class="kit-from kit-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `Elevation` | `int` | `0` | Shadow depth from zero (flat) to four. Defaults to zero. <span class="kit-from">(Inherited from [Button](/csharp/button))</span> |
| `Icon` | `object?` | `null` | Content shown beside the label. Any object; a string renders as text, a Control renders as-is, anything else goes through IconTemplate or the app's data templates. <span class="kit-from">(Inherited from [Button](/csharp/button))</span> |
| `IconPlacement` | [`IconPlacement`](/csharp/icon-placement) | `Left` | Which side of the label the icon sits on. Defaults to Left. <span class="kit-from">(Inherited from [Button](/csharp/button))</span> |
| `IconTemplate` | `IDataTemplate?` | `null` | Template used to render Icon. <span class="kit-from">(Inherited from [Button](/csharp/button))</span> |
| `IsAnimationEnabled` | `bool` | `true` | Enables surface transitions and activation ripples. Disable for reduced motion; focus feedback remains visible. <span class="kit-from">(Inherited from [Button](/csharp/button))</span> |
| `IsExtended` | `bool` | `true` | Shows the label alongside the icon when true; false uses the compact icon form. |
| `IsFullWidth` | `bool` | `false` | Stretches the button across the width offered by its parent. <span class="kit-from">(Inherited from [Button](/csharp/button))</span> |
| `IsLoading` | `bool` | `false` | Shows a spinner in place of the icon and dims the label. While set, the button will not raise Click or execute its command, so callers do not have to guard against double submission. <span class="kit-from">(Inherited from [Button](/csharp/button))</span> |
| `IsRippleEnabled` | `bool` | `false` | Plays an activation ripple for pointer, keyboard, and Invoke activation. Defaults to false. <span class="kit-from">(Inherited from [Button](/csharp/button))</span> |
| `LoadingContent` | `object?` | `null` | Optional replacement for the loading spinner, without changing activation protection. <span class="kit-from">(Inherited from [Button](/csharp/button))</span> |
| `LoadingContentTemplate` | `IDataTemplate?` | `null` | Template for the optional loading content. <span class="kit-from">(Inherited from [Button](/csharp/button))</span> |
| `LoadingPlacement` | [`IconPlacement`](/csharp/icon-placement) | `Left` | Which side of the label the spinner is on. <span class="kit-from">(Inherited from [Button](/csharp/button))</span> |
| `LoadingProgress` | `double?` | `null` | How far along the work is, from 0 to 100, while `IsLoading` is on. Null, the default, shows an indeterminate spinner; a number turns it into a ring that fills. For another look, such as a bar, put a `Progress` in `LoadingContent`. <span class="kit-from">(Inherited from [Button](/csharp/button))</span> |
| `LoadingText` | `string?` | `null` | Replaces the label while loading. <span class="kit-from">(Inherited from [Button](/csharp/button))</span> |
| `RippleBrush` | `IBrush?` | `null` | Overrides the ripple color. The default template uses the foreground when null. <span class="kit-from">(Inherited from [Button](/csharp/button))</span> |
| `Shape` | [`ButtonShape`](/csharp/button-shape) | `Pill` | Corner treatment. <span class="kit-from">(Inherited from [Button](/csharp/button))</span> |
| `Size` | [`ControlSize`](/csharp/control-size) | `Large` | Height, padding and type size of the button. <span class="kit-from">(Inherited from [Button](/csharp/button))</span> |
| `Variant` | [`ButtonVariant`](/csharp/button-variant) | `Filled` | How much visual weight the button carries. Defaults to Filled. <span class="kit-from">(Inherited from [Button](/csharp/button))</span> |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Invoke()` | `bool` | Activates the button through the same click and command path as pointer or keyboard input. <span class="kit-from">(Inherited from [Button](/csharp/button))</span> |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Click` | `RoutedEventArgs` | Raised when the control is pressed, by pointer or keyboard. <span class="kit-from kit-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `kit|FloatingActionButton`. A name with a colon is a state: add it to the type, as in `kit|FloatingActionButton:custom-loading`. A name that starts with `Kit` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:custom-loading` | `LoadingContent` is set. |
| `:danger`, `:danger-outlined`, `:filled`, `:outlined`, `:text`, `:tonal` | `Variant` has this value. |
| `:elev-0`, `:elev-1`, `:elev-2`, `:elev-3`, `:elev-4` | `Elevation` has this value. |
| `:extended` | `IsExtended` is true. |
| `:has-icon` | `Icon` is set. |
| `:icon-only` | There is an icon and no content. |
| `:icon-right` | `IconPlacement` is `Right`. |
| `:large`, `:medium`, `:small` | `Size` has this value. |
| `:loading` | `IsLoading` is true. |
| `:loading-right` | `LoadingPlacement` is `Right`. |
| `:loading-text` | `LoadingText` is set. |
| `:no-animation` | `IsAnimationEnabled` is false. |
| `:pill`, `:square` | `Shape` has this value. |
| `:pointer` | The last input was a mouse or a pen. |
| `:touch` | The last input was a finger. |
| `:width-compact` | The window is 600 wide or less. |
| `:width-expanded` | The window is wider than 1024. |
| `:width-medium` | The window is between 600 and 1024 wide. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `KitBrushDanger` | Background in `:danger`; border in `:danger-outlined`. |
| `KitBrushDangerHover` | Background in `:pointer:danger:pointerover`. |
| `KitBrushDangerPressed` | Background in `:danger:pressed`. |
| `KitBrushDangerSubtle` | Background in `:pointer:danger-outlined:pointerover`. |
| `KitBrushDangerText` | Text in `:danger-outlined`. |
| `KitBrushDisabledBackground` | Background in `:disabled`. |
| `KitBrushDisabledForeground` | Text of the content in `:disabled`. |
| `KitBrushDisabledOutline` | Border in `:disabled`. |
| `KitBrushFocusRing` | Border of the focus ring in `:focus-visible`. |
| `KitBrushForeground` | Text in `:outlined`. |
| `KitBrushForegroundOnAccent` | Text. |
| `KitBrushForegroundOnStatus` | Text in `:danger`. |
| `KitBrushHover` | Background in `:pointer:outlined:pointerover`. |
| `KitBrushOutlineStrong` | Border in `:outlined`. |
| `KitBrushPressed` | Background in `:outlined:pressed`. |
| `KitBrushPrimary` | Background. |
| `KitBrushPrimaryHover` | Background in `:pointer:filled:pointerover`. |
| `KitBrushPrimaryPressed` | Background in `:filled:pressed`. |
| `KitBrushPrimarySubtle` | Background in `:tonal`, `:pointer:text:pointerover`. |
| `KitBrushPrimarySubtleHover` | Background in `:pointer:tonal:pointerover`, `:text:pressed`. |
| `KitBrushPrimarySubtlePressed` | Background in `:tonal:pressed`. |
| `KitBrushPrimaryText` | Text in `:tonal`, `:text`. |
| `KitBorderThin` | Border thickness. |
| `KitControlHeightLg` | Minimum height in `:large`. |
| `KitControlHeightMd` | Minimum height. |
| `KitControlHeightSm` | Minimum height in `:small`. |
| `KitFontSizeLg` | Text size in `:large`. |
| `KitFontSizeMd` | Text size. |
| `KitFontSizeSm` | Text size in `:small`. |
| `KitIconSizeLg` | Diameter of the progress ring in `:large`. |
| `KitIconSizeMd` | Diameter of the progress ring; diameter of the progress ring right. |
| `KitIconSizeSm` | Diameter of the progress ring in `:small`. |
| `KitPaddingComfortable` | Padding in `:large`, `:width-compact`. |
| `KitPaddingCompact` | Padding in `:small`. |
| `KitPaddingDefault` | Padding. |
| `KitRadiusLg` | Corners in `:large`. |
| `KitRadiusMd` | Corners. |
| `KitRadiusNone` | Corners in `:square`. |
| `KitRadiusPill` | Corners in `:pill`. |
| `KitRadiusSm` | Corners in `:small`. |
| `KitShadow0` | Shadow in `:elev-0`, `:disabled`. |
| `KitShadow1` | Shadow in `:elev-1`. |
| `KitShadow2` | Shadow in `:elev-2`. |
| `KitShadow3` | Shadow in `:elev-3`. |
| `KitShadow4` | Shadow in `:elev-4`. |
| `KitTouchTargetMin` | Minimum height in `:touch`; minimum width in `:touch:icon-only`. |
