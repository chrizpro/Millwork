# Data Paginator

## Overview

`DataPaginator` is the footer under a page of records: which rows are showing, how many per page, and buttons for the
first, previous, next and last page. It does not load or slice anything. It tells you which page was asked for, and
you show it. [Data Grid](/components/data-grid) and [Data View](/components/data-view) have paging built in, so reach
for this control when you lay out the records yourself.

## Examples

<Example example="composition-examples" poster="/snapshots/fig-data-paginator-light.png" posterDark="/snapshots/fig-data-paginator-dark.png" :height="760" caption="The live example holds the paginator together with the other small composition controls." />

Bind the page, the page size and the total. `PageIndex` and `PageSize` bind two-way.

```xml
<StackPanel Spacing="12">
    <ItemsControl ItemsSource="{Binding Rows}" />
    <kit:DataPaginator PageIndex="{Binding PageIndex}"
                       PageSize="{Binding PageSize}"
                       TotalCount="{Binding Total}"
                       PageRequested="OnPageRequested" />
</StackPanel>
```

```csharp
private async void OnPageRequested(object? sender, EventArgs e)
{
    var pager = (DataPaginator)sender!;
    await ViewModel.LoadAsync(pager.PageIndex, pager.PageSize);
}
```

`PageRequested` fires when someone presses a button or picks another page size, and not when a binding changes
`PageIndex`. `PageIndex` starts at 0, so row numbers are `PageIndex * PageSize + 1` onward.

### When the total is unknown

Leave `TotalCount` unset when counting is slow or impossible. The summary then shows the page number, the last-page
button turns off, and `HasNextPage` decides whether there is a next page. A common way to know is to ask the
server for one record more than you show.

```csharp
var found = await repository.GetAsync(skip: page * size, take: size + 1);
pager.HasNextPage = found.Count > size;
Rows = found.Take(size).ToList();
```

### Page sizes

`PageSizes` holds the choices: 10, 25, 50 and 100. Change the collection to offer others. A `PageSize` that is not in
the list is added to it. Choosing a size goes back to the first page.

```csharp
pager.PageSizes.Clear();
foreach (var size in new[] { 12, 24, 48 }) pager.PageSizes.Add(size);
pager.PageSize = 24;
```

## Usage notes

If `TotalCount` shrinks, because of a filter or a deleted record, the paginator moves back to the last page that still
exists. That is a change of `PageIndex` and not a request, so reload from the binding in that case.

On a narrow window the parts wrap onto a second line. For a feed people scroll through, "load more" is often a better
fit than pages: see [Data View](/components/data-view#paging-or-load-more). For dots under a carousel, use
[Page Indicator](/components/page-indicator).

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`DataPaginator`](/csharp/data-paginator) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `HasNextPage` | `bool` | `false` | Whether another page follows. Only read when the total is unknown. |
| `PageIndex` | `int` | `0` | The current page, starting at 0. |
| `PageSize` | `int` | `10` | How many rows a page holds. |
| `PageSizes` | `ObservableCollection<int>` | `—` | The page sizes people can choose from. |
| `TotalCount` | `int?` | `null` | How many rows there are in all, or null when you do not know. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `RequestPage(int page)` | `bool` | Goes to a page as if its button had been pressed. Returns false when there is no such page. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `PageRequested` | `EventArgs` | Raised when another page or page size is chosen. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `kit|DataPaginator`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| Kit surface, foreground, primary and outline resources | Shared colors used by the composed/native controls. |
