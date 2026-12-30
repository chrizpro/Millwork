# Sectioned List

## Overview

A scrolling list of groups, each with a header. It can ask for more when people reach the end, and show something when it is
empty. Use it for settings, or for a feed grouped by day.

It creates every row at once, so it is not for thousands of rows. For a long list, use a [List](/components/list) or a
[Data Grid](/components/data-grid).

## Examples

### Basic use

<Example
  example="sectioned-list"
  poster="/snapshots/fig-sectioned-list-light.png"
  posterDark="/snapshots/fig-sectioned-list-dark.png"
  :height="600"
  caption="Scroll to the end and more sections arrive. Empty it to see the empty state."
  phoneOnly />

```xml
<mw:SectionedList LoadMoreCommand="{Binding LoadMoreCommand}" IsLoadingMore="{Binding IsLoading}">
    <mw:SectionedList.EmptyContent>
        <mw:EmptyState Icon="✉" Title="No messages" Description="New conversations appear here." />
    </mw:SectionedList.EmptyContent>

    <mw:ListSection Header="Account" Footer="Signed in as mara@example.com">
        <mw:ListItem Value="On">Notifications</mw:ListItem>
        <mw:ListItem Value="Auto">Sync</mw:ListItem>
    </mw:ListSection>
</mw:SectionedList>
```

A `ListSection` has a `Header`, its rows and an optional `Footer`. Write the rows in XAML, or set `ItemsSource` and
`ItemTemplate` on the section.

### Loading more

`LoadMoreCommand` runs when people scroll near the end. `LoadMoreThreshold` is how near, in pixels.

Set `IsLoadingMore` to true while you load. The list then shows a progress ring and does not ask again. Set it to false when you are
done.

When the content is shorter than the list there is nothing to scroll, so it does not ask. Load enough to fill the
screen at the start.

### Nothing to show

<Figure src="/snapshots/fig-empty-state-light.png" dark="/snapshots/fig-empty-state-dark.png" alt="Two empty states: offline, and no search results with a Clear search action" />

```xml
<mw:EmptyState Icon="☁" Title="You are offline" Description="Check the connection and try again.">
    <mw:Button Content="Retry" Command="{Binding RetryCommand}" />
</mw:EmptyState>
```

```xml
<mw:EmptyState Icon="⌕" Title="No results" Description="Nothing matched “borealis”.">
    <mw:Button Content="Clear search" Variant="Tonal" Command="{Binding ClearSearchCommand}" />
</mw:EmptyState>
```

`EmptyContent` shows when there are no sections. An [Empty State](/components/empty-state) fits well: it says what is
missing and what people can do about it.

## Usage notes

- **To load more from code**, call `RequestLoadMore()`, and `CompleteLoadMore()` when you are done.
- Section headers scroll with their rows. They do not stick to the top.

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`SectionedList`](/csharp/sectioned-list), [`EmptyState`](/csharp/empty-state) and [`ListSection`](/csharp/list-section) list everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `EmptyContent` | `object?` | `null` | Shown when there are no sections. |
| `EmptyState.Content` | `object?` | `null` | An action, usually a button. <span class="millwork-from millwork-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `EmptyState.Description` | `string?` | `null` | Why, and what to do about it. |
| `EmptyState.Icon` | `object?` | `null` | A glyph or image above the title. |
| `EmptyState.Title` | `string?` | `null` | What is missing, in a few words. |
| `IsLoadingMore` | `bool` | `false` | Shows a progress ring and holds further requests. |
| `ItemsSource` | `IEnumerable?` | `null` | The collection to show. Use it instead of writing the items in XAML. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `ListSection.Footer` | `string?` | `null` | Explanatory text under the group. |
| `ListSection.Header` | `object?` | `null` | Caption above the group. <span class="millwork-from millwork-from--avalonia">(Inherited from [HeaderedItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_HeaderedItemsControl))</span> |
| `ListSection.ItemsSource` | `IEnumerable?` | `null` | The collection to show. Use it instead of writing the items in XAML. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `ListSection.ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `LoadMoreCommand` | `ICommand?` | `null` | Run when the list is scrolled near its end. |
| `LoadMoreCommandParameter` | `object?` | `null` | Passed to LoadMoreCommand. |
| `LoadMoreThreshold` | `double` | `120` | How close to the end, in pixels, counts as reaching it. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `CompleteLoadMore()` | `bool` | Ends the current load-more operation. |
| `RequestLoadMore()` | `bool` | Requests another page and marks the list busy until CompleteLoadMore. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `LoadMoreRequested` | `EventArgs` | Raised alongside LoadMoreCommand. |
| `LoadMoreCompleted` | `EventArgs` | CompleteLoadMore ended the busy state. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|SectionedList`. A name with a colon is a state: add it to the type, as in `mw|SectionedList:loading-more`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `SectionedList:loading-more` | `IsLoadingMore` is true. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushForegroundMuted` | Text of the header presenter in `ListSection`. |
| `MillworkBrushForegroundSubtle` | Text of the footer in `ListSection`. |
| `MillworkBrushSurfaceRaised` | Background of `ListSection`. |
| `MillworkFontSizeSm` | Text size of the header presenter in `ListSection`; text size of the footer in `ListSection`. |
| `MillworkRadiusLg` | Corners of `ListSection`. |
