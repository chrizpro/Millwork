# AvatarGroup Class

An overlapping group of avatars with a visible overflow count.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class AvatarGroup : CompositionItemsControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [UserControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_UserControl) → [CompositionItemsControl](/csharp/composition-items-control) → [AvatarGroup](/csharp/avatar-group)

<!-- inherits Avalonia.Controls.UserControl -->

## Constructors

| Name | Description |
| --- | --- |
| `AvatarGroup()` | Creates a `AvatarGroup`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ItemsSourceProperty` | `StyledProperty<IEnumerable?>` | Identifies the `ItemsSource` property. <span class="millwork-from">(Inherited from [CompositionItemsControl](/csharp/composition-items-control))</span> |
| `ItemTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `ItemTemplate` property. <span class="millwork-from">(Inherited from [CompositionItemsControl](/csharp/composition-items-control))</span> |
| `MaxVisibleProperty` | `StyledProperty<int>` | Identifies the `MaxVisible` property. |
| `OverlapProperty` | `StyledProperty<double>` | Identifies the `Overlap` property. |
| `SurplusFormatterProperty` | `StyledProperty<Func<int, object>?>` | Identifies the `SurplusFormatter` property. |
| `TotalCountProperty` | `StyledProperty<int?>` | Identifies the `TotalCount` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Items` | `ObservableCollection<object>` | The items, when they are listed in XAML or added in code. <span class="millwork-from">(Inherited from [CompositionItemsControl](/csharp/composition-items-control))</span> |
| `ItemsSource` | `IEnumerable?` | The items to show. When null, `Items` is used. <span class="millwork-from">(Inherited from [CompositionItemsControl](/csharp/composition-items-control))</span> |
| `ItemTemplate` | `IDataTemplate?` | How each item is drawn. <span class="millwork-from">(Inherited from [CompositionItemsControl](/csharp/composition-items-control))</span> |
| `MaxVisible` | `int` | How many avatars are shown before the rest become a count. The default is `4`. |
| `Overlap` | `double` | How far each avatar covers the one before it, in device-independent pixels. The default is `10`. |
| `SourceItems` <span class="millwork-access">protected</span> | `IReadOnlyList<object>` | The items being shown, from `ItemsSource` or `Items`. <span class="millwork-from">(Inherited from [CompositionItemsControl](/csharp/composition-items-control))</span> |
| `SurplusFormatter` | `Func<int, object>?` | Turns the number of people who did not fit into the content of the last circle. Unset, it reads `+3`. |
| `TotalCount` | `int?` | How many people there are in all, when only some of them are loaded. The count at the end uses it. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `OnItemsChanged()` <span class="millwork-access">protected</span> | `void` | Called when the items or their template change, to build the content again. <span class="millwork-from">(Inherited from [CompositionItemsControl](/csharp/composition-items-control))</span> |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnItemsChanged()` | Called when the items or their template change, to build the content again. You have to override it. |

## See also

- [CompositionHelpers component](/components/composition-helpers)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
