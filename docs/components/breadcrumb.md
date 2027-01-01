# Breadcrumb

## Overview

The path from the top level to the current page. Each step is a link back, except the last, which is the page the person is
on. Use it when pages are nested three or more levels deep. For steps in a task, use [Steps](/components/steps).

## Examples

### Basic use

```xml
<mw:Breadcrumb ItemsSource="{Binding Path}"
               MaxItems="4"
               Command="{Binding NavigateToAncestorCommand}"
               ItemInvoked="OnCrumbInvoked" />
```

<Example example="breadcrumb" poster="/snapshots/fig-breadcrumb-light.png" posterDark="/snapshots/fig-breadcrumb-dark.png" :height="300" caption="Long paths collapse their middle while preserving the root and recent context." />

`Command` receives the item that was pressed. The `ItemInvoked` event has its position in the path as well.

### Long paths

When there are more items than `MaxItems`, an ellipsis takes the place of the middle ones. Pressing it shows them all.
`IsExpanded` binds two-way if your view model should know.

### Separator and collapsed text

<Example example="breadcrumb-options" poster="/snapshots/fig-breadcrumb-options-light.png" posterDark="/snapshots/fig-breadcrumb-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```xml
<mw:Breadcrumb MaxItems="3" CollapsedLabel="More" Separator="›"
               ItemsSource="{Binding CurrentPath}" />
```

`Separator` is the character between two steps, and `SeparatorTemplate` draws it from a template. `CollapsedLabel` replaces
the ellipsis. `ItemTemplate` draws the steps themselves, for example with an icon.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`Breadcrumb`](/csharp/breadcrumb) lists everything. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `CollapsedLabel` | `string` | `"…"` | What a screen reader says for the button that shows the hidden middle items. |
| `Command` | `ICommand?` | `null` | Runs with the invoked ancestor item. |
| `ExpandLabel` | `string` | `"Show full path"` | What a screen reader calls the button that shows the collapsed items. |
| `IsExpanded` | `bool` | `false` | Whether a collapsed path has been disclosed. |
| `ItemsAfterCollapse` | `int` | `0` | How many items stay at the end when the trail is too long and the middle collapses. |
| `ItemsBeforeCollapse` | `int` | `1` | How many items stay at the start when the trail is too long and the middle collapses. |
| `ItemsSource` | `IEnumerable?` | `null` | The collection to show. Use it instead of writing the items in XAML. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `MaxItems` | `int` | `0` | Visible item budget; zero never collapses. |
| `Separator` | `object?` | `"/"` | Content drawn between crumbs. |
| `SeparatorTemplate` | `IDataTemplate?` | `null` | Template used to render the separator. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Collapse(int count, int maxItems, bool expanded)` | `ValueTuple<int, int>` | Which crumbs a path of count shows, and which one stands for the hidden middle. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `ItemInvoked` | [`BreadcrumbEventArgs`](/csharp/breadcrumb-event-args) | Reports the ancestor item and its index. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Breadcrumb`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

Use the properties above for presentation options and [theme tokens](/guide/theming) for application-wide appearance.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `BreadcrumbItem:collapsed` | It is folded into the button that shows the hidden items. |
| `BreadcrumbItem:current` | `IsCurrent` is true. |
| `BreadcrumbItem:ellipsis` | `IsEllipsis` is true. |
| `BreadcrumbItem:first` | It is the first item. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushFocusRing` | Border of `BreadcrumbItem:focus-visible`. |
| `MillworkBrushForeground` | Text of `BreadcrumbItem:current`. |
| `MillworkBrushForegroundSubtle` | Text of the separator in `BreadcrumbItem`. |
| `MillworkBrushHover` | Background of `BreadcrumbItem:pointerover`. |
| `MillworkBrushPressed` | Background of `BreadcrumbItem:pressed`. |
| `MillworkBrushPrimaryText` | Text of `BreadcrumbItem`. |
| `MillworkFontSizeMd` | Text size of `BreadcrumbItem`. |
| `MillworkRadiusSm` | Corners of `BreadcrumbItem`. |
| `MillworkTouchTargetMin` | Touch min height of `BreadcrumbItem`. |
