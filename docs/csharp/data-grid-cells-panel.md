# DataGridCellsPanel Class

Lays one child out per visible column, at the widths the owning DataGrid settled on. The header and every row share it, which is what keeps them aligned.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public abstract class DataGridCellsPanel : Panel
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [Panel](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Panel) → [DataGridCellsPanel](/csharp/data-grid-cells-panel)  
**Derived:** [DataGridCellsPresenter](/csharp/data-grid-cells-presenter), [DataGridHeadersPresenter](/csharp/data-grid-headers-presenter), [DataGridSummaryCellsPresenter](/csharp/data-grid-summary-cells-presenter)

<!-- inherits Avalonia.Controls.Panel -->

## Constructors

| Name | Description |
| --- | --- |
| `DataGridCellsPanel()` <span class="kit-access">protected</span> | Creates a `DataGridCellsPanel`. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Owner` <span class="kit-access">protected</span> | [`DataGrid`](/csharp/data-grid)`?` | The grid this panel belongs to, while it is in one. |
| `VisibleColumns` <span class="kit-access">protected</span> | `IReadOnlyList<DataGridColumn>` | The visible columns in left, scrolling, right display order. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `ArrangeCell(Control, DataGridColumn, Rect)` <span class="kit-access">protected</span> | `void` | Arranges and clips a cell to its frozen or scrolling region. |
| `CreateCell(DataGridColumn)` <span class="kit-access">protected</span> | `Control` | Builds the child for a column. |
| `GetColumnSlots(double, double)` <span class="kit-access">protected</span> | `IReadOnlyDictionary<DataGridColumn, Rect>` | Column rectangles in content coordinates, compensating frozen positions for scrolling. |
| `SyncCell(Control, DataGrid, bool)` <span class="kit-access">protected</span> | `void` | Pushes grid-wide appearance to one child. |

::: details Declarations
```csharp
protected void ArrangeCell(Control child, DataGridColumn column, Rect rect);
protected abstract Control CreateCell(DataGridColumn column);
protected IReadOnlyDictionary<DataGridColumn, Rect> GetColumnSlots(double width, double height);
protected abstract void SyncCell(Control cell, DataGrid grid, bool divided);
```
:::

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `Control CreateCell(DataGridColumn column)` | Builds the child for a column. You have to override it. |
| `void SyncCell(Control cell, DataGrid grid, bool divided)` | Pushes grid-wide appearance to one child. You have to override it. |

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
