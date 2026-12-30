# DataCollectionModel Class

Shared local/remote queries and incremental loading for cards, lists and grids. UI-thread use.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class DataCollectionModel : IDisposable
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [DataCollectionModel](/csharp/data-collection-model)  
**Implements:** [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

## Constructors

| Name | Description |
| --- | --- |
| `DataCollectionModel()` | Creates a `DataCollectionModel`. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `DataSource` | `Func<DataGridQuery, CancellationToken, Task<DataGridPage>>?` | Uses the same query/page contracts as DataGrid. The loader owns remote query semantics. |
| `Filters` | `ObservableCollection<DataGridQueryFilter>` | The filters in use. Changing them loads the first page again. |
| `HasNextPage` | `bool` | Whether there are more items after the last one loaded. |
| `HasPreviousPage` | `bool` | Whether there are pages before the first one loaded. |
| `IsExhausted` | `bool` | Whether everything has been loaded and nothing is left to ask for. |
| `IsLoading` | `bool` | Whether a page is being loaded. |
| `ItemKeySelector` | `Func<object, object>` | What identifies an item. Used to remember the selection and to drop duplicates between pages. Set before the first load, or call `ReloadAsync()` afterward. |
| `Items` | `IReadOnlyList<object>` | The items loaded so far. |
| `ItemsSource` | `IEnumerable?` | Items held in memory. Used when there is no `DataSource`. |
| `LoadError` | `string?` | What went wrong with the last load, or null. |
| `PageIndex` | `int` | The page to show, starting at 0. |
| `PageSize` | `int` | How many items a page holds. Changing it goes back to the first page. The default is `10`. |
| `SearchText` | `string?` | What to search for. Changing it loads the first page again. |
| `SearchTextSelector` | `Func<object, string>` | The text a search looks in, for local items. Set before the first load, or call `ReloadAsync()` afterward. |
| `SelectedKeys` | `ObservableCollection<object>` | The keys of the selected items, including items on pages that are not loaded. |
| `Sorts` | `ObservableCollection<DataGridQuerySort>` | The columns to sort by, in order of priority. Changing them loads the first page again. |
| `TotalCount` | `int?` | How many items match, or null when the source does not know. |
| `ValueSelector` | `Func<object, string, object?>` | Reads an item's value for a column key, for sorting and filtering local items. Set before the first load, or call `ReloadAsync()` afterward. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `CancelLoad()` | `void` | Stops the load that is running. |
| `Dispose()` | `void` | Stops loading and lets go of the source. |
| `LoadNextAsync()` | `Task` | Loads the next page and adds it to the end. |
| `LoadPreviousAsync()` | `Task` | Loads the previous page and adds it to the start. |
| `ReloadAsync()` | `Task` | Loads the current page again. |
| `RetryAsync()` | `Task` | Tries the last load again after it failed. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Changed` | `EventArgs` | Raised when the items, the selection or the loading state change. |

## Used by

- [`DataView.Model`](/csharp/data-view)

## See also

- [DataView component](/components/data-view)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
