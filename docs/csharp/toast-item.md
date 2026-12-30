# ToastItem Class

One message in a `ToastHost`.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class ToastItem : ContentControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [ToastItem](/csharp/toast-item)

<!-- inherits Avalonia.Controls.ContentControl -->

## Constructors

| Name | Description |
| --- | --- |
| `ToastItem()` | Creates a `ToastItem`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ActionTextProperty` | `StyledProperty<string?>` | Identifies the `ActionText` property. |
| `SeverityProperty` | `StyledProperty<AlertSeverity>` | Identifies the `Severity` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ActionText` | `string?` | Caption of the optional action. |
| `Lifetime` | `TimeSpan` | How long the host keeps this toast up. Zero means until dismissed. |
| `Severity` | [`AlertSeverity`](/csharp/alert-severity) | Which color marks the toast. The default is `Info`. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `ActionInvoked` | `EventArgs` | Raised when the action button is pressed. |
| `CloseRequested` | `EventArgs` | Raised when the close button is pressed. |

## Used by

- [`ToastEventArgs.Toast`](/csharp/toast-event-args)
- [`ToastHost.CanShowToast`](/csharp/toast-host)

## See also

- [ToastHost component](/components/toast-host)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
