# SidebarLayout Class

Content with something beside it, such as filters or a summary. When there is no room for both, one goes under the other.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class SidebarLayout : Control
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [SidebarLayout](/csharp/sidebar-layout)

<!-- inherits Avalonia.Controls.Control -->

## Remarks

It measures the room it has itself, not the window. When the sidebar is hidden, the content gets all the room.

## Constructors

| Name | Description |
| --- | --- |
| `SidebarLayout()` | Creates a `SidebarLayout`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ContentProperty` | `StyledProperty<Control?>` | Identifies the `Content` property. |
| `IsStackedProperty` | `DirectProperty<SidebarLayout, bool>` | Identifies the `IsStacked` property. |
| `SidebarPlacementProperty` | `StyledProperty<SidebarPlacement>` | Identifies the `SidebarPlacement` property. |
| `SidebarProperty` | `StyledProperty<Control?>` | Identifies the `Sidebar` property. |
| `SidebarWidthProperty` | `StyledProperty<GridLength>` | Identifies the `SidebarWidth` property. |
| `SpacingProperty` | `StyledProperty<double>` | Identifies the `Spacing` property. |
| `StackBelowProperty` | `StyledProperty<double>` | Identifies the `StackBelow` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Content` | `Control?` | The main part. |
| `IsStacked` | `bool` | Whether the two are under each other now. The state `:stacked` says the same to a style. Read-only. |
| `Sidebar` | `Control?` | What is beside the main part. |
| `SidebarPlacement` | [`SidebarPlacement`](/csharp/sidebar-placement) | The side the sidebar is on. It also decides which of the two is on top when they are stacked. The default is `Left`. |
| `SidebarWidth` | `GridLength` | How wide the sidebar is while the two are beside each other: a number of pixels, `Auto` for the width it asks for, or a share such as `0.5*`, where the content has a share of 1. |
| `Spacing` | `double` | The room between the two. The default is `24`. |
| `StackBelow` | `double` | In less width than this, the two are put under each other. Zero keeps them side by side. The default is `720`. |

## See also

- [Millwork.Controls namespace](/csharp/namespaces/controls)
