# Divider Class

A visual separator for groups of related content.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class Divider : TemplatedControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [Divider](/csharp/divider)

<!-- inherits Avalonia.Controls.Primitives.TemplatedControl -->

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var divider = new Divider { Label = "OR", LabelAlignment = Avalonia.Layout.HorizontalAlignment.Center };
```

## Constructors

| Name | Description |
| --- | --- |
| `Divider()` | Creates a horizontal divider. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `LabelAlignmentProperty` | `StyledProperty<HorizontalAlignment>` | Identifies the `LabelAlignment` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |
| `LineThicknessProperty` | `StyledProperty<double>` | Identifies the `LineThickness` property. |
| `OrientationProperty` | `StyledProperty<Orientation>` | Identifies the `Orientation` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Label` | `string?` | Gets or sets text shown in a break in the middle of a horizontal divider, such as `OR` between two sign-in methods or a date between two days of messages. |
| `LabelAlignment` | `HorizontalAlignment` | Positions the label at the left, center, or right of the line. The default is `Center`. |
| `LineThickness` | `double` | Thickness of the separator in device-independent pixels. The default is `1`. |
| `Orientation` | `Orientation` | Gets or sets whether the divider runs horizontally or vertically. The default is `Horizontal`. |

## See also

- [Divider component](/components/divider)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
