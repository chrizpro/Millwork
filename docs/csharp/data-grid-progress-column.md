# DataGridProgressColumn Class

A DataGrid column that shows each row's number as a Progress: a bar, ring, gauge or row of segments instead of text.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public sealed class DataGridProgressColumn : DataGridColumn
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [DataGridColumn](/csharp/data-grid-column) → [DataGridProgressColumn](/csharp/data-grid-progress-column)

<!-- inherits Avalonia.AvaloniaObject -->

## Remarks

It is an ordinary column with a ready-made `CellTemplate`, so sorting, resizing, hiding and pinning work as they do for any other column, and sorting and searching use the number from `Binding`.

## Constructors

| Name | Description |
| --- | --- |
| `DataGridProgressColumn()` | Creates a column that draws each value as a linear progress bar with its percentage. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ActualWidthProperty` | `DirectProperty<DataGridColumn, double>` | Identifies the `ActualWidth` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `AggregateCalculatorProperty` | `StyledProperty<Func<IReadOnlyList<object>, object?>?>` | Identifies the `AggregateCalculator` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `AggregateFormatProperty` | `StyledProperty<string?>` | Identifies the `AggregateFormat` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `AggregateProperty` | `StyledProperty<DataGridAggregate>` | Identifies the `Aggregate` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `AlignmentProperty` | `StyledProperty<HorizontalAlignment>` | Identifies the `Alignment` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `CellTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `CellTemplate` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `DiameterProperty` | `StyledProperty<double>` | Identifies the `Diameter` property. |
| `EditTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `EditTemplate` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `FilterChoicesProperty` | `StyledProperty<IReadOnlyList<FilterChoice>?>` | Identifies the `FilterChoices` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `FilterCriteriaProperty` | `StyledProperty<ColumnFilter?>` | Identifies the `FilterCriteria` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `FilterProperty` | `StyledProperty<Func<object?, bool>?>` | Identifies the `Filter` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `FilterTextProperty` | `StyledProperty<string?>` | Identifies the `FilterText` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `FilterValueKindProperty` | `StyledProperty<FilterValueKind>` | Identifies the `FilterValueKind` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `FlexProperty` | `StyledProperty<double>` | Identifies the `Flex` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `FormatProperty` | `StyledProperty<string?>` | Identifies the `Format` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `FrozenPositionProperty` | `StyledProperty<DataGridFrozenPosition>` | Identifies the `FrozenPosition` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `HeaderProperty` | `StyledProperty<object?>` | Identifies the `Header` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `HeaderTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `HeaderTemplate` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `IsResizableProperty` | `StyledProperty<bool>` | Identifies the `IsResizable` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `IsRowExpanderProperty` | `StyledProperty<bool>` | Identifies the `IsRowExpander` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `IsSearchableProperty` | `StyledProperty<bool>` | Identifies the `IsSearchable` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `IsSortableProperty` | `StyledProperty<bool>` | Identifies the `IsSortable` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `IsVisibleProperty` | `StyledProperty<bool>` | Identifies the `IsVisible` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `MaximumProperty` | `StyledProperty<double>` | Identifies the `Maximum` property. |
| `MaxWidthProperty` | `StyledProperty<double>` | Identifies the `MaxWidth` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `MinimumProperty` | `StyledProperty<double>` | Identifies the `Minimum` property. |
| `MinWidthProperty` | `StyledProperty<double>` | Identifies the `MinWidth` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `SegmentCountProperty` | `StyledProperty<int>` | Identifies the `SegmentCount` property. |
| `SelectionControlProperty` | `StyledProperty<DataGridSelectionControl>` | Identifies the `SelectionControl` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `ShowValueProperty` | `StyledProperty<bool>` | Identifies the `ShowValue` property. |
| `SortDirectionProperty` | `DirectProperty<DataGridColumn, DataGridSortDirection>` | Identifies the `SortDirection` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `ValueFormatProperty` | `StyledProperty<string>` | Identifies the `ValueFormat` property. |
| `VariantProperty` | `StyledProperty<ProgressVariant>` | Identifies the `Variant` property. |
| `WidthProperty` | `StyledProperty<double>` | Identifies the `Width` property. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ActualWidth` | `double` | The width the grid settled on. Read-only. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `Aggregate` | [`DataGridAggregate`](/csharp/data-grid-aggregate) | Automatic calculation for group footers and table summary rows. The default is `None`. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `AggregateCalculator` | `Func<IReadOnlyList<object>, object?>?` | Receives data rows when Aggregate is Custom; use GetCellValue to read this column. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `AggregateFormat` | `string?` | Format specifier or composite string. Null uses the ordinary column Format. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `Alignment` | `HorizontalAlignment` | Alignment of the header and the cells. Numbers read best on the right. The default is `Left`. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `Binding` | `IBinding?` | The binding, against a row's item, that produces the cell's value. Inside a `DataGrid` it is compiled against the item type of `ItemsSource`. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `CellTemplate` | `IDataTemplate?` | Builds the cell from the row's item, in place of text. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `Comparer` | `IComparer?` | Orders this column's values. Null uses natural ordering, with text compared ignoring case. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `Diameter` | `double` | Size of a circular or gauge cell. 28 by default, which fits a normal row. |
| `EditTemplate` | `IDataTemplate?` | Editor with DataGridEditContext as DataContext; null uses a text field. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `EditValidator` | `Func<object, object?, string?>?` | Returns an error message, or null to accept the proposed row/value pair. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `EditValueCopy` | `Func<object?, object?>?` | Optional copy strategy for mutable cell values in a row edit session. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `Filter` | `Func<object?, bool>?` | Cell-value predicate combined with all other filters. Call grid.Refresh when captured state changes. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `FilterChoices` | `IReadOnlyList<FilterChoice>?` | Optional display labels/typed values for enum or boolean filter operands. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `FilterCriteria` | [`ColumnFilter`](/csharp/column-filter)`?` | The rules a cell must pass for its row to be shown. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `FilterText` | `string?` | Case-insensitive substring filter on formatted cells, including hidden columns. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `FilterValueKind` | [`FilterValueKind`](/csharp/filter-value-kind) | What the column holds, which decides the comparisons and the editor its filter offers. The default is `Text`. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `Flex` | `double` | This column's share of the leftover width, relative to the other flexible columns. The default is `1`. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `Format` | `string?` | How the value becomes text: a format specifier such as `C2` or `d MMM yyyy`, or a composite string such as `{0:N0} units`. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `FrozenPosition` | [`DataGridFrozenPosition`](/csharp/data-grid-frozen-position) | Left, Right, or None; column order is preserved within each region. The default is `None`. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `Header` | `object?` | What the header shows. Usually a string. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `HeaderTemplate` | `IDataTemplate?` | Builds a header from Header data, leaving sorting and resizing intact. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `IsReadOnly` | `bool` | Blocks editing. A ValueSetter is also required for writable cells. The default is `true`. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `IsResizable` | `bool` | Whether the column can be resized by dragging its header's edge. The default is `true`. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `IsRowExpander` | `bool` | Displays a details toggle instead of ordinary cell content. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `IsSearchable` | `bool` | Whether `FilterText` looks in this column. The default is `true`. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `IsSortable` | `bool` | Whether pressing the header sorts by this column. The default is `true`. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `IsVisible` | `bool` | Whether the column is shown. The default is `true`. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `Key` | `string?` | A name for the column that does not change, used in queries, saved views and clipboard errors. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `Maximum` | `double` | The value that counts as full. One hundred by default. |
| `MaxWidth` | `double` | The widest the column gets. The default is `∞`. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `Minimum` | `double` | The value that counts as empty. Zero by default. |
| `MinWidth` | `double` | The narrowest the column gets, by layout or by dragging. The default is `64`. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `PasteParser` | `Func<string, object?>?` | Turns pasted text into the column's value. Throw to refuse it. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `SegmentCount` | `int` | Number of segments in a segmented cell. Five by default. |
| `SelectionControl` | [`DataGridSelectionControl`](/csharp/data-grid-selection-control) | Selection checkbox/radio, independent of boolean fields in the row model. The default is `None`. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `ShowValue` | `bool` | Whether each cell also shows its percentage. True by default. |
| `SortDirection` | [`DataGridSortDirection`](/csharp/data-grid-sort-direction) | How the grid is sorted by this column. Set through `Sort()`. Read-only. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `ValueFormat` | `string` | Composite format for the percentage, such as `"{0:0}%"`. The default is `"{0:0}%"`. |
| `ValueSelector` | `Func<object, object?>?` | The code-side alternative to `Binding`. Takes precedence when both are set. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `ValueSetter` | `Action<object, object?>?` | Writes a validated draft. Explicit callback avoids reflection on trimmed applications. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `Variant` | [`ProgressVariant`](/csharp/progress-variant) | Which look to draw in each cell. Linear by default. |
| `Width` | `double` | A fixed width in pixels. `NaN`, the default, shares leftover room by `Flex`. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `CalculateAggregate(IReadOnlyList<object>)` | `object?` | Calculates this column over the supplied data rows. Numeric aggregates ignore null, nonnumeric, and nonfinite values. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `ClearFilter()` | `void` | Clears this column's filters while preserving bindings. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `FormatAggregate(object?)` | `string` | Formats an aggregate without altering the regular cell format. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `FormatValue(object?)` | `string` | Turns a value into the cell's text, through `Format`. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `GetCellText(object)` | `string` | The text this column shows for an item: what quick search looks in. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |
| `GetCellValue(object)` | `object?` | The value this column shows for an item: what sorting compares. <span class="millwork-from">(Inherited from [DataGridColumn](/csharp/data-grid-column))</span> |

## See also

- [Progress component](/components/progress)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
