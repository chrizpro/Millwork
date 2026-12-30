# Dropdown

## Overview

Picks one item from a list that opens under the field. On a phone the list opens as a sheet instead.

- For two to five short options, a [Segmented Control](/components/segmented-control) or
  [Radio Buttons](/components/radio-button) show them all at once.
- To search, to choose several, or to load results from a server, use [Autocomplete](/components/autocomplete).
- For nested choices, use [Tree Select](/components/tree-select).

## Examples

### Basic use

```xml
<mw:Dropdown Label="Environment"
             PlaceholderText="Choose one"
             ItemsSource="{Binding Environments}"
             SelectedItem="{Binding Environment}"
             IsClearable="True" />
```

It is an Avalonia `ComboBox`, so `ItemsSource`, `ItemTemplate`, `SelectedItem` and `DisplayMemberBinding` work as they do
there. Typing jumps to an item that starts with those letters.

### The field

<Example
  example="dropdown-field"
  poster="/snapshots/dropdown-field-light.png"
  posterDark="/snapshots/dropdown-field-dark.png"
  :height="600" />

`Variant` is the look of the field, `Size` its height, and `Icon` is shown at the start of it.

### Validation

<Example
  example="dropdown-validation"
  poster="/snapshots/dropdown-validation-light.png"
  posterDark="/snapshots/dropdown-validation-dark.png"
  :height="470"
  caption="Clear the ErrorText field and the helper text comes back on its own." />

```xml
<mw:Dropdown Label="Environment"
             HelperText="Applies to the next deployment."
             ErrorText="{Binding EnvironmentError}"
             ItemsSource="{Binding Environments}"
             SelectedItem="{Binding Environment}" />
```

`ErrorText` takes the place of `HelperText` and gives the field its error look. Clear it and the helper text returns.
[Validation](/validation/) can fill it in from rules.

### Clearing, loading and disabled

<Example
  example="dropdown-states"
  poster="/snapshots/dropdown-states-light.png"
  posterDark="/snapshots/dropdown-states-dark.png"
  :height="520" />

- `IsClearable` adds a button that clears the selection.
- `IsLoading` shows a spinner and keeps the list closed while your items are being fetched.

### Choosing on a phone

<Example
  example="dropdown-presentation"
  poster="/snapshots/mobile-sheet-light.png"
  posterDark="/snapshots/mobile-sheet-dark.png"
  device="phone"
  caption="This one starts on Phone. Open the list to see the sheet, then switch to Desktop and open it again." />

In a compact window the list opens as a sheet, with rows that are easy to press. Your XAML stays the same. It depends on the
width of the window and not on touch, so a laptop with a touch screen keeps the popup.

| `Presentation` | Behavior |
| --- | --- |
| `Auto` | A sheet in a compact window, a popup everywhere else. The default. |
| `Popup` | Always the anchored popup. |
| `Sheet` | Always the sheet — for a list long enough that a popup is the wrong shape. |

The sheet is titled with `SheetTitle`, or else with the `Label`.

### Refuse an item

```csharp
environmentDropdown.CanSelectItem = item => ((Environment)item).IsAvailable;
environmentDropdown.SelectionCommitted += (_, e) => Save(e.Item);
```

`CanSelectItem` is asked for every choice, and the field goes back to the last allowed item when it says no. To use the same
rule in several places, [derive a control](/csharp/derive).

## Usage notes

- `SelectionCommitted` is raised after a choice was accepted, with the old and the new item. A choice your code or a binding
  makes counts too, so if you save on it, compare `Item` with what is already saved.
- `Open()` and `Close()` work for the popup and the sheet.
- Pressing the label or the helper text does not open the list.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`Dropdown`](/csharp/dropdown) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CanSelectItem` | `Func<object, bool>?` | `null` | An optional per-instance rule that decides whether an item can be committed. |
| `ErrorText` | `string?` | `null` | Validation message. Non-empty switches the field to its error appearance and replaces HelperText. |
| `HelperText` | `string?` | `null` | Guidance below the field. |
| `Icon` | `object?` | `null` | A glyph, an image or any control at the start of the field. |
| `IconTemplate` | `IDataTemplate?` | `null` | Template used to render `Icon`. |
| `IsClearable` | `bool` | `false` | Shows a clear button while something is selected. |
| `IsLoading` | `bool` | `false` | Progress ring in place of the chevron; stops taking input without touching IsEnabled. |
| `IsReadOnly` | `bool` | `false` | Prevents user edits while allowing application bindings to update the displayed value. |
| `ItemsSource` | `IEnumerable?` | `null` | The collection to show. Use it instead of writing the items in XAML. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `Label` | `string?` | `null` | Caption above the field. |
| `PlaceholderText` | `string?` | `null` | Shown in the field while nothing is selected. <span class="millwork-from millwork-from--avalonia">(Inherited from [ComboBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ComboBox))</span> |
| `Presentation` | [`DropdownPresentation`](/csharp/dropdown-presentation) | `Auto` | Auto, Popup or Sheet. Auto uses a sheet in a compact window and a popup everywhere else. |
| `SelectedIndex` | `int` | `—` | The position of the selected item, counting from 0. It is -1 when nothing is selected. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `SelectedItem` | `object?` | `—` | The selected item, or null. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `SheetTitle` | `string?` | `null` | Caption at the top of the sheet. Falls back to Label, then PlaceholderText. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | Small, Medium or Large. Raised to the 44px floor on touch. |
| `Text` | `string?` | `empty` | The text of the selected item. <span class="millwork-from millwork-from--avalonia">(Inherited from [ComboBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ComboBox))</span> |
| `UsesSheet` | `bool` | `—` | Whether this dropdown would open a sheet rather than a popup right now. |
| `Variant` | [`FieldVariant`](/csharp/field-variant) | `Outlined` | Outlined, filled, or flushed: a line under the text and nothing else. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `ClearSelection()` | `void` | Resets SelectedItem and SelectedIndex without replacing their bindings. |
| `Close()` | `bool` | Closes the popup or compact sheet. Returns whether a presentation was open. |
| `Open()` | `bool` | Opens the popup or compact sheet. Returns false while loading or when no presenter can open. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Opened` | `EventArgs` | Raised when either popup or sheet presentation opens. |
| `Closed` | `EventArgs` | Raised when either popup or sheet presentation closes. |
| `SelectionCommitted` | [`DropdownSelectionEventArgs`](/csharp/dropdown-selection-event-args) | An allowed selection was committed; exposes the previous and current items. |
| `SelectionChanged` | `SelectionChangedEventArgs` | Raised when the selection changes. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Dropdown`. A name with a colon is a state: add it to the type, as in `mw|Dropdown:clearable`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `MillworkDropdownClearTheme` | The clear button. |
| `MillworkDropdownItemTheme` | A row in the list. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:clearable` | `IsClearable` is true and there is something to clear. |
| `:error` | `ErrorText` is set. |
| `:field-filled`, `:field-flushed`, `:field-outlined` | `Variant` has this value. |
| `:has-helper` | `HelperText` or `ErrorText` is set. |
| `:has-icon` | `Icon` is set. |
| `:has-label` | `Label` is set. |
| `:has-value` | Something is selected. |
| `:large`, `:medium`, `:small` | `Size` has this value. |
| `:loading` | `IsLoading` is true. |
| `:pointer` | The last input was a mouse or a pen. |
| `:sheet` | `Presentation` has this value. |
| `:touch` | The last input was a finger. |
| `:width-compact` | The window is 600 wide or less. |
| `:width-expanded` | The window is wider than 1024. |
| `:width-medium` | The window is between 600 and 1024 wide. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDanger` | Border of the field in `:error`. |
| `MillworkBrushDangerText` | Text of the helper in `:error`; text of the label in `:error`. |
| `MillworkBrushDisabledBackground` | Background of the field in `:disabled`. |
| `MillworkBrushDisabledForeground` | Text of the selection box in `:disabled`; text of the placeholder in `:disabled`. |
| `MillworkBrushDisabledOutline` | Border of the field in `:disabled`. |
| `MillworkBrushFocusRing` | Border of the focus ring in `:focus-visible`. |
| `MillworkBrushForeground` | Text. |
| `MillworkBrushForegroundMuted` | Text of the label; line of the chevron. |
| `MillworkBrushForegroundSubtle` | Text of the placeholder; text of the helper; border of the field in `:pointer:field-flushed:pointerover`. |
| `MillworkBrushOutline` | Border. |
| `MillworkBrushOutlineStrong` | Border of the field in `:pointer:field-outlined:pointerover`; border in `:field-flushed`. |
| `MillworkBrushPopupBackground` | Background of the frame. |
| `MillworkBrushPopupBorder` | Border of the frame. |
| `MillworkBrushPrimary` | Border of the field in `:dropdownopen`. |
| `MillworkBrushSurfaceRaised` | Background. |
| `MillworkBrushSurfaceSunken` | Background of the field in `:pointer:field-filled:pointerover`. |
| `MillworkBrushSurfaceVariant` | Background in `:field-filled`. |
| `MillworkBorderThin` | Border thickness. |
| `MillworkControlHeightLg` | Minimum height in `:large`. |
| `MillworkControlHeightMd` | Minimum height. |
| `MillworkControlHeightSm` | Minimum height in `:small`. |
| `MillworkFontSizeLg` | Text size in `:large`. |
| `MillworkFontSizeMd` | Text size. |
| `MillworkFontSizeSm` | Text size of the label; text size of the helper; text size in `:small`. |
| `MillworkRadiusLg` | Corners in `:large`. |
| `MillworkRadiusMd` | Corners; corners of the frame. |
| `MillworkRadiusSm` | Corners in `:small`. |
| `MillworkShadow3` | Shadow of the frame. |
| `MillworkTouchTargetMin` | Minimum height in `:touch`. |
