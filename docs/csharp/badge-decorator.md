# BadgeDecorator Class

A badge anchored to any child; empty badges can be rendered as dots.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class BadgeDecorator : UserControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [UserControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_UserControl) → [BadgeDecorator](/csharp/badge-decorator)

<!-- inherits Avalonia.Controls.UserControl -->

## Constructors

| Name | Description |
| --- | --- |
| `BadgeDecorator()` | Creates a `BadgeDecorator`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `BadgeContentProperty` | `StyledProperty<object?>` | Identifies the `BadgeContent` property. |
| `BadgeHorizontalAlignmentProperty` | `StyledProperty<HorizontalAlignment>` | Identifies the `BadgeHorizontalAlignment` property. |
| `BadgeVerticalAlignmentProperty` | `StyledProperty<VerticalAlignment>` | Identifies the `BadgeVerticalAlignment` property. |
| `ChildContentProperty` | `StyledProperty<object?>` | Identifies the `ChildContent` property. |
| `IsBadgeVisibleProperty` | `StyledProperty<bool>` | Identifies the `IsBadgeVisible` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `BadgeContent` | `object?` | What the badge shows: a number, text, or a control of your own. |
| `BadgeHorizontalAlignment` | `HorizontalAlignment` | Which side of the content the badge sits on. The default is `Right`. |
| `BadgeVerticalAlignment` | `VerticalAlignment` | Whether the badge sits at the top or the bottom of the content. The default is `Top`. |
| `ChildContent` | `object?` | The content the badge sits on. |
| `IsBadgeVisible` | `bool` | Whether the badge is shown. The default is `true`. |

## See also

- [CompositionHelpers component](/components/composition-helpers)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
