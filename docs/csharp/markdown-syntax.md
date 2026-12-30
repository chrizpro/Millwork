# MarkdownSyntax Class

Applies and removes markdown syntax around a selection.

**Namespace:** `AvaloniaControls.Kit.Text`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public static class MarkdownSyntax
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [MarkdownSyntax](/csharp/markdown-syntax)

## Remarks

The methods work on a string and a selection, and need no control. They return the new text and where the selection should be. A selection outside the text is moved inside it, so the methods do not throw for one.

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `InsertLink(string?, int, int, string?)` <span class="kit-access">static</span> | [`MarkdownEdit`](/csharp/markdown-edit) | Turns the selection into a link. The selected text becomes the label, and with no URL yet the caret lands inside the empty parentheses, which is where the next thing typed belongs. |
| `ToggleOrderedList(string?, int, int)` <span class="kit-access">static</span> | [`MarkdownEdit`](/csharp/markdown-edit) | Numbers every line the selection touches, or removes the numbering when it is already there. |
| `TogglePrefix(string?, int, int, string)` <span class="kit-access">static</span> | [`MarkdownEdit`](/csharp/markdown-edit) | Puts `prefix` at the start of every line the selection touches, or removes it from all of them when every line already has it. |
| `ToggleWrap(string?, int, int, string)` <span class="kit-access">static</span> | [`MarkdownEdit`](/csharp/markdown-edit) | Wraps the selection in `marker`, or unwraps it if it is already wrapped. |

::: details Declarations
```csharp
public static MarkdownEdit InsertLink(string? text, int start, int length, string? url = null);
public static MarkdownEdit ToggleOrderedList(string? text, int start, int length);
public static MarkdownEdit TogglePrefix(string? text, int start, int length, string prefix);
public static MarkdownEdit ToggleWrap(string? text, int start, int length, string marker);
```
:::

## See also

- [AvaloniaControls.Kit.Text namespace](/csharp/namespaces/text)
