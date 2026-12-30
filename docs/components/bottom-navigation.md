# Bottom Navigation

## Overview

The main areas of a phone app, in a bar at the bottom of the screen. Each has an icon, a label and, if you like, a badge.

Use it for three to five areas. For two, a [Segmented Control](/components/segmented-control) is enough. For more, or on a wide
window, use a [Navigation Drawer](/components/navigation-drawer).

## Examples

### Basic use

<Example example="bottom-navigation" poster="/snapshots/fig-bottom-navigation-light.png" posterDark="/snapshots/fig-bottom-navigation-dark.png" :height="560" phoneOnly />

```xml
<mw:BottomNavigation SelectedIndex="0">
  <mw:BottomNavigationItem Icon="⌂" Label="Home" />
  <mw:BottomNavigationItem Icon="✉" Label="Inbox" Badge="3" />
</mw:BottomNavigation>
```

Bind `SelectedIndex` or `SelectedItem`, and show the page that belongs to it above the bar. `Badge` is a short text, such as
the number of unread messages.

## Usage notes

- **To show fewer labels**, set `LabelPolicy` to `SelectedOnly` or `Never`. Screen readers still read them. Labels help most
  people, so keep them when they fit.
- **For an item that opens something in place of a page**, such as More, refuse it in `CanSelectIndex` and handle its
  `Tapped` event.
- **To react to a change**, handle `SelectionCommitted`. It has the previous index and the new one.

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`BottomNavigation`](/csharp/bottom-navigation) and [`BottomNavigationItem`](/csharp/bottom-navigation-item) list everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `BottomNavigationItem.Badge` | `string?` | `null` | Optional short badge displayed on the destination. |
| `BottomNavigationItem.Content` | `object?` | `null` | The label under the icon. <span class="millwork-from millwork-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `BottomNavigationItem.Icon` | `object?` | `null` | Content displayed beside the destination label. |
| `BottomNavigationItem.Label` | `string?` | `null` | Text naming the destination. |
| `CanSelectIndex` | `Func<int, bool>?` | `null` | Decides which destinations can be chosen by a tap, a key or `SelectIndex()`. A refused item still raises `Tapped`, so it can open a menu instead. |
| `ItemsSource` | `IEnumerable?` | `null` | The collection to show. Use it instead of writing the items in XAML. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `LabelPolicy` | [`BottomNavigationLabelPolicy`](/csharp/bottom-navigation-label-policy) | `Always` | Which items show their label. |
| `SelectedIndex` | `int` | `—` | The position of the selected item, counting from 0. It is -1 when nothing is selected. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `SelectedItem` | `object?` | `—` | The selected item, or null. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `SelectedItems` | `IList?` | `—` | Every selected item, when more than one can be. <span class="millwork-from millwork-from--avalonia">(Inherited from [ListBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ListBox))</span> |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `SelectIndex(int index)` | `bool` | Selects a valid destination index when CanSelectIndex allows it, preserving the selection binding. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `SelectionCommitted` | [`IndexSelectionChangedEventArgs`](/csharp/index-selection-changed-event-args) | Reports the previous and current selection after a committed change. |
| `SelectionChanged` | `SelectionChangedEventArgs` | Raised when the selection changes. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|BottomNavigation`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `MillworkBrushForegroundOnStatus` | Text and icons on solid success and danger fills. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `BottomNavigationItem:has-badge` | `Badge` is set. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDanger` | Background of the badge in `BottomNavigationItem`. |
| `MillworkBrushForegroundMuted` | Text of `BottomNavigationItem`. |
| `MillworkBrushForegroundOnStatus` | Text of the badge in `BottomNavigationItem`. |
| `MillworkBrushOutline` | Border of `BottomNavigation`. |
| `MillworkBrushPrimarySubtle` | Background of the pill in `BottomNavigationItem:selected`. |
| `MillworkBrushPrimaryText` | Text of `BottomNavigationItem:selected`. |
| `MillworkBrushSurfaceRaised` | Background of `BottomNavigation`. |
| `MillworkRadiusLg` | Corners of `BottomNavigationItem`. |
