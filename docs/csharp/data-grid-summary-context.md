# DataGridSummaryContext Class

A calculated summary exposed to footer templates.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class DataGridSummaryContext
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [DataGridSummaryContext](/csharp/data-grid-summary-context)

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Header` | `string?` | The summary caption. |
| `Items` | `IReadOnlyList<object>` | The data rows included in this calculation. |
| `Values` | `IReadOnlyDictionary<DataGridColumn, object?>` | Results keyed by actual column instances, including hidden columns. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `GetValue(DataGridColumn)` | `object?` | The result for a column, or null when it has no result. |

::: details Declarations
```csharp
public object? GetValue(DataGridColumn column);
```
:::

## Used by

- [`DataGrid.Summaries`](/csharp/data-grid)
- [`DataGridRowGroup.Summary`](/csharp/data-grid-row-group)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
