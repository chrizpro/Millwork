# Tabs

## Overview

A strip of tabs above the content of the selected one. People press a tab, use the arrow keys, or swipe the content
sideways.

Use tabs for parts of one page that people switch between. For the main areas of an app, use a
[Navigation Drawer](/components/navigation-drawer) or [Bottom Navigation](/components/bottom-navigation). For steps in a
fixed order, use [Steps](/components/steps).

## Examples

### Basic use

<Example
  example="tabs"
  poster="/snapshots/fig-tabs-light.png"
  posterDark="/snapshots/fig-tabs-dark.png"
  :height="600"
  caption="Swipe the page, or press a tab. The button inside the first page still takes an ordinary press."
  />

```xml
<mw:Tabs SelectedIndex="{Binding Tab}">
    <mw:Tab Header="Overview"><views:OverviewView /></mw:Tab>
    <mw:Tab Header="Activity"><views:ActivityView /></mw:Tab>
    <mw:Tab Header="Files"><views:FilesView /></mw:Tab>
</mw:Tabs>
```

To create tabs from a collection, set `ItemsSource`, and `ContentTemplate` for the page of each item.

### Looks and position

<Figure src="/snapshots/fig-tabs-variants-light.png" dark="/snapshots/fig-tabs-variants-dark.png" alt="Tabs in the line, pills and enclosed variants, and tabs with the strip on the left" />

```xml
<mw:Tabs Variant="Pills">
    <mw:Tab Header="Overview" />
    <mw:Tab Header="Activity" />
</mw:Tabs>

<mw:Tabs Variant="Line" TabStripPlacement="Left">...</mw:Tabs>
```

`Variant` is the look:

- `Line`, the default, draws a rule along the strip and a bar under the selected tab.
- `Pills` tints the selected tab, without a rule.
- `Enclosed` puts the strip in a track and raises the selected tab out of it.

`TabStripPlacement` puts the strip at the `Top`, `Bottom`, `Left` or `Right`.

### Many tabs

Tabs are equally wide and fill the strip. Set `IsFitted="False"` to make each one as wide as its text. When they do not fit, the
strip scrolls and shows buttons at its ends. `ScrollButtons` decides when those appear, and `ShowHeaderScrollbar` adds a
scrollbar.

There is no menu that lists the hidden tabs. With many destinations, a
[Navigation Drawer](/components/navigation-drawer) is easier to scan.

## Usage notes

- **To stop someone from leaving a tab**, for example one with unsaved changes, set `CanSelectIndex`. It applies to presses,
  keys, swipes and your own code.
- **When a tab is slow to load**, set `ActivationMode="Manual"`. The arrow keys then only move the focus, and
  <kbd>Enter</kbd> or <kbd>Space</kbd> opens the tab.
- Buttons and scrolling lists inside a page keep working. A swipe starts only when the drag is clearly horizontal, and the
  page changes when the finger lifts. A drag on a slider, a chart, a text field or a row that can be swiped never changes the page.
- **To turn swiping off**, set `EnableSwipe="False"`.

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`Tabs`](/csharp/tabs) and [`Tab`](/csharp/tab) list everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `ActivationMode` | [`TabActivationMode`](/csharp/tab-activation-mode) | `Automatic` | Automatic activation selects on arrow navigation. Manual activation waits for Enter or Space. |
| `CanSelectIndex` | `Func<int, bool>?` | `null` | Decides which tabs can be chosen by a tap, a key, a swipe or a method. |
| `EnableSwipe` | `bool` | `true` | Whether dragging the content sideways, with a finger or the mouse, goes to the next tab. |
| `IsFitted` | `bool` | `true` | Stretches headers to equal widths. False sizes each header to its content. |
| `ItemsSource` | `IEnumerable?` | `null` | The collection to show. Use it instead of writing the items in XAML. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `LoopFocus` | `bool` | `true` | Arrow navigation wraps when true and skips disabled tabs. |
| `ScrollButtons` | [`OverflowButtonVisibility`](/csharp/overflow-button-visibility) | `Auto` | When to show buttons that scroll the headers. |
| `SelectedIndex` | `int` | `—` | The position of the selected item, counting from 0. It is -1 when nothing is selected. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `SelectedItem` | `object?` | `—` | The selected item, or null. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `ShowHeaderScrollbar` | `bool` | `false` | Shows a scrollbar under the headers when they do not fit. |
| `Tab.Content` | `object?` | `null` | What the tab selects. <span class="millwork-from millwork-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `Tab.Header` | `object?` | `null` | What the tab shows in the strip. <span class="millwork-from millwork-from--avalonia">(Inherited from [HeaderedContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_HeaderedContentControl))</span> |
| `Variant` | [`TabsVariant`](/csharp/tabs-variant) | `Line` | Line, Pills or Enclosed. Each tab inherits it. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `RevealSelectedHeader()` | `void` | Scrolls the strip so that the selected header is in view. The page around the tabs stays where it is. |
| `ScrollHeaders(int direction)` | `void` | Scrolls the headers: a negative direction toward the first tab, a positive one toward the last. |
| `SelectIndex(int index)` | `bool` | Selects an allowed tab. |
| `SelectNext()` | `bool` | Selects the next tab without moving beyond the end. |
| `SelectPrevious()` | `bool` | Selects the previous tab without moving beyond the start. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `SelectionCommitted` | [`IndexSelectionChangedEventArgs`](/csharp/index-selection-changed-event-args) | The selected tab changed, with previous and current indexes. |
| `SelectionChanged` | `SelectionChangedEventArgs` | Raised when the selection changes. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Tabs`. A name with a colon is a state: add it to the type, as in `mw|Tabs:enclosed`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `:pills`, `:enclosed` | Pseudo-classes on `Tabs` and `Tab`, set from `Variant`. |
| `:strip-left`, `:strip-right`, `:strip-bottom` | Pseudo-classes on `Tab`, set from `TabStripPlacement`. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `Tabs:enclosed`, `Tabs:pills` | `Variant` has this value. |
| `Tab:enclosed`, `Tab:pills` | `Variant` has this value. |
| `Tab:strip-bottom`, `Tab:strip-left`, `Tab:strip-right` | The tabs' `TabStripPlacement` has this value. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDisabledForeground` | Text of `Tab:disabled`. |
| `MillworkBrushForeground` | Text of `Tab:enclosed:selected`. |
| `MillworkBrushForegroundMuted` | Text of `Tab`. |
| `MillworkBrushHover` | Background of `Tab:pills:pointerover`, `Tab:enclosed:pointerover`, `Tab:focus-visible`. |
| `MillworkBrushOutline` | Border of the strip in `Tabs`. |
| `MillworkBrushPressed` | Background of `Tab:pressed`. |
| `MillworkBrushPrimary` | Background of the indicator in `Tab`. |
| `MillworkBrushPrimarySubtle` | Background of `Tab:pills:selected`. |
| `MillworkBrushPrimaryText` | Text of `Tab:selected`. |
| `MillworkBrushSurfaceRaised` | Background of the strip in `Tabs`; background of `Tab:enclosed:selected`. |
| `MillworkBrushSurfaceVariant` | Background of the strip in `Tabs:enclosed`. |
| `MillworkFontSizeMd` | Text size of `Tab`. |
| `MillworkRadiusMd` | Corners of the strip in `Tabs:enclosed`. |
| `MillworkRadiusPill` | Corners of `Tab:pills`. |
| `MillworkRadiusSm` | Corners of `Tab:enclosed`. |
