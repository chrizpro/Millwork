# BottomNavigation Class

A thumb-reachable selector for three to five primary destinations.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class BottomNavigation : ListBox
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl) → [ListBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ListBox) → [BottomNavigation](/csharp/bottom-navigation)

<!-- inherits Avalonia.Controls.ListBox -->

## Constructors

| Name | Description |
| --- | --- |
| `BottomNavigation()` | Creates a `BottomNavigation`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CanSelectIndexProperty` | `StyledProperty<Func<int, bool>?>` | Identifies the `CanSelectIndex` property. |
| `LabelPolicyProperty` | `StyledProperty<BottomNavigationLabelPolicy>` | Identifies the `LabelPolicy` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanSelectIndex` | `Func<int, bool>?` | Decides which destinations can be chosen by a tap, a key or `SelectIndex()`. |
| `LabelPolicy` | [`BottomNavigationLabelPolicy`](/csharp/bottom-navigation-label-policy) | Which items show their label. The default is `Always`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `SelectIndex(int)` | `bool` | Selects a destination, keeping the selection binding. Returns false when the index is out of range or refused. |

::: details Declarations
```csharp
public bool SelectIndex(int index);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `SelectionCommitted` | [`IndexSelectionChangedEventArgs`](/csharp/index-selection-changed-event-args) | Raised after another destination is selected, with the previous and current index. |

## See also

- [BottomNavigation component](/components/bottom-navigation)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
