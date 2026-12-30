# RichTextEditor Class

A text editor with a formatting toolbar, keyboard shortcuts and a live preview.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class RichTextEditor : TemplatedControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [RichTextEditor](/csharp/rich-text-editor)

<!-- inherits Avalonia.Controls.Primitives.TemplatedControl -->

## Remarks

The document is a Markdown string. Typing, the caret, selection, undo and the clipboard come from Avalonia's TextBox. The formatting commands come from `MarkdownSyntax`, which you can also use without the editor.

## Constructors

| Name | Description |
| --- | --- |
| `RichTextEditor()` | Creates a `RichTextEditor`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. |
| `HelperTextProperty` | `StyledProperty<string?>` | Identifies the `HelperText` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |
| `MinLinesProperty` | `StyledProperty<int>` | Identifies the `MinLines` property. |
| `ModeProperty` | `StyledProperty<RichTextEditorMode>` | Identifies the `Mode` property. |
| `PlaceholderProperty` | `StyledProperty<string?>` | Identifies the `Placeholder` property. |
| `PreviewProperty` | `DirectProperty<RichTextEditor, Control?>` | Identifies the `Preview` property. |
| `ShowToolbarProperty` | `StyledProperty<bool>` | Identifies the `ShowToolbar` property. |
| `TextProperty` | `StyledProperty<string?>` | Identifies the `Text` property. |
| `ToolsProperty` | `StyledProperty<RichTextTools>` | Identifies the `Tools` property. |
| `WordCountProperty` | `DirectProperty<RichTextEditor, int>` | Identifies the `WordCount` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ErrorText` | `string?` | Validation message. Non-empty switches the appearance and replaces the helper text. |
| `HelperText` | `string?` | Guidance below it. Replaced by `ErrorText` when that is set. |
| `IsReadOnly` | `bool` | Stops editing without dimming the text, for a document someone may still want to read. |
| `Label` | `string?` | Caption above the editor. |
| `MinLines` | `int` | How many lines tall the editor starts. It grows past this with the content. The default is `6`. |
| `Mode` | [`RichTextEditorMode`](/csharp/rich-text-editor-mode) | Which panes are shown. Defaults to `Edit`. |
| `Placeholder` | `string?` | Watermark shown in an empty editor. |
| `Preview` | `Control?` | The rendered preview. Rebuilt shortly after typing stops. Read-only. |
| `ShowToolbar` | `bool` | The formatting toolbar. Shortcuts keep working when it is hidden. The default is `true`. |
| `Text` | `string?` | The markdown source. Binds two-way. |
| `Tools` | [`RichTextTools`](/csharp/rich-text-tools) | Which formatting buttons the toolbar offers. Defaults to `All`. |
| `WordCount` | `int` | Words in the source, for a character or word budget shown next to the editor. Read-only. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `ClearDocument()` | `bool` | Clears the document without replacing the text binding. |
| `FocusEditor()` | `bool` | Moves keyboard focus into the source editor when it is available. |
| `HasTool(RichTextTools)` | `bool` | Whether a given tool is switched on, for the template to bind each button's visibility. |
| `InsertLink(string?)` | `void` | Turns the selection into a link, leaving the caret where the URL goes. |
| `OnFormattingApplied()` <span class="kit-access">protected</span> | `void` | Raises `FormattingApplied`. |
| `OnPreviewRebuilt()` <span class="kit-access">protected</span> | `void` | Raises `PreviewRebuilt`. |
| `RefreshPreview()` | `void` | Rebuilds the preview immediately. |
| `SetMode(RichTextEditorMode)` | `bool` | Changes mode and reports whether it changed. |
| `ToggleBold()` | `void` | Applies bold to the selection, or removes it. |
| `ToggleBulletList()` | `void` | Makes the lines the selection touches a bullet list, or removes it. |
| `ToggleCode()` | `void` | Applies inline code to the selection, or removes it. |
| `ToggleHeading()` | `void` | Makes the lines the selection touches a heading, or removes it. |
| `ToggleItalic()` | `void` | Applies italic to the selection, or removes it. |
| `ToggleNumberedList()` | `void` | Makes the lines the selection touches a numbered list, or removes it. |
| `ToggleQuote()` | `void` | Makes the lines the selection touches a quote, or removes it. |
| `ToggleStrikethrough()` | `void` | Applies strikethrough to the selection, or removes it. |

::: details Declarations
```csharp
public bool ClearDocument();
public bool FocusEditor();
public bool HasTool(RichTextTools tool);
public void InsertLink(string? url = null);
protected virtual void OnFormattingApplied();
protected virtual void OnPreviewRebuilt();
public void RefreshPreview();
public bool SetMode(RichTextEditorMode mode);
public void ToggleBold();
public void ToggleBulletList();
public void ToggleCode();
public void ToggleHeading();
public void ToggleItalic();
public void ToggleNumberedList();
public void ToggleQuote();
public void ToggleStrikethrough();
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `FormattingApplied` | `EventArgs` | Raised after a formatting command changes the source. |
| `PreviewRebuilt` | `EventArgs` | Raised after the preview is rebuilt. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnFormattingApplied()` | Raises `FormattingApplied`. |
| `void OnPreviewRebuilt()` | Raises `PreviewRebuilt`. |

## See also

- [RichTextEditor component](/components/rich-text-editor)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
