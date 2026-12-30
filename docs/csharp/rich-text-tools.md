# RichTextTools Enum

Which formatting buttons a `RichTextEditor` offers.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum RichTextTools
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [RichTextTools](/csharp/rich-text-tools)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new RichTextEditor { Tools = RichTextTools.None };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `None` | 0 | No toolbar. The keyboard shortcuts still work. |
| `Bold` | 1 | Bold, from Ctrl+B. |
| `Italic` | 2 | Italic, from Ctrl+I. |
| `Strikethrough` | 4 | Text with a line through it. |
| `Code` | 8 | Inline code. |
| `Heading` | 16 | Second-level heading on the lines the selection touches. |
| `Quote` | 32 | Block quote. |
| `BulletList` | 64 | A list with bullets. |
| `NumberedList` | 128 | A list with numbers. |
| `Link` | 256 | Link, from Ctrl+K. |
| `All` | 511 | Everything. The default. |

## Used by

- [`RichTextEditor.Tools`](/csharp/rich-text-editor)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
