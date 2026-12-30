# PullToRefresh Class

A touch surface that converts a downward pull into a refresh command.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class PullToRefresh : ContentControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [PullToRefresh](/csharp/pull-to-refresh)

<!-- inherits Avalonia.Controls.ContentControl -->

## Constructors

| Name | Description |
| --- | --- |
| `PullToRefresh()` | Creates a `PullToRefresh`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `IsRefreshingProperty` | `StyledProperty<bool>` | Identifies the `IsRefreshing` property. |
| `PullProgressProperty` | `StyledProperty<double>` | Identifies the `PullProgress` property. |
| `RefreshCommandParameterProperty` | `StyledProperty<object?>` | Identifies the `RefreshCommandParameter` property. |
| `RefreshCommandProperty` | `StyledProperty<ICommand?>` | Identifies the `RefreshCommand` property. |
| `ThresholdProperty` | `StyledProperty<double>` | Identifies the `Threshold` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `IsRefreshing` | `bool` | Whether a refresh is running. Set it to false when your work is done. |
| `PullProgress` | `double` | How far the pull has come, from 0 to 1. Read-only. |
| `RefreshCommand` | `ICommand?` | The command to run when a refresh starts. |
| `RefreshCommandParameter` | `object?` | What is passed to `RefreshCommand`. |
| `Threshold` | `double` | How far down to pull before letting go refreshes, in device-independent pixels. The default is `72`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `CompleteRefresh()` | `bool` | Ends the refresh. Returns false when none is running. |
| `OnRefreshCompleted()` <span class="kit-access">protected</span> | `void` | Raises `RefreshCompleted`. |
| `OnRefreshRequested()` <span class="kit-access">protected</span> | `void` | Raises `RefreshRequested`. |
| `RequestRefresh()` | `bool` | Starts a refresh as if someone had pulled. Returns false when one is running or the command refuses. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `RefreshCompleted` | `EventArgs` | Raised when a refresh ends. |
| `RefreshRequested` | `EventArgs` | Raised when a refresh starts. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnRefreshCompleted()` | Raises `RefreshCompleted`. |
| `void OnRefreshRequested()` | Raises `RefreshRequested`. |

## See also

- [PullToRefresh component](/components/pull-to-refresh)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
