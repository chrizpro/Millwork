# Color Picker

## Overview

Lets people choose a color in a square, with a hue strip, as a hex value, or from a row of swatches. `ColorPicker` stands on the page. `ColorField` is a form
field that opens it. `ColorPalette` is only the swatches.

When people choose from a few fixed colors, use `ColorPalette`. It is quicker, and they cannot choose a color that does not
fit.

## Examples

### Basic use

<Example
  example="color-picker"
  poster="/snapshots/fig-color-picker-light.png"
  posterDark="/snapshots/fig-color-picker-dark.png"
  :height="600"
  caption="Drag in the square, move the hue strip, type a hex value or press a swatch." />

```xml
<mw:ColorPicker Color="{Binding Accent}" IsAlphaEnabled="True" />
```

`Color` binds two-way. `IsAlphaEnabled` adds a strip for the opacity. Without it, a color is always opaque.

### Only some of the parts

```xml
<!-- Swatches only. -->
<mw:ColorPicker Color="{Binding LabelColor}" ShowSpectrum="False" ShowHex="False"
                Palette="{Binding BrandColors}" />
```

`ShowSpectrum`, `ShowHex` and `ShowPalette` turn the parts on and off. `Palette` is the list of swatches.

### In a form

<Example
  example="color-field"
  poster="/snapshots/fig-color-field-light.png"
  posterDark="/snapshots/fig-color-field-dark.png"
  :height="440"
  caption="Press a field to open the picker. On a phone it opens in a sheet." />

```xml
<mw:ColorField Label="Accent" Color="{Binding Accent}" HelperText="Used for buttons and links." />
```

`ColorField` shows the color and its hex value. The picker opens in a popup, or in a [Sheet](/components/sheet) on a narrow
window. The color changes while people choose, so there is nothing to confirm.

### Only swatches

```xml
<mw:ColorPalette ItemsSource="{Binding BrandColors}" SelectedColor="{Binding LabelColor}" />
```

## Usage notes

- `Color` changes all the time during a drag. If saving takes effort, wait until people press a button of yours.
- The hex field takes `RGB`, `RRGGBB` and, with opacity, `AARRGGBB`. Anything else is refused when people leave the field, and the
  color stays as it was.
- The picker remembers the hue of a gray. Dragging a blue to gray and back gives blue again.
- `Hue`, `Saturation`, `Brightness` and `Alpha` can be bound to controls of your own.

### Not in this version

Number fields for RGB and HSL, an eyedropper, recent colors, and color names in the hex field.

### Platform notes

<div class="millwork-platforms">
  <div class="millwork-platform">
    <span class="millwork-platform__name">Desktop</span>
    <span>The square and the strips take the arrow keys once focused; Shift makes the step larger.</span>
  </div>
  <div class="millwork-platform">
    <span class="millwork-platform__name">Mobile</span>
    <span><code>ColorField</code> opens its picker in a sheet. Swatches are 44px to a finger and touch one another, so there is no dead space between them to miss into.</span>
  </div>
</div>

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`ColorPicker`](/csharp/color-picker), [`ColorField`](/csharp/color-field) and [`ColorPalette`](/csharp/color-palette) list everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Alpha` | `double` | `1` | Each 0 to 1. |
| `Brightness` | `double` | from `Color` | Brightness, 0–1. Initially derived from the default Color. |
| `CanSelectColor` | `Func<Color, bool>?` | `null` | Decides whether a color can be chosen in the hex field, or set with `SetColor()`. |
| `Color` | `Color` | `#5B4BD6` | The chosen color. Binds two-way. |
| `ColorField.Color` | `Color` | `#5B4BD6` | The chosen color. Binds two-way. |
| `ColorField.ErrorText` | `string?` | `null` | As on every other field. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `ColorField.HelperText` | `string?` | `null` | As on every other field. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `ColorField.HexText` | `string` | `—` | The current color as the field writes it. |
| `ColorField.IsAlphaEnabled` | `bool` | `false` | Offers opacity in the picker. |
| `ColorField.IsOpen` | `bool` | `false` | Whether the picker is showing. Binds two-way. |
| `ColorField.IsReadOnly` | `bool` | `false` | Prevents user editing, opening, and clearing. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `ColorField.Label` | `string?` | `null` | As on every other field. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `ColorField.Palette` | `IEnumerable<Color>` | `16 colors` | The swatches offered in the picker. |
| `ColorField.PreviewBrush` | `IBrush` | `—` | A brush of the current color, for the swatch in the field. |
| `ColorField.SupportingText` | `string?` | `—` | The line under the picker: the error if there is one, the helper text otherwise. <span class="millwork-from">(Inherited from [PickerField](/csharp/picker-field))</span> |
| `ColorField.UsesSheet` | `bool` | `—` | Whether the picker would open in a sheet right now. |
| `ColorPalette.DefaultColors` | `IReadOnlyList<Color>` | `—` | Static. The default sixteen. |
| `ColorPalette.ItemsSource` | `IEnumerable?` | `16 items` | The swatches, as Color values. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `ColorPalette.ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `ColorPalette.SelectedColor` | `Color?` | `null` | The chosen swatch. Binds two-way. |
| `ColorPalette.SelectedIndex` | `int` | `—` | The position of the selected item, counting from 0. It is -1 when nothing is selected. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `ColorPalette.SelectedItem` | `object?` | `—` | The selected item, or null. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `ColorPalette.SelectedItems` | `IList?` | `—` | Every selected item, when more than one can be. <span class="millwork-from millwork-from--avalonia">(Inherited from [ListBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ListBox))</span> |
| `HexText` | `string?` | `"#5B4BD6"` | The color as hex. Editing it edits the color. |
| `Hue` | `double` | from `Color` | Hue in degrees, 0–360. Initially derived from the default Color. |
| `IsAlphaEnabled` | `bool` | `false` | Adds an opacity strip and keeps the alpha channel. |
| `IsReadOnly` | `bool` | `false` | Prevents user edits while allowing application bindings to update the displayed value. |
| `OpaqueColor` | `Color` | `—` | The current color at full opacity: what the opacity strip fades from. |
| `Palette` | `IEnumerable<Color>` | `16 colors` | The swatches offered. |
| `PreviewBrush` | `IBrush` | `—` | A brush of the current color, for the preview. |
| `Saturation` | `double` | from `Color` | Saturation, 0–1. Initially derived from the default Color. |
| `ShowHex` | `bool` | `true` | Whether the hex field is shown. |
| `ShowPalette` | `bool` | `true` | Whether the swatches are shown. |
| `ShowSpectrum` | `bool` | `true` | Whether the square and the strips are shown. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ColorField.ClearColor()` | `void` | Clears the selected color to transparent. |
| `ColorField.Close()` | `bool` | Closes the picker presentation. |
| `ColorField.Open()` | `bool` | Opens the adaptive picker presentation. |
| `CommitHex(string? text)` | `bool` | Parses and commits a hex color. |
| `SetColor(Color color)` | `bool` | Commits an allowed color while preserving bindings. |
| `ToHex(Color color, bool withAlpha)` | `string` | Static. Formats a color as the hex field does. |
| `TryParseHex(string? text, out Color color)` | `bool` | Static. Reads what the hex field accepts. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `ColorChanged` | `EventArgs` | The color changed, whichever part changed it. |
| `ColorCommitted` | `EventArgs` | Raised once when a change is finished: on letting go of the square or a strip, after an arrow key, on <kbd>Enter</kbd> or on leaving the hex field, on choosing a swatch, and after `SetColor()` or `CommitHex()`. Save on this one. `ColorChanged` is raised all through a drag. |
| `ColorField.Opened` | `EventArgs` | Raised after the picker opens. |
| `ColorField.Closed` | `EventArgs` | Raised after the picker closes. |
| `ColorPalette.SelectionChanged` | `SelectionChangedEventArgs` | Raised when the selection changes. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|ColorPicker`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `ColorField:error` | `ErrorText` is set. |
| `ColorField:has-helper` | `HelperText` or `ErrorText` is set. |
| `ColorField:has-label` | `Label` is set. |
| `ColorField:readonly` | `IsReadOnly` is true. |
| `ColorField:touch` | The last input was a finger. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDanger` | Border of the button in `ColorField:error`. |
| `MillworkBrushDangerText` | Text of the helper in `ColorField:error`. |
| `MillworkBrushFocusRing` | Line of the ring in `ColorSwatch:focus-visible`. |
| `MillworkBrushForeground` | Text of `ColorField`. |
| `MillworkBrushForegroundMuted` | Text of the label in `ColorField`; line of the icon in `ColorField`. |
| `MillworkBrushForegroundSubtle` | Text of the helper in `ColorField`. |
| `MillworkBrushOutline` | Border of `ColorField`. |
| `MillworkBrushOutlineStrong` | Border of the frame in `ColorPicker`; line of the ellipse in `ColorField`; line of the ellipse in `ColorSwatch`. |
| `MillworkBrushPopupBackground` | Background of the frame in `ColorField`. |
| `MillworkBrushPopupBorder` | Border of the frame in `ColorField`. |
| `MillworkBrushPrimary` | Line of the ring in `ColorSwatch:selected`. |
| `MillworkBorderThin` | Border thickness of `ColorField`; border thickness of the frame in `ColorField`. |
| `MillworkFontSizeMd` | Text size of `ColorField`. |
| `MillworkFontSizeSm` | Text size of the label in `ColorField`; text size of the helper in `ColorField`. |
| `MillworkRadiusLg` | Corners of the frame in `ColorField`. |
| `MillworkRadiusMd` | Corners of `ColorField`. |
