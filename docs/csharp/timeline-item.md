# TimelineItem Class

One entry of a Timeline: a marker on the line, a title, a time and the detail under them.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class TimelineItem : ContentControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [TimelineItem](/csharp/timeline-item)

<!-- inherits Avalonia.Controls.ContentControl -->

## Constructors

| Name | Description |
| --- | --- |
| `TimelineItem()` | Creates a `TimelineItem`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `BodyMarginProperty` | `DirectProperty<TimelineItem, Thickness>` | Identifies the `BodyMargin` property. |
| `HasErrorProperty` | `StyledProperty<bool>` | Identifies the `HasError` property. |
| `HeaderProperty` | `StyledProperty<object?>` | Identifies the `Header` property. |
| `HeaderTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `HeaderTemplate` property. |
| `ItemSpacingProperty` | `StyledProperty<double>` | Identifies the `ItemSpacing` property. |
| `MarkerProperty` | `StyledProperty<object?>` | Identifies the `Marker` property. |
| `MarkerTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `MarkerTemplate` property. |
| `OppositeContentProperty` | `StyledProperty<object?>` | Identifies the `OppositeContent` property. |
| `OppositeContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `OppositeContentTemplate` property. |
| `ShowConnectorsProperty` | `StyledProperty<bool>` | Identifies the `ShowConnectors` property. |
| `StepTextProperty` | `DirectProperty<TimelineItem, string>` | Identifies the `StepText` property. |
| `TimeProperty` | `StyledProperty<string?>` | Identifies the `Time` property. |
| `TimeWidthProperty` | `StyledProperty<double>` | Identifies the `TimeWidth` property. |
| `VariantProperty` | `StyledProperty<TimelineVariant>` | Identifies the `Variant` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `BodyMargin` | `Thickness` | The space around the title and details: a gap beside the marker column and the entry spacing below. A template binding rather than a converter, so the styles for left, last and horizontal entries can replace it. Read-only. |
| `HasError` | `bool` | Marks a step whose work was rejected, so it can be found and fixed. Shows in the danger color in a stepper. |
| `Header` | `object?` | The title of the entry. |
| `HeaderTemplate` | `IDataTemplate?` | Template for the entry title. |
| `ItemSpacing` | `double` | Inherited gap after this item; ignored for the final entry. The default is `26`. |
| `Marker` | `object?` | A glyph inside a larger marker. Without one the marker is a dot. |
| `MarkerTemplate` | `IDataTemplate?` | Template for custom marker content. |
| `OppositeContent` | `object?` | What stands on the other side of the line, such as a date. |
| `OppositeContentTemplate` | `IDataTemplate?` | How the content on the other side is drawn. |
| `ShowConnectors` | `bool` | Whether this item's connector is shown. The default is `true`. |
| `StepText` | `string` | What the marker shows in a stepper when there is no custom `Marker`: the step number, a check once done, or an exclamation mark for an error. Read-only. |
| `Time` | `string?` | When it happened, as it should read: `09:41`, `Yesterday`, `12 Mar`. |
| `TimeWidth` | `double` | Width of the time column. Set by the timeline. The default is `88`. |
| `Variant` | [`TimelineVariant`](/csharp/timeline-variant) | The marker's color. The default is `Primary`. |

## See also

- [Timeline component](/components/timeline)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
