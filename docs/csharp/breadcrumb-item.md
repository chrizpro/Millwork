# BreadcrumbItem Class

One crumb of a Breadcrumb.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class BreadcrumbItem : Button
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button) → [BreadcrumbItem](/csharp/breadcrumb-item)

<!-- inherits Avalonia.Controls.Button -->

## Constructors

| Name | Description |
| --- | --- |
| `BreadcrumbItem()` | Creates a `BreadcrumbItem`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CollapsedLabelProperty` | `StyledProperty<string>` | Identifies the `CollapsedLabel` property. |
| `IsCurrentProperty` | `DirectProperty<BreadcrumbItem, bool>` | Identifies the `IsCurrent` property. |
| `IsEllipsisProperty` | `DirectProperty<BreadcrumbItem, bool>` | Identifies the `IsEllipsis` property. |
| `SeparatorProperty` | `StyledProperty<object?>` | Identifies the `Separator` property. |
| `SeparatorTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `SeparatorTemplate` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CollapsedLabel` | `string` | Expansion label inherited from the breadcrumb. The default is `"…"`. |
| `IsCurrent` | `bool` | Whether this crumb is the current page. Read-only. |
| `IsEllipsis` | `bool` | Whether this crumb stands in for the collapsed middle of the path. Read-only. |
| `Separator` | `object?` | What is drawn before this crumb. Set by the breadcrumb. The default is `"/"`. |
| `SeparatorTemplate` | `IDataTemplate?` | Template for the separator, inherited from the breadcrumb. |

## See also

- [Breadcrumb component](/components/breadcrumb)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
