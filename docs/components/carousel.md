# Carousel

## Overview

Full-width pages, one at a time. People swipe or drag, press a dot, or use arrows if you turn them on. It suits an
introduction to an app, photos and product highlights.

People often miss what is on the later pages, so do not put anything there that they must see.

## Examples

### Basic use

<Example
  example="carousel"
  poster="/snapshots/fig-carousel-light.png"
  posterDark="/snapshots/fig-carousel-dark.png"
  :height="600"
  caption="Swipe or drag between the pages, press a dot, and try the arrows and automatic movement." />

```xml
<mw:Carousel SelectedIndex="{Binding Page}">
    <views:WelcomeView />
    <views:FeaturesView />
    <views:SignInView />
</mw:Carousel>
```

`SelectedIndex` binds two-way. To create pages from a collection, set `ItemsSource` and `ItemTemplate`.

### Arrows

```xml
<mw:Carousel ShowArrows="True" IsLooping="True">
    ...
</mw:Carousel>
```

`ShowArrows` draws a button at each side, for people with a mouse. Each arrow disables itself at the first or last page, unless
`IsLooping` is on. The arrows lie over the page, so keep about 44 pixels free at the sides.

### Moving by itself

```xml
<mw:Carousel AutoPlay="True" AutoPlayInterval="0:0:5" IsPaused="{Binding Paused}">
    ...
</mw:Carousel>
```

`AutoPlay` shows each page for `AutoPlayInterval` and then starts again from the first. It waits while the pointer is over it, while focus
is inside it and while a finger is down. A small button beside the dots pauses it, and `IsPaused` does the same from your
view model.

It does not move when people have asked for less motion (`MillworkPreferences.ReduceMotion`). Avoid it for text that people need to
read.

### The dots

```xml
<mw:PageIndicator Count="4" SelectedIndex="{Binding Step}" />
```

The dots are a control of their own, the [Page Indicator](/components/page-indicator). `IndicatorMode` changes them to text or a progress track, and `ShowIndicator="False"`
removes them.

## Usage notes

- **To turn swiping off**, for example around a map or a drawing, set `EnableSwipe="False"`. A drag on a slider, a chart, a text field
  or a row that can be swiped never changes the page.
- **To keep people on a page**, for example until they accept the terms, set `CanSelectIndex`.
- **From code**, `MoveNext()`, `MovePrevious()` and `MoveTo()` return false when the page did not change.

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`Carousel`](/csharp/carousel) and [`PageIndicator`](/csharp/page-indicator) list everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `AutoPlay` | `bool` | `false` | Moves to the next page on a timer, wrapping at the end. Waits while hovered, focused or pressed, and is off under reduced motion. |
| `AutoPlayInterval` | `TimeSpan` | `5 s` | Time each page is shown. At least 200 milliseconds. |
| `CanSelectIndex` | `Func<int, bool>?` | `null` | Decides which pages people can go to. |
| `EnableSwipe` | `bool` | `true` | Whether dragging a page sideways, with a finger or the mouse, goes to the next one. |
| `IndicatorMode` | [`PageIndicatorMode`](/csharp/page-indicator-mode) | `Dots` | Presentation used by the page indicator. |
| `IsLooping` | `bool` | `false` | Wraps swipe and MoveNext/MovePrevious at either end. |
| `IsPaused` | `bool` | `false` | Holds automatic movement still. Two-way; the pause button toggles it. |
| `IsPlaying` | `bool` | `—` | True while the timer is actually advancing pages. |
| `ItemsSource` | `IEnumerable?` | `null` | The collection to show. Use it instead of writing the items in XAML. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `PageIndicator.Count` | `int` | `0` | How many dots. |
| `SelectedIndex` | `int` | `0` | The position of the selected item, counting from 0. It is -1 when nothing is selected. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `SelectedItem` | `object?` | `—` | The selected item, or null. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `ShowArrows` | `bool` | `false` | Shows previous and next buttons over the pages. |
| `ShowIndicator` | `bool` | `true` | Whether the row of dots is shown. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `AdvanceAutoPlay()` | `bool` | Moves one page forward the way a timer tick does, wrapping at the end. |
| `MoveNext()` | `bool` | Moves forward, wrapping when `IsLooping` is true. |
| `MovePrevious()` | `bool` | Moves backward, wrapping when `IsLooping` is true. |
| `MoveTo(int index)` | `bool` | Moves to an allowed page. |
| `PageIndicator.SelectIndex(int index)` | `bool` | Selects an allowed dot and preserves its binding. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `PageChanged` | [`IndexSelectionChangedEventArgs`](/csharp/index-selection-changed-event-args) | The current page changed. |
| `SelectionChanged` | `SelectionChangedEventArgs` | Raised when the selection changes. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `PageIndicator.SelectionCommitted` | [`IndexSelectionChangedEventArgs`](/csharp/index-selection-changed-event-args) | A pointer or method selected a dot. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Carousel`. A name with a colon is a state: add it to the type, as in `mw|Carousel:arrows`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

Use the properties above for presentation options and [theme tokens](/guide/theming) for application-wide appearance.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:arrows` | `ShowArrows` is true. |
| `:autoplay` | `AutoPlay` is true. |
| `:paused` | `IsPaused` is true. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushForeground` | Text of the carousel arrow. |
| `MillworkBrushForegroundMuted` | Text of the carousel playpause. |
| `MillworkBrushOutline` | Border of the carousel arrow. |
| `MillworkBrushSurfaceRaised` | Background of the carousel arrow. |
