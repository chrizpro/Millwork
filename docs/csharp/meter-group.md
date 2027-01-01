# MeterGroup Class

A single bar divided into labeled segments, each a share of a whole, with a legend that names them.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class MeterGroup : TemplatedControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [MeterGroup](/csharp/meter-group)

<!-- inherits Avalonia.Controls.Primitives.TemplatedControl -->

## Examples

```csharp
using Millwork.Controls;

var meter = new MeterGroup { Maximum = 128, ValueSuffix = " GB" };
meter.Items.Add(new MeterItem("Apps", 34));
meter.Items.Add(new MeterItem("Photos", 28));
```

## Remarks

`MeterItem` has `Label`, `Value` and `Brush` properties and a constructor taking a label, a value and an optional brush. `MeterLegendPlacement` is `Bottom`, `Top`, `Start`, `End` or `None`.

## Constructors

| Name | Description |
| --- | --- |
| `MeterGroup()` | Creates a meter group. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ItemsProperty` | `DirectProperty<MeterGroup, IList<MeterItem>>` | Identifies the `Items` property. |
| `LegendPlacementProperty` | `StyledProperty<MeterLegendPlacement>` | Identifies the `LegendPlacement` property. |
| `MaximumProperty` | `StyledProperty<double>` | Identifies the `Maximum` property. |
| `OrientationProperty` | `StyledProperty<Orientation>` | Identifies the `Orientation` property. |
| `SegmentGapProperty` | `StyledProperty<double>` | Identifies the `SegmentGap` property. |
| `ShowValuesProperty` | `StyledProperty<bool>` | Identifies the `ShowValues` property. |
| `ThicknessProperty` | `StyledProperty<double>` | Identifies the `Thickness` property. |
| `TotalProperty` | `DirectProperty<MeterGroup, double>` | Identifies the `Total` property. |
| `ValueFormatProperty` | `StyledProperty<string>` | Identifies the `ValueFormat` property. |
| `ValueSuffixProperty` | `StyledProperty<string?>` | Identifies the `ValueSuffix` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Items` | `IList<MeterItem>` | The segments, in the order they run along the bar. Edit this list, or bind one of your own. |
| `LegendPlacement` | [`MeterLegendPlacement`](/csharp/meter-legend-placement) | Where the legend sits, or `None` to hide it. The default is `Bottom`. |
| `Maximum` | `double` | The whole the segments are shares of. When the segments add up to less, the rest of the bar stays empty; when they add up to more, they are scaled down to fit. Zero uses the total of the segments as the whole. The default is `100`. |
| `Orientation` | `Orientation` | A bar that runs across, the default, or one that runs down. |
| `SegmentGap` | `double` | The space between segments. The default is `2`. |
| `ShowValues` | `bool` | Shows each segment's value next to its label in the legend. The default is `true`. |
| `Thickness` | `double` | How thick the bar is, in device-independent pixels. The default is `10`. |
| `Total` | `double` | The total of all segment values. Read-only. |
| `ValueFormat` | `string` | Standard .NET numeric format for the values in the legend. The default is `"0.##"`. |
| `ValueSuffix` | `string?` | Text after each value in the legend, such as " GB" or "%". |

## See also

- [MeterGroup component](/components/meter-group)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
