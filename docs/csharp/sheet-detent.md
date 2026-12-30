# SheetDetent Enum

How tall a `Sheet` rests when it is open.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum SheetDetent
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [SheetDetent](/csharp/sheet-detent)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new Sheet { Detent = SheetDetent.Content };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Content` | 0 | As tall as its content, up to most of the screen. The default. |
| `Half` | 1 | Half the available height. |
| `Large` | 2 | Most of the available height, leaving the page visible behind the top edge. |

## Used by

- [`Sheet.Detent`](/csharp/sheet)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
