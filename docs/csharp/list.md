# List Class

A selectable, data-driven collection of ListItem rows with the kit's list treatment.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class List : ListBox
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl) → [ListBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ListBox) → [List](/csharp/list)

<!-- inherits Avalonia.Controls.ListBox -->

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var inbox = new List
{
    Header = "Inbox",
    IsDense = true,
    ShowDividers = true,
    Items = { new ListItem { Content = "Alice" }, new ListItem { Content = "Bob" } },
};
```

## Constructors

| Name | Description |
| --- | --- |
| `List()` | Creates a list that updates row dividers when items change. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `DisableGuttersProperty` | `StyledProperty<bool>` | Identifies the `DisableGutters` property. |
| `DividerInsetProperty` | `StyledProperty<Thickness>` | Identifies the `DividerInset` property. |
| `HeaderProperty` | `StyledProperty<object?>` | Identifies the `Header` property. |
| `HeaderTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `HeaderTemplate` property. |
| `IsDenseProperty` | `StyledProperty<bool>` | Identifies the `IsDense` property. |
| `ShowDividersProperty` | `StyledProperty<bool>` | Identifies the `ShowDividers` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `DisableGutters` | `bool` | Removes horizontal row padding, inherited by rows. |
| `DividerInset` | `Thickness` | Insets the row dividers, inherited by rows. |
| `Header` | `object?` | Optional fixed header above the scrollable rows. |
| `HeaderTemplate` | `IDataTemplate?` | Template for the fixed header. |
| `IsDense` | `bool` | Uses compact row spacing. Inherited by rows unless locally overridden. |
| `ShowDividers` | `bool` | Whether a rule separates rows. The default is `true`. |

## See also

- [List component](/components/list)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
