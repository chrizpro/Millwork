# Search Bar

## Overview

A field for searching, with a button that clears it. <kbd>Enter</kbd> starts the search.

To suggest matches while people type, use an [Autocomplete](/components/autocomplete). To find commands in your app, use
a [Command Palette](/components/command-palette).

## Examples

### Basic use

```xml
<mw:SearchBar Watermark="Search projects" Text="{Binding Query}" />
```

<Example example="search-bar" poster="/snapshots/fig-search-bar-light.png" posterDark="/snapshots/fig-search-bar-dark.png" :height="360" caption="SearchBar is independently demoable and retains native text editing behavior." />

### While typing, or on Enter

```xml
<!-- Live filtering: the query is the text. -->
<mw:SearchBar Watermark="Filter" Size="Small" Text="{Binding Filter}" />

<!-- An explicit search on Enter. -->
<mw:SearchBar Watermark="Search messages" Size="Large" Submitted="OnSearchSubmitted" />
```

Bind `Text` to filter while people type. When a search takes time, handle `Submitted`, which is raised by <kbd>Enter</kbd>.

## Usage notes

- `Small` fits a toolbar. `Large` fits the top of a phone screen.
- To search a [Data Grid](/components/data-grid#sorting-and-search), bind its `FilterText` to the same property.
- It is a [Text Field](/components/text-field), so label, helper text and variants work the same.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`SearchBar`](/csharp/search-bar) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CharacterCountText` | `string` | — | The counter text, such as "17 / 80". <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ErrorText` | `string?` | `null` | Validation text which replaces HelperText. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `HelperText` | `string?` | `null` | Supporting text displayed below the surface unless an error is present. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsClearable` | `bool` | `true` | Shows a clear action while text is present. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `IsRequired` | `bool` | `false` | Shows a required marker. Use Form validation to enforce required input. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Label` | `string?` | `null` | Caption displayed above the entry surface. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `LeadingContent` | `object?` | `null` | Content before the editor, such as a search icon or currency symbol. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `LeadingContentTemplate` | `IDataTemplate?` | `null` | How the content at the start is drawn. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `RequiredMarker` | `string` | `"*"` | The mark after the label of a required field. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ReserveHelperSpace` | `bool` | `false` | Retains a supporting-text row to prevent validation layout jumps. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `ShowCharacterCount` | `bool` | `false` | Shows the length against `MaxLength` under the field. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Shared control size ramp. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
| `SubmitOnEnter` | `bool` | `true` | Whether Enter invokes Submit instead of being ignored. <span class="millwork-from">(Inherited from [TextField](/csharp/text-field))</span> |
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

Style the control through its type, `mw|SearchBar`. A name with a colon is a state: add it to the type, as in `mw|SearchBar:clearable`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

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
| `:search` | Always. It tells a search bar from a text field. |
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
| `MillworkBrushSurfaceVariant` | Background. |
| `MillworkBorderThin` | Border thickness. |
| `MillworkControlHeightLg` | Minimum height in `:large`. |
| `MillworkControlHeightMd` | Minimum height. |
| `MillworkControlHeightSm` | Minimum height in `:small`. |
| `MillworkFontSizeLg` | Text size in `:large`. |
| `MillworkFontSizeMd` | Text size. |
| `MillworkFontSizeSm` | Text size of the label; text size of the required; text size of the helper; text size of the counter; and 2 more. |
| `MillworkRadiusMd` | Corners. |
| `MillworkTouchTargetMin` | Touch min height. |
