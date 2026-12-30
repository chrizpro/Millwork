# SwipeActionRow Class

A mobile row that exposes contextual actions from either edge.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class SwipeActionRow : ContentControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [SwipeActionRow](/csharp/swipe-action-row)

<!-- inherits Avalonia.Controls.ContentControl -->

## Constructors

| Name | Description |
| --- | --- |
| `SwipeActionRow()` | Creates a `SwipeActionRow`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CanRevealSideProperty` | `StyledProperty<Func<SwipeRevealSide, bool>?>` | Identifies the `CanRevealSide` property. |
| `LeadingActionsProperty` | `StyledProperty<object?>` | Identifies the `LeadingActions` property. |
| `RevealSideProperty` | `StyledProperty<SwipeRevealSide>` | Identifies the `RevealSide` property. |
| `TrailingActionsProperty` | `StyledProperty<object?>` | Identifies the `TrailingActions` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanRevealSide` | `Func<SwipeRevealSide, bool>?` | Decides whether a side can be uncovered, or closed again. |
| `LeadingActions` | `object?` | What is uncovered when the row is swiped toward its end. |
| `RevealSide` | [`SwipeRevealSide`](/csharp/swipe-reveal-side) | Which side is uncovered now. The default is `None`. |
| `TrailingActions` | `object?` | What is uncovered when the row is swiped toward its start. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `CloseActions()` | `bool` | Covers the actions again. |
| `OnRevealChanged()` <span class="kit-access">protected</span> | `void` | Raises `RevealChanged`. |
| `Reveal(SwipeRevealSide)` | `bool` | Uncovers a side, keeping the binding. Returns false when nothing changes or it is refused. |
| `RevealLeading()` | `bool` | Uncovers the leading actions. |
| `RevealTrailing()` | `bool` | Uncovers the trailing actions. |

::: details Declarations
```csharp
public bool CloseActions();
protected virtual void OnRevealChanged();
public bool Reveal(SwipeRevealSide side);
public bool RevealLeading();
public bool RevealTrailing();
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `RevealChanged` | `EventArgs` | Raised when another side is uncovered, or both are covered. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnRevealChanged()` | Raises `RevealChanged`. |

## See also

- [SwipeActionRow component](/components/swipe-action-row)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
