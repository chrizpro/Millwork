# Page Indicator

## Overview

A row of dots that shows which page people are on. A [Carousel](/components/carousel) already has one. Use it by itself when
you show the pages in another way.

For steps with names, use [Steps](/components/steps). For the pages of a table, use a
[Data Paginator](/components/data-paginator).

## Examples

### Basic use

```xml
<mw:PageIndicator Count="5" SelectedIndex="{Binding CurrentPage, Mode=TwoWay}" />
```

<Example example="page-indicator" poster="/snapshots/fig-page-indicator-light.png" posterDark="/snapshots/fig-page-indicator-dark.png" :height="300" caption="Press a dot to select its page." />

Pressing a dot selects its page. The arrow keys, <kbd>Home</kbd> and <kbd>End</kbd> work as well.

## Usage notes

- **With more than about eight pages**, set `Mode` to `Text`, which shows the page and the total, or to `Progress`, which shows
  a filled track.
- **To lock some pages**, set `CanSelectIndex`.
- `DotSize` and `Spacing` change the dots.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`PageIndicator`](/csharp/page-indicator) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CanSelectIndex` | `Func<int, bool>?` | `null` | Decides which pages can be selected. |
| `Count` | `int` | `0` | Number of pages. |
| `DotSize` | `double` | `8` | How wide each dot is, in pixels. |
| `Mode` | [`PageIndicatorMode`](/csharp/page-indicator-mode) | `Dots` | Chooses dots, text, or a progress track. |
| `SelectedIndex` | `int` | `0` | Two-way current page index. |
| `Spacing` | `double` | `8` | The gap between dots, in pixels. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `SelectIndex(int index)` | `bool` | Selects a valid, allowed index. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `SelectionCommitted` | [`IndexSelectionChangedEventArgs`](/csharp/index-selection-changed-event-args) | Reports previous and new index after selection through the control. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|PageIndicator`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

Use the properties above for presentation options and [theme tokens](/guide/theming) for application-wide appearance.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushOutlineStrong` | The other pages. |
| `MillworkBrushPrimary` | The current page. |
