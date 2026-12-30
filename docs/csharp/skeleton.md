# Skeleton Class

A shimmering placeholder block, used to sketch the shape of content that has not loaded yet. Card composes several of these to mirror its own slot layout while IsLoading is set.

**Namespace:** `AvaloniaControls.Kit.Primitives`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class Skeleton : ContentControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Skeleton](/csharp/skeleton)

<!-- inherits Avalonia.Controls.ContentControl -->

## Constructors

| Name | Description |
| --- | --- |
| `Skeleton()` | Creates a rounded skeleton. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AnimationProperty` | `StyledProperty<SkeletonAnimation>` | Identifies the `Animation` property. |
| `IsAnimatedProperty` | `StyledProperty<bool>` | Identifies the `IsAnimated` property. |
| `VariantProperty` | `StyledProperty<SkeletonVariant>` | Identifies the `Variant` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Animation` | [`SkeletonAnimation`](/csharp/skeleton-animation) | Wave, pulse, or static presentation. Reduced motion disables both animated modes. The default is `Wave`. |
| `IsAnimated` | `bool` | Whether the shimmer sweep runs. Set to `false` for a static gray block - worth doing when many skeletons are on screen at once, or to respect a reduced-motion setting. The default is `true`. |
| `Variant` | [`SkeletonVariant`](/csharp/skeleton-variant) | Placeholder shape: Rounded, Rectangular, or Circular. The default is `Rounded`. |

## See also

- [Skeleton component](/components/skeleton)
- [AvaloniaControls.Kit.Primitives namespace](/csharp/namespaces/primitives)
