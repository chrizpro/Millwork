# DataView Class

Searchable selectable cards/lists with shared local/remote queries and explicit load states.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class DataView : UserControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [UserControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_UserControl) → [DataView](/csharp/data-view)

<!-- inherits Avalonia.Controls.UserControl -->

## Constructors

| Name | Description |
| --- | --- |
| `DataView()` | Creates a `DataView`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AutoLoadThresholdProperty` | `StyledProperty<double?>` | Identifies the `AutoLoadThreshold` property. |
| `IncrementalLoadingProperty` | `StyledProperty<bool>` | Identifies the `IncrementalLoading` property. |
| `IsMultipleProperty` | `StyledProperty<bool>` | Identifies the `IsMultiple` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `ItemTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `ItemTemplate` property. |
| `LayoutProperty` | `StyledProperty<DataViewLayout>` | Identifies the `Layout` property. |
| `ModelProperty` | `StyledProperty<DataCollectionModel?>` | Identifies the `Model` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AutoLoadThreshold` | `double?` | Pixel threshold for automatic forward incremental loading; null selects manual loading. |
| `IncrementalLoading` | `bool` | Adds pages to the list as you go, in place of the page buttons. |
| `IsMultiple` | `bool` | Lets several items be selected. |
| `IsReadOnly` | `bool` | Shows the selection without letting people change it. |
| `ItemTemplate` | `IDataTemplate?` | How each item is drawn. |
| `Layout` | [`DataViewLayout`](/csharp/data-view-layout) | Whether the items are a list or tiles. The default is `List`. |
| `Model` | [`DataCollectionModel`](/csharp/data-collection-model) | The items, the query, the selection and the loading state. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `LoadPreviousAsync()` | `Task` | Adds the previous page above the list and keeps your place in it. |

## See also

- [DataView component](/components/data-view)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
