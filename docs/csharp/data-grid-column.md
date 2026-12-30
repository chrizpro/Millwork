# DataGridColumn Class

One column of a `DataGrid`: where a cell's value comes from and how it is shown.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class DataGridColumn : AvaloniaObject
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [DataGridColumn](/csharp/data-grid-column)  
**Derived:** [DataGridProgressColumn](/csharp/data-grid-progress-column)

<!-- inherits Avalonia.AvaloniaObject -->

## Remarks

A column is not a control. It describes cells, and the grid builds them. The value comes from `Binding` in XAML or `ValueSelector` in code; sorting and quick search use that same value, so a column with a `CellTemplate` still sorts if it has one.

## Constructors

| Name | Description |
| --- | --- |
| `DataGridColumn()` | Creates a `DataGridColumn`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ActualWidthProperty` | `DirectProperty<DataGridColumn, double>` | Identifies the `ActualWidth` property. |
| `AggregateCalculatorProperty` | `StyledProperty<Func<IReadOnlyList<object>, object?>?>` | Identifies the `AggregateCalculator` property. |
| `AggregateFormatProperty` | `StyledProperty<string?>` | Identifies the `AggregateFormat` property. |
| `AggregateProperty` | `StyledProperty<DataGridAggregate>` | Identifies the `Aggregate` property. |
| `AlignmentProperty` | `StyledProperty<HorizontalAlignment>` | Identifies the `Alignment` property. |
| `CellTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `CellTemplate` property. |
| `EditTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `EditTemplate` property. |
| `FilterChoicesProperty` | `StyledProperty<IReadOnlyList<FilterChoice>?>` | Identifies the `FilterChoices` property. |
| `FilterCriteriaProperty` | `StyledProperty<ColumnFilter?>` | Identifies the `FilterCriteria` property. |
| `FilterProperty` | `StyledProperty<Func<object?, bool>?>` | Identifies the `Filter` property. |
| `FilterTextProperty` | `StyledProperty<string?>` | Identifies the `FilterText` property. |
| `FilterValueKindProperty` | `StyledProperty<FilterValueKind>` | Identifies the `FilterValueKind` property. |
| `FlexProperty` | `StyledProperty<double>` | Identifies the `Flex` property. |
| `FormatProperty` | `StyledProperty<string?>` | Identifies the `Format` property. |
| `FrozenPositionProperty` | `StyledProperty<DataGridFrozenPosition>` | Identifies the `FrozenPosition` property. |
| `HeaderProperty` | `StyledProperty<object?>` | Identifies the `Header` property. |
| `HeaderTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `HeaderTemplate` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `IsResizableProperty` | `StyledProperty<bool>` | Identifies the `IsResizable` property. |
| `IsRowExpanderProperty` | `StyledProperty<bool>` | Identifies the `IsRowExpander` property. |
| `IsSearchableProperty` | `StyledProperty<bool>` | Identifies the `IsSearchable` property. |
| `IsSortableProperty` | `StyledProperty<bool>` | Identifies the `IsSortable` property. |
| `IsVisibleProperty` | `StyledProperty<bool>` | Identifies the `IsVisible` property. |
| `MaxWidthProperty` | `StyledProperty<double>` | Identifies the `MaxWidth` property. |
| `MinWidthProperty` | `StyledProperty<double>` | Identifies the `MinWidth` property. |
| `SelectionControlProperty` | `StyledProperty<DataGridSelectionControl>` | Identifies the `SelectionControl` property. |
| `SortDirectionProperty` | `DirectProperty<DataGridColumn, DataGridSortDirection>` | Identifies the `SortDirection` property. |
| `WidthProperty` | `StyledProperty<double>` | Identifies the `Width` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ActualWidth` | `double` | The width the grid settled on. Read-only. |
| `Aggregate` | [`DataGridAggregate`](/csharp/data-grid-aggregate) | Automatic calculation for group footers and table summary rows. The default is `None`. |
| `AggregateCalculator` | `Func<IReadOnlyList<object>, object?>?` | Receives data rows when Aggregate is Custom; use GetCellValue to read this column. |
| `AggregateFormat` | `string?` | Format specifier or composite string. Null uses the ordinary column Format. |
| `Alignment` | `HorizontalAlignment` | Alignment of the header and the cells. Numbers read best on the right. The default is `Left`. |
| `Binding` | `IBinding?` | The binding, against a row's item, that produces the cell's value. Inside a `DataGrid` it is compiled against the item type of `ItemsSource`. |
| `CellTemplate` | `IDataTemplate?` | Builds the cell from the row's item, in place of text. |
| `Comparer` | `IComparer?` | Orders this column's values. Null uses natural ordering, with text compared ignoring case. |
| `EditTemplate` | `IDataTemplate?` | Editor with DataGridEditContext as DataContext; null uses a text field. |
| `EditValidator` | `Func<object, object?, string?>?` | Returns an error message, or null to accept the proposed row/value pair. |
| `EditValueCopy` | `Func<object?, object?>?` | Optional copy strategy for mutable cell values in a row edit session. |
| `Filter` | `Func<object?, bool>?` | Cell-value predicate combined with all other filters. Call grid.Refresh when captured state changes. |
| `FilterChoices` | `IReadOnlyList<FilterChoice>?` | Optional display labels/typed values for enum or boolean filter operands. |
| `FilterCriteria` | [`ColumnFilter`](/csharp/column-filter)`?` | The rules a cell must pass for its row to be shown. |
| `FilterText` | `string?` | Case-insensitive substring filter on formatted cells, including hidden columns. |
| `FilterValueKind` | [`FilterValueKind`](/csharp/filter-value-kind) | What the column holds, which decides the comparisons and the editor its filter offers. The default is `Text`. |
| `Flex` | `double` | This column's share of the leftover width, relative to the other flexible columns. The default is `1`. |
| `Format` | `string?` | How the value becomes text: a format specifier such as `C2` or `d MMM yyyy`, or a composite string such as `{0:N0} units`. |
| `FrozenPosition` | [`DataGridFrozenPosition`](/csharp/data-grid-frozen-position) | Left, Right, or None; column order is preserved within each region. The default is `None`. |
| `Header` | `object?` | What the header shows. Usually a string. |
| `HeaderTemplate` | `IDataTemplate?` | Builds a header from Header data, leaving sorting and resizing intact. |
| `IsReadOnly` | `bool` | Blocks editing. A ValueSetter is also required for writable cells. The default is `true`. |
| `IsResizable` | `bool` | Whether the column can be resized by dragging its header's edge. The default is `true`. |
| `IsRowExpander` | `bool` | Displays a details toggle instead of ordinary cell content. |
| `IsSearchable` | `bool` | Whether `FilterText` looks in this column. The default is `true`. |
| `IsSortable` | `bool` | Whether pressing the header sorts by this column. The default is `true`. |
| `IsVisible` | `bool` | Whether the column is shown. The default is `true`. |
| `Key` | `string?` | A name for the column that does not change, used in queries, saved views and clipboard errors. |
| `MaxWidth` | `double` | The widest the column gets. The default is `∞`. |
| `MinWidth` | `double` | The narrowest the column gets, by layout or by dragging. The default is `64`. |
| `PasteParser` | `Func<string, object?>?` | Turns pasted text into the column's value. Throw to refuse it. |
| `SelectionControl` | [`DataGridSelectionControl`](/csharp/data-grid-selection-control) | Selection checkbox/radio, independent of boolean fields in the row model. The default is `None`. |
| `SortDirection` | [`DataGridSortDirection`](/csharp/data-grid-sort-direction) | How the grid is sorted by this column. Set through `Sort()`. Read-only. |
| `ValueSelector` | `Func<object, object?>?` | The code-side alternative to `Binding`. Takes precedence when both are set. |
| `ValueSetter` | `Action<object, object?>?` | Writes a validated draft. Explicit callback avoids reflection on trimmed applications. |
| `Width` | `double` | A fixed width in pixels. `NaN`, the default, shares leftover room by `Flex`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `CalculateAggregate(IReadOnlyList<object>)` | `object?` | Calculates this column over the supplied data rows. Numeric aggregates ignore null, nonnumeric, and nonfinite values. |
| `ClearFilter()` | `void` | Clears this column's filters while preserving bindings. |
| `FormatAggregate(object?)` | `string` | Formats an aggregate without altering the regular cell format. |
| `FormatValue(object?)` | `string` | Turns a value into the cell's text, through `Format`. |
| `GetCellText(object)` | `string` | The text this column shows for an item: what quick search looks in. |
| `GetCellValue(object)` | `object?` | The value this column shows for an item: what sorting compares. |

::: details Declarations
```csharp
public object? CalculateAggregate(IReadOnlyList<object> items);
public void ClearFilter();
public string FormatAggregate(object? value);
public string FormatValue(object? value);
public string GetCellText(object item);
public object? GetCellValue(object item);
```
:::

## Used by

- [`ColumnFilterEditor.Column`](/csharp/column-filter-editor)
- [`DataGrid.Columns`](/csharp/data-grid)
- [`DataGrid.SortColumn`](/csharp/data-grid)
- [`DataGridCell.Column`](/csharp/data-grid-cell)
- [`DataGridColumnGroup.Columns`](/csharp/data-grid-column-group)
- [`DataGridColumnHeader.Column`](/csharp/data-grid-column-header)
- [`DataGridEditContext.Column`](/csharp/data-grid-edit-context)
- [`DataGridRowDraft.Values`](/csharp/data-grid-row-draft)
- [`DataGridSortDescriptor.Column`](/csharp/data-grid-sort-descriptor)
- [`DataGridSummaryContext.Values`](/csharp/data-grid-summary-context)
- [`DataGridSummaryRow.ValueSelector`](/csharp/data-grid-summary-row)
- [`TreeGrid.Columns`](/csharp/tree-grid)

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
