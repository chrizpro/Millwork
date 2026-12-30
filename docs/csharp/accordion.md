# Accordion Class

A group of disclosure panels, optionally restricting the group to one open item.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class Accordion : ItemsControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [Accordion](/csharp/accordion)

<!-- inherits Avalonia.Controls.ItemsControl -->

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var accordion = new Accordion
{
    AllowMultiple = false,
    ItemSpacing = 8,
    Items =
    {
        new AccordionItem { Header = "Shipping", Content = new TextBlock { Text = "Ships in 2 days" } },
        new AccordionItem { Header = "Returns", Content = new TextBlock { Text = "30-day returns" } },
    },
};
```

## Constructors

| Name | Description |
| --- | --- |
| `Accordion()` | Creates an accordion. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AllowMultipleProperty` | `StyledProperty<bool>` | Identifies the `AllowMultiple` property. |
| `ExpandedIndexProperty` | `StyledProperty<int>` | Identifies the `ExpandedIndex` property. |
| `IsCollapsibleProperty` | `StyledProperty<bool>` | Identifies the `IsCollapsible` property. |
| `ItemSpacingProperty` | `StyledProperty<double>` | Identifies the `ItemSpacing` property. |
| `VariantProperty` | `StyledProperty<AccordionVariant>` | Identifies the `Variant` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AllowMultiple` | `bool` | Whether more than one item may remain open. |
| `ExpandedIndex` | `int` | The first open index, or -1. Setting an index opens that panel; -1 requests CollapseAll. The default is `-1`. |
| `IsCollapsible` | `bool` | When false, requests to collapse the last open panel are rejected. Switching panels remains allowed. The default is `true`. |
| `ItemSpacing` | `double` | Spacing between panels. Zero joins their edges. The default is `8`. |
| `Variant` | [`AccordionVariant`](/csharp/accordion-variant) | The look of the panels: bordered cards, plain rules, or tinted cards. Handed to each panel. The default is `Outlined`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Collapse(int)` | `bool` | Closes an item by index. Returns false for an invalid index. |
| `CollapseAll()` | `void` | Closes all realized panels. |
| `Expand(int)` | `bool` | Opens an item by index. Returns false for an invalid index. |
| `ExpandAll()` | `void` | Opens all panels when `AllowMultiple` is enabled. |

::: details Declarations
```csharp
public bool Collapse(int index);
public void CollapseAll();
public bool Expand(int index);
public void ExpandAll();
```
:::

## See also

- [Accordion component](/components/accordion)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
