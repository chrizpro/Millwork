# DataGridCellAddress Struct

The place of a cell in a `DataGrid`.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public readonly record struct DataGridCellAddress
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [DataGridCellAddress](/csharp/data-grid-cell-address)

## Constructors

| Name | Description |
| --- | --- |
| `DataGridCellAddress(int, int)` | The place of a cell in a `DataGrid`. |

::: details Declarations
```csharp
public DataGridCellAddress(int Row, int Column);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Column` | `int` | The column among those shown, starting at 0. |
| `Row` | `int` | The row on the current page, starting at 0. |

## Used by

- [`DataGrid.ActiveCell`](/csharp/data-grid)
- [`DataGrid.SelectionAnchor`](/csharp/data-grid)

## See also

- [DataGrid component](/components/data-grid)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
