# ChartLegend Class

Legend buttons toggle series visibility and expose their labels to keyboard users.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class ChartLegend : UserControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [UserControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_UserControl) → [ChartLegend](/csharp/chart-legend)

<!-- inherits Avalonia.Controls.UserControl -->

## Constructors

| Name | Description |
| --- | --- |
| `ChartLegend()` | Creates a legend. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ChartProperty` | `StyledProperty<CategoryChartBase?>` | Identifies the `Chart` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Chart` | [`CategoryChartBase`](/csharp/category-chart-base)`?` | The chart whose series the legend lists. Choosing an entry shows or hides that series. |

## See also

- [LineChart component](/components/line-chart)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
