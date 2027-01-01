# Pick List

## Overview

Moves an ordered subset between available and chosen collections. It suits permission editors,
report columns and assignment screens where the resulting order matters.

## Examples

```xml
<mw:PickList SourceItems="{Binding AvailableColumns}"
             TargetItems="{Binding ReportColumns}"
             SourceHeader="Available columns"
             TargetHeader="In the report"
             Moved="OnColumnsMoved" />
```

<Example example="pick-list" poster="/snapshots/fig-pick-list-light.png" posterDark="/snapshots/fig-pick-list-dark.png" :height="500" caption="Move one or many items between lists, then reorder the chosen collection." />

The control edits both supplied `IList` instances in place, so use mutable collections. Double-click
also moves an item. `ItemTemplate` is shared by both sides. Set `CanReorder="False"` when target
order has no meaning.

In less than 480 pixels the lists go under each other, and the arrows turn with them. That takes more height, so use
`MinHeight` rather than `Height` when the page is also for phones.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`PickList`](/csharp/pick-list) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CanReorder` | `bool` | `true` | Shows target ordering actions. |
| `ItemTemplate` | `IDataTemplate?` | `null` | Shared row template. |
| `ItemTextSelector` | `Func<object, string>?` | `null` | The text an item is searched by. Unset, the item's `ToString` is used. |
| `ShowFilters` | `bool` | `false` | Shows search fields and select-all actions above each list. |
| `SourceFilter` | `string` | `empty` | Search text for available items. |
| `SourceHeader` | `object?` | `"Available"` | Caption above the available list. |
| `SourceItems` | `IList?` | `null` | What can be chosen. Edited in place as items move. |
| `TargetFilter` | `string` | `empty` | Search text for chosen items. |
| `TargetHeader` | `object?` | `"Chosen"` | Caption above the chosen list. |
| `TargetItems` | `IList?` | `null` | What has been chosen, in order. Edited in place as items move. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `MoveAllToSource()` | `bool` | Moves every visible chosen item back to the available list. |
| `MoveAllToTarget()` | `bool` | Moves every visible available item to the chosen list. |
| `MoveDown()` | `bool` | Moves the selected chosen items one place later. |
| `MoveItems(IEnumerable<object> items, PickListDirection direction)` | `bool` | Moves specified items programmatically. |
| `MoveToSource()` | `bool` | Moves the selected chosen items back to the available list. |
| `MoveToTarget()` | `bool` | Moves the selected available items to the end of the chosen list. |
| `MoveUp()` | `bool` | Moves the selected chosen items one place earlier. |
| `RefreshFilters()` | `void` | Refreshes visible items after plain list or label changes. |
| `SelectAllVisibleSource(bool select = true)` | `void` | Selects all visible available items, or clears their selection. |
| `SelectAllVisibleTarget(bool select = true)` | `void` | Selects all visible chosen items, or clears their selection. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Moved` | [`PickListMovedEventArgs`](/csharp/pick-list-moved-event-args) | Reports moved items and direction after the collections change. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|PickList`. A name with a colon is a state: add it to the type, as in `mw|PickList:reorderable`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:reorderable` | `CanReorder` is true. |
| `:stacked` | The control is less than 480 wide, so its lists are under each other. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushForegroundMuted` | Text of the source header; text of the target header. |
| `MillworkFontSizeSm` | Text size of the source header; text size of the target header. |
