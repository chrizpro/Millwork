# Rich Text Editor

Part of [Extensions](/extensions/). It is currently included in `Millwork`; a NuGet package of its own is planned.

## Overview

An editor for formatted text, with a toolbar and a live preview. The text is Markdown, a plain `string` that you can store
anywhere.

People see the Markdown they type, and the formatted result beside it. It is not an editor like Word, where the text
itself turns bold as you type: see [What this is not](#what-this-is-not). For text without formatting, use a
[Text Area](/components/text-area).

## Examples

### Basic use

```xml
<mw:RichTextEditor Label="Release notes"
                   Text="{Binding Notes}"
                   Mode="Split"
                   HelperText="Markdown. Ctrl+B, Ctrl+I and Ctrl+K." />
```

### Editing

<Example
  example="editor-editing"
  poster="/snapshots/editor-tools-light.png"
  posterDark="/snapshots/editor-tools-dark.png"
  :height="680"
  caption="Select a word, press B, then press it again." />

A button formats the selected text, or the word at the caret when nothing is selected. Pressing it again removes the formatting.

| Shortcut | Does |
| --- | --- |
| `Ctrl` + `B` | Bold |
| `Ctrl` + `I` | Italic |
| `Ctrl` + `K` | Link, leaving the caret where the URL goes |

The shortcuts also work without the toolbar.

### Editor and preview

<Example
  example="editor-modes"
  poster="/snapshots/editor-modes-light.png"
  posterDark="/snapshots/editor-modes-dark.png"
  :height="620" />

| `Mode` | Shows |
| --- | --- |
| `Split` | Source and preview side by side. **The default.** |
| `Edit` | The source only, for a field where the markdown itself is the point. |
| `Preview` | The rendered result only — useful with `IsReadOnly` for showing a stored document. |

Below 620 pixels, `Split` puts the preview under the editor. The preview follows shortly after people stop typing.

### Choosing the tools

<Example
  example="editor-tools"
  poster="/snapshots/editor-tools-light.png"
  posterDark="/snapshots/editor-tools-dark.png"
  :height="620"
  caption="A comment box does not need a heading button." />

```xml
<!-- A comment box: inline formatting only -->
<mw:RichTextEditor Tools="Bold,Italic,Code,Link" Text="{Binding Comment}" />

<!-- No toolbar at all. The shortcuts still work. -->
<mw:RichTextEditor Tools="None" Text="{Binding Comment}" />
```

`Tools` lists the buttons to show. A comment box, for example, rarely needs headings.

### What the preview shows

| Supported | Not supported |
| --- | --- |
| Headings `#` to `######` | Tables |
| `**bold**`, `*italic*`, `_italic_` | Nested lists |
| `~~strikethrough~~`, `` `code` `` | Footnotes, task lists |
| `> quotes` | Inline HTML |
| `- bullets`, `1. numbered` | Images |
| Fenced code blocks | Reference-style links |

Links are drawn but do not open. To show Markdown that this preview does not support, bind `Text` to a viewer of your own and set
`Mode="Edit"`.

### Formatting from your own code

The editor has a method for each button, such as `ToggleBold()` and `InsertLink()`. `MarkdownSyntax` does the same on a
plain string, for a text box of your own:

```csharp
var edit = MarkdownSyntax.ToggleWrap(text, selectionStart, selectionLength, "**");
Text = edit.Text;
// edit.SelectionStart / edit.SelectionLength say where the caret should land
```

## Usage notes

- **To show a stored text without editing**, set `Mode="Preview"`.
- **To limit the length**, show `WordCount` beside the editor and check it when people save.
- **To react after formatting**, handle `FormattingApplied`. `PreviewRebuilt` tells you that the preview is up to date.

### What this is not

It does not hide the Markdown. Pressing **B** puts `**` around the word, and the word turns bold in the preview. An editor where the text
itself is formatted needs a document model, and its own caret, selection, undo and input methods. This one takes those from
Avalonia's `TextBox`, so they work the same on every platform.

If the people who use your app should never see Markdown, this is the wrong control.

### Platform notes

<div class="millwork-platforms">
  <div class="millwork-platform">
    <span class="millwork-platform__name">Desktop</span>
    <span>Where <code>Mode="Split"</code> earns its place. Full keyboard editing, undo and clipboard come from the underlying <code>TextBox</code>.</span>
  </div>
  <div class="millwork-platform">
    <span class="millwork-platform__name">Mobile</span>
    <span>The toolbar buttons grow to the 44px floor on touch, and a split editor stacks into two rows rather than two half-width columns. On a phone with the keyboard up there is room for one pane, so <code>Mode="Edit"</code> is worth setting explicitly there. See <a href="./../guide/adaptive">the adaptive axis</a>.</span>
  </div>
</div>

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`RichTextEditor`](/csharp/rich-text-editor) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ErrorText` | `string?` | `null` | Validation message. Non-empty switches the appearance and replaces HelperText. |
| `HelperText` | `string?` | `null` | Guidance below it. |
| `IsReadOnly` | `bool` | `false` | Stops editing without dimming the text. Formatting commands become no-ops. |
| `Label` | `string?` | `null` | Caption above the editor. |
| `MinLines` | `int` | `6` | How many lines tall the editor starts. It grows with the content. |
| `Mode` | [`RichTextEditorMode`](/csharp/rich-text-editor-mode) | `Split` | Split, Edit or Preview. Split stacks into two rows below 620px. |
| `Placeholder` | `string?` | `null` | Watermark shown in an empty editor. |
| `Preview` | `Control?` | `—` | Read-only. The rendered preview, rebuilt shortly after typing stops. |
| `ShowToolbar` | `bool` | `true` | The toolbar. Shortcuts work without it. |
| `Text` | `string?` | `null` | The markdown source. Binds two-way. |
| `Tools` | [`RichTextTools`](/csharp/rich-text-tools) | `All` | Flags — which toolbar buttons to offer. None hides the toolbar and keeps the shortcuts. |
| `WordCount` | `int` | `—` | Read-only. Words in the source, for a budget shown beside the editor. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearDocument()` | `bool` | Clears the document without replacing the text binding. |
| `FocusEditor()` | `bool` | Moves keyboard focus into the source editor when it is available. |
| `HasTool(RichTextTools tool)` | `bool` | Whether a given tool is switched on, for the template to bind each button's visibility. |
| `InsertLink(string? url = null)` | `void` | Turns the selection into a link, leaving the caret where the URL goes. |
| `RefreshPreview()` | `void` | Rebuilds the preview immediately. |
| `SetMode(RichTextEditorMode mode)` | `bool` | Changes mode and reports whether it changed. |
| `ToggleBold()` | `void` | Applies bold to the selection, or removes it. |
| `ToggleBulletList()` | `void` | Makes the lines the selection touches a bullet list, or removes it. |
| `ToggleCode()` | `void` | Applies inline code to the selection, or removes it. |
| `ToggleHeading()` | `void` | Makes the lines the selection touches a heading, or removes it. |
| `ToggleItalic()` | `void` | Applies italic to the selection, or removes it. |
| `ToggleNumberedList()` | `void` | Makes the lines the selection touches a numbered list, or removes it. |
| `ToggleQuote()` | `void` | Makes the lines the selection touches a quote, or removes it. |
| `ToggleStrikethrough()` | `void` | Applies strikethrough to the selection, or removes it. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `FormattingApplied` | `EventArgs` | Raised after a formatting command changes the source. |
| `PreviewRebuilt` | `EventArgs` | Raised after the preview is rebuilt. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|RichTextEditor`. A name with a colon is a state: add it to the type, as in `mw|RichTextEditor:error`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `MillworkEditorToolTheme` | A toolbar button. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:error` | `ErrorText` is set. |
| `:has-helper` | `HelperText` or `ErrorText` is set. |
| `:has-label` | `Label` is set. |
| `:mode-edit`, `:mode-preview`, `:mode-split` | `Mode` has this value. |
| `:pointer` | The last input was a mouse or a pen. |
| `:stacked` | The editor and the preview are above each other, because there is no room side by side. |
| `:toolbar` | The toolbar is shown and has tools. |
| `:touch` | The last input was a finger. |
| `:width-compact` | The window is 600 wide or less. |
| `:width-expanded` | The window is wider than 1024. |
| `:width-medium` | The window is between 600 and 1024 wide. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDanger` | Border of the frame in `:error`. |
| `MillworkBrushDangerText` | Text of the helper in `:error`; text of the label in `:error`. |
| `MillworkBrushForeground` | Text. |
| `MillworkBrushForegroundMuted` | Text of the label. |
| `MillworkBrushForegroundSubtle` | Text of the helper. |
| `MillworkBrushOutline` | Border; border of the toolbar; background of the divider. |
| `MillworkBrushSurfaceRaised` | Background. |
| `MillworkBrushSurfaceSunken` | Background of the toolbar. |
| `MillworkBorderThin` | Border thickness. |
| `MillworkFontSizeMd` | Text size. |
| `MillworkFontSizeSm` | Text size of the label; text size of the editor; text size of the helper. |
| `MillworkRadiusMd` | Corners. |
| `MillworkTouchTargetMin` | Width of the bold in `:touch`; height of the bold in `:touch`; width of the italic in `:touch`; height of the italic in `:touch`; and 14 more. |
