# StepItem Class

One step of a Steps: a numbered marker, a title and a line of description.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class StepItem : TabItem
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [HeaderedContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_HeaderedContentControl) → [TabItem](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TabItem) → [StepItem](/csharp/step-item)

<!-- inherits Avalonia.Controls.TabItem -->

## Constructors

| Name | Description |
| --- | --- |
| `StepItem()` | Creates a `StepItem`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `DescriptionProperty` | `StyledProperty<string?>` | Identifies the `Description` property. |
| `HasErrorProperty` | `StyledProperty<bool>` | Identifies the `HasError` property. |
| `IsCompleteProperty` | `StyledProperty<bool?>` | Identifies the `IsComplete` property. |
| `IsOptionalProperty` | `StyledProperty<bool>` | Identifies the `IsOptional` property. |
| `IsSkippedProperty` | `StyledProperty<bool>` | Identifies the `IsSkipped` property. |
| `IsVerticalProperty` | `StyledProperty<bool>` | Identifies the `IsVertical` property. |
| `NumberProperty` | `DirectProperty<StepItem, string>` | Identifies the `Number` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Description` | `string?` | A line under the title: what the step asks for. |
| `HasError` | `bool` | Marks a step whose input was rejected, so it can be found and fixed. |
| `IsComplete` | `bool?` | Whether the step shows as done. Null, the default, follows how far the task has got. |
| `IsOptional` | `bool` | Says "Optional" under the title. It informs; it does not change which steps can be reached. |
| `IsSkipped` | `bool` | Shows that the step was passed over: a dash in the marker, a muted title and "Skipped" under it. |
| `IsVertical` | `bool` | Whether the step is laid out for a vertical list. `Steps` sets it. |
| `Number` | `string` | The step's position, from one, as the marker shows it. Read-only. |

## See also

- [Steps component](/components/steps)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
