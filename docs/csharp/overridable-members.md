# Overridable members

Every method and property Millwork lets a subclass override, by the class that introduces it.
[Derive from a control](/csharp/derive) explains when to use one instead of an event or a property.

The names follow the .NET pattern:

- **`On…`** runs when the event of the same name happens, and raises it. Call the base method, or the event is not raised.
- **`Can…`** makes a decision. Return false to refuse. The table says what is being asked; for a dialog or a sheet, prefer
  `OnClosing`, which also covers a bound `IsOpen` that turns false.
- **`…ing` methods**, such as `OnClosing` and `OnExpanding`, run before the change. Set `e.Cancel` to stop it.

<!-- generated -->

### AccordionItem

[AccordionItem](/csharp/accordion-item).

| Member | What the base does |
| --- | --- |
| `void OnCollapsed()` | Raises `Collapsed`. Override for a reusable panel family. |
| `void OnCollapsing(CancelEventArgs e)` | Raises the cancelable closing event. |
| `void OnExpanded()` | Raises `Expanded`. Override for a reusable panel family. |
| `void OnExpanding(CancelEventArgs e)` | Raises the cancelable opening event. |

### ActionSheet

[ActionSheet](/csharp/action-sheet).

| Member | What the base does |
| --- | --- |
| `void OnActionInvoked(ActionSheetItem item)` | Raises `ActionInvoked`. |

### Alert

[Alert](/csharp/alert).

| Member | What the base does |
| --- | --- |
| `void OnActionInvoked()` | Raises `ActionInvoked`. Override to add reusable action behavior. |
| `void OnClosed()` | Raises `Closed`. |
| `void OnClosing(AlertClosingEventArgs e)` | Raises `Closing`. Override to apply a reusable closing policy. |
| `void OnOpened()` | Raises `Opened`. |
| `void OnOpening(CancelEventArgs e)` | Raises `Opening`. |

### AsyncValidationRule

[AsyncValidationRule](/csharp/async-validation-rule), and what derives from it: [CustomAsyncRule](/csharp/custom-async-rule).

| Member | What the base does |
| --- | --- |
| `Task<bool> IsValidAsync(ValidationContext context, CancellationToken cancellation)` | Whether the value passes. You have to override it. |

### Card

[Card](/csharp/card).

| Member | What the base does |
| --- | --- |
| `void OnActivated()` | Raises the clickable card event. Override to add reusable activation behavior. |
| `void OnCollapsing(CancelEventArgs e)` | Raises `Collapsing`. |
| `void OnExpanding(CancelEventArgs e)` | Raises `Expanding`. |

### Carousel

[Carousel](/csharp/carousel).

| Member | What the base does |
| --- | --- |
| `void OnPageChanged(IndexSelectionChangedEventArgs e)` | Raises `PageChanged`. |

### CartesianChartBase

[CartesianChartBase](/csharp/cartesian-chart-base), and what derives from it: [AreaChart](/csharp/area-chart), [BarChart](/csharp/bar-chart), [BoxPlot](/csharp/box-plot), [BubbleMap](/csharp/bubble-map), [CategoryChartBase](/csharp/category-chart-base), [ComposedChart](/csharp/composed-chart), [Histogram](/csharp/histogram), [LineChart](/csharp/line-chart), [RadarChart](/csharp/radar-chart), [ScatterPlot](/csharp/scatter-plot), [TrendChartBase](/csharp/trend-chart-base).

| Member | What the base does |
| --- | --- |
| `bool CentersCategories` | Whether a category label sits in the middle of its slot, as under a bar, instead of on its point. |
| `void DrawAxes(DrawingContext context)` | Draws the axis labels and reference lines. The default is a vertical value axis beside the plot. |
| `double EffectiveMaximum` | Upper end of the value axis after fitting it to the data. |
| `double EffectiveMinimum` | Lower end of the value axis after fitting it to the data. |
| `bool SupportsZoom` | Whether this chart can zoom, pan and select regions. |

### CategoryChartBase

[CategoryChartBase](/csharp/category-chart-base), and what derives from it: [AreaChart](/csharp/area-chart), [BarChart](/csharp/bar-chart), [ComposedChart](/csharp/composed-chart), [LineChart](/csharp/line-chart), [RadarChart](/csharp/radar-chart), [TrendChartBase](/csharp/trend-chart-base).

| Member | What the base does |
| --- | --- |
| `IEnumerable<double> GetScaleValues(IReadOnlyList<RenderedSeries> series)` | Values used by the automatic scale. Stacked charts can supply cumulative bounds. |

### ChartBase

[ChartBase](/csharp/chart-base), and what derives from it: [AreaChart](/csharp/area-chart), [BarChart](/csharp/bar-chart), [BoxPlot](/csharp/box-plot), [BubbleMap](/csharp/bubble-map), [CartesianChartBase](/csharp/cartesian-chart-base), [CategoryChartBase](/csharp/category-chart-base), [ComposedChart](/csharp/composed-chart), [HeatMap](/csharp/heat-map), [Histogram](/csharp/histogram), [LineChart](/csharp/line-chart), [PieChart](/csharp/pie-chart), [RadarChart](/csharp/radar-chart), [ScatterPlot](/csharp/scatter-plot), [TrendChartBase](/csharp/trend-chart-base).

| Member | What the base does |
| --- | --- |
| `void DrawInteractionOverlay(DrawingContext context)` | Draws the ring around the highlighted value. |
| `string FormatValue(double value)` | Formats a value for tooltips and assistive technology. |
| `IReadOnlyList<ChartDataItem> GetDataItems()` | The values a person can point at, with their positions. |
| `ChartDataItem? HitTestItem(Point position, IReadOnlyList<ChartDataItem> points)` | Finds the value under a position: by default the nearest one, within reach. |
| `void OnDataChanged()` | Called after the data changes. Raises `DataChanged`. |
| `Rect Plot` | The rectangle the data is drawn in, in the chart's coordinates. |

### Chip

[Chip](/csharp/chip).

| Member | What the base does |
| --- | --- |
| `void OnRemoved()` | Raises `Removed`. Override to customize a reusable chip family. |

### ColorField

[ColorField](/csharp/color-field).

| Member | What the base does |
| --- | --- |
| `void OnClosed()` | Raises `Closed`. |
| `void OnOpened()` | Raises `Opened`. |

### ColorPicker

[ColorPicker](/csharp/color-picker).

| Member | What the base does |
| --- | --- |
| `void OnColorCommitted()` | Raises `ColorCommitted`. |

### Compare

[Compare](/csharp/compare).

| Member | What the base does |
| --- | --- |
| `void OnPositionCommitted(CompareEventArgs e)` | Raises `PositionCommitted`. |

### CompositionItemsControl

[CompositionItemsControl](/csharp/composition-items-control), and what derives from it: [AvatarGroup](/csharp/avatar-group), [ButtonGroup](/csharp/button-group).

| Member | What the base does |
| --- | --- |
| `void OnItemsChanged()` | Called when the items or their template change, to build the content again. You have to override it. |

### DataGridCellsPanel

[DataGridCellsPanel](/csharp/data-grid-cells-panel), and what derives from it: [DataGridCellsPresenter](/csharp/data-grid-cells-presenter), [DataGridHeadersPresenter](/csharp/data-grid-headers-presenter), [DataGridSummaryCellsPresenter](/csharp/data-grid-summary-cells-presenter).

| Member | What the base does |
| --- | --- |
| `Control CreateCell(DataGridColumn column)` | Builds the child for a column. You have to override it. |
| `void SyncCell(Control cell, DataGrid grid, bool divided)` | Pushes grid-wide appearance to one child. You have to override it. |

### DateTimeField

[DateTimeField](/csharp/date-time-field).

| Member | What the base does |
| --- | --- |
| `void OnDateCommitted()` | Raises `DateCommitted`. |

### Dial

[Dial](/csharp/dial), and what derives from it: [Knob](/csharp/knob).

| Member | What the base does |
| --- | --- |
| `void OnValueCommitted(RangeValueCommittedEventArgs e)` | Raises `ValueCommitted`. |

### Dialog

[Dialog](/csharp/dialog), and what derives from it: [AlertDialog](/csharp/alert-dialog).

| Member | What the base does |
| --- | --- |
| `bool CanClose(DialogCloseReason reason)` | Evaluates per-reason dismissal settings. Override for a reusable dismissal policy. |
| `void OnClosed(DialogClosedEventArgs e)` | Raises `Closed`. |
| `void OnClosing(DialogClosingEventArgs e)` | Raises `Closing`. Override to specialize the closing decision. |
| `void OnOpened()` | Raises `Opened`. |
| `void OnOpening(DialogOpeningEventArgs e)` | Raises `Opening`. Override to specialize the opening decision. |

### Dropdown

[Dropdown](/csharp/dropdown).

| Member | What the base does |
| --- | --- |
| `bool CanCommitSelection(object item)` | Decides whether an item can be committed. Override for a reusable specialized dropdown. |
| `void OnClosed()` | Raises `Closed`. |
| `void OnOpened()` | Raises `Opened`. |
| `void OnSelectionCommitted(DropdownSelectionEventArgs e)` | Raises `SelectionCommitted`. |

### ListItem

[ListItem](/csharp/list-item).

| Member | What the base does |
| --- | --- |
| `void OnSelectionChanged()` | Raises `SelectionChanged`. |

### NavigationDrawer

[NavigationDrawer](/csharp/navigation-drawer).

| Member | What the base does |
| --- | --- |
| `void OnClosed()` | Raises `Closed`. |
| `void OnClosing(CancelEventArgs e)` | Raises `Closing`. |
| `void OnOpened()` | Raises `Opened`. |
| `void OnOpening(CancelEventArgs e)` | Raises `Opening`. |

### NavigationStack

[NavigationStack](/csharp/navigation-stack).

| Member | What the base does |
| --- | --- |
| `void OnNavigated(NavigationStackEventArgs e)` | Raises the detailed and compatibility completion events. |
| `void OnNavigating(NavigationStackEventArgs e)` | Raises `Navigating`. Override to apply a reusable navigation policy. |

### NumericField

[NumericField](/csharp/numeric-field).

| Member | What the base does |
| --- | --- |
| `void OnParseFailed()` | Raises `ParseFailed`. |
| `void OnValueChanging(NumericValueChangingEventArgs e)` | Raises `ValueChanging`. |
| `void OnValueCommitted()` | Raises `ValueCommitted`. |

### OtpField

[OtpField](/csharp/otp-field).

| Member | What the base does |
| --- | --- |
| `void OnCompleted()` | Raises `Completed`. Override to add reusable completion behavior. |
| `void OnSubmitted()` | Raises `Submitted`. |

### PageIndicator

[PageIndicator](/csharp/page-indicator).

| Member | What the base does |
| --- | --- |
| `void OnSelectionCommitted(IndexSelectionChangedEventArgs e)` | Raises `SelectionCommitted`. |

### Progress

[Progress](/csharp/progress).

| Member | What the base does |
| --- | --- |
| `void OnCompleted()` | Raises `Completed`. |

### PullToRefresh

[PullToRefresh](/csharp/pull-to-refresh).

| Member | What the base does |
| --- | --- |
| `void OnRefreshCompleted()` | Raises `RefreshCompleted`. |
| `void OnRefreshRequested()` | Raises `RefreshRequested`. |

### Rating

[Rating](/csharp/rating).

| Member | What the base does |
| --- | --- |
| `void OnRatingCommitted()` | Raises `RatingCommitted`. |

### ResponsiveGrid

[ResponsiveGrid](/csharp/responsive-grid).

| Member | What the base does |
| --- | --- |
| `int GetColumnCount(double width)` | How many columns fit in a width. |

### RichTextEditor

[RichTextEditor](/csharp/rich-text-editor).

| Member | What the base does |
| --- | --- |
| `void OnFormattingApplied()` | Raises `FormattingApplied`. |
| `void OnPreviewRebuilt()` | Raises `PreviewRebuilt`. |

### SectionedList

[SectionedList](/csharp/sectioned-list).

| Member | What the base does |
| --- | --- |
| `void OnLoadMoreCompleted()` | Raises `LoadMoreCompleted`. |
| `void OnLoadMoreRequested()` | Raises `LoadMoreRequested`. |

### SegmentedControl

[SegmentedControl](/csharp/segmented-control).

| Member | What the base does |
| --- | --- |
| `void OnSelectionCommitted(IndexSelectionChangedEventArgs e)` | Raises `SelectionCommitted`. |

### Sheet

[Sheet](/csharp/sheet), and what derives from it: [ActionSheet](/csharp/action-sheet), [SelectionSheet](/csharp/selection-sheet).

| Member | What the base does |
| --- | --- |
| `void OnClosed(SheetClosedEventArgs e)` | Raises both close completion events. |
| `void OnClosing(SheetClosingEventArgs e)` | Raises `Closing`. |
| `void OnOpened()` | Raises `Opened`. |
| `void OnOpening(CancelEventArgs e)` | Raises `Opening`. |

### Slider

[Slider](/csharp/slider).

| Member | What the base does |
| --- | --- |
| `void OnValueCommitted(RangeValueCommittedEventArgs e)` | Raises `ValueCommitted`. |

### SlideToConfirm

[SlideToConfirm](/csharp/slide-to-confirm).

| Member | What the base does |
| --- | --- |
| `void OnConfirmed()` | Raises `Confirmed`. |

### Steps

[Steps](/csharp/steps).

| Member | What the base does |
| --- | --- |
| `bool OnCanMoveTo(int index)` | Checks the composed navigation policy. Override for reusable validation. |

### SwipeActionRow

[SwipeActionRow](/csharp/swipe-action-row).

| Member | What the base does |
| --- | --- |
| `void OnRevealChanged()` | Raises `RevealChanged`. |

### Tabs

[Tabs](/csharp/tabs).

| Member | What the base does |
| --- | --- |
| `void OnSelectionCommitted(IndexSelectionChangedEventArgs e)` | Raises `SelectionCommitted`. |

### TextField

[TextField](/csharp/text-field), and what derives from it: [NumericField](/csharp/numeric-field), [SearchBar](/csharp/search-bar), [TextArea](/csharp/text-area).

| Member | What the base does |
| --- | --- |
| `void OnRevealChanged()` | Raises `RevealChanged`. |
| `void OnSubmitted()` | Raises `Submitted`. |
| `void OnTextCleared()` | Raises `TextCleared`. |

### TimeField

[TimeField](/csharp/time-field).

| Member | What the base does |
| --- | --- |
| `void OnTimeCommitted()` | Raises `TimeCommitted`. |

### Timeline

[Timeline](/csharp/timeline).

| Member | What the base does |
| --- | --- |
| `void OnCurrentChanged(IndexSelectionChangedEventArgs e)` | Raises `CurrentChanged`. |

### ToastHost

[ToastHost](/csharp/toast-host).

| Member | What the base does |
| --- | --- |
| `ToastItem CreateToast(object message, AlertSeverity severity, TimeSpan lifetime, string? actionText)` | Creates the item used by `Show()`. Override for a custom toast subtype. |
| `void OnToastDismissed(ToastDismissedEventArgs e)` | Raises `ToastDismissed`. |
| `void OnToastPresented(ToastEventArgs e)` | Raises `ToastPresented`. |
| `void OnToastQueued(ToastEventArgs e)` | Raises `ToastQueued`. |

### ValidationRule

[ValidationRule](/csharp/validation-rule), and what derives from it: [AsyncValidationRule](/csharp/async-validation-rule), [CompareRule](/csharp/compare-rule), [CustomAsyncRule](/csharp/custom-async-rule), [CustomRule](/csharp/custom-rule), [EmailRule](/csharp/email-rule), [MatchesRule](/csharp/matches-rule), [MaxLengthRule](/csharp/max-length-rule), [MinLengthRule](/csharp/min-length-rule), [PatternRule](/csharp/pattern-rule), [RangeRule](/csharp/range-rule), [RequiredIfRule](/csharp/required-if-rule), [RequiredRule](/csharp/required-rule), [UrlRule](/csharp/url-rule).

| Member | What the base does |
| --- | --- |
| `string DefaultMessage(ValidationContext context)` | The wording used when `Message` is not set. `{0}` is the field's name. You have to override it. |
| `IEnumerable<Control> GetDependencies(Control from)` | The other fields this rule's answer depends on. When one of them changes, the field is checked again, so a message that is no longer true goes away and one that now is true appears. |
| `bool IsValid(ValidationContext context)` | Whether the value passes. You have to override it. |
