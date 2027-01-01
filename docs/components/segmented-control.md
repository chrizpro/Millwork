# Segmented Control

## Overview

A row of joined segments for a small choice: a view switcher, a time range, a unit. One segment is selected at a time. It
can also be a row of toggles, such as bold, italic and underline.

It suits two to five short labels. With more, use a [Dropdown](/components/dropdown). To switch the page below it, use
[Tabs](/components/tabs), which screen readers announce as tabs.

## Examples

### Basic use

<Example
  example="segmented-control"
  poster="/snapshots/fig-segmented-control-light.png"
  posterDark="/snapshots/fig-segmented-control-dark.png"
  :height="600" />

```xml
<mw:SegmentedControl ItemsSource="{Binding Ranges}" SelectedItem="{Binding Range}" />
```

Bind `SelectedItem`, or `SelectedIndex` if you prefer a number. You can also write the segments in XAML as
`SegmentedControlItem`s. All segments are equally wide.

### Several at once

<Figure src="/snapshots/fig-segmented-control-outlined-light.png" dark="/snapshots/fig-segmented-control-outlined-dark.png" alt="Outlined segments: one of a set, several toggles on at once, and a disabled row" />

```xml
<mw:SegmentedControl Variant="Outlined" SelectionMode="Multiple, Toggle">
    <mw:SegmentedControlItem Content="B" FontWeight="Bold" IsSelected="{Binding IsBold}" />
    <mw:SegmentedControlItem Content="I" FontStyle="Italic" IsSelected="{Binding IsItalic}" />
    <mw:SegmentedControlItem Content="U" IsSelected="{Binding IsUnderlined}" />
</mw:SegmentedControl>
```

`SelectionMode="Multiple, Toggle"` lets each segment be switched on and off by itself. Bind the `IsSelected` of a segment to
read or set just that one.

`Variant` is the look. `Track` puts the segments on one shared surface and raises the selected one. `Outlined` gives each
segment its own border, which suits toggles and toolbars.

### Sizes

<Figure src="/snapshots/fig-segmented-control-sizes-light.png" dark="/snapshots/fig-segmented-control-sizes-dark.png" alt="A segmented control at small, medium and large sizes" />

`Size` is `Small`, `Medium` or `Large`.

## Usage notes

- **To keep some segments from being chosen**, set `CanSelectIndex`. It applies to taps, keys and your own code.
- **To change the selection from code** without losing a binding, use `SelectIndex()`, `SelectNext()` and
  `SelectPrevious()`. They return false when nothing changed.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`SegmentedControl`](/csharp/segmented-control) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CanSelectIndex` | `Func<int, bool>?` | `null` | Decides which segments can be chosen by a tap, a key or a method. |
| `IsReadOnly` | `bool` | `false` | Prevents user edits while allowing application bindings to update the displayed value. |
| `ItemsSource` | `IEnumerable?` | `null` | The segments. Inline SegmentedControlItem children work too. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `ItemTemplate` | `IDataTemplate?` | `null` | Builds the content of a segment. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `SelectedIndex` | `int` | `—` | The position of the selected item, counting from 0. It is -1 when nothing is selected. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `SelectedItem` | `object?` | `—` | The selected item, or null. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `SelectedItems` | `IList?` | `—` | Every selected item, when more than one can be. <span class="millwork-from millwork-from--avalonia">(Inherited from [ListBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ListBox))</span> |
| `SelectionMode` | `SelectionMode` | `Single` | How many items can be selected. `Multiple` and `Toggle` allow several, or none. <span class="millwork-from millwork-from--avalonia">(Inherited from [ListBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ListBox))</span> |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Visible height and typography scale of every segment. |
| `Variant` | [`SegmentedControlVariant`](/csharp/segmented-control-variant) | `Track` | `Track` shares one track; `Outlined` draws separate bordered segments. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `SelectIndex(int index)` | `bool` | Selects a segment by index. |
| `SelectNext()` | `bool` | Selects the next segment. |
| `SelectPrevious()` | `bool` | Selects the previous segment. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `SelectionCommitted` | [`IndexSelectionChangedEventArgs`](/csharp/index-selection-changed-event-args) | Raised after the selected segment changes. |
| `SelectionChanged` | `SelectionChangedEventArgs` | Raised when the selection changes. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|SegmentedControl`. A name with a colon is a state: add it to the type, as in `mw|SegmentedControl:large`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `SegmentedControl:large`, `SegmentedControl:medium`, `SegmentedControl:small` | `Size` has this value. |
| `SegmentedControl:outlined` | `Variant` has this value. |
| `SegmentedControlItem:large`, `SegmentedControlItem:medium`, `SegmentedControlItem:small` | The segmented control's `Size` has this value. |
| `SegmentedControlItem:outlined` | The segmented control's `Variant` is `Outlined`. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDisabledForeground` | Text of `SegmentedControlItem:disabled`. |
| `MillworkBrushFocusRing` | Border of `SegmentedControlItem:focus-visible`. |
| `MillworkBrushForeground` | Text of `SegmentedControlItem:selected`. |
| `MillworkBrushForegroundMuted` | Text of `SegmentedControlItem`. |
| `MillworkBrushHover` | Background of `SegmentedControlItem:outlined:pointerover`. |
| `MillworkBrushOutline` | Border of `SegmentedControlItem:outlined`. |
| `MillworkBrushPrimary` | Border of `SegmentedControlItem:outlined:selected`. |
| `MillworkBrushPrimarySubtle` | Background of `SegmentedControlItem:outlined:selected`. |
| `MillworkBrushPrimaryText` | Text of `SegmentedControlItem:outlined:selected`. |
| `MillworkBrushSurfaceRaised` | Background of `SegmentedControlItem:selected`. |
| `MillworkBrushSurfaceVariant` | Background of `SegmentedControl`. |
| `MillworkBorderThin` | Border thickness of `SegmentedControlItem:outlined`. |
| `MillworkFontSizeLg` | Text size of `SegmentedControlItem:large`. |
| `MillworkFontSizeMd` | Text size of `SegmentedControlItem`. |
| `MillworkFontSizeSm` | Text size of `SegmentedControlItem:small`. |
| `MillworkRadiusMd` | Corners of `SegmentedControl`. |
| `MillworkRadiusSm` | Corners of `SegmentedControlItem`. |
| `MillworkShadow1` | Shadow of `SegmentedControlItem:selected`. |
| `MillworkTouchTargetMin` | Touch min height of `SegmentedControlItem`. |
