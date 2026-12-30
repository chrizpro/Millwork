# DataGridLines Enum

Which separators a `DataGrid` draws between cells.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum DataGridLines
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [DataGridLines](/csharp/data-grid-lines)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new DataGrid { GridLines = DataGridLines.None };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `None` | 0 | No separators. |
| `Horizontal` | 1 | A rule under each row. The default. |
| `All` | 2 | A rule under each row and between each column. |

## Used by

- [`DataGrid.GridLines`](/csharp/data-grid)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
