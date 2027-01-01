# Text Area

## Overview

A field for text of several lines, such as a note or a description. For formatted text, use a
[Rich Text Editor](/components/rich-text-editor).

## Examples

### Basic use

```xml
<mw:TextArea Label="Release notes" Text="{Binding Notes}" HelperText="Visible to your team" />
```

<Example example="text-area" poster="/snapshots/fig-text-area-light.png" posterDark="/snapshots/fig-text-area-dark.png" :height="360" caption="TextArea keeps Avalonia's native multiline editing, selection, and input-method behavior." />

### Look and errors

```xml
<!-- Filled, with a watermark and no label text above it. -->
<mw:TextArea Variant="Filled" Watermark="What could be better?" Text="{Binding Feedback}" />

<!-- Validation works exactly as it does on TextField. -->
<mw:TextArea Label="Description" Text="{Binding Description}" ErrorText="{Binding DescriptionError}" />
```

Label, helper text, errors, sizes, variants and the character count work as in a [Text Field](/components/text-field).

## Usage notes

- <kbd>Enter</kbd> starts a new line, so a text area is not submitted with it.
- **To let it grow with the text**, set `AutoSize="True"`. It starts at `MinRows` lines and scrolls after `MaxRows`. Otherwise, give
  it a `Height` that shows how much text you expect.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`TextArea`](/csharp/text-area) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AutoSize` | `bool` | `false` | Grows with the text, from `MinRows` to `MaxRows` lines, and scrolls after that. Off, the area keeps the height it is given. |
| `CharacterCountText` | `string` | — | The counter text, such as "17 / 80". <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ErrorText` | `string?` | `null` | Validation text which replaces HelperText. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `HelperText` | `string?` | `null` | Supporting text displayed below the surface unless an error is present. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsClearable` | `bool` | `false` | Shows a clear action while text is present. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsRequired` | `bool` | `false` | Shows a required marker. Use Form validation to enforce required input. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Label` | `string?` | `null` | Caption displayed above the entry surface. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `LeadingContent` | `object?` | `null` | Content before the editor, such as a search icon or currency symbol. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `LeadingContentTemplate` | `IDataTemplate?` | `null` | How the content at the start is drawn. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `MaxRows` | `int` | `10` | Most lines shown while `AutoSize` is on, before the text scrolls. Ten by default. |
| `MinRows` | `int` | `3` | Fewest lines shown while `AutoSize` is on. Three by default. |
| `RequiredMarker` | `string` | `"*"` | The mark after the label of a required field. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ReserveHelperSpace` | `bool` | `false` | Retains a supporting-text row to prevent validation layout jumps. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ShowCharacterCount` | `bool` | `false` | Shows the length against `MaxLength` under the field. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Shared control size ramp. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `SubmitOnEnter` | `bool` | `false` | Whether Enter invokes Submit instead of being ignored. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Text` | `string?` | `null` | The text in the field. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [TextBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TextBox))</span> |
| `TrailingContent` | `object?` | `null` | Content after the editor. Action controls retain their own keyboard focus. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `TrailingContentTemplate` | `IDataTemplate?` | `null` | How the content at the end is drawn. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Variant` | [`FieldVariant`](/csharp/field-variant) | `Outlined` | Outlined or filled treatment. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearText()` | `bool` | Clears the current text. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `SetText(string? text)` | `void` | Replaces the text without replacing an existing binding. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Submit()` | `bool` | Commits the current text as an intent. Returns false when disabled or read-only. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `TextCleared` | `EventArgs` | Raised after non-empty text is cleared through ClearText. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Submitted` | `EventArgs` | Raised when Submit is invoked. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `TextChanged` | `TextChangedEventArgs` | Raised as the text changes. <span class="millwork-from millwork-from--avalonia">(Inherited from [TextBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TextBox))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|TextArea`. A name with a colon is a state: add it to the type, as in `mw|TextArea:clearable`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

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
| `:multiline` | Always. It tells a text area from a text field. |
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
