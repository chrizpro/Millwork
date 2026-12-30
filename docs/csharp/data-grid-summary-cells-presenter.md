# DataGridSummaryCellsPresenter Class

Aligned summary cells using the same column widths and pinning as the data rows.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public sealed class DataGridSummaryCellsPresenter : DataGridCellsPanel
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [Panel](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Panel) → [DataGridCellsPanel](/csharp/data-grid-cells-panel) → [DataGridSummaryCellsPresenter](/csharp/data-grid-summary-cells-presenter)

<!-- inherits Avalonia.Controls.Panel -->

## Constructors

| Name | Description |
| --- | --- |
| `DataGridSummaryCellsPresenter()` | Creates a `DataGridSummaryCellsPresenter`. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Owner` <span class="millwork-access">protected</span> | [`DataGrid`](/csharp/data-grid)`?` | The grid this panel belongs to, while it is in one. <span class="millwork-from">(Inherited from [DataGridCellsPanel](/csharp/data-grid-cells-panel))</span> |
| `VisibleColumns` <span class="millwork-access">protected</span> | `IReadOnlyList<DataGridColumn>` | The visible columns in left, scrolling, right display order. <span class="millwork-from">(Inherited from [DataGridCellsPanel](/csharp/data-grid-cells-panel))</span> |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `ArrangeCell(Control, DataGridColumn, Rect)` <span class="millwork-access">protected</span> | `void` | Arranges and clips a cell to its frozen or scrolling region. <span class="millwork-from">(Inherited from [DataGridCellsPanel](/csharp/data-grid-cells-panel))</span> |
| `CreateCell(DataGridColumn)` <span class="millwork-access">protected</span> | `Control` | Builds the child for a column. <span class="millwork-from">(Inherited from [DataGridCellsPanel](/csharp/data-grid-cells-panel))</span> |
| `GetColumnSlots(double, double)` <span class="millwork-access">protected</span> | `IReadOnlyDictionary<DataGridColumn, Rect>` | Column rectangles in content coordinates, compensating frozen positions for scrolling. <span class="millwork-from">(Inherited from [DataGridCellsPanel](/csharp/data-grid-cells-panel))</span> |
| `SyncCell(Control, DataGrid, bool)` <span class="millwork-access">protected</span> | `void` | Pushes grid-wide appearance to one child. <span class="millwork-from">(Inherited from [DataGridCellsPanel](/csharp/data-grid-cells-panel))</span> |

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
