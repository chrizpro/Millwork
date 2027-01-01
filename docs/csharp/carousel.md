# Carousel Class

Full-width pages shown one at a time, moved between by swiping, with dots, optional arrows and optional automatic movement.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class Carousel : Avalonia.Controls.Carousel
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl) → [Avalonia.Controls.Carousel](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Carousel) → [Carousel](/csharp/carousel)

<!-- inherits Avalonia.Controls.Carousel -->

## Examples

```csharp
using Avalonia.Controls;
using Millwork.Controls;
using Carousel = Millwork.Controls.Carousel; // Avalonia has one too.

var carousel = new Carousel
{
    IsLooping = true,
    ShowIndicator = true,
    Items = { new TextBlock { Text = "One" }, new TextBlock { Text = "Two" } },
};
```

## Remarks

Items, selection and the transition come from Avalonia's Carousel. Millwork adds dragging, dots, arrows and automatic movement.

## Constructors

| Name | Description |
| --- | --- |
| `Carousel()` | Creates a `Carousel`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AutoPlayIntervalProperty` | `StyledProperty<TimeSpan>` | Identifies the `AutoPlayInterval` property. |
| `AutoPlayProperty` | `StyledProperty<bool>` | Identifies the `AutoPlay` property. |
| `CanSelectIndexProperty` | `StyledProperty<Func<int, bool>?>` | Identifies the `CanSelectIndex` property. |
| `EnableSwipeProperty` | `StyledProperty<bool>` | Identifies the `EnableSwipe` property. |
| `IndicatorModeProperty` | `StyledProperty<PageIndicatorMode>` | Identifies the `IndicatorMode` property. |
| `IsLoopingProperty` | `StyledProperty<bool>` | Identifies the `IsLooping` property. |
| `IsPausedProperty` | `StyledProperty<bool>` | Identifies the `IsPaused` property. |
| `IsPlayingProperty` | `DirectProperty<Carousel, bool>` | Identifies the `IsPlaying` property. |
| `ShowArrowsProperty` | `StyledProperty<bool>` | Identifies the `ShowArrows` property. |
| `ShowIndicatorProperty` | `StyledProperty<bool>` | Identifies the `ShowIndicator` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AutoPlay` | `bool` | Moves to the next page on a timer, wrapping from the last page to the first. It waits while the pointer is over the carousel, focus is inside it, or a finger is down, and it does not run at all when `MillworkPreferences.ReduceMotion` is set. |
| `AutoPlayInterval` | `TimeSpan` | Time each page is shown during `AutoPlay`. At least 200 milliseconds. The default is `5 s`. |
| `CanSelectIndex` | `Func<int, bool>?` | Decides which pages people can go to. |
| `EnableSwipe` | `bool` | Whether dragging a page sideways, with a finger or the mouse, goes to the next one. A drag that starts on something with a use for it, such as a slider, a text field or a chart, never does. The default is `true`. |
| `IndicatorMode` | [`PageIndicatorMode`](/csharp/page-indicator-mode) | Presentation used by the page indicator. The default is `Dots`. |
| `IsLooping` | `bool` | Whether next/previous navigation wraps at either end. |
| `IsPaused` | `bool` | Holds `AutoPlay` still. The pause button in the template toggles it, which keeps an automatically moving carousel stoppable by the people it would otherwise distract. |
| `IsPlaying` | `bool` | True while the timer is actually advancing pages. Read-only. |
| `ShowArrows` | `bool` | Shows previous and next buttons over the pages. Swiping and the dots keep working either way; the arrows are for pointer and keyboard users who expect a visible control. |
| `ShowIndicator` | `bool` | Whether the row of dots is shown. The default is `true`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `AdvanceAutoPlay()` | `bool` | Advances one page for an autoplay tick, wrapping at the end. |
| `MoveNext()` | `bool` | Moves forward, wrapping when `IsLooping` is true. |
| `MovePrevious()` | `bool` | Moves backward, wrapping when `IsLooping` is true. |
| `MoveTo(int)` | `bool` | Moves to a page by index. Returns false for an invalid or rejected index. |
| `OnPageChanged(IndexSelectionChangedEventArgs)` <span class="millwork-access">protected</span> | `void` | Raises `PageChanged`. |

::: details Declarations
```csharp
public bool AdvanceAutoPlay();
public bool MoveNext();
public bool MovePrevious();
public bool MoveTo(int index);
protected virtual void OnPageChanged(IndexSelectionChangedEventArgs e);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `PageChanged` | [`IndexSelectionChangedEventArgs`](/csharp/index-selection-changed-event-args) | Raised after the current page changes. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnPageChanged(IndexSelectionChangedEventArgs e)` | Raises `PageChanged`. |

## See also

- [Carousel component](/components/carousel)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
