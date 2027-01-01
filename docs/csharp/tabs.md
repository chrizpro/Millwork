# Tabs Class

A strip of tabs above the content of whichever is selected. Swipe the content to move between them.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class Tabs : TabControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl) → [TabControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TabControl) → [Tabs](/csharp/tabs)

<!-- inherits Avalonia.Controls.TabControl -->

## Examples

```csharp
using System;
using Avalonia.Controls;
using Millwork.Controls;

var tabs = new Tabs
{
    Items =
    {
        new Tab { Header = "Overview", Content = new TextBlock { Text = "Summary" } },
        new Tab { Header = "Activity", Content = new TextBlock { Text = "History" } },
    },
};

tabs.SelectionCommitted += (_, e) =>
    System.Diagnostics.Debug.WriteLine($"{e.PreviousIndex} -> {e.Index}");
tabs.SelectNext();
```

## Constructors

| Name | Description |
| --- | --- |
| `Tabs()` | Creates a `Tabs`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ActivationModeProperty` | `StyledProperty<TabActivationMode>` | Identifies the `ActivationMode` property. |
| `CanSelectIndexProperty` | `StyledProperty<Func<int, bool>?>` | Identifies the `CanSelectIndex` property. |
| `EnableSwipeProperty` | `StyledProperty<bool>` | Identifies the `EnableSwipe` property. |
| `IsFittedProperty` | `StyledProperty<bool>` | Identifies the `IsFitted` property. |
| `LoopFocusProperty` | `StyledProperty<bool>` | Identifies the `LoopFocus` property. |
| `ScrollButtonsProperty` | `StyledProperty<OverflowButtonVisibility>` | Identifies the `ScrollButtons` property. |
| `ShowHeaderScrollbarProperty` | `StyledProperty<bool>` | Identifies the `ShowHeaderScrollbar` property. |
| `VariantProperty` | `StyledProperty<TabsVariant>` | Identifies the `Variant` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ActivationMode` | [`TabActivationMode`](/csharp/tab-activation-mode) | Automatic activation selects on arrow navigation. Manual activation waits for Enter or Space. The default is `Automatic`. |
| `CanSelectIndex` | `Func<int, bool>?` | Decides which tabs can be chosen by a tap, a key, a swipe or a method. |
| `EnableSwipe` | `bool` | Whether dragging the content sideways, with a finger or the mouse, goes to the next tab. A drag that starts on something with a use for it, such as a slider, a text field or a chart, never does. The default is `true`. |
| `IsFitted` | `bool` | Stretches headers to equal widths. False sizes each header to its content. The default is `true`. |
| `LoopFocus` | `bool` | Arrow navigation wraps when true and skips disabled tabs. The default is `true`. |
| `ScrollButtons` | [`OverflowButtonVisibility`](/csharp/overflow-button-visibility) | When to show buttons that scroll the headers. The default is `Auto`. |
| `ShowHeaderScrollbar` | `bool` | Shows a scrollbar under the headers when they do not fit. |
| `Variant` | [`TabsVariant`](/csharp/tabs-variant) | The look of the strip and the selected tab: a line, pills, or an enclosed track. The default is `Line`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `OnSelectionCommitted(IndexSelectionChangedEventArgs)` <span class="millwork-access">protected</span> | `void` | Raises `SelectionCommitted`. |
| `RevealSelectedHeader()` | `void` | Scrolls the strip so that the selected header is in view. The page around the tabs stays where it is. |
| `ScrollHeaders(int)` | `void` | Scrolls the headers: a negative direction toward the first tab, a positive one toward the last. |
| `SelectIndex(int)` | `bool` | Selects a tab by index. Returns false for an invalid or rejected index. |
| `SelectNext()` | `bool` | Selects the next tab without moving beyond the end. |
| `SelectPrevious()` | `bool` | Selects the previous tab without moving beyond the start. |

::: details Declarations
```csharp
protected virtual void OnSelectionCommitted(IndexSelectionChangedEventArgs e);
public void RevealSelectedHeader();
public void ScrollHeaders(int direction);
public bool SelectIndex(int index);
public bool SelectNext();
public bool SelectPrevious();
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `SelectionCommitted` | [`IndexSelectionChangedEventArgs`](/csharp/index-selection-changed-event-args) | Raised after the selected tab changes. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnSelectionCommitted(IndexSelectionChangedEventArgs e)` | Raises `SelectionCommitted`. |

## See also

- [Tabs component](/components/tabs)
- [Class index](/csharp/classes)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
