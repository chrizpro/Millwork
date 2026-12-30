# PickerField Class

Shared surface of DateTimeField and TimeField: the field furniture around a picker.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public abstract class PickerField : TemplatedControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [PickerField](/csharp/picker-field)  
**Derived:** [ColorField](/csharp/color-field), [DateTimeField](/csharp/date-time-field), [TimeField](/csharp/time-field)

<!-- inherits Avalonia.Controls.Primitives.TemplatedControl -->

## Constructors

| Name | Description |
| --- | --- |
| `PickerField()` <span class="kit-access">protected</span> | Creates the field. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. |
| `HelperTextProperty` | `StyledProperty<string?>` | Identifies the `HelperText` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |
| `SupportingTextProperty` | `DirectProperty<PickerField, string?>` | Identifies the `SupportingText` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ErrorText` | `string?` | Validation message. Non-empty switches to the error appearance and replaces `HelperText`. |
| `HelperText` | `string?` | Guidance below the picker. |
| `IsReadOnly` | `bool` | Prevents user edits while allowing application bindings to update the displayed value. |
| `Label` | `string?` | Caption above the picker. |
| `SupportingText` | `string?` | The line under the picker: the error if there is one, the helper text otherwise. Read-only. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `ReportSelectionError(string?)` <span class="kit-access">protected</span> | `void` | Reports picker rejection without replacing an application-supplied ErrorText. |

::: details Declarations
```csharp
protected void ReportSelectionError(string? message);
```
:::

## See also

- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
