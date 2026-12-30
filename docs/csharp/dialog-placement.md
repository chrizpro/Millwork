# DialogPlacement Enum

Where a `Dialog` sits on its scrim.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum DialogPlacement
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [DialogPlacement](/csharp/dialog-placement)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Dialog { Placement = DialogPlacement.Top };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Center` | 0 | In the middle. The default. |
| `Top` | 1 | Against the top edge, as a command palette or a search sits. |
| `Bottom` | 2 | Against the bottom edge. |

## Used by

- [`Dialog.Placement`](/csharp/dialog)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
