# IconPlacement Enum

Which side of a button's text its icon sits on.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum IconPlacement
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [IconPlacement](/csharp/icon-placement)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Button { IconPlacement = IconPlacement.Left };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Left` | 0 | Before the text. |
| `Right` | 1 | After the text. |

## Used by

- [`Button.IconPlacement`](/csharp/button)
- [`Button.LoadingPlacement`](/csharp/button)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
