# Numeric Field

## Overview

A field for a number, between a minimum and a maximum. It can have minus and plus buttons.

When the exact number matters less than the feel of it, such as a volume, use a [Slider](/components/slider). For numbers that are really text,
such as a phone number or a card number, use a [Text Field](/components/text-field) with a `Mask`.

## Examples

### Basic use

```xml
<mw:NumericField Label="Quantity" Value="{Binding Quantity}" Minimum="1" Maximum="10" />
```

<Example example="numeric-field" poster="/snapshots/fig-numeric-field-light.png" posterDark="/snapshots/fig-numeric-field-dark.png" :height="620" />

`Value` binds two-way and stays between `Minimum` and `Maximum`. These are 0 and 100 unless you change them. When the value can be
higher, write `Maximum` before `Value` in XAML, because each is applied in turn.

### Format

```xml
<mw:NumericField Label="Budget" Maximum="100000" FormatString="N0" Value="{Binding Budget}" />
<mw:NumericField Label="Tax rate" FormatString="0.0" Variant="Filled" Value="{Binding TaxRate}" />
```

`FormatString` is how the number is written when people leave the field. Use a format that can be read back, such as `N2`. Put a currency or a unit beside the
number with `LeadingContent` or `TrailingContent`.

`DecimalPlaces` rounds the value itself. `Culture` sets the decimal separator, and is otherwise that of the system.

### Minus and plus buttons

<Example example="numeric-field-stepper" poster="/snapshots/fig-numeric-field-stepper-light.png" posterDark="/snapshots/fig-numeric-field-stepper-dark.png" :height="600" caption="A counter with typing turned off, and a field that can be typed or stepped." />

```xml
<!-- A counter: only the buttons and arrow keys change it -->
<mw:NumericField ShowStepButtons="True" IsTextEditable="False"
                 Minimum="1" Maximum="8" Value="{Binding Guests}" />

<!-- Step buttons on a field you can still type into -->
<mw:NumericField Label="Quantity" ShowStepButtons="True" Step="0.5" FormatString="0.0"
                 Value="{Binding Quantity}" />
```

The buttons change the value by `Step`, and disable themselves at the limits. With `IsTextEditable="False"` you get a small
counter, for guests or copies. The buttons take the place of `LeadingContent` and `TrailingContent`.

### When the value changes

```xml
<mw:NumericField Label="Amount" Minimum="-1000" Maximum="1000"
                 UpdateTrigger="LostFocus" DecimalPlaces="2"
                 Step="0.25" LargeStep="10" FormatString="N2" />
```

By default `Value` follows each key press. With `UpdateTrigger="LostFocus"` it changes when people leave the field or press
<kbd>Enter</kbd>. With `Explicit`, it changes on <kbd>Enter</kbd> or when you call `CommitText()`.

Text that is not a number stays in the field, so that people can correct it, and `ParseFailed` is raised. `Value` keeps the last
good number.

## Usage notes

- <kbd>↑</kbd> and <kbd>↓</kbd> change the value by `Step`, and with <kbd>Shift</kbd> by `LargeStep`. <kbd>Page Up</kbd> and <kbd>Page Down</kbd> do the same as with <kbd>Shift</kbd>. Turn this off with
  `IsSpinEnabled="False"`.
- **To use the mouse wheel**, set `AllowMouseWheel="True"`. It works while the field has focus.
- **To refuse some values**, set `CanChangeValue`, or handle `ValueChanging` and set `e.Cancel`. Both apply to the buttons and to
  changes from code.
- Label, helper text, error, size and variant work as in a [Text Field](/components/text-field).

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`NumericField`](/csharp/numeric-field) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AllowMouseWheel` | `bool` | `false` | Allows wheel stepping while focused, enabled, editable, and spin-enabled. False leaves wheel events to scrolling. |
| `CanChangeValue` | `Func<double, bool>?` | `null` | Decides whether a method or a step button can set a value. |
| `CharacterCountText` | `string` | — | The counter text, such as "17 / 80". <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Culture` | `CultureInfo?` | `null` | Parsing/formatting override; null uses CurrentCulture. |
| `DecimalPlaces` | `int` | `-1` | Rounding precision clamped to -1–15; -1 disables rounding. |
| `ErrorText` | `string?` | `null` | Validation text which replaces HelperText. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `FormatString` | `string` | `"0.##"` | Standard numeric format used when synchronizing Value into text. |
| `HelperText` | `string?` | `null` | Supporting text displayed below the surface unless an error is present. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsClearable` | `bool` | `false` | Shows a clear action while text is present. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsEnabled` | `bool` | `true` | Enables interaction and numeric intents. <span class="millwork-from millwork-from--avalonia">(Inherited from [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement))</span> |
| `IsReadOnly` | `bool` | `false` | Prevents editing and numeric intents. <span class="millwork-from millwork-from--avalonia">(Inherited from [TextBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TextBox))</span> |
| `IsRequired` | `bool` | `false` | Shows a required marker. Use Form validation to enforce required input. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsSpinEnabled` | `bool` | `true` | Enables keyboard arrow stepping. |
| `IsTextEditable` | `bool` | `true` | Whether the number can be typed. Turn it off with `ShowStepButtons` for a counter. |
| `Label` | `string?` | `null` | Caption displayed above the entry surface. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `LargeStep` | `double` | `10` | Step of Shift+Up/Down and of Page Up/Down, finite and positive. |
| `LeadingContent` | `object?` | `null` | Content before the editor, such as a search icon or currency symbol. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `LeadingContentTemplate` | `IDataTemplate?` | `null` | How the content at the start is drawn. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Maximum` | `double` | `100` | Largest accepted value. |
| `Minimum` | `double` | `0` | Smallest accepted value. |
| `RequiredMarker` | `string` | `"*"` | The mark after the label of a required field. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ReserveHelperSpace` | `bool` | `false` | Retains a supporting-text row to prevent validation layout jumps. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ShowCharacterCount` | `bool` | `false` | Shows the length against `MaxLength` under the field. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ShowStepButtons` | `bool` | `false` | Shows a minus button before the number and a plus button after it. They replace any leading and trailing content. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Shared control size ramp. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Step` | `double` | `1` | How much the arrow keys, the step buttons, `Increase()` and `Decrease()` change the value. |
| `SubmitOnEnter` | `bool` | `false` | Whether Enter also invokes Submit and its Submitted event; Enter always attempts a numeric commit. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Text` | `string?` | `"0"` | What is typed in the field, before it is read as a number. <span class="millwork-from millwork-from--avalonia">(Inherited from [TextBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TextBox))</span> |
| `TrailingContent` | `object?` | `null` | Content after the editor. Action controls retain their own keyboard focus. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `TrailingContentTemplate` | `IDataTemplate?` | `null` | How the content at the end is drawn. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `UpdateTrigger` | [`NumericUpdateTrigger`](/csharp/numeric-update-trigger) | `PropertyChanged` | PropertyChanged, LostFocus, or Explicit text commits. |
| `Value` | `double` | `0` | Two-way numeric value, constrained to Minimum through Maximum. |
| `Variant` | [`FieldVariant`](/csharp/field-variant) | `Outlined` | Outlined or filled treatment. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearText()` | `bool` | Clears the current text. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `CommitText()` | `bool` | Parses and commits the current text. |
| `Decrease()` | `bool` | Subtracts Step. |
| `Increase()` | `bool` | Adds Step. |
| `SetNumericValue(double value)` | `bool` | Requests a bounded value while preserving the binding. |
| `SetText(string? text)` | `void` | Replaces the text without replacing an existing binding. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Submit()` | `bool` | Commits the current text as an intent. Returns false when disabled or read-only. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `ValueChanging` | [`NumericValueChangingEventArgs`](/csharp/numeric-value-changing-event-args) | Raised before a method or a step button changes the value. Set Cancel to keep the old one. |
| `ParseFailed` | `EventArgs` | Raised when submitted text cannot be parsed in the current culture. |
| `ValueCommitted` | `EventArgs` | Raised once when a change is finished: on <kbd>Enter</kbd> or on leaving the field after typing, and after a step or a method changes the value. `Value` itself follows each keystroke. |
| `TextCleared` | `EventArgs` | Raised after non-empty text is cleared through ClearText. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Submitted` | `EventArgs` | Raised when Submit is invoked. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `TextChanged` | `TextChangedEventArgs` | Raised as the text changes. <span class="millwork-from millwork-from--avalonia">(Inherited from [TextBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TextBox))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|NumericField`. A name with a colon is a state: add it to the type, as in `mw|NumericField:clearable`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:clearable` | `IsClearable` is true and there is something to clear. |
| `:error` | `ErrorText` is set. |
| `:field-filled`, `:field-flushed`, `:field-outlined` | `Variant` has this value. |
| `:has-helper` | `HelperText` or `ErrorText` is set. |
| `:has-label` | `Label` is set. |
| `:has-text` | `Text` is set. |
| `:large`, `:medium`, `:small` | `Size` has this value. |
| `:over-limit` | The text is as long as `MaxLength` allows. |
| `:password` | `IsPassword` is true. |
| `:reveal-button` | It is a password field and `ShowRevealButton` is true. |
| `:revealed` | It is a password field and the password is shown. |
| `:show-count` | `ShowCharacterCount` is true. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDanger` | Border of the field in `:error`, `:field-flushed:error`. |
| `MillworkBrushDangerText` | Text of the required; text of the counter in `:show-count:over-limit`; text of the helper in `:error`. |
| `MillworkBrushDisabledForeground` | Text in `:disabled`. |
| `MillworkBrushFocusRing` | Border of the field in `:focus-visible`, `:field-flushed:focus-visible`. |
| `MillworkBrushForeground` | Text. |
| `MillworkBrushForegroundMuted` | Text of the label. |
| `MillworkBrushForegroundSubtle` | Text of the helper; text of the counter; text of the watermark; border of the field in `:field-flushed:pointerover`. |
| `MillworkBrushOutline` | Border. |
| `MillworkBrushOutlineStrong` | Border in `:field-flushed`. |
| `MillworkBrushPrimaryText` | Text of the reveal button. |
| `MillworkBrushSurfaceVariant` | Background in `:field-filled`. |
| `MillworkBorderThin` | Border thickness. |
| `MillworkControlHeightLg` | Minimum height in `:large`. |
| `MillworkControlHeightMd` | Minimum height. |
| `MillworkControlHeightSm` | Minimum height in `:small`. |
| `MillworkFontSizeLg` | Text size in `:large`. |
| `MillworkFontSizeMd` | Text size. |
| `MillworkFontSizeSm` | Text size of the label; text size of the required; text size of the helper; text size of the counter; and 2 more. |
| `MillworkRadiusMd` | Corners. |
| `MillworkTouchTargetMin` | Touch min height. |
