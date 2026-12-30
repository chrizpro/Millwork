# BottomNavigationItem Class

One destination in a BottomNavigation.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class BottomNavigationItem : ListBoxItem
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [ListBoxItem](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ListBoxItem) → [BottomNavigationItem](/csharp/bottom-navigation-item)

<!-- inherits Avalonia.Controls.ListBoxItem -->

## Constructors

| Name | Description |
| --- | --- |
| `BottomNavigationItem()` | Creates a `BottomNavigationItem`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `BadgeProperty` | `StyledProperty<string?>` | Identifies the `Badge` property. |
| `IconProperty` | `StyledProperty<object?>` | Identifies the `Icon` property. |
| `LabelPolicyProperty` | `StyledProperty<BottomNavigationLabelPolicy>` | Identifies the `LabelPolicy` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Badge` | `string?` | A short note on the icon, such as an unread count. |
| `Icon` | `object?` | The picture above the label. |
| `Label` | `string?` | The name of the destination. |
| `LabelPolicy` | [`BottomNavigationLabelPolicy`](/csharp/bottom-navigation-label-policy) | Whether this item shows its label. The bar sets it from its own `LabelPolicy`. The default is `Always`. |

## See also

- [BottomNavigation component](/components/bottom-navigation)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
