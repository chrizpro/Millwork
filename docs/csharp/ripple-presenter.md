# RipplePresenter Class

A clipped activation ripple used by the default button template.

**Namespace:** `AvaloniaControls.Kit.Primitives`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public sealed class RipplePresenter : Control
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [RipplePresenter](/csharp/ripple-presenter)

<!-- inherits Avalonia.Controls.Control -->

## Constructors

| Name | Description |
| --- | --- |
| `RipplePresenter()` | Creates a ripple that does not intercept input. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CornerRadiusProperty` | `StyledProperty<CornerRadius>` | Identifies the `CornerRadius` property. |
| `FallbackBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `FallbackBrush` property. |
| `RippleBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `RippleBrush` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CornerRadius` | `CornerRadius` | The clipping corners, matching the button surface. |
| `FallbackBrush` | `IBrush?` | The template foreground, used when no explicit ripple color is supplied. |
| `RippleBrush` | `IBrush?` | The color of the ripple. Its opacity fades automatically. |

## See also

- [AvaloniaControls.Kit.Primitives namespace](/csharp/namespaces/primitives)
