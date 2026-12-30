# ButtonGroup Class

A set of adjacent buttons sharing size and visual treatment.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class ButtonGroup : CompositionItemsControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [UserControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_UserControl) → [CompositionItemsControl](/csharp/composition-items-control) → [ButtonGroup](/csharp/button-group)

<!-- inherits Avalonia.Controls.UserControl -->

## Constructors

| Name | Description |
| --- | --- |
| `ButtonGroup()` | Creates a `ButtonGroup`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ItemsSourceProperty` | `StyledProperty<IEnumerable?>` | Identifies the `ItemsSource` property. <span class="millwork-from">(Inherited from [CompositionItemsControl](/csharp/composition-items-control))</span> |
| `ItemTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `ItemTemplate` property. <span class="millwork-from">(Inherited from [CompositionItemsControl](/csharp/composition-items-control))</span> |
| `OrientationProperty` | `StyledProperty<Orientation>` | Identifies the `Orientation` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `VariantProperty` | `StyledProperty<ButtonVariant>` | Identifies the `Variant` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Items` | `ObservableCollection<object>` | The items, when they are listed in XAML or added in code. <span class="millwork-from">(Inherited from [CompositionItemsControl](/csharp/composition-items-control))</span> |
| `ItemsSource` | `IEnumerable?` | The items to show. When null, `Items` is used. <span class="millwork-from">(Inherited from [CompositionItemsControl](/csharp/composition-items-control))</span> |
| `ItemTemplate` | `IDataTemplate?` | How each item is drawn. <span class="millwork-from">(Inherited from [CompositionItemsControl](/csharp/composition-items-control))</span> |
| `Orientation` | `Orientation` | Whether the buttons run across or down. The default is `Horizontal`. |
| `Size` | [`ControlSize`](/csharp/control-size) | The size of every button in the group. The default is `Medium`. |
| `SourceItems` <span class="millwork-access">protected</span> | `IReadOnlyList<object>` | The items being shown, from `ItemsSource` or `Items`. <span class="millwork-from">(Inherited from [CompositionItemsControl](/csharp/composition-items-control))</span> |
| `Variant` | [`ButtonVariant`](/csharp/button-variant) | How every button in the group looks. The default is `Outlined`. |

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
