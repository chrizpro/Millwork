# ValidationMessage Class

Shows one field's message, for a control with nowhere of its own to show it: a check box, a switch, a chip group.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class ValidationMessage : TemplatedControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ValidationMessage](/csharp/validation-message)

<!-- inherits Avalonia.Controls.Primitives.TemplatedControl -->

## Constructors

| Name | Description |
| --- | --- |
| `ValidationMessage()` | Creates a `ValidationMessage`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ForProperty` | `StyledProperty<Control?>` | Identifies the `For` property. |
| `TextProperty` | `DirectProperty<ValidationMessage, string?>` | Identifies the `Text` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `For` | `Control?` | The field whose message this shows. In XAML, `{Binding #Terms}`. |
| `Text` | `string?` | The message shown. Read-only. |

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
