# Changelog

All notable changes to Millwork are recorded here. This project follows
[Semantic Versioning](https://semver.org/).

Nothing has been published yet. Everything below is the contents of the first release, **0.1.0**,
which is cut by pushing a `v0.1.0` tag; until then it is listed under *Unreleased*.

## [Unreleased]

### Added

**Foundation**
- Design token set with light and dark theme dictionaries, and `MillworkTheme` as the entry point.
- Adaptive axis — `MillworkAdaptive` with the `FormFactor` (Compact/Medium/Expanded) and `InputMode`
  (Pointer/Touch) inherited attached properties, plus the `:width-compact`, `:width-medium`,
  `:width-expanded`, `:touch` and `:pointer` pseudo-classes on the controls whose look depends on them.
  Layout switches on window width and input modality, never on the operating system.
- With a finger, the controls people tap are at least `MillworkTouchTargetMin` (44px) high and hover
  styles are suppressed rather than fired by a tap. `MillworkAdaptive.TouchMinHeight` and `TouchMinWidth` change the floor of
  one control. The state `:touch` is on every control of the window.
- `Skeleton` and `SelectionSheet` primitives.
- `MillworkSymbols` — a small font with the arrows and marks the templates draw, so they also appear in a browser,
  which has no other font to borrow them from.

**Layout and display**
- `ResponsiveGrid`, `SidebarLayout`, and `MillworkAdaptive.VisibleFrom` and `VisibleUpTo` — for pages that also fit a phone.
- `Calendar` — an inline month with `SelectionMode` (single, multiple, range, none), `SelectedDate`,
  `SelectedDates`, `RangeStart`/`RangeEnd`, `Minimum`/`Maximum`, `DisabledDates`, `DateFilter`, `Markers`,
  `FirstDayOfWeek`, `ShowWeekNumbers`, `ShowOutsideDays`, `ShowTodayButton`, month and year grids, and full
  keyboard control.
- `Compare` — two contents under a draggable divider with `Position`, `Orientation`, labels and keyboard control.
- `MeterGroup` and `MeterItem` — a segmented bar of labeled shares of a whole, with a legend.
- `Splitter` — two resizable panes with `FirstSize`, minimum sizes, a collapsible first pane and keyboard
  resizing.

**Actions and forms**
- `Button` — `Variant` (Filled, Tonal, Outlined, Text, Danger, DangerOutlined), `Size`, `Shape`,
  `Icon`/`IconTemplate`/`IconPlacement`, `IsLoading`, `IsFullWidth`.
- `SplitButton`, `ContextMenu`, `MenuFlyout` and `MenuItem`, drawn in the Millwork style.
- `Dropdown` — `Label`, `HelperText`, `ErrorText`, `Variant`, `Size`, `Icon`, `IsClearable`,
  `IsLoading`, `ClearSelection()`, imperative open/close, selection policy and lifecycle hooks;
  `Presentation` (Auto/Popup/Sheet) and `SheetTitle`, so a compact window gets a bottom sheet.
- The text field family — `TextField` (with `IsPassword`, `IsPasswordRevealed` and a built-in reveal button), `TextArea`, `SearchBar`, `NumericField` —
  plus `Switch`, `CheckBox` and `RadioButton`.
- `Slider` — `Size`, `Label`, `ShowValue`, `ValueFormat`, `ValueSuffix`, `DisplayValue`,
  `HelperText`, `ErrorText`, `ShowTicks`, `ShowValueTooltip`. Both orientations are templated, and
  the thumb grows from 18px to 26px on touch.
- `Chip`, `SegmentedControl`, `OtpField`, `DateTimeField`, `TimeField`, `Dial`, `Knob`,
  `ColorPicker`, `ColorField`, `ColorPalette`, `FileUpload`, `PickList`.
- `RichTextEditor` — a markdown editor with a formatting toolbar, Ctrl+B/I/K shortcuts, a live
  preview and Edit/Split/Preview modes. `MarkdownSyntax` is public, so formatting can be applied
  from your own commands.
- `Badge` — `Count` capped at `MaxCount` (shown as `99+`) and hidden at zero unless `ShowZero`,
  and `Variant` (Danger, Primary, Neutral, Success, Warning).
- `Divider` — `Label` for a labeled break in a horizontal divider.
- `Switch` — `Content` is shown as the setting's name beside the track.
- `Progress` — `Label`, `ShowValue`, `Fraction` and `ValueText`; the indeterminate state animates.

**Validation**
- Rules for any form control (`mw:Validation.Rules`, or the short form
  `mw:Validation.Rule="required|email|min:8"`): required, min/max length, pattern, email, url,
  range, matches, custom and asynchronous rules.
- Eager, Aggressive, Lazy and Passive interaction modes.
- `Form`, `ValidationSummary` and `ValidationMessage`.
- Validation from code: `Form.IsValid` and `Problems` (silent validity), `DirtyFields`, `TouchedFields`, `GetValues`, `GetField`
  and by-name `GetValue`, `SetValue` and `Validate`; `Reset(values)`, `Restore` and `RestoreDirty`; `SetError` and `SetErrors` for
  server messages; `Validation.IsValid`. Dirty now means different from the starting value.
- Cross-field rules: `RequiredIfRule`, `CompareRule`, `CustomRule.WithContext` with `ValidationContext.GetValue`, and
  `Validation.DependsOn`; a field is checked again when a field it reads changes.

**Surfaces, lists and navigation**
- `Card` — header/media/body/expandable/footer/actions slots, `Variant` and `Elevation`,
  `IsClickable` with `Command`, `IsSelectable`/`IsSelected`, `IsExpandable`/`IsExpanded`,
  `IsLoading`, `IsBusy`, `EmptyContent`.
- `Sheet` — a bottom sheet with `IsOpen` (two-way), `Title`, `Detent` (Content/Half/Large),
  `ShowHandle`, `IsDismissable` and drag-to-dismiss. `SelectionSheet` derives from it, so
  `Dropdown`'s sheet gained the drag for free. `ActionSheet` builds on it.
- `Dialog` — imperative `Open()` / `Close()`, cancellable opening and closing lifecycle, close
  reasons, custom header/footer regions, and protected virtual hooks for derived dialogs.
- `Alert` (inline or snackbar) and `ToastHost`, `Avatar`, `Rating`, `Tooltip`, `EmptyState`.
- `DataGrid` — sorting (ordered multi-column through `SortDescriptions`, additive `Sort`,
  `ApplySorts`, `SortChanged`, Ctrl/Command-header interaction), quick search, paging, selection,
  resizable and flexible columns, formatted or templated cells.
- `List`, `ListItem` (with an optional `Value` or `ValueContent` for settings rows), `SectionedList`, `ListSection`, `Accordion`, `AccordionItem`,
  `Tree`, `Timeline`, `Breadcrumb`, `Steps`.
- Mobile: `TopAppBar`, `BottomNavigation`, `FloatingActionButton`, `SpeedDial`, `SwipeActionRow`,
  `PullToRefresh`, `SlideToConfirm`, `NavigationStack`, `NavigationDrawer`, `Tabs`, `Carousel`, `PageIndicator`.

**Charts**
- `BarChart`, `Histogram`, `LineChart`, `AreaChart`, `PieChart`, `ScatterPlot`, `BoxPlot`,
  `HeatMap`, `BubbleMap`, `Sparkline`.

**API depth**
- An API depth pass across the library: intent methods, lifecycle events, composable policies,
  detailed reasons, and protected virtual hooks where a control owns behavior. Passive primitives and
  native Avalonia toggles remain intentionally declarative and framework-native.

**Variations**
- `Appearance` (Solid, Subtle, Outline) on `CheckBox`, `RadioButton`, `Alert` and `Badge`; `Switch.IsRaised`.
- `FieldVariant.Flushed` (a line under the text) on `TextField`, `Dropdown`, `Autocomplete` and `OtpField`.
- `Tabs.Variant` (Line, Pills, Enclosed) and a strip on any side; `Accordion.Variant` (Outlined, Plain, Filled).
- `Dialog.Size` and `Dialog.Placement`; `Alert` neutral severity and `IsLoading`.
- `TextField.ShowCharacterCount` and `Mask`; `Slider.Origin`; `ChipVariant.Tonal` and `Solid`; `Chip.Shape`.
- `EnableSwipe` on `Tabs` and `Carousel`.
- `Avatar.Diameter` and `AutoColor`; `Button.LoadingText` and `LoadingPlacement`; `Progress.IsStriped` and `Shape`; `Card.Size`.

**Documentation**
- Every component page says what the control is for, what to use in its place, and how to do the common things, with its
  members at the end.
- The C# API has a page for each class in the .NET style, and *Build on Millwork* pages with tested examples of a chart, a
  field and a control of your own.
- Documentation site with a live playground per control, each with a device frame that runs the
  playground at real phone and tablet dimensions with the mobile code path forced.
- One-component figures for every component page, rendered by the test suite from the real controls.
- Guides, recipes, a C# API reference, a Validation section, release notes and a blog.
- A showcase of seven apps that run in the page: a shop, a social network, a search ranking tool, a hiking app, a pocket money app, a
  drum machine and a photo editor.

### Changed
- Lists of a control, such as `Calendar.SelectedDates`, `DateTimeField.ExcludedDates`, `Autocomplete.SelectedItems` and
  `CommandPalette.Commands`, can be bound to a list of your view model. They are `IList<T>` now.
- Every control that the keyboard reaches has the same focus ring, `MillworkFocusAdorner`, and only one.
- A vertical `Steps` puts the content under the list when there is no room beside it.
- `Switch` shows `OnContent` or `OffContent` beside its track when you set them.
- A `Button` with a `Background` of its own keeps it under the pointer and when pressed. It has the state `:custom-background`.
- The content of a `Button` can stretch, and a label that does not fit ends in an ellipsis.
- A `TextArea` fills the `Height` it is given, and its placeholder starts at the top and wraps.
- `Chip` follows `HorizontalContentAlignment`.
- On a phone, controls have the size for a finger from the start, and not only after the first tap.
- A finger never makes a control smaller. A button with a `MinHeight` of 56 in a style became 44 high.
- Text fields, switches, ratings, split buttons, segments, breadcrumbs, steps, tree nodes, menu items, pick lists, swatches and the small buttons
  inside controls also have a target of 44 pixels for a finger. They were smaller.
- `Steps` and a horizontal `Timeline` go down the page where they have no room, which `MinStepWidth` sets, and the lists of a
  `PickList` go under each other.
- `Steps` keeps the current step when `IsVertical` changes. It went back to the first one.
- `DateTimeField` and `TimeField` with wheels can be as narrow as a phone needs. They were cut off below 296 and 242 pixels.
- The "…" of a collapsed `Breadcrumb` is on the same line as its items.
- A chart can be lower than 180 pixels. That height is now only what a chart asks for when nothing sets one.
- `Progress` with `ShowTrack="False"` hides the track of a straight bar too.
- `ColumnFilterEditor` writes its comparisons in words: "Greater or equal", not `GreaterOrEqual`.
- `Background`, `BorderBrush`, `BorderThickness`, `CornerRadius` and `Padding` now work on every
  control that has a box. Variants and sizes only set defaults, so an application's own value wins. A
  test holds every control to this, set before or after loading.
- `Dialog.SurfacePadding` is now `Dialog.Padding`.
- `CartesianChartBase` holds the grid, axis, range and zoom members. `PieChart` and `HeatMap` no
  longer offer settings they never drew.
- `Alert.Closing` carries `AlertClosingEventArgs`, so a handler can see the reason and cancel.
- Children written inside `AvatarGroup`, `ButtonGroup` and `BadgeDecorator` in XAML are their items or content.
- Every public property has been checked to do something you can see or read, set before or after loading. The checks are
  in `verification/Verification.Checks` (`--effects`, `--reach`, `--text`).
- Every field shares one definition of `Label`, `HelperText`, `ErrorText` and `IsReadOnly`
  (`FieldProperties`), and every overlay one definition of its focus properties
  (`ModalFocusProperties`). Custom fields adopt them with `AddOwner`.

### Fixed
- `DataGrid`: dragging the edge of a column without a fixed width made it jump; a row that came from a `DataSource` could not be
  opened; a cell whose save was refused refused every correction as well; and a button in `EmptyContent` could not be pressed.
- A `Popover` that was once kept open by `CloseRequested` could not be closed any more.
- Text typed into a `TextField` with a `Mask` came out in the wrong order when the mask began with a sign, as in `(000) 000-0000`.
- The buttons inside a `TextField` or a `NumericField` moved away from under the pointer when the press scrolled the page.
- `RadioButton` did not follow the arrow keys.
- `TreeNode` showed nothing when its children could not be loaded. It says what went wrong and offers to try again.
- A swipe over a slider, a chart or a swipeable row also changed the page of the `Tabs` or the `Carousel` around it.
- A day chosen from the calendar of a `DateTimeField` set the time to midnight.
- `SpeedDial` with `OpenOnHover` stayed open after one of its actions was pressed, closed on the way from its button to an action,
  and at the left of a page opened and closed without end.
- The buttons of `RichTextEditor` had no names for a screen reader and no tooltips.
- Dots of a chart were cut off at the edge of the plot, and a pie with one value was not drawn.
- An unchecked `CheckBox` or `RadioButton` with the `Subtle` appearance was hard to see. It has an outline now.
- A segmented `Progress` rebuilt all of its segments whenever its value changed, which made a page with a few live meters slow.
- `Rating` rounded a value from the app to whole stars, so 4.3 with a `Precision` of 1 was stored as 4. Only choices snap now.
- A narrow `NumericField` with step buttons had no room for its number.
- The bars of a `Sparkline` started at the lowest value, so the smallest bar was not visible. They start at zero.
- The label of `SlideToConfirm` did not follow a changed `Content`.
- Icons in a `BottomNavigation` without labels were not in the middle, and a long subtitle of an `AccordionItem` was cut off.
- The gap beside a part that is not there: a `Card` title without an icon sat 12 pixels further in than the text below
  it, and a `CheckBox`, `RadioButton` or `Switch` without a label kept the room for one.
- `ButtonGroup` drew a double line between outlined buttons, and stacked buttons had different widths.
- The validation properties, such as `Validation.Error`, were registered under another type, so a binding or a selector
  could not find them by name.
- `MillworkBrushInfo` was missing from the theme. The fifth series of a chart and the fifth part of a `MeterGroup` used a
  color that did not follow the theme.
- `RadarChart` stretched off center when zoomed, and drew axis labels and reference lines flat across the
  circle. Labels now follow the first spoke, reference lines are rings, and it no longer zooms.
- A forbidden date or time picked in `DateTimeField` or `TimeField` stayed in the picker and hid every
  later `SelectedDate` or `SelectedTime`.
- An `ErrorText` bound to a view-model property that was null hid the validation rules' message.
- `ValidateAsync` ran an asynchronous rule twice.
- `OtpField.HasError` never reached the boxes: the error style lost to the boxes' own styles.
- `Progress` bound its fill width to `Value`, so a value of 50 drew fifty pixels.
- Charts looked their theme brushes up without walking the tree and always drew in fallback colors.
- `Rating` stars did not render; they are now drawn paths bound to the theme.
- `Badge` stretched to the height of its row.
- The checkmark overflowed a small `CheckBox`.
- The `Snackbar` action was an unstyled framework button, unreadable on the snackbar surface.
- `TopAppBar` reserved an empty navigation slot beside a bare title.
- The list and feedback theme (`ListItem`, `Divider`, `Badge`, `Progress`,
  `Snackbar`, `Dialog`, `Tooltip`) was never merged into `MillworkTheme`, so those controls rendered as
  plain text outside their own tests.
- A control derived from a Millwork control keeps Millwork's look. Many lost their theme before.
- Charts, `PageIndicator`, the slider's range track and its marks redraw when the theme changes between light and dark.
- `PullToRefresh` no longer refreshes when people drag a list that is scrolled down. The pull starts at the top.

### Known gaps
- `RichTextEditor` stores markdown rather than a formatted-run document, and its preview renders a
  subset: no tables, nested lists, footnotes or inline HTML.
- `Sheet` has one resting detent, not a set of stops to drag between, and does not yet inset itself
  for safe areas.
- `DataGrid` cannot fold groups of rows, or reorder columns by dragging.
- Pages, drawers and sheets act on a swipe when the finger lifts, and do not follow it.
- Nothing yet insets itself for a notch or a home indicator.
