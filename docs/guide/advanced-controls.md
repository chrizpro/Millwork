# Advanced controls

Drafts that wait for approval, search against a server, tables that load page by page, charts people can explore: this
page shows how the larger controls work together, and what they leave to you.

## Try them

These run the real controls. Pick one, press **Try it**, and use it.

| Example | What to try |
| --- | --- |
| [Inputs](/playground/index.html?control=input-depth) | Date shortcuts, typed dates, Apply and Cancel, unavailable times, text areas that grow, half stars and slider marks |
| [Ranges](/playground/index.html?control=range-examples) | Two-thumb and logarithmic sliders, date ranges, and time ranges that cross midnight |
| [Autocomplete](/playground/index.html?control=autocomplete-examples) | Asynchronous search, people with the same name, several choices, and free text tags |
| [Data Grid](/playground/index.html?control=remote-grid) | Remote pages, selection across pages, asynchronous editing, copying cells, CSV and saved layouts |
| [Tree](/playground/index.html?control=tree-examples) | Children that load on demand, check boxes that follow their parents, and renaming with F2 |
| [Charts](/playground/index.html?control=chart-interaction) | Tooltips, keyboard highlights, the legend, zoom, pan and selecting a region |
| [Composition](/playground/index.html?control=composition-examples) | Avatar groups, badges, button groups, steps, tooltips, pagination and transfer lists |

<Example example="input-depth" poster="/snapshots/fig-input-depth-light.png" posterDark="/snapshots/fig-input-depth-dark.png" :height="760" caption="Drafts, validation and richer fields." />

## Pickers that wait for approval

`RequireConfirmation` keeps a choice as a draft until someone presses **Apply**. `DateTimeField`, `TimeField` and
`ColorField` have it, and the [range fields](/components/temporal-ranges) always work that way.

```csharp
var date = new DateTimeField
{
    UseCalendar = true,
    UseTextEntry = true,
    RequireConfirmation = true,
    DisablePast = true,
    DateFormat = "yyyy-MM-dd",
};
date.Shortcuts.Add(new PickerShortcut<DateTimeOffset>(
    "Next week", () => DateTimeOffset.Now.AddDays(7), Accept: false));
date.Accepted += (_, change) => SaveDate(change.Value);
date.ValidationChanged += (_, validation) => ShowReason(validation.Reason);
```

- **`Accepted`** reports a person's decision, even when the value stays the same. A binding that updates the field does
  not raise it.
- **`DraftValue`** holds the choice so far. `PreviewValue`, `Accept` and `Cancel` let your own buttons do what the
  built-in ones do.
- **`UseTextEntry`** adds typing beside the picker. It reads the field's `DateFormat` or `TimeFormat` in the current
  culture, and `ValidationReason` says what is wrong with what was typed.
- **`PreserveInvalidValue`** keeps a value from your data on screen when it breaks a rule, with the reason, so it can be
  corrected rather than lost.

A range field commits when both ends and the distance between them are valid. Dates are calendar dates. Timestamps use
the time zone you configure, and their length is real elapsed time across a clock change.

## Search and tags

```csharp
var people = new Autocomplete
{
    IsMultiple = true,
    MaximumSelections = 5,
    TokenLimit = 2,
    ItemKeySelector = item => ((Person)item).Id,
    ItemLabelSelector = item => ((Person)item).Name,
};
people.LoadItemsAsync = async (query, cancellation) =>
    (await repository.SearchPeople(query, cancellation)).Cast<object>().ToArray();
```

Return a stable key from `ItemKeySelector`. It is how the control recognizes a chosen person when the next search
returns a new object for them.

An older search that finishes late is ignored, and one that fails offers a retry. Set `OptionTemplate` for richer rows,
and call `RefreshResults` after changing a filter callback. `TagsInput` is the same control set up for several values
and free text.

## Remote tables

Give the grid a `DataSource` and it asks for one page at a time, with the search, sorting and filters to apply. See
[Data Grid](/components/data-grid) for the full contract. These are the points that catch people:

- **Give every column a `Key` and the grid a `RowKeySelector`.** Selection and saved layouts depend on them.
- **The server sorts, filters and pages.** The grid does not do it again. `Filter` callbacks and groups are code, so
  they are not part of the request.
- **Without a total**, return `null` for it and set `HasNextPage`.
- **`SaveEditAsync` returns `null` when it worked**, and otherwise the message to show. It also has to update the row's
  object. A refused save keeps what was typed.
- **After a change on the server**, call `ReloadAsync(invalidateCache: true)`. Pages are kept until you do.
- **"Select all" may cover rows that are not loaded.** With `SelectAllMatchingRows`, act on everything that matches the
  query except `ExcludedRowKeys`.
- **Pasting checks the whole block first, then saves cell by cell.** If one save fails, the earlier ones stay. For all
  or nothing, send the block to the server as one operation.
- **`ExportCsv` exports the loaded page** of remote data. It neutralizes values that a spreadsheet would run as a
  formula.

`SaveViewState` and `RestoreViewState` remember widths, order, sorting and filters.
`CreateColumnChooser` gives people a list to show, hide and reorder columns.

## Charts

- **Labels.** `ShowAxisLabels`, `CategoryLabels` and `ValueAxis` name the axes. Leave room with `PlotPadding`. When
  category labels would run into each other, the chart draws every second one, or every third.
- **Units.** `ChartAxis.LabelFormatter` turns numbers into prices, percentages or dates.
- **Large differences.** A logarithmic axis needs values above zero.
- **Two scales.** In a [Composed Chart](/components/composed-chart#a-scale-of-its-own) a series can have its own axis,
  written on the right.
- **Exploring.** Wheel, <kbd>+</kbd> and <kbd>-</kbd> zoom, <kbd>Ctrl</kbd> and drag pans, <kbd>Esc</kbd> resets.
  With `EnableBrushSelection`, <kbd>Shift</kbd> and drag selects a region.
- **Linking.** Give each `ChartSeries` an `Id`, and pass one chart's `HighlightChanged` to another's `Highlight`.
- **For everyone.** A chart is a picture to a screen reader. `GetAccessibleData()` returns its values with their labels
  for a table beside it.

## Language and motion

Both settings are inherited, so set them once on the window:

```csharp
MillworkPreferences.SetReduceMotion(window, true);
MillworkPreferences.SetStrings(window, new MillworkStrings(
    Apply: "Anwenden", Cancel: "Abbrechen", Retry: "Erneut versuchen", Loading: "Wird geladen…",
    NoResults: "Keine Treffer", Remove: "Entfernen", ExpandPath: "Ganzen Pfad zeigen",
    Optional: "Optional", Skipped: "Übersprungen", Completed: "Abgeschlossen"));
```

`MillworkStrings` covers the words that controls bring themselves. The operating system's reduced motion setting is not read
for you, so pass it on. It affects loading animations, the carousel and `SlideToConfirm`.

## Limits

What the controls do not do, so you can plan for it.

| Control | Limit |
| --- | --- |
| `Alert` as a snackbar | It pauses while the window is inactive. In a browser it does not know that the tab is hidden. |
| App bars, bottom navigation, sheets, toasts | They do not keep clear of a notch or a home indicator. Give them a margin on such phones. |
| `Autocomplete` | A group name appears before each label, not as a heading. Chosen values cannot be reordered by dragging. |
| `Breadcrumb` | Collapsed levels expand in place. There is no menu of them. |
| `ButtonGroup`, `BadgeDecorator` | A group sets the size and variant of its buttons. A badge sits at the corner of a rectangle, also on a round avatar. |
| Charts | No time axis, percent stacking, pinch zoom or overview strip. `ScatterPlot` draws one series. |
| `DataGrid` | No spanning cells, formulas, Excel export, printing, or columns dragged with the pointer. |
| Date and time fields | No week numbers, other calendars or separate seconds. |
| `NavigationDrawer` | It opens at the end of a swipe and does not follow the finger. |
| `PickList` | Items have to be in memory. It does not load them page by page. |
| Range fields | Each end has its own picker. You cannot drag across one calendar to choose both, except with [`Calendar`](/components/calendar) on the page. |
| `Rating` | Screen readers get the value, but no announcement as it changes. |
| `Skeleton` | It takes the size of its content, and does not imitate its text and pictures. |
| `Slider` | `Scale` changes what is shown, not the value. For uneven steps, use `Mapping`. |
| `Steps` | Your app decides when a step is done, and shows the content for it. |
| `Tabs` | Hidden tabs are reached by scrolling. There is no menu of them. |
| `TextField` | The required marker is only a marker. A [validation rule](/validation/) makes the field required. |
| `Tooltip` | It stays at its control and does not follow the pointer. |
| `TreeNode` | A check box counts loaded children only. Nodes cannot be dragged. `MoveTo` works on a node's own items, so with bound data, move the item in your model. |

The [roadmap](/releases/roadmap) says which of these are planned.
