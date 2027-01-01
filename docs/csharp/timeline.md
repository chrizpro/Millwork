# Timeline Class

Events in order down a line: an order's progress, a deployment's history, an activity feed.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class Timeline : ItemsControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [Timeline](/csharp/timeline)

<!-- inherits Avalonia.Controls.ItemsControl -->

## Examples

```csharp
using Avalonia.Controls;
using Millwork.Controls;

var timeline = new Timeline
{
    ShowConnectors = true,
    ItemSpacing = 24,
    Items =
    {
        new TimelineItem { Content = "Order placed" },
        new TimelineItem { Content = "Shipped" },
    },
};
```

## Remarks

Items are TimelineItems, or data with an ItemTemplate. The line stops at the last entry, and the time column appears only when some entry has a time.

## Constructors

| Name | Description |
| --- | --- |
| `Timeline()` | Creates a `Timeline`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AlignmentProperty` | `StyledProperty<TimelineAlignment>` | Identifies the `Alignment` property. |
| `CanGoBackProperty` | `DirectProperty<Timeline, bool>` | Identifies the `CanGoBack` property. |
| `CanGoNextProperty` | `DirectProperty<Timeline, bool>` | Identifies the `CanGoNext` property. |
| `CanMoveToProperty` | `StyledProperty<Func<int, bool>?>` | Identifies the `CanMoveTo` property. |
| `CurrentIndexProperty` | `StyledProperty<int>` | Identifies the `CurrentIndex` property. |
| `IsInteractiveProperty` | `StyledProperty<bool>` | Identifies the `IsInteractive` property. |
| `ItemSpacingProperty` | `StyledProperty<double>` | Identifies the `ItemSpacing` property. |
| `MinStepWidthProperty` | `StyledProperty<double>` | Identifies the `MinStepWidth` property. |
| `ModeProperty` | `StyledProperty<TimelineMode>` | Identifies the `Mode` property. |
| `OrientationProperty` | `StyledProperty<Orientation>` | Identifies the `Orientation` property. |
| `ShowConnectorsProperty` | `StyledProperty<bool>` | Identifies the `ShowConnectors` property. |
| `TimeWidthProperty` | `StyledProperty<double>` | Identifies the `TimeWidth` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Alignment` | [`TimelineAlignment`](/csharp/timeline-alignment) | Which side of the line the entries are on. The default is `Right`. |
| `CanGoBack` | `bool` | True when `Back()` can move to the step before. Read-only. |
| `CanGoNext` | `bool` | True when `Next()` can move on to another step. Read-only. |
| `CanMoveTo` | `Func<int, bool>?` | Optional policy for moving to a step by pressing it or by `MoveTo()`, `Next()` and `Back()`. |
| `CurrentIndex` | `int` | The step the work has reached, counting from zero. Steps before it show as done and steps after it as upcoming. Minus one means none has started; a number past the last step means all are done. Binds two-way. |
| `IsInteractive` | `bool` | Lets people press a step to make it current. Off, the stepper only shows progress and the application moves it. |
| `ItemSpacing` | `double` | Space below each entry except the final entry. The default is `26`. |
| `MinStepWidth` | `double` | The least room for one step across the page. When there is less, as on a phone, the steps go down the page. Set it to 0 to keep them across. The default is `72`. |
| `Mode` | [`TimelineMode`](/csharp/timeline-mode) | Events, the default, or Stepper. In stepper mode each entry is a numbered step: the ones before `CurrentIndex` are done, the one at it is current, and the rest are still to come. |
| `Orientation` | `Orientation` | Lays the steps out down the page, the default, or across it. Only a stepper turns across; a history of events always runs down. |
| `ShowConnectors` | `bool` | Whether lines connect timeline entries. The default is `true`. |
| `TimeWidth` | `double` | Width of the time column, so that every entry's line falls in the same place. The default is `88`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Back()` | `bool` | Moves to the previous step. |
| `Complete()` | `void` | Marks every step done, by moving the current step past the last one. |
| `MoveTo(int)` | `bool` | Moves to a step by index. Returns false for an invalid index or one the policy refuses. |
| `Next()` | `bool` | Moves to the next step. |
| `OnCurrentChanged(IndexSelectionChangedEventArgs)` <span class="millwork-access">protected</span> | `void` | Raises `CurrentChanged`. |

::: details Declarations
```csharp
public bool Back();
public void Complete();
public bool MoveTo(int index);
public bool Next();
protected virtual void OnCurrentChanged(IndexSelectionChangedEventArgs e);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `CurrentChanged` | [`IndexSelectionChangedEventArgs`](/csharp/index-selection-changed-event-args) | Raised after `CurrentIndex` changes, with the old and new index. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnCurrentChanged(IndexSelectionChangedEventArgs e)` | Raises `CurrentChanged`. |

## See also

- [Timeline component](/components/timeline)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
