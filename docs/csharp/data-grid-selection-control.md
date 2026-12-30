# DataGridSelectionControl Enum

A built-in row-selection control.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum DataGridSelectionControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [DataGridSelectionControl](/csharp/data-grid-selection-control)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new DataGridColumn { SelectionControl = DataGridSelectionControl.None };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `None` | 0 | Ordinary cell content. |
| `CheckBox` | 1 | Checkboxes with a current-page select-all header. |
| `RadioButton` | 2 | Radio buttons selecting one row. |

## Used by

- [`DataGridColumn.SelectionControl`](/csharp/data-grid-column)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
