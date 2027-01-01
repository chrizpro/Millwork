# Millwork.Controls Namespace

Contains the Millwork controls, their item containers, and the enumerations, event data, and data types they use.

## Classes

| Name | Description |
| --- | --- |
| [Accordion](/csharp/accordion) | A group of disclosure panels, optionally restricting the group to one open item. |
| [AccordionItem](/csharp/accordion-item) | A disclosure panel with an independent header and body: one item of an `Accordion`, or a standalone panel. |
| [ActionSheet](/csharp/action-sheet) | A `Sheet` of actions that closes itself when one is chosen: the thumb-reachable answer to a context menu. |
| [ActionSheetInvokedEventArgs](/csharp/action-sheet-invoked-event-args) | Arguments raised when an action-sheet item is invoked. |
| [ActionSheetItem](/csharp/action-sheet-item) | One action in an `ActionSheet`: a full-width, touch-height row. |
| [Alert](/csharp/alert) | A message with an optional title, action and close button. In the flow of a page it is an inline alert; with `Presentation` set to `Snackbar` it is a transient bar that hides itself. |
| [AlertClosingEventArgs](/csharp/alert-closing-event-args) | Cancelable closure arguments carrying the reason. |
| [AlertDialog](/csharp/alert-dialog) | A `Dialog` used for confirmation and destructive decisions. |
| [AreaChart](/csharp/area-chart) | Values joined by a line, with the space under it filled. |
| [Autocomplete](/csharp/autocomplete) | A field you type into that suggests matches, for one value or several, with independent query, highlight and value state. |
| [AutocompleteSelectionEventArgs](/csharp/autocomplete-selection-event-args) | Value changes caused by selecting or removing a search option. |
| [Avatar](/csharp/avatar) | A person or entity representation with image, initials fallback, and optional presence status. |
| [AvatarGroup](/csharp/avatar-group) | An overlapping group of avatars with a visible overflow count. |
| [Badge](/csharp/badge) | A compact count or status label used to annotate another element. |
| [BadgeDecorator](/csharp/badge-decorator) | A badge anchored to any child; empty badges can be rendered as dots. |
| [BarChart](/csharp/bar-chart) | Values as bars, for one series or several, upright or lying down. |
| [BottomNavigation](/csharp/bottom-navigation) | A thumb-reachable selector for three to five primary destinations. |
| [BottomNavigationItem](/csharp/bottom-navigation-item) | One destination in a `BottomNavigation`. |
| [BoxPlot](/csharp/box-plot) | The spread of several groups of values: the middle half as a box, the median as a line, the extremes as whiskers. |
| [Breadcrumb](/csharp/breadcrumb) | The path from the root to the current page, each step a link back to it. The last crumb is the current page and is not a link. |
| [BreadcrumbEventArgs](/csharp/breadcrumb-event-args) | Carries the breadcrumb that was pressed. |
| [BreadcrumbItem](/csharp/breadcrumb-item) | One crumb of a `Breadcrumb`. |
| [BubbleMap](/csharp/bubble-map) | An X/Y bubble plot where the third value controls marker size. |
| [Button](/csharp/button) | A themed button with emphasis variants, a size ramp, optional icon, and a loading state that suppresses activation. |
| [ButtonGroup](/csharp/button-group) | A set of adjacent buttons sharing size and visual treatment. |
| [Calendar](/csharp/calendar) | A month at a glance, always on the page: choose a day, several days or a stretch of days, and mark the days that have something on them. It is the inline version of the calendar inside `DateTimeField`. |
| [CalendarMarker](/csharp/calendar-marker) | A small mark under a day of a `Calendar`: an appointment, a deadline, a day with something on it. |
| [Card](/csharp/card) | A surface that groups related content. Beyond the usual content slot it offers a header with title/subtitle/icon, a media slot, a footer, an action strip, three surface variants with an elevation ramp, optional click and selection behavior, an expandable region, and loading, busy and empty states. |
| [Carousel](/csharp/carousel) | Full-width pages shown one at a time, moved between by swiping, with dots underneath. |
| [CartesianChartBase](/csharp/cartesian-chart-base) | Region selection. |
| [CategoryChartBase](/csharp/category-chart-base) | Shared series, scale, and collection updates for category-based charts. |
| [ChartAxis](/csharp/chart-axis) | Shared numeric axis formatting and explicit bounds. |
| [ChartBase](/csharp/chart-base) | Data, highlighting, tooltips and keyboard access shared by every chart. |
| [ChartDataItem](/csharp/chart-data-item) | One thing a chart shows: a bar, a slice, a point. Tooltips, highlights and events use it. |
| [ChartItemEventArgs](/csharp/chart-item-event-args) | Which item a chart event is about. |
| [ChartLegend](/csharp/chart-legend) | Legend buttons toggle series visibility and expose their labels to keyboard users. |
| [ChartReferenceLine](/csharp/chart-reference-line) | A line across the plot at a fixed value, such as a target or a limit. |
| [ChartRegionEventArgs](/csharp/chart-region-event-args) | The part of a plot someone dragged out. |
| [ChartSeries](/csharp/chart-series) | A named series of evenly spaced observations shared by bar, line, area, and radar charts. |
| [CheckBox](/csharp/check-box) | A themed check box with the built-in nullable `IsChecked` state. |
| [Chip](/csharp/chip) | A compact pill for a filter, a choice or an entered value. Toggles like a filter chip by default; turn `IsSelectable` off and `IsRemovable` on for an input chip. |
| [ColorField](/csharp/color-field) | A field that shows a color and its hex value, and opens a `ColorPicker` to change it. |
| [ColorPalette](/csharp/color-palette) | A wrapping grid of color swatches, one of which can be selected. |
| [ColorPicker](/csharp/color-picker) | Chooses a color three ways at once: a saturation and brightness square with a hue strip, a hex field, and a palette of swatches. All of them edit the one `Color`. |
| [ColorSpectrum](/csharp/color-spectrum) | The saturation and brightness square of a `ColorPicker`, for one hue. |
| [ColorSwatch](/csharp/color-swatch) | One swatch in a `ColorPalette`. |
| [ColorTrack](/csharp/color-track) | A strip with a thumb: the hue and opacity sliders of a `ColorPicker`. |
| [ColumnFilter](/csharp/column-filter) | Empty rule lists match every value. Invalid constraints match no value. |
| [ColumnFilterEditor](/csharp/column-filter-editor) | Stages typed column constraints; Apply replaces the accepted filter, Clear removes it. |
| [CommandEntry](/csharp/command-entry) | An action or navigation entry. Supply Command or ExecuteAsync; hosts choose opening shortcuts. |
| [CommandEntryEventArgs](/csharp/command-entry-event-args) | Which command was run. |
| [CommandPalette](/csharp/command-palette) | Search/rank grouped commands, execute with policies, and compose with the existing modal dialog. |
| [Compare](/csharp/compare) | Shows two pieces of content in the same space, with a draggable divider that reveals one or the other: a before-and-after photo, two versions of a design, a light and a dark theme. |
| [CompareEventArgs](/csharp/compare-event-args) | Carries where the divider of a `Compare` came to rest. |
| [ComposedChart](/csharp/composed-chart) | Bar, line, and area series share category coordinates while optionally using separate value axes. |
| [CompositionItemsControl](/csharp/composition-items-control) | A composition surface with an observable collection and optional external source. |
| [ContextMenu](/csharp/context-menu) | A menu that opens where the pointer or finger asked for it: right-click, long press, or the menu key. Assign it to any control's `ContextMenu`. |
| [DataCollectionModel](/csharp/data-collection-model) | Shared local/remote queries and incremental loading for cards, lists and grids. UI-thread use. |
| [DataGrid](/csharp/data-grid) | A table of rows and columns with sorting, filtering, paging, selection and resizable columns. |
| [DataGridCell](/csharp/data-grid-cell) | One cell of a `DataGrid`. |
| [DataGridCellEditEventArgs](/csharp/data-grid-cell-edit-event-args) | Cell edit event. Starting/committing handlers can cancel the operation. |
| [DataGridCellsPanel](/csharp/data-grid-cells-panel) | Lays one child out per visible column, at the widths the owning `DataGrid` settled on. The header and every row share it, which is what keeps them aligned. |
| [DataGridCellsPresenter](/csharp/data-grid-cells-presenter) | The cells of one `DataGridRow`. |
| [DataGridColumn](/csharp/data-grid-column) | One column of a `DataGrid`: where a cell's value comes from and how it is shown. |
| [DataGridColumnGroup](/csharp/data-grid-column-group) | A spanning header above referenced columns or nested groups. |
| [DataGridColumnHeader](/csharp/data-grid-column-header) | The header of one `DataGridColumn`: its caption, sort state and resize grip. |
| [DataGridColumnState](/csharp/data-grid-column-state) | What `SaveViewState()` remembers about one column. |
| [DataGridEditContext](/csharp/data-grid-edit-context) | A single-cell draft. Editor templates bind Value rather than mutate the row. |
| [DataGridGroupBoundaryPresenter](/csharp/data-grid-group-boundary-presenter) | Group headers or subtotals adjoining a data row. These never enter the selection model. |
| [DataGridGroupDescriptor](/csharp/data-grid-group-descriptor) | A level of row grouping. Keys use value equality, including a null key. |
| [DataGridHeadersPresenter](/csharp/data-grid-headers-presenter) | The header cells of a `DataGrid`. |
| [DataGridPage](/csharp/data-grid-page) | One page of rows, returned by a data source. |
| [DataGridProgressColumn](/csharp/data-grid-progress-column) | A `DataGrid` column that shows each row's number as a `Progress`: a bar, ring, gauge or row of segments instead of text. |
| [DataGridQuery](/csharp/data-grid-query) | A remote grid query using stable column keys. Total count may be unknown. |
| [DataGridQueryFilter](/csharp/data-grid-query-filter) | The filter on one column of a query. |
| [DataGridQuerySort](/csharp/data-grid-query-sort) | One column a query is sorted by. |
| [DataGridRow](/csharp/data-grid-row) | One row of a `DataGrid`. |
| [DataGridRowControl](/csharp/data-grid-row-control) | A grid-owned selection or expansion control that follows the row item on recycling. |
| [DataGridRowDetailsPresenter](/csharp/data-grid-row-details-presenter) | Lazily presents expanded row details with the row item as DataContext. |
| [DataGridRowDraft](/csharp/data-grid-row-draft) | The edited values of one row, before they are saved. |
| [DataGridRowEventArgs](/csharp/data-grid-row-event-args) | Carries the row an event on a `DataGrid` is about. |
| [DataGridRowGroup](/csharp/data-grid-row-group) | A filtered-data row group. Groups span pages; headers repeat on each page. |
| [DataGridRowsPresenter](/csharp/data-grid-rows-presenter) | The list that holds a `DataGrid`'s rows. |
| [DataGridSortDescriptor](/csharp/data-grid-sort-descriptor) | One column and direction in a `DataGrid` sort. |
| [DataGridSummaryCellsPresenter](/csharp/data-grid-summary-cells-presenter) | Aligned summary cells using the same column widths and pinning as the data rows. |
| [DataGridSummaryContext](/csharp/data-grid-summary-context) | A calculated summary exposed to footer templates. |
| [DataGridSummaryPresenter](/csharp/data-grid-summary-presenter) | Table summaries held below the vertically scrolling data. |
| [DataGridSummaryRow](/csharp/data-grid-summary-row) | A summary row declaration. Calculations use column aggregates unless overridden. |
| [DataGridViewportPresenter](/csharp/data-grid-viewport-presenter) | Header/footer content held within the horizontal viewport. |
| [DataGridViewState](/csharp/data-grid-view-state) | A saved view of a `DataGrid`: its columns, sorts, search and page. It can be stored as JSON. |
| [DataPaginator](/csharp/data-paginator) | A data-page footer with row counts, page sizes, and support for an unknown total. |
| [DataView](/csharp/data-view) | Searchable selectable cards/lists with shared local/remote queries and explicit load states. |
| [DateRangeField](/csharp/date-range-field) | Two date editors whose interval is validated and committed atomically. |
| [DateTimeField](/csharp/date-time-field) | A labeled date picker: day, month and year wheels behind a field. |
| [DateTimeRangeField](/csharp/date-time-range-field) | An interval of instants. Each endpoint is a date field that includes the time of day. |
| [Dial](/csharp/dial) | An instrument dial: a bounded value read against a scale and needle. |
| [DialFace](/csharp/dial-face) | The needle and scale drawn for a `Dial`. |
| [DialGauge](/csharp/dial-gauge) | Shared drawing properties for rotary range faces. The original ring face remains available to custom themes. |
| [Dialog](/csharp/dialog) | An in-tree modal dialog surface. Place it last in a panel so it renders over page content. |
| [DialogClosedEventArgs](/csharp/dialog-closed-event-args) | Arguments raised after a dialog closes. |
| [DialogClosingEventArgs](/csharp/dialog-closing-event-args) | Cancelable arguments for a dialog closing. |
| [DialogOpeningEventArgs](/csharp/dialog-opening-event-args) | Cancelable arguments for a dialog opening. |
| [Divider](/csharp/divider) | A visual separator for groups of related content. |
| [Dropdown](/csharp/dropdown) | A themed single-select dropdown with an optional label, helper text and error text, a size ramp, two field treatments, a leading icon, a clear button and a loading state. |
| [DropdownSelectionEventArgs](/csharp/dropdown-selection-event-args) | Carries a committed dropdown selection. |
| [EditSession&lt;T&gt;](/csharp/edit-session) | Isolated record draft with asynchronous validation/persistence and accepted-value restoration. |
| [EmptyState](/csharp/empty-state) | What a screen shows in place of content it does not have: an icon, a title, a line of explanation and a way forward. |
| [FieldProperties](/csharp/field-properties) | The properties every field shares. Each field adds itself as an owner, so `TextField.ErrorTextProperty` and `Dropdown.ErrorTextProperty` are the same property. |
| [FileRejectedEventArgs](/csharp/file-rejected-event-args) | Carries a file a `FileUpload` turned away, and why. |
| [FileUpload](/csharp/file-upload) | Choose files to upload, by pressing a button or dropping them on the control, and see the chosen files listed with their sizes and progress. |
| [FileUploadEntry](/csharp/file-upload-entry) | One file in a `FileUpload`: its name and size, and how its upload is going. |
| [FilterChoice](/csharp/filter-choice) | One entry in a filter's list of values. |
| [FilterRule](/csharp/filter-rule) | One test on a cell, such as "greater than 10". |
| [FilterValue](/csharp/filter-value) | A serializable typed operand. Use Parse to validate invariant text. |
| [FloatingActionButton](/csharp/floating-action-button) | A high-emphasis mobile action that can collapse to its icon. |
| [Form](/csharp/form) | Groups the fields inside it so they can be checked, submitted and reset together, and keeps the list of what is wrong. |
| [HeatMap](/csharp/heat-map) | A grid of cells colored by value. |
| [HierarchicalTree](/csharp/hierarchical-tree) | A virtualized, searchable presentation of a shared HierarchyModel. |
| [HierarchyModel](/csharp/hierarchy-model) | Shared loaded hierarchy, filtering, expansion and key-based selection. Use on the UI thread. |
| [HierarchyNode](/csharp/hierarchy-node) | A stable-key hierarchy node. Children and label changes are observed by HierarchyModel. |
| [HierarchyNodeEventArgs](/csharp/hierarchy-node-event-args) | Which node was chosen. |
| [HierarchyRow](/csharp/hierarchy-row) | A visible node and how deep it is, as a tree view lists it. |
| [Histogram](/csharp/histogram) | How often values fall in each range, as bars that touch. |
| [IndexSelectionChangedEventArgs](/csharp/index-selection-changed-event-args) | Arguments for an index-based selection commit. |
| [Knob](/csharp/knob) | A physical rotary control with a raised disc and a short indicator on its face. |
| [KnobFace](/csharp/knob-face) | The raised face and short indicator drawn for a `Knob`. |
| [LineChart](/csharp/line-chart) | Values joined by a line, for one series or several. |
| [List](/csharp/list) | A selectable, data-driven collection of `ListItem` rows with Millwork's list treatment. |
| [ListItem](/csharp/list-item) | One row, with optional leading, supporting and trailing content and an optional value at the trailing edge. It is the row a `List` is made of, and it works equally well on its own. |
| [ListSection](/csharp/list-section) | A captioned group of rows on one raised surface, as settings and contact lists are built. |
| [LogarithmicSliderScale](/csharp/logarithmic-slider-scale) | A logarithmic domain; minimum and maximum must both be positive. |
| [MenuFlyout](/csharp/menu-flyout) | A `MenuFlyout` drawn in this library's style: for a `SplitButton`, or any control's `Flyout`. |
| [MenuFlyoutPresenter](/csharp/menu-flyout-presenter) | The panel a `MenuFlyout` shows its items in. |
| [MenuItem](/csharp/menu-item) | One entry in a `ContextMenu` or `MenuFlyout`. A header of `-` makes a separator. |
| [MeterGroup](/csharp/meter-group) | A single bar divided into labeled segments, each a share of a whole: storage by file type, a budget by category, the stages of a pipeline. A legend names the segments. |
| [MeterItem](/csharp/meter-item) | One labeled share of a `MeterGroup`. |
| [ModalFocusProperties](/csharp/modal-focus-properties) | The focus properties `Dialog`, `Sheet` and `NavigationDrawer` share. Each adds itself as an owner, so the property, its default and its meaning are the same on all three. |
| [NavigationDiagnostics](/csharp/navigation-diagnostics) | Publishes navigation outcomes for diagnostic tools when a listener is attached. |
| [NavigationDrawer](/csharp/navigation-drawer) | A panel that slides in from the leading edge over a scrim, for top-level destinations. |
| [NavigationStack](/csharp/navigation-stack) | A stack of pages with push and pop, a slide between them, and the platform back gesture wired to `Pop()`. |
| [NavigationStackEventArgs](/csharp/navigation-stack-event-args) | Arguments for navigation policy and lifecycle events. |
| [NumericField](/csharp/numeric-field) | A `TextField` that maintains a bounded numeric value alongside its editable text. |
| [NumericValueChangingEventArgs](/csharp/numeric-value-changing-event-args) | Cancelable arguments for a requested numeric value. |
| [OtpCell](/csharp/otp-cell) | One box of a `OtpField`. |
| [OtpField](/csharp/otp-field) | A one-time code or PIN entered into a row of single-character boxes. |
| [PageIndicator](/csharp/page-indicator) | A row of dots, one per page, with the current one marked. Pressing a dot selects its page. |
| [PickerField](/csharp/picker-field) | Shared surface of `DateTimeField` and `TimeField`: the field furniture around a picker. |
| [PickerShortcut&lt;T&gt;](/csharp/picker-shortcut) | A labeled, lazily computed picker shortcut. Null means clear. |
| [PickerValueEventArgs&lt;T&gt;](/csharp/picker-value-event-args) | Preview or acceptance context for a nullable picker value. |
| [PickList](/csharp/pick-list) | Two lists side by side: what is available, and what has been chosen, with buttons to move items between them and to order the chosen ones. Columns for a report, members for a group. |
| [PickListMovedEventArgs](/csharp/pick-list-moved-event-args) | Carries what a `PickList` moved. |
| [PieChart](/csharp/pie-chart) | Shares of a whole as slices, or as a ring. |
| [Popover](/csharp/popover) | An anchored surface built on Avalonia's native light-dismiss and placement handling. |
| [PopoverPresenter](/csharp/popover-presenter) | The surface a `Popover` draws its content on. |
| [Progress](/csharp/progress) | Shows how far something has got, or that it is busy: a bar, a ring, a gauge or a row of segments. |
| [ProgressConverters](/csharp/progress-converters) | Converters used by the `Progress` control theme. |
| [ProgressSegment](/csharp/progress-segment) | One segment of a segmented `Progress`. |
| [PullToRefresh](/csharp/pull-to-refresh) | A touch surface that converts a downward pull into a refresh command. |
| [RadarChart](/csharp/radar-chart) | Compares observations on radial category axes sharing a common value scale. |
| [RadioButton](/csharp/radio-button) | A themed radio button that retains Avalonia's standard group selection behavior. |
| [RangeSelectionEventArgs](/csharp/range-selection-event-args) | A preview or committed interval, with its input origin. |
| [RangeValueCommittedEventArgs](/csharp/range-value-committed-event-args) | Arguments raised after an imperative range value commits. |
| [Rating](/csharp/rating) | An accessible, keyboard-operable rating selector rendered as a row of stars. |
| [RecordEditor](/csharp/record-editor) | Template-driven record editing actions for any IEditSession. |
| [ResponsiveGrid](/csharp/responsive-grid) | Puts its children in equal columns, as many as fit: four beside each other in a wide window, one on a phone. |
| [RichTextConverters](/csharp/rich-text-converters) | One converter per toolbar button, each answering "is my flag set?". |
| [RichTextEditor](/csharp/rich-text-editor) | A text editor with a formatting toolbar, keyboard shortcuts and a live preview. |
| [ScatterPlot](/csharp/scatter-plot) | Points placed by two values, to show how the two relate. |
| [SearchBar](/csharp/search-bar) | A search-oriented `TextField` with a search glyph and clearable text by default. |
| [SectionedList](/csharp/sectioned-list) | A scrolling list of `ListSection`s that asks for more as its end comes into view and says so when it has nothing to show. |
| [SegmentedControl](/csharp/segmented-control) | A track of mutually exclusive segments, one of which is selected. |
| [SegmentedControlItem](/csharp/segmented-control-item) | One segment of a `SegmentedControl`. |
| [SelectionValidationEventArgs](/csharp/selection-validation-event-args) | Validation feedback, independently of application-provided error text. |
| [Sheet](/csharp/sheet) | A panel that rises from the bottom edge over a scrim, dismissed by dragging it down, tapping outside it, or pressing Escape. |
| [SheetClosedEventArgs](/csharp/sheet-closed-event-args) | Arguments raised after a sheet closes. |
| [SheetClosingEventArgs](/csharp/sheet-closing-event-args) | Cancelable arguments for sheet closing. |
| [SheetConverters](/csharp/sheet-converters) | Detent heights, derived from the space the sheet has to work with. |
| [SidebarLayout](/csharp/sidebar-layout) | Content with something beside it, such as filters or a summary. When there is no room for both, one goes under the other. |
| [Slider](/csharp/slider) | A themed slider with an optional label, a live value readout, helper and error text, tick marks and a value bubble while dragging. |
| [SliderMark](/csharp/slider-mark) | A named stop on a `Slider`. |
| [SliderMarksPresenter](/csharp/slider-marks-presenter) | Renders labeled marks below a horizontal slider without handling input. |
| [SlideToConfirm](/csharp/slide-to-confirm) | A pill-shaped track with a circle you drag from the left to the right, and hold at the far end, before the action happens. |
| [Sparkline](/csharp/sparkline) | A small chart without axes, for showing a trend alongside a number or label. |
| [SpeedDial](/csharp/speed-dial) | A floating action button that fans out a few related actions when pressed: New, with Photo, Document and Folder behind it. |
| [SpeedDialAction](/csharp/speed-dial-action) | One action of a `SpeedDial`: a small round button with a label beside it. |
| [SplitButton](/csharp/split-button) | A button with a primary action and a menu of related ones behind a chevron: Save, with Save as and Save a copy beside it. |
| [Splitter](/csharp/splitter) | Two panes side by side, or one above the other, with a divider the person drags to give more room to one: a sidebar and its content, an editor and its preview, a list and its details. |
| [SplitterEventArgs](/csharp/splitter-event-args) | Carries where the divider of a `Splitter` came to rest. |
| [StepItem](/csharp/step-item) | One step of a `Steps`: a numbered marker, a title and a line of description. |
| [Steps](/csharp/steps) | A task in numbered steps — a checkout, an onboarding, a form too long for one screen — with the progress through them drawn as a row of markers above the current step's content. |
| [SwipeActionRow](/csharp/swipe-action-row) | A mobile row that exposes contextual actions from either edge. |
| [Switch](/csharp/switch) | A themed switch for immediately applied binary settings. |
| [Tab](/csharp/tab) | One tab of a `Tabs`: a header in the strip and the content it selects. |
| [Tabs](/csharp/tabs) | A strip of tabs above the content of whichever is selected. Swipe the content to move between them. |
| [TagsInput](/csharp/tags-input) | Editable tokens with free text enabled by default. |
| [TextArea](/csharp/text-area) | A multiline `TextField` with the same label, validation and supporting-text contract. |
| [TextField](/csharp/text-field) | A themed single-line text field with label, supporting text, validation and a clear affordance. |
| [TimeChoice](/csharp/time-choice) | A digital appointment choice, with its availability. |
| [TimeField](/csharp/time-field) | A labeled time picker: hour and minute wheels behind a field. |
| [Timeline](/csharp/timeline) | Events in order down a line: an order's progress, a deployment's history, an activity feed. |
| [TimelineItem](/csharp/timeline-item) | One entry of a `Timeline`: a marker on the line, a title, a time and the detail under them. |
| [TimelineSpacingConverter](/csharp/timeline-spacing-converter) | Converts entry spacing to the timeline body's trailing margin. |
| [TimeRangeField](/csharp/time-range-field) | A time-of-day interval, optionally crossing midnight. |
| [ToastDismissedEventArgs](/csharp/toast-dismissed-event-args) | Arguments raised after a toast is dismissed. |
| [ToastEventArgs](/csharp/toast-event-args) | Arguments for toast host lifecycle events. |
| [ToastHost](/csharp/toast-host) | Where toasts appear. Put one last in the root panel of a screen and call `Show()`; it queues what does not fit and dismisses each after its time. |
| [ToastItem](/csharp/toast-item) | One message in a `ToastHost`. |
| [Tooltip](/csharp/tooltip) | A descriptive tooltip surface, optionally installed through Avalonia's native tooltip service. |
| [TopAppBar](/csharp/top-app-bar) | A mobile screen header with navigation, title, and action slots. |
| [Tree](/csharp/tree) | A hierarchy to browse and pick from: folders, an org chart, categories. |
| [TreeGrid](/csharp/tree-grid) | Expanded hierarchy with native grid columns, sibling sorting and ancestor-preserving filters. |
| [TreeNode](/csharp/tree-node) | One node of a `Tree`. |
| [TreeSelect](/csharp/tree-select) | A field popup for choosing stable keys from a loaded or lazy hierarchy. |
| [TrendChartBase](/csharp/trend-chart-base) | Shared interpolation, missing-data and stroke options for line and area charts. |
| [ValidationMessage](/csharp/validation-message) | Shows one field's message, for a control with nowhere of its own to show it: a check box, a switch, a chip group. |
| [ValidationSummary](/csharp/validation-summary) | The list of a form's problems, each one a link to the field it is about. |

## Structs

| Name | Description |
| --- | --- |
| [BoxPlotItem](/csharp/box-plot-item) | The five numbers a `BoxPlot` draws for one group. |
| [BubbleMapPoint](/csharp/bubble-map-point) | One bubble of a `BubbleMap`: where it is and how much it stands for. |
| [ChartPoint](/csharp/chart-point) | One point of a `ScatterPlot`. |
| [DataGridCellAddress](/csharp/data-grid-cell-address) | The place of a cell in a `DataGrid`. |
| [DateRange](/csharp/date-range) | An inclusive date interval with independently nullable endpoints. |
| [DateTimeRange](/csharp/date-time-range) | Two moments, each with its own offset from UTC. Either end can be open. |
| [HeatMapCell](/csharp/heat-map-cell) | One cell of a `HeatMap`. |
| [SliderRange](/csharp/slider-range) | An atomic pair of slider endpoints. |
| [TimeRange](/csharp/time-range) | Two times of day. Either end can be open. |

## Interfaces

| Name | Description |
| --- | --- |
| [IEditSession](/csharp/i-edit-session) | A draft being edited, with the members an editor such as `RecordEditor` needs. `EditSession` implements it. |
| [ISliderScale](/csharp/i-slider-scale) | A scale maps domain values to normalized track positions and back. |

## Enums

| Name | Description |
| --- | --- |
| [AccordionVariant](/csharp/accordion-variant) | How the panels of an `Accordion` are drawn. |
| [AlertCloseReason](/csharp/alert-close-reason) | Why an alert was asked to close. |
| [AlertPresentation](/csharp/alert-presentation) | How an `Alert` is presented. |
| [AlertSeverity](/csharp/alert-severity) | Semantic meaning and visual treatment of an `Alert`. |
| [Appearance](/csharp/appearance) | How strongly a control is colored, independent of which color it is. Shared by the controls that can be solid, tinted or only outlined, such as `CheckBox` and `RadioButton`. |
| [AvatarShape](/csharp/avatar-shape) | Outline shape of an `Avatar`. |
| [AvatarStatus](/csharp/avatar-status) | Optional presence indicator on an `Avatar`. |
| [BadgeVariant](/csharp/badge-variant) | Color treatment of a `Badge`. |
| [BarChartLayout](/csharp/bar-chart-layout) | How a `BarChart` arranges several series in one category. |
| [BottomNavigationLabelPolicy](/csharp/bottom-navigation-label-policy) | When a `BottomNavigation` shows the labels under its icons. |
| [ButtonShape](/csharp/button-shape) | Corner treatment for a `Button`. |
| [ButtonVariant](/csharp/button-variant) | Visual emphasis of a `Button`, from most to least prominent. |
| [CardActionsAlignment](/csharp/card-actions-alignment) | Horizontal arrangement of a `Card`'s action strip. |
| [CardMediaPlacement](/csharp/card-media-placement) | Where a `Card`'s media sits relative to its body. |
| [CardVariant](/csharp/card-variant) | Surface treatment of a `Card`. |
| [ChartInterpolation](/csharp/chart-interpolation) | How a trend connects consecutive observations. |
| [ChartMarkerShape](/csharp/chart-marker-shape) | The shape of a line chart's observation markers. |
| [ChartOrientation](/csharp/chart-orientation) | Which way a chart's bars run. |
| [ChartSeriesKind](/csharp/chart-series-kind) | How a series is drawn in a `ComposedChart`. |
| [ChartTooltipMode](/csharp/chart-tooltip-mode) | What a chart's tooltip describes. |
| [ChipShape](/csharp/chip-shape) | Corner treatment for a `Chip`. |
| [ChipVariant](/csharp/chip-variant) | The surface treatment of a chip. |
| [ColorTrackKind](/csharp/color-track-kind) | What a `ColorTrack` draws along its length. |
| [ControlSize](/csharp/control-size) | Size ramp shared by the interactive controls. |
| [DataGridAggregate](/csharp/data-grid-aggregate) | A calculation performed on a column's raw values. |
| [DataGridFrozenPosition](/csharp/data-grid-frozen-position) | The edge at which a column remains during horizontal scrolling. |
| [DataGridLines](/csharp/data-grid-lines) | Which separators a `DataGrid` draws between cells. |
| [DataGridSelectionControl](/csharp/data-grid-selection-control) | A built-in row-selection control. |
| [DataGridSelectionMode](/csharp/data-grid-selection-mode) | How rows in a `DataGrid` respond to selection input. |
| [DataGridSortDirection](/csharp/data-grid-sort-direction) | Sort state of a `DataGridColumn`. |
| [DataGridSummaryScope](/csharp/data-grid-summary-scope) | The rows included in a table summary. |
| [DataViewLayout](/csharp/data-view-layout) | How a `DataView` arranges its items. |
| [DateSelectionMode](/csharp/date-selection-mode) | How many days a `Calendar` lets a person choose, and how. |
| [DialogCloseReason](/csharp/dialog-close-reason) | Why a `Dialog` was asked to close. |
| [DialogPlacement](/csharp/dialog-placement) | Where a `Dialog` sits on its scrim. |
| [DialogSize](/csharp/dialog-size) | How wide a `Dialog` can be. |
| [FieldVariant](/csharp/field-variant) | Field treatment for a `Dropdown`. |
| [FileRejectionReason](/csharp/file-rejection-reason) | Why a `FileUpload` turned a file away. |
| [FileUploadStatus](/csharp/file-upload-status) | Where a `FileUploadEntry` is in its upload. |
| [FilterJoin](/csharp/filter-join) | How a column combines its constraints. |
| [FilterOperator](/csharp/filter-operator) | How a `FilterRule` compares a cell with a value. |
| [FilterValueKind](/csharp/filter-value-kind) | The type of a filter operand; temporal operands use invariant text. |
| [HierarchySelectionMode](/csharp/hierarchy-selection-mode) | What choosing a node of a `HierarchyModel` selects. |
| [IconPlacement](/csharp/icon-placement) | Which side of a button's text its icon sits on. |
| [InputChangeSource](/csharp/input-change-source) | Origin of an accepted edit. |
| [MeterLegendPlacement](/csharp/meter-legend-placement) | Where the legend of a `MeterGroup` sits relative to its bar. |
| [NavigationDrawerMode](/csharp/navigation-drawer-mode) | How a `NavigationDrawer` shares the window with the page. |
| [NavigationOperation](/csharp/navigation-operation) | The mutation requested of a `NavigationStack`. |
| [NumericUpdateTrigger](/csharp/numeric-update-trigger) | When editable text updates the numeric value. |
| [OverflowButtonVisibility](/csharp/overflow-button-visibility) | When `Tabs` shows the buttons that scroll its headers. |
| [PageIndicatorMode](/csharp/page-indicator-mode) | Page indicator presentations. |
| [PickListDirection](/csharp/pick-list-direction) | Which way items moved in a `PickList`. |
| [ProgressShape](/csharp/progress-shape) | The corners of the bar of a linear `Progress`. |
| [ProgressVariant](/csharp/progress-variant) | How a `Progress` is drawn. |
| [RadarGridShape](/csharp/radar-grid-shape) | The shape of a radar chart's concentric grid. |
| [RichTextEditorMode](/csharp/rich-text-editor-mode) | Which panes a `RichTextEditor` shows. |
| [RichTextTools](/csharp/rich-text-tools) | Which formatting buttons a `RichTextEditor` offers. |
| [SegmentedControlVariant](/csharp/segmented-control-variant) | How a `SegmentedControl` is drawn. |
| [SelectionValidationReason](/csharp/selection-validation-reason) | Machine-readable reason a picker request cannot be accepted. |
| [SheetCloseReason](/csharp/sheet-close-reason) | Why a `Sheet` was asked to close. |
| [SheetDetent](/csharp/sheet-detent) | How tall a `Sheet` rests when it is open. |
| [SidebarPlacement](/csharp/sidebar-placement) | The side of a `SidebarLayout` that the sidebar is on. |
| [SliderOrigin](/csharp/slider-origin) | Where the fill of a `Slider` starts. |
| [SliderTrackMode](/csharp/slider-track-mode) | Which part of a `Slider`'s track is filled. |
| [SliderValueLabelMode](/csharp/slider-value-label-mode) | When a `Slider` shows its value in a bubble over the thumb. |
| [SparklineKind](/csharp/sparkline-kind) | How a compact trend is drawn. |
| [SpeedDialDirection](/csharp/speed-dial-direction) | Which way a `SpeedDial` opens its actions. |
| [SwipeRevealSide](/csharp/swipe-reveal-side) | Which actions of a `SwipeActionRow` are uncovered. |
| [TabActivationMode](/csharp/tab-activation-mode) | When keyboard focus activates a tab. |
| [TabsVariant](/csharp/tabs-variant) | How the strip of a `Tabs` and its selected tab are drawn. |
| [TimelineAlignment](/csharp/timeline-alignment) | Which side of a `Timeline`'s line its entries are on. |
| [TimelineMode](/csharp/timeline-mode) | What a `Timeline` shows. |
| [TimelineVariant](/csharp/timeline-variant) | Color of a `TimelineItem`'s marker. |
| [ToastDismissReason](/csharp/toast-dismiss-reason) | Why a toast left its host. |
