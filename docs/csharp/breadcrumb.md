# Breadcrumb Class

The path from the root to the current page, each step a link back to it. The last crumb is the current page and is not a link.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class Breadcrumb : ItemsControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [Breadcrumb](/csharp/breadcrumb)

<!-- inherits Avalonia.Controls.ItemsControl -->

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var path = new Breadcrumb
{
    ItemsSource = new[] { "Home", "Library", "Reports", "2026" },
    MaxItems = 3,
    Separator = "/",
};
```

## Remarks

A path with more than `MaxItems` crumbs shows its root, … and the last crumbs. Pressing … shows the rest.

## Constructors

| Name | Description |
| --- | --- |
| `Breadcrumb()` | Creates a `Breadcrumb`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CollapsedLabelProperty` | `StyledProperty<string>` | Identifies the `CollapsedLabel` property. |
| `CommandProperty` | `StyledProperty<ICommand?>` | Identifies the `Command` property. |
| `ExpandLabelProperty` | `StyledProperty<string>` | Identifies the `ExpandLabel` property. |
| `IsExpandedProperty` | `StyledProperty<bool>` | Identifies the `IsExpanded` property. |
| `ItemsAfterCollapseProperty` | `StyledProperty<int>` | Identifies the `ItemsAfterCollapse` property. |
| `ItemsBeforeCollapseProperty` | `StyledProperty<int>` | Identifies the `ItemsBeforeCollapse` property. |
| `MaxItemsProperty` | `StyledProperty<int>` | Identifies the `MaxItems` property. |
| `SeparatorProperty` | `StyledProperty<object?>` | Identifies the `Separator` property. |
| `SeparatorTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `SeparatorTemplate` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CollapsedLabel` | `string` | What a screen reader says for the button that shows the hidden middle items. The default is `"…"`. |
| `Command` | `ICommand?` | Run with the pressed crumb's item as its parameter. |
| `ExpandLabel` | `string` | What a screen reader calls the button that shows the collapsed items. The default is `"Show full path"`. |
| `IsExpanded` | `bool` | Whether a collapsed path has been expanded. Set by pressing the ellipsis. |
| `ItemsAfterCollapse` | `int` | How many items stay at the end when the trail is too long and the middle collapses. |
| `ItemsBeforeCollapse` | `int` | How many items stay at the start when the trail is too long and the middle collapses. The default is `1`. |
| `MaxItems` | `int` | How many crumbs show before the middle collapses. Zero, the default, never collapses. |
| `Separator` | `object?` | What sits between crumbs. A slash by default; a chevron (`›`) is the other common choice. |
| `SeparatorTemplate` | `IDataTemplate?` | Template used to render the separator. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Collapse(int, int, bool)` <span class="kit-access">static</span> | `(int, int)` | Which crumbs a path of `count` shows, and which one stands for the hidden middle. |

::: details Declarations
```csharp
public static (int, int) Collapse(int count, int maxItems, bool expanded);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `ItemInvoked` | [`BreadcrumbEventArgs`](/csharp/breadcrumb-event-args) | Raised when a crumb other than the current page is pressed. |

## See also

- [Breadcrumb component](/components/breadcrumb)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
