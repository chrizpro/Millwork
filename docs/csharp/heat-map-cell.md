# HeatMapCell Struct

One cell of a `HeatMap`.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public readonly record struct HeatMapCell
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [HeatMapCell](/csharp/heat-map-cell)

## Constructors

| Name | Description |
| --- | --- |
| `HeatMapCell(int, int, double)` | One cell of a `HeatMap`. |

::: details Declarations
```csharp
public HeatMapCell(int Row, int Column, double Value);
```
:::

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Column` | `int` | The cell's column, starting at 0. |
| `Row` | `int` | The cell's row, starting at 0. |
| `Value` | `double` | The number that sets the cell's color. |

## Used by

- [`HeatMap.Cells`](/csharp/heat-map)

## See also

- [HeatMap component](/components/heat-map)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
