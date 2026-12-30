# ScrollGutter Class

Lets a scroll viewer reach into the padding on its right, so the scroll bar runs there instead of over the content. Put the same amount of margin on the right of the content.

**Namespace:** `AvaloniaControls.Kit.Primitives`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class ScrollGutter : Decorator
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [Decorator](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Decorator) → [ScrollGutter](/csharp/scroll-gutter)

<!-- inherits Avalonia.Controls.Decorator -->

## Remarks

A negative margin would do this for a fixed size, but layout subtracts it twice from content that fills the width.

## Constructors

| Name | Description |
| --- | --- |
| `ScrollGutter()` | Creates a `ScrollGutter`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `OutsetProperty` | `StyledProperty<Thickness>` | Identifies the `Outset` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Outset` | `Thickness` | How far the child reaches past each edge. |

## See also

- [AvaloniaControls.Kit.Primitives namespace](/csharp/namespaces/primitives)
