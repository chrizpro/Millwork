# Card Class

A surface that groups related content. Beyond the usual content slot it offers a header with title/subtitle/icon, a media slot, a footer, an action strip, three surface variants with an elevation ramp, optional click and selection behavior, an expandable region, and loading, busy and empty states.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class Card : ContentControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Card](/csharp/card)

<!-- inherits Avalonia.Controls.ContentControl -->

## Examples

```csharp
using Avalonia.Controls;
using Millwork.Controls;

var card = new Card
{
    Title = "Pro plan",
    Subtitle = "Billed monthly",
    Variant = CardVariant.Outlined,
    IsClickable = true,
    Content = new TextBlock { Text = "Unlimited projects" },
};

card.Click += (_, _) => System.Diagnostics.Debug.WriteLine("Card activated");
```

## Remarks

Every part is optional, and a part that is not set takes no room.

## Constructors

| Name | Description |
| --- | --- |
| `Card()` | Creates a `Card`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ActionsAlignmentProperty` | `StyledProperty<CardActionsAlignment>` | Identifies the `ActionsAlignment` property. |
| `ActionsProperty` | `StyledProperty<object?>` | Identifies the `Actions` property. |
| `BusyContentProperty` | `StyledProperty<object?>` | Identifies the `BusyContent` property. |
| `ClickEvent` | `RoutedEvent<RoutedEventArgs>` | Raised when a clickable card is activated by pointer, Enter or Space. |
| `CollapsedEvent` | `RoutedEvent<RoutedEventArgs>` | Raised after the expandable region has been closed. |
| `CommandParameterProperty` | `StyledProperty<object?>` | Identifies the `CommandParameter` property. |
| `CommandProperty` | `StyledProperty<ICommand?>` | Identifies the `Command` property. |
| `ElevationProperty` | `StyledProperty<int>` | Identifies the `Elevation` property. |
| `EmptyContentProperty` | `StyledProperty<object?>` | Identifies the `EmptyContent` property. |
| `ExpandedContentProperty` | `StyledProperty<object?>` | Identifies the `ExpandedContent` property. |
| `ExpandedContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `ExpandedContentTemplate` property. |
| `ExpandedEvent` | `RoutedEvent<RoutedEventArgs>` | Raised after the expandable region has been opened. |
| `FooterProperty` | `StyledProperty<object?>` | Identifies the `Footer` property. |
| `FooterTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `FooterTemplate` property. |
| `HeaderProperty` | `StyledProperty<object?>` | Identifies the `Header` property. |
| `HeaderTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `HeaderTemplate` property. |
| `IconProperty` | `StyledProperty<object?>` | Identifies the `Icon` property. |
| `IconTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `IconTemplate` property. |
| `IsBusyProperty` | `StyledProperty<bool>` | Identifies the `IsBusy` property. |
| `IsClickableProperty` | `StyledProperty<bool>` | Identifies the `IsClickable` property. |
| `IsExpandableProperty` | `StyledProperty<bool>` | Identifies the `IsExpandable` property. |
| `IsExpandedProperty` | `StyledProperty<bool>` | Identifies the `IsExpanded` property. |
| `IsLoadingProperty` | `StyledProperty<bool>` | Identifies the `IsLoading` property. |
| `IsSelectableProperty` | `StyledProperty<bool>` | Identifies the `IsSelectable` property. |
| `IsSelectedProperty` | `StyledProperty<bool>` | Identifies the `IsSelected` property. |
| `MediaPlacementProperty` | `StyledProperty<CardMediaPlacement>` | Identifies the `MediaPlacement` property. |
| `MediaProperty` | `StyledProperty<object?>` | Identifies the `Media` property. |
| `MediaSizeProperty` | `StyledProperty<double>` | Identifies the `MediaSize` property. |
| `MediaTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `MediaTemplate` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `SubtitleProperty` | `StyledProperty<string?>` | Identifies the `Subtitle` property. |
| `TitleProperty` | `StyledProperty<string?>` | Identifies the `Title` property. |
| `VariantProperty` | `StyledProperty<CardVariant>` | Identifies the `Variant` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Actions` | `object?` | The action strip at the bottom of the card. Usually a horizontal `StackPanel` of buttons. |
| `ActionsAlignment` | [`CardActionsAlignment`](/csharp/card-actions-alignment) | Horizontal arrangement of `Actions`. Defaults to `End`. |
| `BusyContent` | `object?` | Optional message shown beside the progress ring while `IsBusy` is set. |
| `Command` | `ICommand?` | Command run when a clickable card is activated. While it cannot run, the card cannot be pressed, but the controls on it still work. |
| `CommandParameter` | `object?` | Parameter passed to `Command`. |
| `Elevation` | `int` | Shadow depth from 0 (flat) to 4, coerced into that range. Only meaningful for `Elevated`; the other variants ignore it. The default is `1`. |
| `EmptyContent` | `object?` | Shown in place of the body when `Content` is null and the card is not loading. |
| `ExpandedContent` | `object?` | Content revealed when the card is expanded. |
| `ExpandedContentTemplate` | `IDataTemplate?` | Template used to render `ExpandedContent`. |
| `Footer` | `object?` | Content below the body, separated by a divider. |
| `FooterTemplate` | `IDataTemplate?` | Template used to render `Footer`. |
| `Header` | `object?` | Arbitrary header content. Takes the place of `Title`, `Subtitle` and `Icon` when set, for cases the shorthand does not cover. |
| `HeaderTemplate` | `IDataTemplate?` | Template used to render `Header`. |
| `Icon` | `object?` | A glyph, an image or any control at the start of the header. |
| `IconTemplate` | `IDataTemplate?` | Template used to render `Icon`. |
| `IsBusy` | `bool` | Dims the card and puts a progress ring over it while leaving the content in place. Use this for a refresh, where the stale content is still worth showing. Interaction is blocked while it is set. |
| `IsClickable` | `bool` | Makes the whole card activatable: it takes focus, responds to hover, and raises `Click` and runs `Command` on pointer, Enter or Space. A card that is not clickable is not a tab stop and shows no interactive affordance. |
| `IsExpandable` | `bool` | Shows a chevron in the header that opens and closes `ExpandedContent`. |
| `IsExpanded` | `bool` | Whether the expandable region is open. Two-way by default. |
| `IsLoading` | `bool` | Replaces the card's own slots with shimmering placeholders shaped like them. Use this for a first load, where there is no content to show yet. |
| `IsSelectable` | `bool` | Makes the card selectable. Activating it toggles `IsSelected`, which draws a selection ring. Combine with `IsClickable` for a card that both selects and runs a command. |
| `IsSelected` | `bool` | Whether the card is currently selected. Two-way by default. |
| `Media` | `object?` | Media content - typically an `Image`. Bleeds to the card edges rather than sitting inside the padding. |
| `MediaPlacement` | [`CardMediaPlacement`](/csharp/card-media-placement) | Where the media sits relative to the body. Defaults to `Top`. |
| `MediaSize` | `double` | Height of top/bottom media, or width of left/right media. Leave unset to let the media size itself. |
| `MediaTemplate` | `IDataTemplate?` | Template used to render `Media`. |
| `Size` | [`ControlSize`](/csharp/control-size) | How much room there is inside the card: tight for a dense list of cards, roomy for a hero. Medium is the default. |
| `Subtitle` | `string?` | Secondary header line, rendered muted beneath the title. |
| `Title` | `string?` | Primary header line. |
| `Variant` | [`CardVariant`](/csharp/card-variant) | Surface treatment. Defaults to `Elevated`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Activate()` | `bool` | Activates the card exactly as pointer or keyboard input would. |
| `Collapse()` | `bool` | Closes the expandable region. |
| `Expand()` | `bool` | Opens the expandable region. |
| `OnActivated()` <span class="millwork-access">protected</span> | `void` | Raises the clickable card event. Override to add reusable activation behavior. |
| `OnCollapsing(CancelEventArgs)` <span class="millwork-access">protected</span> | `void` | Raises `Collapsing`. |
| `OnExpanding(CancelEventArgs)` <span class="millwork-access">protected</span> | `void` | Raises `Expanding`. |
| `ToggleExpansion()` | `bool` | Toggles the expandable region. |

::: details Declarations
```csharp
public bool Activate();
public bool Collapse();
public bool Expand();
protected virtual void OnActivated();
protected virtual void OnCollapsing(CancelEventArgs e);
protected virtual void OnExpanding(CancelEventArgs e);
public bool ToggleExpansion();
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Click` | `RoutedEventArgs` | Raised when a clickable card is activated. |
| `Collapsed` | `RoutedEventArgs` | Raised after the expandable region has been closed. |
| `Collapsing` | `CancelEventArgs` | Raised before the expandable region closes. Set Cancel to reject the transition. |
| `Expanded` | `RoutedEventArgs` | Raised after the expandable region has been opened. |
| `Expanding` | `CancelEventArgs` | Raised before the expandable region opens. Set Cancel to reject the transition. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnActivated()` | Raises the clickable card event. Override to add reusable activation behavior. |
| `void OnCollapsing(CancelEventArgs e)` | Raises `Collapsing`. |
| `void OnExpanding(CancelEventArgs e)` | Raises `Expanding`. |

## See also

- [Card component](/components/card)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
