# RichTextEditorMode Enum

Which panes a `RichTextEditor` shows.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public enum RichTextEditorMode
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [RichTextEditorMode](/csharp/rich-text-editor-mode)

## Examples

```csharp
using Millwork.Controls;

var control = new RichTextEditor { Mode = RichTextEditorMode.Edit };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Edit` | 0 | The source only, for a field where the markdown itself is the point. |
| `Split` | 1 | Source and preview side by side, stacking when there is no room for two columns. The default. |
| `Preview` | 2 | The rendered result only. |

## Used by

- [`RichTextEditor.Mode`](/csharp/rich-text-editor)

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
