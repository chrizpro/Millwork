# SectionedList Class

A scrolling list of ListSections that asks for more as its end comes into view and says so when it has nothing to show.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class SectionedList : ItemsControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [SectionedList](/csharp/sectioned-list)

<!-- inherits Avalonia.Controls.ItemsControl -->

## Constructors

| Name | Description |
| --- | --- |
| `SectionedList()` | Creates a `SectionedList`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `EmptyContentProperty` | `StyledProperty<object?>` | Identifies the `EmptyContent` property. |
| `IsLoadingMoreProperty` | `StyledProperty<bool>` | Identifies the `IsLoadingMore` property. |
| `LoadMoreCommandParameterProperty` | `StyledProperty<object?>` | Identifies the `LoadMoreCommandParameter` property. |
| `LoadMoreCommandProperty` | `StyledProperty<ICommand?>` | Identifies the `LoadMoreCommand` property. |
| `LoadMoreThresholdProperty` | `StyledProperty<double>` | Identifies the `LoadMoreThreshold` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `EmptyContent` | `object?` | Shown when the list has no sections. An `EmptyState` is the intended content. |
| `IsLoadingMore` | `bool` | Shows a progress ring under the last section, and holds further requests until it clears. |
| `LoadMoreCommand` | `ICommand?` | Run when the list is scrolled to within `LoadMoreThreshold` of its end. |
| `LoadMoreCommandParameter` | `object?` | Passed to `LoadMoreCommand`. |
| `LoadMoreThreshold` | `double` | How close to the end, in pixels, counts as reaching it. The default is `120`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `CompleteLoadMore()` | `bool` | Ends the current load-more operation. |
| `OnLoadMoreCompleted()` <span class="kit-access">protected</span> | `void` | Raises `LoadMoreCompleted`. |
| `OnLoadMoreRequested()` <span class="kit-access">protected</span> | `void` | Raises `LoadMoreRequested`. |
| `RequestLoadMore()` | `bool` | Requests another page and marks the list busy until `CompleteLoadMore()`. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `LoadMoreCompleted` | `EventArgs` | Raised after `CompleteLoadMore()` ends a load. |
| `LoadMoreRequested` | `EventArgs` | Raised alongside `LoadMoreCommand`. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnLoadMoreCompleted()` | Raises `LoadMoreCompleted`. |
| `void OnLoadMoreRequested()` | Raises `LoadMoreRequested`. |

## See also

- [SectionedList component](/components/sectioned-list)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
