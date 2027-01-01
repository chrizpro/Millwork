# Button

## Overview

Runs an action. It comes in six levels of emphasis and three sizes, can have an icon, and can show that its action is still
running.

For a link to another page of the app, a [Breadcrumb](/components/breadcrumb), [Tabs](/components/tabs) or a
[List](/components/list) may say more. For one main action with alternatives, use a [Split Button](/components/split-button).

## Examples

### Basic use

```xml
<mw:Button Content="Save changes" Command="{Binding SaveCommand}" />
```

It is an Avalonia `Button`, so `Command`, `CommandParameter`, `Click`, `IsDefault` and `IsCancel` work as they do there.

### Emphasis

<Example
  example="button-emphasis"
  poster="/snapshots/button-emphasis-light.png"
  posterDark="/snapshots/button-emphasis-dark.png"
  :height="420"
  caption="Try it, then change Variant — the markup underneath updates with it." />

| Variant | Use it for |
| --- | --- |
| `Filled` | The single highest-emphasis action on a screen. |
| `Tonal` | Secondary actions that still need to read as primary-colored. |
| `Outlined` | Neutral secondary actions. |
| `Text` | Tertiary or inline actions. |
| `Danger` | Destructive confirmation. |
| `DangerOutlined` | Destructive actions that are not the focus of the screen. |

Use **one** filled button in each area of a screen, and a lower level for everything beside it. There are two levels for
destructive actions, because *Delete* is the main action in a confirmation and a minor one in a list of settings.

### Size and shape

<Example
  example="button-sizing"
  poster="/snapshots/button-sizing-light.png"
  posterDark="/snapshots/button-sizing-dark.png"
  :height="530" />

`Size` changes the height, the padding and the text together. `Shape` changes only the corners. `IsFullWidth` fills the
available width, as is usual in a form or on a phone.

Choose the size for how dense the screen is. You do not need `Large` for fingers: with touch, every size is at least 44
pixels tall.

### Icons

<Example
  example="button-icons"
  poster="/snapshots/button-icons-light.png"
  posterDark="/snapshots/button-icons-dark.png"
  :height="570"
  caption="Clear the Content field with an icon set to get the square icon-only form." />

```xml
<mw:Button Content="Continue" Icon="→" IconPlacement="Right" Variant="Outlined" />
```

`Icon` takes text, a control, or data for `IconTemplate`. A button with an icon and no content becomes square. It then has no
name for a screen reader, so give it one:

```xml
<mw:Button Icon="★" AutomationProperties.Name="Add to favorites" />
```

### Loading

<Example
  example="button-states"
  poster="/snapshots/button-states-light.png"
  posterDark="/snapshots/button-states-dark.png"
  :height="540"
  caption="Run it, press the button, then turn Loading on and press again — the counter stops moving." />

```xml
<mw:Button Content="Save changes"
           Command="{Binding SaveCommand}"
           IsLoading="{Binding IsSaving}" />
```

While `IsLoading` is on, the button shows a spinner and ignores every press, so an action cannot be started twice. It keeps
its focus and its look, unlike a disabled button.

`LoadingText` replaces the label, and `LoadingPlacement` puts the spinner before or after it:

<Figure src="/snapshots/fig-button-loading-light.png" dark="/snapshots/fig-button-loading-dark.png" alt="Buttons that show Saving while loading, with the spinner before the text and after it" />

```xml
<mw:Button Content="Save" LoadingText="Saving…" IsLoading="{Binding IsSaving}" />
<mw:Button Content="Save" LoadingText="Saving…" LoadingPlacement="Right" IsLoading="{Binding IsSaving}" />
```

`LoadingContent` replaces the spinner itself:

```xml
<mw:Button Content="Save" IsLoading="{Binding IsSaving}" LoadingContent="…" />
```

### Shadow and ripple

<Example example="button-feedback" poster="/snapshots/button-feedback-light.png" posterDark="/snapshots/button-feedback-dark.png" :height="560" caption="Try it, change the elevation, and press the button to see the ripple." />

```xml
<mw:Button Content="Save" Elevation="2" IsRippleEnabled="True" />
```

`Elevation` is a shadow from 0, which is flat, to 4. `IsRippleEnabled` plays a ripple from the point of the press.

## Usage notes

- Name the action after what it does: *Save changes*, not *OK*.
- `IsAnimationEnabled="False"` turns off the ripple and the color transitions. The spinner still turns.
- `Invoke()` presses the button from code. It runs `Click` and `Command`, and returns false when the button is disabled, is
  loading, or its command cannot run.
- There is no hover style with touch, so do not depend on one to show that something can be pressed.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`Button`](/csharp/button) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CanInvoke` | `bool` | `—` | Whether Invoke can activate the button right now. |
| `ClickMode` | `ClickMode` | `Release` | Whether a press counts as the pointer goes down or as it comes up. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |
| `Command` | `ICommand?` | `null` | Runs when the control is pressed. The control is disabled while the command cannot run. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |
| `CommandParameter` | `object?` | `null` | Value passed to Command when the action runs. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |
| `Content` | `object?` | `null` | The label: text, or any content. <span class="millwork-from millwork-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `Elevation` | `int` | `0` | Shadow depth, clamped from 0 (flat) to 4. |
| `Icon` | `object?` | `null` | Content shown beside the label. A string, a control, or anything your templates handle. |
| `IconPlacement` | [`IconPlacement`](/csharp/icon-placement) | `Left` | Which side of the label the icon sits on. |
| `IconTemplate` | `IDataTemplate?` | `null` | Template used to render Icon. |
| `IsAnimationEnabled` | `bool` | `true` | Enables ripple and surface transitions. Focus feedback remains visible when false. |
| `IsCancel` | `bool` | `false` | Presses the button when someone presses Escape in the window. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |
| `IsDefault` | `bool` | `false` | Presses the button when someone presses Enter in the window. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |
| `IsFullWidth` | `bool` | `false` | Stretches the button across its parent. |
| `IsLoading` | `bool` | `false` | Shows a progress ring and suppresses both Click and Command. Does not touch IsEnabled. |
| `IsRippleEnabled` | `bool` | `false` | Plays activation feedback for pointer, keyboard, and Invoke(). |
| `LoadingContent` | `object?` | `null` | Optional replacement for the loading spinner, without changing activation protection. |
| `LoadingContentTemplate` | `IDataTemplate?` | `null` | Template for the optional loading content. |
| `LoadingPlacement` | [`IconPlacement`](/csharp/icon-placement) | `Left` | Which side of the label the spinner is on. |
| `LoadingProgress` | `double?` | `null` | How far along the work is, from 0 to 100, while `IsLoading` is on. Null, the default, shows an indeterminate spinner; a number turns it into a ring that fills. For another look, such as a bar, put a `Progress` in `LoadingContent`. |
| `LoadingText` | `string?` | `null` | Replaces the label while loading. |
| `RippleBrush` | `IBrush?` | `null` | Ripple color; defaults to Foreground. |
| `Shape` | [`ButtonShape`](/csharp/button-shape) | `Rounded` | Rounded, Pill or Square corners. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Small (30px), Medium (38px) or Large (46px). Raised to the 44px floor on touch. |
| `Variant` | [`ButtonVariant`](/csharp/button-variant) | `Filled` | Filled, Tonal, Outlined, Text, Danger or DangerOutlined. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Invoke()` | `bool` | Activates the button through the same click and command path as pointer or keyboard input. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Click` | `RoutedEventArgs` | Raised when the button is activated by pointer, keyboard, or its invocation method. <span class="millwork-from millwork-from--avalonia">(Inherited from [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Button`. A name with a colon is a state: add it to the type, as in `mw|Button:custom-background`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

Every color the button draws resolves through a token. To restyle every button in your app,
override the tokens rather than the template — see [Theming](/guide/theming).

| Token or style target | Purpose |
| --- | --- |
| `:loading-text`, `:loading-right` | Pseudo-classes set from `LoadingText` and `LoadingPlacement`. |
| `MillworkBrushPrimary` / `Hover` / `Pressed` | The filled variant's fill. |
| `MillworkBrushPrimarySubtle` / `SubtleHover` | The tonal and text variants. |
| `MillworkBrushOutlineStrong` | The outlined variant's border. |
| `MillworkBrushDanger` / `DangerText` | Both danger variants. |
| `MillworkControlHeightSm` / `Md` / `Lg` | The size ramp. |
| `MillworkTouchTargetMin` | The floor applied on touch. |
| `MillworkRadiusSm` / `Md` / `Lg` / `Pill` | Corner treatment per size and shape. |
| `MillworkBrushForegroundOnStatus` | Text and icons on solid success and danger fills. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:custom-background` | `Background` is not the one of the theme. |
| `:custom-loading` | `LoadingContent` is set. |
| `:danger`, `:danger-outlined`, `:filled`, `:outlined`, `:text`, `:tonal` | `Variant` has this value. |
| `:elev-0`, `:elev-1`, `:elev-2`, `:elev-3`, `:elev-4` | `Elevation` has this value. |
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
| `MillworkBrushDanger` | Background in `:danger`; border in `:danger-outlined`. |
| `MillworkBrushDangerHover` | Background in `:pointer:danger:pointerover`. |
| `MillworkBrushDangerPressed` | Background in `:danger:pressed`. |
| `MillworkBrushDangerSubtle` | Background in `:pointer:danger-outlined:pointerover`. |
| `MillworkBrushDangerText` | Text in `:danger-outlined`. |
| `MillworkBrushDisabledBackground` | Background in `:disabled`. |
| `MillworkBrushDisabledForeground` | Text of the content in `:disabled`. |
| `MillworkBrushDisabledOutline` | Border in `:disabled`. |
| `MillworkBrushFocusRing` | Border of the focus ring in `:focus-visible`. |
| `MillworkBrushForeground` | Text in `:outlined`. |
| `MillworkBrushForegroundOnAccent` | Text. |
| `MillworkBrushForegroundOnStatus` | Text in `:danger`. |
| `MillworkBrushHover` | Background in `:pointer:outlined:pointerover`. |
| `MillworkBrushOutlineStrong` | Border in `:outlined`. |
| `MillworkBrushPressed` | Background in `:outlined:pressed`. |
| `MillworkBrushPrimary` | Background. |
| `MillworkBrushPrimaryHover` | Background in `:pointer:filled:pointerover`. |
| `MillworkBrushPrimaryPressed` | Background in `:filled:pressed`. |
| `MillworkBrushPrimarySubtle` | Background in `:tonal`, `:pointer:text:pointerover`. |
| `MillworkBrushPrimarySubtleHover` | Background in `:pointer:tonal:pointerover`, `:text:pressed`. |
| `MillworkBrushPrimarySubtlePressed` | Background in `:tonal:pressed`. |
| `MillworkBrushPrimaryText` | Text in `:tonal`, `:text`. |
| `MillworkBorderThin` | Border thickness. |
| `MillworkControlHeightLg` | Minimum height in `:large`. |
| `MillworkControlHeightMd` | Minimum height. |
| `MillworkControlHeightSm` | Minimum height in `:small`. |
| `MillworkFontSizeLg` | Text size in `:large`. |
| `MillworkFontSizeMd` | Text size. |
| `MillworkFontSizeSm` | Text size in `:small`. |
| `MillworkIconSizeLg` | Diameter of the progress ring in `:large`. |
| `MillworkIconSizeMd` | Diameter of the progress ring; diameter of the progress ring right. |
| `MillworkIconSizeSm` | Diameter of the progress ring in `:small`. |
| `MillworkPaddingComfortable` | Padding in `:large`, `:width-compact`. |
| `MillworkPaddingCompact` | Padding in `:small`. |
| `MillworkPaddingDefault` | Padding. |
| `MillworkRadiusLg` | Corners in `:large`. |
| `MillworkRadiusMd` | Corners. |
| `MillworkRadiusNone` | Corners in `:square`. |
| `MillworkRadiusPill` | Corners in `:pill`. |
| `MillworkRadiusSm` | Corners in `:small`. |
| `MillworkShadow0` | Shadow in `:elev-0`, `:disabled`. |
| `MillworkShadow1` | Shadow in `:elev-1`. |
| `MillworkShadow2` | Shadow in `:elev-2`. |
| `MillworkShadow3` | Shadow in `:elev-3`. |
| `MillworkShadow4` | Shadow in `:elev-4`. |
| `MillworkTouchTargetMin` | Touch min height; touch min width in `:icon-only`. |
