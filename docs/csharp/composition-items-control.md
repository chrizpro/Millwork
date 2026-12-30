# CompositionItemsControl Class

A composition surface with an observable collection and optional external source.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public abstract class CompositionItemsControl : UserControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [UserControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_UserControl) → [CompositionItemsControl](/csharp/composition-items-control)  
**Derived:** [AvatarGroup](/csharp/avatar-group), [ButtonGroup](/csharp/button-group)

<!-- inherits Avalonia.Controls.UserControl -->

## Constructors

| Name | Description |
| --- | --- |
| `CompositionItemsControl()` <span class="kit-access">protected</span> | Creates a `CompositionItemsControl`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ItemsSourceProperty` | `StyledProperty<IEnumerable?>` | Identifies the `ItemsSource` property. |
| `ItemTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `ItemTemplate` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Items` | `ObservableCollection<object>` | The items, when they are listed in XAML or added in code. |
| `ItemsSource` | `IEnumerable?` | The items to show. When null, `Items` is used. |
| `ItemTemplate` | `IDataTemplate?` | How each item is drawn. |
| `SourceItems` <span class="kit-access">protected</span> | `IReadOnlyList<object>` | The items being shown, from `ItemsSource` or `Items`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `OnItemsChanged()` <span class="kit-access">protected</span> | `void` | Called when the items or their template change, to build the content again. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnItemsChanged()` | Called when the items or their template change, to build the content again. You have to override it. |

## See also

- [CompositionHelpers component](/components/composition-helpers)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
