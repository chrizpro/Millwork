# Timeline

## Overview

Events in order, down a line: the history of an order, a deployment or a conversation. With `Mode="Stepper"` it shows
progress instead: numbered steps, with the finished ones checked and the current one highlighted.

If each step has a page of content with Back and Next, use [Steps](/components/steps).

## Examples

### Basic use

```xml
<mw:Timeline TimeWidth="88">
  <mw:TimelineItem Header="Ordered" Time="Mon 09:41" Variant="Success">
    Two items, paid by card.
  </mw:TimelineItem>
  <mw:TimelineItem Header="Out for delivery" Time="Today" />
  <mw:TimelineItem Header="Delivered" Variant="Neutral">Not yet.</mw:TimelineItem>
</mw:Timeline>
```

<Example example="timeline" poster="/snapshots/fig-timeline-light.png" posterDark="/snapshots/fig-timeline-dark.png" :height="520" caption="Status variants and custom markers communicate state without constraining the event body." />

`TimeWidth` gives all times the same width, so the line stays straight. For events from your data, set `ItemsSource` and an
`ItemTemplate`.

### Spacing and lines

<Example example="timeline-options" poster="/snapshots/fig-timeline-options-light.png" posterDark="/snapshots/fig-timeline-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<mw:Timeline ItemSpacing="8" ShowConnectors="False">
  <mw:TimelineItem Header="Build completed" Time="09:41" Content="All checks passed." />
  <mw:TimelineItem Header="Published" Time="09:45" />
</mw:Timeline>
```

`ItemSpacing` and `ShowConnectors` apply to every item, unless an item sets its own. `MarkerTemplate` and `HeaderTemplate`
draw the marker and the title from your data.

### As a stepper

<Example example="timeline-stepper" poster="/snapshots/fig-timeline-stepper-light.png" posterDark="/snapshots/fig-timeline-stepper-dark.png" :height="620" caption="Move through the steps with Back and Next, turn the layout, and let people press a step." />

```xml
<mw:Timeline Mode="Stepper" Orientation="Horizontal" CurrentIndex="{Binding Step}">
  <mw:TimelineItem Header="Cart">Review your items.</mw:TimelineItem>
  <mw:TimelineItem Header="Shipping">Where should it go?</mw:TimelineItem>
  <mw:TimelineItem Header="Payment" HasError="{Binding PaymentRejected}">Card or invoice.</mw:TimelineItem>
  <mw:TimelineItem Header="Confirm">One last look.</mw:TimelineItem>
</mw:Timeline>
```

`CurrentIndex` is the current step, counted from zero. Steps before it are done. Use -1 when nothing has started. `Complete()`
marks every step as done.

- **Move** by binding `CurrentIndex`, or with `Next()`, `Back()` and `MoveTo(index)`.
- **Let people press a step** with `IsInteractive`.
- **Refuse a move** with `CanMoveTo`, for example while the form is not valid.
- **Show a problem** with `HasError` on an item.
- **Turn it across** with `Orientation="Horizontal"`. That suits a few short steps. A history always runs down.

`Time` and `Alignment` are for histories and do nothing in a stepper.

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`Timeline`](/csharp/timeline) and [`TimelineItem`](/csharp/timeline-item) list everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Alignment` | [`TimelineAlignment`](/csharp/timeline-alignment) | `Right` | Which side of the line the entries are on. |
| `CanGoBack` | `bool` | `—` | Whether `Back()` has somewhere to go. Read-only. |
| `CanGoNext` | `bool` | `—` | Whether `Next()` has somewhere to go. Read-only. |
| `CanMoveTo` | `Func<int, bool>?` | `null` | Policy for moving to a step. |
| `CurrentIndex` | `int` | `0` | The step the work has reached, from zero. Steps before it are done. Binds two-way. |
| `IsInteractive` | `bool` | `false` | Lets people press a step to make it current. |
| `ItemSpacing` | `double` | `26` | Space below each entry except the final entry. |
| `ItemsSource` | `IEnumerable?` | `null` | The collection to show. Use it instead of writing the items in XAML. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `MinStepWidth` | `double` | `72` | The least room for one step across the page. With less, the steps go down the page. 0 keeps them across. |
| `Mode` | [`TimelineMode`](/csharp/timeline-mode) | `Events` | `Events`, a history, or `Stepper`, numbered steps with a current one. |
| `Orientation` | `Orientation` | `Vertical` | Down the page or across it. Applies to a stepper only. |
| `ShowConnectors` | `bool` | `true` | Whether lines connect timeline entries. |
| `TimelineItem.Content` | `object?` | `null` | The detail under the heading. <span class="millwork-from millwork-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `TimelineItem.HasError` | `bool` | `false` | Marks a step whose work was rejected, in a stepper. |
| `TimelineItem.Header` | `object?` | `null` | The title of the entry. |
| `TimelineItem.HeaderTemplate` | `IDataTemplate?` | `null` | Template for the entry title. |
| `TimelineItem.ItemSpacing` | `double` | `26` | Inherited gap after this item; ignored for the final entry. |
| `TimelineItem.Marker` | `object?` | `null` | A glyph inside a larger marker. Without one the marker is a dot. |
| `TimelineItem.MarkerTemplate` | `IDataTemplate?` | `null` | Template for custom marker content. |
| `TimelineItem.ShowConnectors` | `bool` | `true` | Whether this item's connector is shown. |
| `TimelineItem.StepText` | `string` | `—` | What a stepper marker shows: the number, a check, or an exclamation mark. Read-only. |
| `TimelineItem.Time` | `string?` | `null` | When it happened, as it should read: 09:41, Yesterday, 12 Mar. |
| `TimelineItem.TimeWidth` | `double` | `88` | Width of the time column. Set by the timeline. |
| `TimelineItem.Variant` | [`TimelineVariant`](/csharp/timeline-variant) | `Primary` | The marker's color. |
| `TimeWidth` | `double` | `88` | Shared width of the time column. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Back()` | `bool` | Moves a stepper to the previous step. |
| `Complete()` | `void` | Marks every step done. |
| `MoveTo(int index)` | `bool` | Moves a stepper to a step, if the index is valid and the policy allows it. |
| `Next()` | `bool` | Moves a stepper to the next step. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `CurrentChanged` | [`IndexSelectionChangedEventArgs`](/csharp/index-selection-changed-event-args) | Raised after `CurrentIndex` changes, with the old and new step. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Timeline`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `MillworkBrushForegroundOnStatus` | Text and icons on solid success and danger fills. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `TimelineItem:completed`, `TimelineItem:current`, `TimelineItem:upcoming` | The timeline is a stepper and the item is before, at or after the current step. |
| `TimelineItem:danger`, `TimelineItem:neutral`, `TimelineItem:primary`, `TimelineItem:success`, `TimelineItem:warning` | `Variant` has this value. |
| `TimelineItem:error` | `HasError` is true, in a stepper. |
| `TimelineItem:has-header` | `Header` is set. |
| `TimelineItem:has-marker` | `Marker` is set. |
| `TimelineItem:horizontal` | The timeline is a stepper that runs across. |
| `TimelineItem:interactive` | The item can be pressed. |
| `TimelineItem:last` | It is the last item. |
| `TimelineItem:stepper` | The timeline's `Mode` is `Stepper`. |
| `TimelineItem:timed` | The timeline has a column for times. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDanger` | Background of the dot in `TimelineItem:danger`, `TimelineItem:stepper:error`. |
| `MillworkBrushDangerText` | Text of the header in `TimelineItem:stepper:error`. |
| `MillworkBrushForeground` | Text of `TimelineItem`. |
| `MillworkBrushForegroundMuted` | Text of the time in `TimelineItem`; text of the content in `TimelineItem`; text of the marker in `TimelineItem:neutral`, `TimelineItem:stepper:upcoming`; text of the step text in `TimelineItem:stepper:upcoming`; and 1 more. |
| `MillworkBrushForegroundOnAccent` | Text of the marker in `TimelineItem`; text of the step text in `TimelineItem`. |
| `MillworkBrushForegroundOnStatus` | Text of the marker in `TimelineItem:success`, `TimelineItem:warning`, `TimelineItem:danger` and 1 more states; text of the step text in `TimelineItem:success`, `TimelineItem:warning`, `TimelineItem:danger` and 1 more states. |
| `MillworkBrushOutline` | Background of the line in `TimelineItem`. |
| `MillworkBrushOutlineStrong` | Border of the dot in `TimelineItem:neutral`, `TimelineItem:stepper:upcoming`. |
| `MillworkBrushPrimary` | Background of the dot in `TimelineItem`; background of the line in `TimelineItem:stepper:completed`. |
| `MillworkBrushPrimarySubtle` | Border of the dot in `TimelineItem:stepper:current`. |
| `MillworkBrushSuccess` | Background of the dot in `TimelineItem:success`. |
| `MillworkBrushSurface` | Border of the dot in `TimelineItem`; background of the dot in `TimelineItem:neutral`, `TimelineItem:stepper:upcoming`. |
| `MillworkBrushWarning` | Background of the dot in `TimelineItem:warning`. |
| `MillworkFontSizeSm` | Text size of the time in `TimelineItem`; text size of the marker in `TimelineItem`; text size of the step text in `TimelineItem`. |
