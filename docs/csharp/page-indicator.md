# PageIndicator Class

A row of dots, one per page, with the current one marked. Pressing a dot selects its page.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class PageIndicator : Control
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [PageIndicator](/csharp/page-indicator)

<!-- inherits Avalonia.Controls.Control -->

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var dots = new PageIndicator
{
    Count = 5,
    SelectedIndex = 1,
    DotSize = 8,
};
```

## Constructors

| Name | Description |
| --- | --- |
| `PageIndicator()` | Breathing room around the dots, which is also what makes them pressable. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CanSelectIndexProperty` | `StyledProperty<Func<int, bool>?>` | Identifies the `CanSelectIndex` property. |
| `CountProperty` | `StyledProperty<int>` | Identifies the `Count` property. |
| `DotSizeProperty` | `StyledProperty<double>` | Identifies the `DotSize` property. |
| `ModeProperty` | `StyledProperty<PageIndicatorMode>` | Identifies the `Mode` property. |
| `SelectedIndexProperty` | `StyledProperty<int>` | Identifies the `SelectedIndex` property. |
| `SpacingProperty` | `StyledProperty<double>` | Identifies the `Spacing` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanSelectIndex` | `Func<int, bool>?` | Decides which pages can be selected. |
| `Count` | `int` | How many pages there are. |
| `DotSize` | `double` | Diameter of a dot. The default is `8`. |
| `Mode` | [`PageIndicatorMode`](/csharp/page-indicator-mode) | Chooses dots, text, or a progress track. The default is `Dots`. |
| `SelectedIndex` | `int` | The current page. Binds two-way. |
| `Spacing` | `double` | Gap between dots. The default is `8`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `OnSelectionCommitted(IndexSelectionChangedEventArgs)` <span class="kit-access">protected</span> | `void` | Raises `SelectionCommitted`. |
| `SelectIndex(int)` | `bool` | Selects an index through the policy. |

::: details Declarations
```csharp
protected virtual void OnSelectionCommitted(IndexSelectionChangedEventArgs e);
public bool SelectIndex(int index);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `SelectionCommitted` | [`IndexSelectionChangedEventArgs`](/csharp/index-selection-changed-event-args) | Raised after a page dot is selected through the control. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnSelectionCommitted(IndexSelectionChangedEventArgs e)` | Raises `SelectionCommitted`. |

## See also

- [PageIndicator component](/components/page-indicator)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
