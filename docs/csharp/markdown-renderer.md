# MarkdownRenderer Class

Turns a subset of markdown into Avalonia controls for the editor's preview.

**Namespace:** `AvaloniaControls.Kit.Text`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public static class MarkdownRenderer
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [MarkdownRenderer](/csharp/markdown-renderer)

## Remarks

Supports headings, bold, italic, code, strikethrough, links, quotes, bullet and numbered lists, and fenced code. Tables, footnotes, nested lists and HTML are shown as plain text. Colors and sizes follow the theme.

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Render(string?, StyledElement)` <span class="kit-access">static</span> | `Control` | Builds the preview for `markdown`, themed from `host`. |

::: details Declarations
```csharp
public static Control Render(string? markdown, StyledElement host);
```
:::

## See also

- [AvaloniaControls.Kit.Text namespace](/csharp/namespaces/text)
