# MarkdownEdit Struct

The result of a formatting command: new text, and where the selection should land.

**Namespace:** `AvaloniaControls.Kit.Text`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public readonly record struct MarkdownEdit
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [MarkdownEdit](/csharp/markdown-edit)

## Constructors

| Name | Description |
| --- | --- |
| `MarkdownEdit(string, int, int)` | The result of a formatting command: new text, and where the selection should land. |

::: details Declarations
```csharp
public MarkdownEdit(string Text, int SelectionStart, int SelectionLength);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `SelectionLength` | `int` | How many characters are selected after the edit. |
| `SelectionStart` | `int` | Where the selection starts after the edit. |
| `Text` | `string` | The text after the edit. |

## See also

- [RichTextEditor component](/components/rich-text-editor)
- [AvaloniaControls.Kit.Text namespace](/csharp/namespaces/text)
