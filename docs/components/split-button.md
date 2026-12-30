# Split Button

## Overview

A button with a second, smaller button beside it that opens related actions. Use it when one action is the usual choice, such as
Save, and others are close to it, such as Save as.

When no action is the usual one, use a normal [Button](/components/button) that opens a
[Menu Flyout](/components/context-menu).

## Examples

### Basic use

```xml
<kit:SplitButton Content="Save" Command="{Binding SaveCommand}" Variant="Tonal">
  <kit:SplitButton.Flyout>
    <kit:MenuFlyout Placement="BottomEdgeAlignedLeft">
      <kit:MenuItem Header="Save as…" Command="{Binding SaveAsCommand}" />
      <kit:MenuItem Header="Save a copy" Command="{Binding SaveCopyCommand}" />
    </kit:MenuFlyout>
  </kit:SplitButton.Flyout>
</kit:SplitButton>
```

<Example example="split-button" poster="/snapshots/fig-split-button-light.png" posterDark="/snapshots/fig-split-button-dark.png" :height="360" caption="Filled, tonal and outlined split buttons in three sizes." />

The left part works like any button, with `Command`, `CommandParameter` and `Click`. The right part only opens the `Flyout`.

### The menu

<Figure src="/snapshots/fig-split-button-menu-light.png" dark="/snapshots/fig-split-button-menu-dark.png" alt="A split button with its menu laid out beneath it" />

The flyout can hold anything. `MenuFlyout` and `MenuItem` give you a menu in the Kit's style, with icons, shortcuts and
submenus. See [Context Menu](/components/context-menu).

## Usage notes

- `Variant` is `Filled`, `Tonal` or `Outlined`. `Size` is `Small`, `Medium` or `Large`.
- Do not hide an action in the menu if people need it often. Give it a button.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`SplitButton`](/csharp/split-button) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Command` | `ICommand?` | `null` | Inherited primary action. <span class="kit-from kit-from--avalonia">(Inherited from [Avalonia.Controls.SplitButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_SplitButton))</span> |
| `CommandParameter` | `object?` | `null` | Inherited primary action. <span class="kit-from kit-from--avalonia">(Inherited from [Avalonia.Controls.SplitButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_SplitButton))</span> |
| `Content` | `object?` | `null` | The label of the main button. <span class="kit-from kit-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `Flyout` | `FlyoutBase?` | `null` | Inherited popup opened by the secondary segment. <span class="kit-from kit-from--avalonia">(Inherited from [Avalonia.Controls.SplitButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_SplitButton))</span> |
| `Icon` | `object?` | `null` | Content before the primary label. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Small, medium or large density. |
| `Variant` | [`ButtonVariant`](/csharp/button-variant) | `Filled` | Filled, Tonal or Outlined visual emphasis. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| — | — | No component-specific public methods. Standard Avalonia methods remain available. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Click` | `RoutedEventArgs` | Raised when the button is activated by pointer, keyboard, or its invocation method. <span class="kit-from kit-from--avalonia">(Inherited from [Avalonia.Controls.SplitButton](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_SplitButton))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `kit|SplitButton`. A name with a colon is a state: add it to the type, as in `kit|SplitButton:filled`. A name that starts with `Kit` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:filled`, `:outlined`, `:tonal` | `Variant` has this value. |
| `:has-icon` | `Icon` is set. |
| `:large`, `:small` | `Size` has this value. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `KitBrushFocusRing` | Border of the focus ring in `:focus-visible`. |
| `KitBrushForeground` | Text in `:outlined`. |
| `KitBrushForegroundOnAccent` | Text. |
| `KitBrushOutlineStrong` | Border in `:outlined`; background of the separator in `:outlined`. |
| `KitBrushPrimary` | Background. |
| `KitBrushPrimaryHover` | Background of the separator. |
| `KitBrushPrimarySubtle` | Background in `:tonal`. |
| `KitBrushPrimarySubtlePressed` | Background of the separator in `:tonal`. |
| `KitBrushPrimaryText` | Text in `:tonal`. |
| `KitBorderThin` | Border thickness. |
| `KitControlHeightLg` | Minimum height in `:large`. |
| `KitControlHeightMd` | Minimum height. |
| `KitControlHeightSm` | Minimum height in `:small`. |
| `KitFontSizeLg` | Text size in `:large`. |
| `KitFontSizeMd` | Text size. |
| `KitFontSizeSm` | Text size in `:small`. |
| `KitRadiusMd` | Corners. |
