# Card

## Overview

A surface that groups related content. It has places for a header, media, a body, a footer and actions, and all are optional.
It can also be pressed, selected or expanded, and show that it is loading or empty.

For many cards that load from a server, put them in a [Data View](/components/data-view).

## Examples

### Basic use

```xml
<kit:Card Title="Quarterly report" Subtitle="Updated 2 minutes ago">
    <TextBlock Text="Revenue is up 12% on the previous quarter." TextWrapping="Wrap" />
</kit:Card>
```

### Surface

<Example
  example="card-surfaces"
  poster="/snapshots/card-surfaces-light.png"
  posterDark="/snapshots/card-surfaces-dark.png"
  :height="470" />

| Variant | Treatment |
| --- | --- |
| `Elevated` | Raised surface with a drop shadow from `Elevation` (0–4). The default. |
| `Outlined` | Flat surface with a hairline border and no shadow. |
| `Filled` | Tinted surface with neither border nor shadow. |

In the dark theme a raised card is lighter than the page, because a shadow is hard to see on a dark background.

### Header, footer and actions

<Example
  example="card-structure"
  poster="/snapshots/card-structure-light.png"
  posterDark="/snapshots/card-structure-dark.png"
  :height="600"
  caption="Turn slots off one at a time — nothing leaves a gap behind it." />

```xml
<kit:Card Title="Quarterly report" Subtitle="Updated 2 minutes ago" Icon="◆">
    <TextBlock Text="Revenue is up 12% on the previous quarter." TextWrapping="Wrap" />

    <kit:Card.Footer>
        <TextBlock Text="Source: finance warehouse" FontSize="12" />
    </kit:Card.Footer>

    <kit:Card.Actions>
        <StackPanel Orientation="Horizontal" Spacing="8">
            <kit:Button Content="Dismiss" Variant="Text" Size="Small" />
            <kit:Button Content="Open" Size="Small" />
        </StackPanel>
    </kit:Card.Actions>
</kit:Card>
```

`Title`, `Subtitle` and `Icon` fill the header. Set `Header` instead for content of your own. `ActionsAlignment` places the
actions at the `Start`, `Center` or `End`, or stretches them.

### Media

<Example
  example="card-media"
  poster="/snapshots/card-media-light.png"
  posterDark="/snapshots/card-media-dark.png"
  :height="540"
  caption="Move MediaPlacement around — the corner radius follows the media to whichever edge it lands on." />

```xml
<kit:Card Title="Sales by region" MediaPlacement="Left" MediaSize="88">
    <kit:Card.Media>
        <Image Source="{Binding Thumbnail}" Stretch="UniformToFill" />
    </kit:Card.Media>
    <TextBlock Text="Up 12% quarter on quarter." TextWrapping="Wrap" />
</kit:Card>
```

Media reaches the edges of the card. `MediaPlacement` puts it on any side. `MediaSize` is its height at the top or bottom, and
its width at the left or right.

### Press or select

<Example
  example="card-interaction"
  poster="/snapshots/card-interaction-light.png"
  posterDark="/snapshots/card-interaction-dark.png"
  :height="560"
  caption="Run it, press the card, then turn the action strip on and press Open instead — the count does not move." />

```xml
<kit:Card Title="Deployment"
          IsClickable="True"
          Command="{Binding OpenCommand}"
          CommandParameter="{Binding Deployment}" />
```

- `IsClickable` makes the whole card work like a button: it can be focused, responds to <kbd>Enter</kbd> and
  <kbd>Space</kbd>, raises `Click` and runs `Command`.
- `IsSelectable` switches `IsSelected` with each press and draws a ring around the card.

You can use both. A button or field inside the card works on its own, and pressing it does not press the card.

### Expand

<Example
  example="card-expanding"
  poster="/snapshots/card-expanding-light.png"
  posterDark="/snapshots/card-expanding-dark.png"
  :height="500"
  caption="The transition is real — the still frames above are only its two ends." />

`IsExpandable` adds an arrow to the header that shows and hides `ExpandedContent`. `IsExpanded` binds two-way. On a card that
can also be pressed, the arrow only expands.

### Loading, busy and empty

<Example
  example="card-states"
  poster="/snapshots/card-states-section-light.png"
  posterDark="/snapshots/card-states-section-dark.png"
  :height="520" />

```xml
<kit:Card Title="Results" IsLoading="{Binding IsFirstLoad}" IsBusy="{Binding IsRefreshing}">
    <kit:Card.EmptyContent>
        <StackPanel Spacing="8">
            <TextBlock Text="No results" HorizontalAlignment="Center" />
            <kit:Button Content="Clear filters" Variant="Text" Size="Small" />
        </StackPanel>
    </kit:Card.EmptyContent>
</kit:Card>
```

| Property | Use it | Shows |
| --- | --- | --- |
| `IsLoading` | The first time, when there is nothing to show yet | A skeleton in the shape of the card |
| `IsBusy` | For a refresh, when the old content is still useful | The content behind a veil, with a spinner |
| `EmptyContent` | When there is no content | What you put there, such as *No results* |

### Padding

<Figure src="/snapshots/fig-card-sizes-light.png" dark="/snapshots/fig-card-sizes-dark.png" alt="Three cards with small, medium and large inner padding" />

```xml
<kit:Card Size="Large" Title="Plan">...</kit:Card>
```

`Size` sets the room inside the card: 12 pixels for `Small` and 28 for `Large`. In a compact window a card has less padding
by itself.

## Usage notes

- With touch, a card that can be pressed gets a border, because it cannot show a hover effect.
- `Activate()`, `Expand()` and `Collapse()` do from code what a person does. `Expanding` and `Collapsing` can be canceled.
- Do not make a card pressable if its only job is to hold a button.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`Card`](/csharp/card) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Actions` | `object?` | `null` | The action strip. |
| `ActionsAlignment` | [`CardActionsAlignment`](/csharp/card-actions-alignment) | `End` | Start, Center, End or Stretch. |
| `BusyContent` | `object?` | `null` | Optional message shown beside the progress ring while `IsBusy` is set. |
| `Command` | `ICommand?` | `null` | Command run when a clickable card is activated. |
| `CommandParameter` | `object?` | `null` | Parameter passed to `Command`. |
| `Content` | `object?` | `null` | The body of the card. <span class="kit-from kit-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `Elevation` | `int` | `1` | Shadow depth 0-4, clamped. Elevated variant only. |
| `EmptyContent` | `object?` | `null` | Shown when Content is null and the card is not loading. |
| `ExpandedContent` | `object?` | `null` | Content revealed when expanded. |
| `ExpandedContentTemplate` | `IDataTemplate?` | `null` | Template used to render ExpandedContent. |
| `Footer` | `object?` | `null` | Content below the body, separated by a divider. |
| `FooterTemplate` | `IDataTemplate?` | `null` | Template used to render `Footer`. |
| `Header` | `object?` | `null` | Arbitrary header content. Takes the place of `Title`, `Subtitle` and `Icon` when set, for cases the shorthand does not cover. |
| `HeaderTemplate` | `IDataTemplate?` | `null` | Template used to render `Header`. |
| `Icon` | `object?` | `null` | A glyph, an image or any control at the start of the header. |
| `IconTemplate` | `IDataTemplate?` | `null` | Template used to render `Icon`. |
| `IsBusy` | `bool` | `false` | Dims the card and puts a progress ring over it while leaving the content in place. Use this for a refresh, where the stale content is still worth showing. Interaction is blocked while it is set. |
| `IsClickable` | `bool` | `false` | Makes the surface activatable and a tab stop; raises Click and runs Command. |
| `IsExpandable` | `bool` | `false` | Adds a chevron to the header. |
| `IsExpanded` | `bool` | `false` | Whether the expandable region is open. Binds two-way; raises Expanded and Collapsed. |
| `IsLoading` | `bool` | `false` | Replaces the slots with a skeleton shaped like them. |
| `IsSelectable` | `bool` | `false` | Activation toggles IsSelected. |
| `IsSelected` | `bool` | `false` | Draws a selection ring. Binds two-way. |
| `Media` | `object?` | `null` | Media content - typically an `Image`. Bleeds to the card edges rather than sitting inside the padding. |
| `MediaPlacement` | [`CardMediaPlacement`](/csharp/card-media-placement) | `Top` | Top, Left, Right or Bottom. |
| `MediaSize` | `double` | `NaN` | Height for top/bottom media, width for left/right. Unset lets the media size itself. |
| `MediaTemplate` | `IDataTemplate?` | `null` | Template used to render `Media`. |
| `Size` | [`ControlSize`](/csharp/control-size) | `Medium` | The padding inside the card. |
| `Subtitle` | `string?` | `null` | Secondary header line, rendered muted beneath the title. |
| `Title` | `string?` | `null` | Primary header line. |
| `Variant` | [`CardVariant`](/csharp/card-variant) | `Elevated` | Elevated, Outlined or Filled. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Activate()` | `bool` | Runs selection, Click, and Command exactly as user activation would. |
| `Collapse()` | `bool` | Closes the expandable region. |
| `Expand()` | `bool` | Opens the expandable region. |
| `ToggleExpansion()` | `bool` | Opens or closes the expandable region. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Click` | `RoutedEventArgs` | A clickable card was activated. |
| `Expanded` | `RoutedEventArgs` | Raised after the expandable region has been opened. |
| `Collapsed` | `RoutedEventArgs` | Raised after the expandable region has been closed. |
| `Expanding` | `CancelEventArgs` | Raised before the expandable region opens. Set Cancel to reject the transition. |
| `Collapsing` | `CancelEventArgs` | Raised before the expandable region closes. Set Cancel to reject the transition. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `kit|Card`. A name with a colon is a state: add it to the type, as in `kit|Card:busy`. A name that starts with `Kit` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `KitCardChevronTheme` | The expand button in the header. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:busy` | `IsBusy` is true. |
| `:clickable` | `IsClickable` is true. |
| `:elev-0`, `:elev-1`, `:elev-2`, `:elev-3`, `:elev-4` | `Elevation` has this value. |
| `:elevated`, `:filled`, `:outlined` | `Variant` has this value. |
| `:empty` | There is no content and it is not loading. |
| `:expandable` | `IsExpandable` is true. |
| `:expanded` | `IsExpanded` is true. |
| `:has-actions` | `Actions` is set. |
| `:has-footer` | `Footer` is set. |
| `:has-header` | `Header`, `Title`, `Subtitle` or `Icon` is set. |
| `:has-icon` | `Icon` is set. |
| `:has-media` | `Media` is set. |
| `:large`, `:small` | `Size` has this value. |
| `:loading` | `IsLoading` is true. |
| `:media-bottom`, `:media-left`, `:media-right`, `:media-top` | `MediaPlacement` has this value. |
| `:pointer` | The last input was a mouse or a pen. |
| `:selectable` | `IsSelectable` is true. |
| `:selected` | `IsSelected` is true. |
| `:touch` | The last input was a finger. |
| `:width-compact` | The window is 600 wide or less. |
| `:width-expanded` | The window is wider than 1024. |
| `:width-medium` | The window is between 600 and 1024 wide. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `KitBrushFocusRing` | Border of the ring in `:focus-visible`. |
| `KitBrushForeground` | Text; text of the title. |
| `KitBrushForegroundMuted` | Text of the subtitle; text of the busy content. |
| `KitBrushForegroundSubtle` | Text of the empty in `:empty`. |
| `KitBrushOutline` | Background of the frame; border in `:outlined`, `:touch:clickable`. |
| `KitBrushOutlineStrong` | Border in `:pointer:outlined:clickable:pointerover`. |
| `KitBrushPrimarySubtle` | Background in `:selected`. |
| `KitBrushScrim` | Background of the busy overlay. |
| `KitBrushSelectionRing` | Border of the ring in `:selected`. |
| `KitBrushSurfaceRaised` | Background; background of the frame. |
| `KitBrushSurfaceSunken` | Background in `:pointer:clickable:pointerover`, `:pointer:selectable:pointerover`. |
| `KitBrushSurfaceVariant` | Background in `:filled`. |
| `KitBorderThin` | Border thickness. |
| `KitCardPadding` | Padding. |
| `KitCardPaddingCompact` | Padding in `:width-compact`. |
| `KitFontSizeLg` | Text size of the title. |
| `KitFontSizeMd` | Text size. |
| `KitFontSizeSm` | Text size of the subtitle. |
| `KitRadiusLg` | Corners. |
| `KitRadiusMd` | Corners in `:width-compact`. |
| `KitRadiusPill` | Corners of the frame. |
| `KitShadow0` | Shadow in `:elev-0`, `:outlined`, `:filled`. |
| `KitShadow1` | Shadow in `:elev-1`, `:elevated:clickable:pressed`. |
| `KitShadow2` | Shadow of the frame; shadow in `:elev-2`. |
| `KitShadow3` | Shadow in `:elev-3`, `:pointer:elevated:clickable:pointerover`. |
| `KitShadow4` | Shadow in `:elev-4`. |
