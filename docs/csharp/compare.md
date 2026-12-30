# Compare Class

Shows two pieces of content in the same space, with a draggable divider that reveals one or the other.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class Compare : TemplatedControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [Compare](/csharp/compare)

<!-- inherits Avalonia.Controls.Primitives.TemplatedControl -->

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var compare = new Compare
{
    First = new Image { Source = before },
    Second = new Image { Source = after },
    FirstLabel = "Before",
    SecondLabel = "After",
    Position = 0.5,
};
compare.PositionCommitted += (_, e) => Save(e.Position);
```

## Remarks

Both contents are laid out at the full size of the control and the second is clipped to what is past the divider, so they line up exactly. `CompareEventArgs.Position` carries the final position.

## Constructors

| Name | Description |
| --- | --- |
| `Compare()` | Creates a `Compare`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `FirstLabelProperty` | `StyledProperty<string?>` | Identifies the `FirstLabel` property. |
| `FirstProperty` | `StyledProperty<object?>` | Identifies the `First` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `KeyboardStepProperty` | `StyledProperty<double>` | Identifies the `KeyboardStep` property. |
| `OrientationProperty` | `StyledProperty<Orientation>` | Identifies the `Orientation` property. |
| `PositionProperty` | `StyledProperty<double>` | Identifies the `Position` property. |
| `SecondLabelProperty` | `StyledProperty<string?>` | Identifies the `SecondLabel` property. |
| `SecondProperty` | `StyledProperty<object?>` | Identifies the `Second` property. |
| `ShowHandleProperty` | `StyledProperty<bool>` | Identifies the `ShowHandle` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `First` | `object?` | What shows on the left, or on the top in a vertical comparison. It fills the whole control. |
| `FirstLabel` | `string?` | A short caption for `First`, such as "Before". It is shown in the corner of that side and read by screen readers. |
| `IsReadOnly` | `bool` | Shows the current position but ignores the pointer and keyboard. Bindings can still move it. |
| `KeyboardStep` | `double` | How far an arrow key moves the divider, as a fraction of the whole. The Page keys move it by four times as much. The default is `0.05`. |
| `Orientation` | `Orientation` | `Horizontal`, the default, puts the two contents side by side with an upright divider that moves left and right. `Vertical` stacks them with a flat divider that moves up and down. |
| `Position` | `double` | Where the divider sits, from 0 at the left or top edge to 1 at the right or bottom edge. Binds two-way. The default is `0.5`. |
| `Second` | `object?` | What shows on the right, or on the bottom in a vertical comparison. It fills the whole control. |
| `SecondLabel` | `string?` | A short caption for `Second`, such as "After". |
| `ShowHandle` | `bool` | Shows the round grip on the divider. Turn it off for a plain line. The default is `true`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `OnPositionCommitted(CompareEventArgs)` <span class="kit-access">protected</span> | `void` | Raises `PositionCommitted`. |

::: details Declarations
```csharp
protected virtual void OnPositionCommitted(CompareEventArgs e);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `PositionCommitted` | [`CompareEventArgs`](/csharp/compare-event-args) | Raised when the person finishes dragging the divider, with the position it ended at. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnPositionCommitted(CompareEventArgs e)` | Raises `PositionCommitted`. |

## See also

- [Compare component](/components/compare)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
