# DialogSize Enum

How wide a `Dialog` can be.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum DialogSize
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [DialogSize](/csharp/dialog-size)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Dialog { Size = DialogSize.Large };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Small` | 0 | 360 pixels. A short question. |
| `Medium` | 1 | 480 pixels. The default. |
| `Large` | 2 | 680 pixels. A form. |
| `ExtraLarge` | 3 | 880 pixels. A table or a preview. |
| `Full` | 4 | The whole screen, with square corners. |

## Used by

- [`Dialog.Size`](/csharp/dialog)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
