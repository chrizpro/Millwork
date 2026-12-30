# DropdownPresentation Enum

How a `Dropdown` presents its list.

**Namespace:** `AvaloniaControls.Kit.Adaptive`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum DropdownPresentation
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [DropdownPresentation](/csharp/dropdown-presentation)

## Examples

```csharp
using AvaloniaControls.Kit.Adaptive;
using AvaloniaControls.Kit.Controls;

var control = new Dropdown { Presentation = DropdownPresentation.Auto };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `Auto` | 0 | A sheet when the window is `Compact`, otherwise a popup. |
| `Popup` | 1 | Always the anchored popup, whatever the window size. |
| `Sheet` | 2 | Always the bottom sheet, whatever the window size. |

## Used by

- [`Dropdown.Presentation`](/csharp/dropdown)

## See also

- [AvaloniaControls.Kit.Adaptive namespace](/csharp/namespaces/adaptive)
