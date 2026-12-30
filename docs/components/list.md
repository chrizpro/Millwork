# List

## Overview

`List` is a selectable, data-driven collection of rows, and `ListItem` is the row. A `List` creates a `ListItem` for each item and takes care of selection, dividers and density. A `ListItem` also works by itself: drop a few in a panel for a menu, a settings screen or an inbox, with no list around them.

## Examples

<Example example="list" poster="/snapshots/fig-list-light.png" posterDark="/snapshots/fig-list-dark.png" :height="400" caption="A selected row, supporting text, trailing metadata, and dividers." />

```xml
<kit:List SelectedItem="{Binding SelectedMessage}" SelectionMode="Single">
  <kit:ListItem LeadingContent="◉" SupportingText="Ada Lovelace" TrailingContent="Today">
    Design review
  </kit:ListItem>
  <kit:ListItem LeadingContent="▤" SupportingText="Grace Hopper" TrailingContent="Yesterday">
    Release notes
  </kit:ListItem>
</kit:List>
```

`List` derives from Avalonia's `ListBox`, so selection modes, keyboard navigation, `ItemsSource`, `ItemTemplate` and `SelectedItem` work the way you already know. It uses a virtualizing stack panel, so a long `ItemsSource` does not need every row on screen. For a collection of your own objects, set `ItemsSource` and an `ItemTemplate`, or let the rows be plain `ListItem`s:

```xml
<kit:List ItemsSource="{Binding Messages}" SelectedItem="{Binding Selected}">
  <kit:List.ItemTemplate>
    <DataTemplate x:DataType="vm:Message">
      <TextBlock Text="{Binding Subject}" />
    </DataTemplate>
  </kit:List.ItemTemplate>
</kit:List>
```

### The row

A row has a main line, `Content`, and four optional slots:

| Slot | What it is for |
| --- | --- |
| `LeadingContent` | An icon, avatar or other content before the text. |
| `SupportingText` | A second, quieter line under the main one. |
| `TrailingContent` | Metadata or an action after the text, such as a date or a chevron. |
| `Value` or `ValueContent` | The current setting at the trailing edge. See below. |

`LeadingContentTemplate`, `TrailingContentTemplate` and `ValueContentTemplate` draw slot data from a view model. Every slot is optional, and a row with none closes up around its text.

### Density, gutters and dividers

Row defaults are set once on the list and inherited by every row. A row can override any of them.

```xml
<kit:List Header="Recent documents" IsDense="True" DisableGutters="True"
          DividerInset="14,0,0,0" ShowDividers="True">
  <kit:ListItem Content="Release notes" SupportingText="Updated today" />
</kit:List>
```

`Header` and `HeaderTemplate` put content above the scrolling rows. `IsDense` shortens the rows, `DisableGutters` removes their horizontal padding, `DividerInset` indents the rule between rows, and `ShowDividers="False"` removes it for a softer, grouped look. Dense rows keep a 44 pixel hit target on touch screens.

### A row on its own

<Figure src="/snapshots/fig-list-item-light.png" dark="/snapshots/fig-list-item-dark.png" alt="Six rows on a surface: plain, with leading and trailing content, selected, and two settings rows with a value" />

<Example example="list-item-options" poster="/snapshots/fig-list-item-options-light.png" posterDark="/snapshots/fig-list-item-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<kit:ListItem LeadingContent="●" SupportingText="Manage notification preferences." TrailingContent="›">Notifications</kit:ListItem>
<kit:ListItem Content="Selected row" SupportingText="IsSelected is two-way" IsSelected="{Binding IsCurrent}" />
```

Outside a list, a `ListItem` is a presentation row. It does not select itself or raise a click, so set `IsSelected` from your own state, or call `Select()`, `Deselect()` and `ToggleSelection()`, which keep a binding intact. `SelectionChanged` reports the change without turning the row into a button. Put a command on the control you place in `TrailingContent`, such as a button, when the row needs an action.

### A value for settings

A row in a preferences screen shows the current choice at its trailing edge. `Value` is that text, and `ValueContent` replaces it with any content, such as a switch.

```xml
<kit:ListItem SupportingText="Use your device preference." Value="System">Appearance</kit:ListItem>

<kit:ListItem Content="Notifications" IsDense="True">
  <kit:ListItem.ValueContent>
    <kit:Switch IsChecked="{Binding NotificationsEnabled}" />
  </kit:ListItem.ValueContent>
</kit:ListItem>
```

The trailing edge shows one thing: `TrailingContent` first, then `ValueContent`, then the text `Value`. Embedded controls own their commands and bindings, and the row does not intercept their input. Put these rows in a [Sectioned List](/components/sectioned-list) for the grouped look of a settings screen.

## Usage notes

Use a `List` when people choose among rows, or when the rows come from a collection. Use bare `ListItem`s for a short, fixed set of rows that are not a selection, such as a settings screen. For rows of comparable columns, use a [Data Grid](/components/data-grid); for cards, tiles or an unknown total, a [Data View](/components/data-view).

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`List`](/csharp/list) and [`ListItem`](/csharp/list-item) list everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `List.DisableGutters` | `bool` | `false` | Removes horizontal row padding, inherited by rows. |
| `List.DividerInset` | `Thickness` | `0` | Insets the row dividers, inherited by rows. |
| `List.Header` | `object?` | `null` | Optional fixed header above the scrollable rows. |
| `List.HeaderTemplate` | `IDataTemplate?` | `null` | Template for the fixed header. |
| `List.IsDense` | `bool` | `false` | Uses compact row spacing. Inherited by rows unless locally overridden. |
| `List.ItemsSource` | `IEnumerable?` | `null` | The collection the rows are created from. <span class="kit-from kit-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `List.ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. <span class="kit-from kit-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `List.SelectedIndex` | `int` | `—` | ListBox selection state and behavior. <span class="kit-from kit-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `List.SelectedItem` | `object?` | `—` | ListBox selection state and behavior. <span class="kit-from kit-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `List.SelectedItems` | `IList?` | `—` | Every selected item, when more than one can be. <span class="kit-from kit-from--avalonia">(Inherited from [ListBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ListBox))</span> |
| `List.ShowDividers` | `bool` | `true` | Adds a rule between rows. |
| `ListItem.Content` | `object?` | `null` | The main line of the row. <span class="kit-from kit-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `ListItem.DisableGutters` | `bool` | `false` | Removes horizontal padding, normally inherited from the list. |
| `ListItem.DividerInset` | `Thickness` | `0` | Insets the bottom rule, normally inherited from the list. |
| `ListItem.HasDivider` | `bool` | `false` | Whether the row has a bottom rule. Managed by the list. |
| `ListItem.IsDense` | `bool` | `false` | Compact spacing, normally inherited from the list. |
| `ListItem.IsSelected` | `bool` | `false` | Whether the row is selected. Two-way. A list sets it for the rows it creates. <span class="kit-from kit-from--avalonia">(Inherited from [ListBoxItem](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ListBoxItem))</span> |
| `ListItem.LeadingContent` | `object?` | `null` | Icon or other content before the main text. |
| `ListItem.LeadingContentTemplate` | `IDataTemplate?` | `null` | Template for leading content. |
| `ListItem.SupportingText` | `string?` | `null` | Optional line under the main content. |
| `ListItem.TrailingContent` | `object?` | `null` | Metadata or an action after the main text. |
| `ListItem.TrailingContentTemplate` | `IDataTemplate?` | `null` | Template for trailing content, such as a secondary action. |
| `ListItem.Value` | `string?` | `null` | A short value at the trailing edge, such as the current setting. Hidden when `TrailingContent` or `ValueContent` is set. |
| `ListItem.ValueContent` | `object?` | `null` | Custom content in place of the text `Value`, such as a switch. |
| `ListItem.ValueContentTemplate` | `IDataTemplate?` | `null` | Template for `ValueContent`. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ListItem.Deselect()` | `bool` | Clears selection while preserving its binding. False when it was not selected. |
| `ListItem.Select()` | `bool` | Selects the row while preserving its binding. False when it already is. |
| `ListItem.ToggleSelection()` | `bool` | Toggles selection. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `List.SelectionChanged` | `SelectionChangedEventArgs` | Raised when the selection changes. <span class="kit-from kit-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `ListItem.SelectionChanged` | `EventArgs` | Raised after the row's selection state changes. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `kit|List`. A name with a colon is a state: add it to the type, as in `kit|List:has-header`. A name that starts with `Kit` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `KitBrushFocusRing` | The row's outline when focused from the keyboard. |
| `KitBrushForeground` | Row text. |
| `KitBrushForegroundMuted` | Supporting text and the value. |
| `KitBrushHover` | A row under the pointer. |
| `KitBrushOutline` | The rule between rows. |
| `KitBrushPrimarySubtle` | A selected row. |
| `KitFontSizeSm` | Supporting text size. |
| `KitTouchTargetMin` | The least height of a dense row on a touch screen. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `List:has-header` | `Header` is set. |
| `ListItem:custom-value` | `ValueContent` is set. |
| `ListItem:dense` | `IsDense` is true. |
| `ListItem:divided` | A line is drawn under it. |
| `ListItem:has-leading` | There is something before the text. |
| `ListItem:has-supporting` | There is a second line of text. |
| `ListItem:has-trailing` | There is something after the text. |
| `ListItem:no-gutters` | `DisableGutters` is true. |
| `ListItem:touch` | The last input was a finger. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `KitBrushFocusRing` | Border of `ListItem:focus-visible`. |
| `KitBrushForeground` | Text of `ListItem`. |
| `KitBrushForegroundMuted` | Text of the supporting in `ListItem`; text of the value text in `ListItem`. |
| `KitBrushHover` | Background of `ListItem:pointerover`. |
| `KitBrushOutline` | Border of `List`; background of the divider in `ListItem`. |
| `KitBrushPrimarySubtle` | Background of `ListItem:selected`. |
| `KitBrushSurfaceRaised` | Background of `List`. |
| `KitFontSizeSm` | Text size of the supporting in `ListItem`. |
| `KitRadiusMd` | Corners of `List`. |
| `KitTouchTargetMin` | Minimum height of `ListItem:dense:touch`. |
