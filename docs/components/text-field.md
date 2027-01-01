# Text Field

## Overview

A field for one line of text, with a label, helper text and an error message. It can also be a password field, count
characters, and format a phone number while people type.

For several lines, use a [Text Area](/components/text-area). There are also fields for a
[number](/components/numeric-field), a [date](/components/date-time-field), a [code](/components/otp-field) and a
[search](/components/search-bar).

## Examples

### Basic use

```xml
<mw:TextField Label="Name" Text="{Binding Name}" HelperText="Shown to your team" IsClearable="True" />
```

<Example example="text-field" poster="/snapshots/fig-text-field-variants-light.png" posterDark="/snapshots/fig-text-field-variants-dark.png" :height="360" caption="The same native editing, selection, IME and keyboard behavior is retained from Avalonia TextBox." />

`Text` binds two-way. `Watermark` is the gray text in an empty field. It disappears when people type, so do not use it as the label.
`IsClearable` adds a button that empties the field.

### Errors

<Figure src="/snapshots/fig-text-field-validation-light.png" dark="/snapshots/fig-text-field-validation-dark.png" alt="A field in its error state beside a disabled field" />

```xml
<mw:TextField Label="Email"
              Text="{Binding Email}"
              HelperText="We never share it"
              ErrorText="{Binding EmailError}" />
```

When `ErrorText` has a value, the field turns red and shows it in place of the helper text. You can also leave this to a rule:

```xml
<mw:TextField Label="Email" mw:Validation.Rule="required|email" />
```

See [Validation](/validation/) for the rules, and for forms.

### Without a box

<Figure src="/snapshots/fig-text-field-flushed-light.png" dark="/snapshots/fig-text-field-flushed-dark.png" alt="Flushed text fields: empty, with a value, with helper text, with an error, a password field and a dropdown, each with only a line under the text" />

```xml
<mw:TextField Label="Name" Variant="Flushed" Text="{Binding Name}" />
```

`Variant` is `Outlined`, `Filled` or `Flushed`. A flushed field has only a line under the text. Use it inside a card or a
table, where a box would be too much. The other fields and the [Dropdown](/components/dropdown) have it too.

### Sizes

<Figure src="/snapshots/fig-text-field-sizes-light.png" dark="/snapshots/fig-text-field-sizes-dark.png" alt="Small, medium and large text fields" />

`Size` is `Small`, `Medium` or `Large`. On touch screens all sizes are at least 44 pixels tall.

### Password

<Example example="password-field" poster="/snapshots/fig-password-field-light.png" posterDark="/snapshots/fig-password-field-dark.png" :height="360" caption="Hidden, revealed, rejected and the filled treatment. Press Show to reveal the text." />

```xml
<mw:TextField Label="Password" IsPassword="True" Text="{Binding Password}" />
```

`IsPassword` hides the text and keeps it from being copied. A button at the end shows it again, so that people can check what they
typed. To use a checkbox of your own, turn the button off:

```xml
<mw:TextField Label="Password" IsPassword="True" ShowRevealButton="False"
              Text="{Binding Password}" IsPasswordRevealed="{Binding ShowPassword}" />
<mw:CheckBox Content="Show password" IsChecked="{Binding ShowPassword}" />
```

To ask for the same password twice, use the `matches` rule on the second field:
`mw:Validation.Rule="required|matches:Password"`.

### Character count

<Figure src="/snapshots/fig-text-field-extras-light.png" dark="/snapshots/fig-text-field-extras-dark.png" alt="Text fields with a character counter, one over its limit in red, and masked phone and card number fields" />

```xml
<mw:TextField Label="Bio" MaxLength="80" ShowCharacterCount="True" />
```

`ShowCharacterCount` shows "17 / 80" when `MaxLength` is set.

### Mask

```xml
<mw:TextField Label="Phone" Mask="(000) 000-0000" />
```

`Mask` formats the text while people type. `0` is a digit, `A` is a letter and `*` is either. Other characters are filled
in. `Text` has the formatted text, "(555) 123-4567", and `UnmaskedText` only what people typed, "5551234567".

## Usage notes

- **To act on <kbd>Enter</kbd>**, set `SubmitOnEnter="True"` and handle `Submitted`.
- **To keep the form from jumping** when an error appears, set `ReserveHelperSpace="True"`.
- `IsRequired` only draws the mark beside the label. Add the `required` rule to check it.
- `LeadingContent` and `TrailingContent` put an icon or a unit inside the field.
- To make a field for a type of your own, see [Make a field of your own](/csharp/own-field).

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`TextField`](/csharp/text-field) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CharacterCountText` | `string` | — | The counter text, such as "17 / 80". |
| `ErrorText` | `string?` | `null` | Validation text which replaces HelperText. |
| `HelperText` | `string?` | `null` | Supporting text displayed below the surface unless an error is present. |
| `IsClearable` | `bool` | `false` | Shows a clear action while text is present. |
| `IsPassword` | `bool` | `false` | Masks the text as dots and adds a Show and Hide button. The text cannot be copied out. |
| `IsPasswordRevealed` | `bool` | `false` | Whether a password field shows its text instead of masking it. Binds two-way. |
| `IsRequired` | `bool` | `false` | Shows a required marker. Use Form validation to enforce required input. |
| `Label` | `string?` | `null` | Caption displayed above the entry surface. |
| `LeadingContent` | `object?` | `null` | Content before the editor, such as a search icon or currency symbol. |
| `LeadingContentTemplate` | `IDataTemplate?` | `null` | How the content at the start is drawn. |
| `Mask` | `string?` | `null` | Input pattern: `0` digit, `A` letter, `*` letter or digit, anything else literal. |
| `RequiredMarker` | `string` | `"*"` | The mark after the label of a required field. |
| `ReserveHelperSpace` | `bool` | `false` | Retains a supporting-text row to prevent validation layout jumps. |
| `ShowCharacterCount` | `bool` | `false` | Shows the length against `MaxLength` under the field. |
| `ShowRevealButton` | `bool` | `true` | Shows the Show and Hide button in a password field. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Shared control size ramp. |
| `SubmitOnEnter` | `bool` | `false` | Whether Enter invokes Submit instead of being ignored. |
| `Text` | `string?` | `null` | The text in the field. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [TextBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TextBox))</span> |
| `TrailingContent` | `object?` | `null` | Content after the editor. Action controls retain their own keyboard focus. |
| `TrailingContentTemplate` | `IDataTemplate?` | `null` | How the content at the end is drawn. |
| `UnmaskedText` | `string` | — | The text without the mask's literal characters. |
| `Variant` | [`FieldVariant`](/csharp/field-variant) | `Outlined` | Outlined, filled, or flushed: a line under the text and nothing else. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearText()` | `bool` | Clears the current text. |
| `Conceal()` | `bool` | Masks the password text. |
| `Reveal()` | `bool` | Shows the password text. |
| `SetText(string? text)` | `void` | Replaces the text without replacing an existing binding. |
| `Submit()` | `bool` | Commits the current text as an intent. Returns false when disabled or read-only. |
| `ToggleReveal()` | `bool` | Toggles a password field between masked and revealed. False when it is not a password field. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `TextCleared` | `EventArgs` | Raised after non-empty text is cleared through ClearText. |
| `Submitted` | `EventArgs` | Raised when Submit is invoked. |
| `TextChanged` | `TextChangedEventArgs` | Raised as the text changes. <span class="millwork-from millwork-from--avalonia">(Inherited from [TextBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TextBox))</span> |
| `RevealChanged` | `EventArgs` | Raised after a password field's reveal state changes. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|TextField`. A name with a colon is a state: add it to the type, as in `mw|TextField:clearable`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `:show-count`, `:over-limit` | Pseudo-classes for the character counter. |
| `MillworkBrushPrimaryText` | The Show and Hide button of a password field. |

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
