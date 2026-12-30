# Data View

## Overview

`DataView` shows a collection as a list or as wrapping cards, with search, selection and paging built in. It is for data you want to lay out in your own way, where a [Data Grid](/components/data-grid)'s rows and columns are the wrong shape: a gallery, a set of project cards, a feed. Its strength is loading from a server a page at a time, when the total is not known in advance.

## Examples

<Example example="data-view-examples" poster="/snapshots/fig-data-view-light.png" posterDark="/snapshots/fig-data-view-dark.png" :height="800" caption="Search, load more, switch to cards, or tick the failing request to see Retry. Cancel stops a load in progress." />

```csharp
var model = new DataCollectionModel
{
    PageSize = 8,
    ItemKeySelector = item => ((Project)item).Name,
    SearchTextSelector = item => ((Project)item).Name,
};
model.DataSource = async (query, token) =>
{
    var page = await api.GetProjectsAsync(query.Search, query.PageIndex, query.PageSize, token);
    return new(page.Items, null, page.HasMore);   // total unknown, more pages available
};

var view = new DataView
{
    Model = model,
    IncrementalLoading = true,
    IsMultiple = true,
    ItemTemplate = new FuncDataTemplate<Project>((project, _) => new TextBlock { Text = project?.Name }),
};
await model.ReloadAsync();
```

The control and its data are separate. A `DataCollectionModel` holds the query, the loaded items, the selection and the loading state, and `DataView` draws it. That keeps paging and loading logic out of your view, and the same model contract is used by [Data Grid](/components/data-grid), so a remote loader written for one works for the other.

### Local data

For a list already in memory, set `ItemsSource` on the model. Search, paging and selection work over it with no loader.

```csharp
var model = new DataCollectionModel { ItemsSource = projects, PageSize = 20 };
```

### Remote data

Set `DataSource` to an async callback that receives a query, with the search text and page, and a cancellation token, and returns a page of items. Return the total count when you know it, or `null` when you do not and a flag saying whether another page exists. Only one request is in flight: a new search or page cancels the one before it.

The model reports what is happening in `IsLoading`, `LoadError` and `IsExhausted`. When a page fails, the view shows the message and a **Retry** button. `RetryAsync()` loads the page that failed, and `CancelLoad()` stops a request in progress.

### Layout

`Layout` is `List`, the default, or `Tiles`. A list is virtualized, so thousands of rows cost no more than a screenful. Tiles wrap across the width and are not virtualized, which suits a page or two of cards but not an endless feed.

### Paging or "load more"

By default the view shows a page footer with page size and first, previous, next and last. Set `IncrementalLoading` for a feed: the footer becomes **Load previous** and **Load more** buttons, and items append to the list. Loading previous items keeps your place in the list. Set `AutoLoadThreshold` to a distance in pixels and the next page loads on its own as people scroll near the end.

### Selection

Selection follows each item's key, from `ItemKeySelector`, and not its position, so a selected item stays selected when it moves to a new page or the list reloads. `IsMultiple` allows several. `IsReadOnly` shows the selection without letting people change it. The selected keys are in `Model.SelectedKeys`.

## Usage notes

Use a Data View when each record is a card, a tile or a custom row, and especially when the total is unknown. Use a [Data Grid](/components/data-grid) when records are rows of comparable columns, and a plain [List](/components/list) for a short, local list with no paging. See the [Data workflows guide](/guide/data-workflows) for the query and selection contracts and what your application is responsible for.

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`DataView`](/csharp/data-view) and [`DataCollectionModel`](/csharp/data-collection-model) list everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AutoLoadThreshold` | `double?` | `null` | Pixel threshold for automatic forward incremental loading; null selects manual loading. |
| `DataCollectionModel.DataSource` | `Func<`[`DataGridQuery`](/csharp/data-grid-query)`, CancellationToken, Task<`[`DataGridPage`](/csharp/data-grid-page)`>>?` | `null` | Uses the same query/page contracts as DataGrid. The loader owns remote query semantics. |
| `DataCollectionModel.Filters` | `ObservableCollection<`[`DataGridQueryFilter`](/csharp/data-grid-query-filter)`>` | `empty` | The filters in use. Changing them loads the first page again. |
| `DataCollectionModel.HasNextPage` | `bool` | `false` | Whether there are more items after the last one loaded. |
| `DataCollectionModel.HasPreviousPage` | `bool` | `false` | Whether there are pages before the first one loaded. |
| `DataCollectionModel.IsExhausted` | `bool` | `false` | Whether everything has been loaded and nothing is left to ask for. |
| `DataCollectionModel.IsLoading` | `bool` | `false` | Whether a page is being loaded. |
| `DataCollectionModel.ItemKeySelector` | `Func<object, object>` | `—` | What identifies an item. Used to remember the selection and to drop duplicates between pages. Set before the first load, or call `ReloadAsync()` afterward. |
| `DataCollectionModel.Items` | `IReadOnlyList<object>` | `empty` | The items loaded so far. |
| `DataCollectionModel.ItemsSource` | `IEnumerable?` | `null` | Items held in memory. Used when there is no `DataSource`. |
| `DataCollectionModel.LoadError` | `string?` | `null` | What went wrong with the last load, or null. |
| `DataCollectionModel.PageIndex` | `int` | `0` | The page to show, starting at 0. |
| `DataCollectionModel.PageSize` | `int` | `10` | How many items a page holds. Changing it goes back to the first page. |
| `DataCollectionModel.SearchText` | `string?` | `null` | What to search for. Changing it loads the first page again. |
| `DataCollectionModel.SearchTextSelector` | `Func<object, string>` | `—` | The text a search looks in, for local items. Set before the first load, or call `ReloadAsync()` afterward. |
| `DataCollectionModel.SelectedKeys` | `ObservableCollection<object>` | `empty` | The keys of the selected items, including items on pages that are not loaded. |
| `DataCollectionModel.Sorts` | `ObservableCollection<`[`DataGridQuerySort`](/csharp/data-grid-query-sort)`>` | `empty` | The columns to sort by, in order of priority. Changing them loads the first page again. |
| `DataCollectionModel.TotalCount` | `int?` | `null` | How many items match, or null when the source does not know. |
| `DataCollectionModel.ValueSelector` | `Func<object, string, object?>` | `—` | Reads an item's value for a column key, for sorting and filtering local items. Set before the first load, or call `ReloadAsync()` afterward. |
| `IncrementalLoading` | `bool` | `false` | Adds pages to the list as you go, in place of the page buttons. |
| `IsMultiple` | `bool` | `false` | Lets several items be selected. |
| `IsReadOnly` | `bool` | `false` | Shows the selection without letting people change it. |
| `ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. |
| `Layout` | [`DataViewLayout`](/csharp/data-view-layout) | `List` | Whether the items are a list or tiles. |
| `Model` | [`DataCollectionModel`](/csharp/data-collection-model) | `—` | The items, the query, the selection and the loading state. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `DataCollectionModel.CancelLoad()` | `void` | Stops the load that is running. |
| `DataCollectionModel.Dispose()` | `void` | Stops loading and lets go of the source. |
| `DataCollectionModel.LoadNextAsync()` | `Task` | Loads the next page and adds it to the end. |
| `DataCollectionModel.LoadPreviousAsync()` | `Task` | Loads the previous page and adds it to the start. |
| `DataCollectionModel.ReloadAsync()` | `Task` | Loads the current page again. |
| `DataCollectionModel.RetryAsync()` | `Task` | Tries the last load again after it failed. |
| `LoadPreviousAsync()` | `Task` | Adds the previous page above the list and keeps your place in it. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `DataCollectionModel.Changed` | `EventArgs` | Raised when the items, the selection or the loading state change. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|DataView`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `MillworkBrushOutline` | The border around the list. |
| `MillworkBrushPrimarySubtle` | A selected item. |
| `MillworkBrushSurfaceVariant` | An item under the pointer. |
