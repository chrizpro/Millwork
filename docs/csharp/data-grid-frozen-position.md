# DataGridFrozenPosition Enum

The edge at which a column remains during horizontal scrolling.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public enum DataGridFrozenPosition
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [ValueType](https://learn.microsoft.com/dotnet/api/system.valuetype) → [Enum](https://learn.microsoft.com/dotnet/api/system.enum) → [DataGridFrozenPosition](/csharp/data-grid-frozen-position)

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var control = new DataGridColumn { FrozenPosition = DataGridFrozenPosition.None };
```

## Fields

| Name | Value | Description |
| --- | --- | --- |
| `None` | 0 | Scroll normally. |
| `Left` | 1 | Pin to the left edge. |
| `Right` | 2 | Pin to the right edge. |

## Used by

- [`DataGridColumn.FrozenPosition`](/csharp/data-grid-column)
- [`DataGridColumnState.FrozenPosition`](/csharp/data-grid-column-state)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
