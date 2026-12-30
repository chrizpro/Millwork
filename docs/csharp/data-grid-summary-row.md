# DataGridSummaryRow Class

A summary row declaration. Calculations use column aggregates unless overridden.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class DataGridSummaryRow : AvaloniaObject
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [DataGridSummaryRow](/csharp/data-grid-summary-row)

<!-- inherits Avalonia.AvaloniaObject -->

## Constructors

| Name | Description |
| --- | --- |
| `DataGridSummaryRow()` | Creates a `DataGridSummaryRow`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `HeaderProperty` | `StyledProperty<string?>` | Identifies the `Header` property. |
| `ScopeProperty` | `StyledProperty<DataGridSummaryScope>` | Identifies the `Scope` property. |
| `ValueSelectorProperty` | `StyledProperty<Func<DataGridColumn, IReadOnlyList<object>, object?>?>` | Identifies the `ValueSelector` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Header` | `string?` | A caption displayed above the aligned aggregate cells. The default is `"Total"`. |
| `Scope` | [`DataGridSummaryScope`](/csharp/data-grid-summary-scope) | FilteredRows, CurrentPage, or SelectedRows. The default is `FilteredRows`. |
| `ValueSelector` | `Func<DataGridColumn, IReadOnlyList<object>, object?>?` | Optional override for every column; null uses each column's aggregate. |

## Used by

- [`DataGrid.SummaryRows`](/csharp/data-grid)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
