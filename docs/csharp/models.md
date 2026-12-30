# Use the models on their own

Several controls keep their logic in a class that has no user interface. You can use that class behind a view of your own,
in a view model, or in a test.

| Class | Does | Used by |
| --- | --- | --- |
| [`DataCollectionModel`](/csharp/data-collection-model) | Paging, search, sorting, filters, selection, retry | [Data View](/components/data-view) |
| [`HierarchyModel`](/csharp/hierarchy-model) | Expanding, search, selection and lazy loading in a tree | [Tree Select](/components/tree-select), [Tree Grid](/components/tree-grid) |
| [`EditSession<T>`](/csharp/edit-session) | A draft that is validated, saved or thrown away | [`RecordEditor`](/csharp/record-editor) |
| [`ColumnFilter`](/csharp/column-filter) | Tests a value against rules such as "between 100 and 500" | [Data Grid](/components/data-grid) |
| [`ISliderScale`](/csharp/i-slider-scale) | Turns a value into a position | [Slider](/components/slider) |

Use them on the UI thread. Dispose of the first three when the view that owns them goes away, which also stops any work in
progress.

## Load a list in pages

`DataCollectionModel` calls a loader that you write. This view model loads twenty messages at a time:

<<< @/../AvaloniaControls.Kit.Tests/Documentation/Examples/Models.cs#feed

The loader gets a [`DataGridQuery`](/csharp/data-grid-query) with the page, the search text, the sorts and the filters, and
returns a [`DataGridPage`](/csharp/data-grid-page). It is the same pair that a data grid uses, so one loader can serve both.

- `LoadNextAsync` adds a page to the end. Set `PageIndex` instead to replace the page.
- Changing `SearchText`, `Sorts` or `Filters` loads the first page again.
- A failed load leaves the loaded items in place and puts the reason in `LoadError`. `RetryAsync` tries again.
- If a newer request has started, the result of an older one is ignored.

The model raises `Changed` and does not implement `INotifyPropertyChanged`. Read `Items`, `IsLoading` and `LoadError` in a
handler and copy them to what your view binds to.

For items that are already in memory, set `ItemsSource` instead of `DataSource`. Then `SearchTextSelector` and
`ValueSelector` tell the model what to search, sort and filter by.

## Work with a tree

`HierarchyModel` turns a tree into the flat list of rows that are visible now:

<<< @/../AvaloniaControls.Kit.Tests/Documentation/Examples/Models.cs#outline

`Rows` is an observable collection. Each [`HierarchyRow`](/csharp/hierarchy-row) has a `Node` and a `Depth`, so an
`ItemsControl` is enough to draw it. A search keeps the parents of a match and opens them for as long as the search lasts.

Give several views the same model when they should share expansion, selection and search.

## Edit a copy

`EditSession<T>` keeps the accepted value and the draft apart:

<<< @/../AvaloniaControls.Kit.Tests/Documentation/Examples/Models.cs#session

Bind your form to `Draft` and call `SaveAsync` or `Cancel`. The session raises property changes for `IsDirty`, `IsSaving`
and `Error`.

- The second argument copies the value. Copy lists and other objects inside it too, or edits to them reach the original.
- `ValidateAsync` and `SaveDraftAsync` return what is wrong, or null. While either reports a problem the draft is kept.
- If the draft does not raise `PropertyChanged`, call `MarkChanged()` after an edit.

## Apply a filter yourself

A `ColumnFilter` can be tested against any value, for example in a loader that filters in memory:

<<< @/../AvaloniaControls.Kit.Tests/Documentation/Examples/Models.cs#filter

`Validate()` returns what is wrong with a filter, such as a range whose ends are reversed. A filter that is not valid
matches nothing.

## Give a slider your own scale

Implement `ISliderScale` when neither the even scale nor [`LogarithmicSliderScale`](/csharp/logarithmic-slider-scale) fits:

<<< @/../AvaloniaControls.Kit.Tests/Documentation/Examples/Models.cs#scale

```xml
<kit:Slider Minimum="0" Maximum="100000" Value="{Binding Budget}">
  <kit:Slider.Mapping>
    <local:SquareRootScale />
  </kit:Slider.Mapping>
</kit:Slider>
```

The two methods have to undo each other, or the thumb moves away from the pointer.

## See also

- [Data workflows](/guide/data-workflows): the controls that are built on these models.
