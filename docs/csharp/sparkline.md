# Sparkline Class

A small chart without axes, for showing a trend alongside a number or label.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class Sparkline : TemplatedControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [Sparkline](/csharp/sparkline)

<!-- inherits Avalonia.Controls.Primitives.TemplatedControl -->

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var trend = new Sparkline
{
    Values = new double[] { 3, 5, 4, 8, 6 },
    Kind = SparklineKind.Line,
    ShowLastPoint = true,
};
```

## Constructors

| Name | Description |
| --- | --- |
| `Sparkline()` | Creates a `Sparkline`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `FillProperty` | `StyledProperty<IBrush?>` | Identifies the `Fill` property. |
| `KindProperty` | `StyledProperty<SparklineKind>` | Identifies the `Kind` property. |
| `ShowLastPointProperty` | `StyledProperty<bool>` | Identifies the `ShowLastPoint` property. |
| `StrokeProperty` | `StyledProperty<IBrush?>` | Identifies the `Stroke` property. |
| `StrokeThicknessProperty` | `StyledProperty<double>` | Identifies the `StrokeThickness` property. |
| `ValuesProperty` | `StyledProperty<IReadOnlyList<double>?>` | Identifies the `Values` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Fill` | `IBrush?` | Area fill, used only for `Area`. |
| `Kind` | [`SparklineKind`](/csharp/sparkline-kind) | Line, Area, or Bar treatment. The default is `Line`. |
| `ShowLastPoint` | `bool` | Whether a dot marks the newest value in line and area treatments. The default is `true`. |
| `Stroke` | `IBrush?` | Line or column color. |
| `StrokeThickness` | `double` | Width of the line in pixels. The default is `2.5`. |
| `Values` | `IReadOnlyList<double>?` | Ordered values to plot. A collection that notifies changes redraws automatically. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Refresh()` | `void` | Redraws after values in a non-notifying collection are edited in place. |

## See also

- [Sparkline component](/components/sparkline)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
