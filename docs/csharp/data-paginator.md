# DataPaginator Class

A data-page footer with row counts, page sizes, and support for an unknown total.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class DataPaginator : UserControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [UserControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_UserControl) → [DataPaginator](/csharp/data-paginator)

<!-- inherits Avalonia.Controls.UserControl -->

## Constructors

| Name | Description |
| --- | --- |
| `DataPaginator()` | Creates a `DataPaginator`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `HasNextPageProperty` | `StyledProperty<bool>` | Identifies the `HasNextPage` property. |
| `PageIndexProperty` | `StyledProperty<int>` | Identifies the `PageIndex` property. |
| `PageSizeProperty` | `StyledProperty<int>` | Identifies the `PageSize` property. |
| `TotalCountProperty` | `StyledProperty<int?>` | Identifies the `TotalCount` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `HasNextPage` | `bool` | Whether another page follows. Only read when the total is unknown. |
| `PageIndex` | `int` | The current page, starting at 0. |
| `PageSize` | `int` | How many rows a page holds. The default is `10`. |
| `PageSizes` | `ObservableCollection<int>` | The page sizes people can choose from. |
| `TotalCount` | `int?` | How many rows there are in all, or null when you do not know. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `RequestPage(int)` | `bool` | Goes to a page as if its button had been pressed. Returns false when there is no such page. |

::: details Declarations
```csharp
public bool RequestPage(int page);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `PageRequested` | `EventArgs` | Raised when another page or page size is chosen. |

## See also

- [DataPaginator component](/components/data-paginator)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
