# DataGridSelectionMode Enum

How rows in a `DataGrid` respond to selection input.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum DataGridSelectionMode
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [DataGridSelectionMode](/csharp/data-grid-selection-mode)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new DataGrid { SelectionMode = DataGridSelectionMode.None };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `None` | 0 | Rows cannot be selected. |
| `Single` | 1 | One row at a time. The default. |
| `Multiple` | 2 | Several rows, extended with Ctrl and Shift. |
| `Toggle` | 3 | Several rows, each press toggling one. The mode that works with a finger. |

## Used by

- [`DataGrid.SelectionMode`](/csharp/data-grid)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
