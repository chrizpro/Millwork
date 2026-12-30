# Avatar Class

A person or entity representation with image, initials fallback, and optional presence status.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class Avatar : ContentControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Avatar](/csharp/avatar)

<!-- inherits Avalonia.Controls.ContentControl -->

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var avatar = new Avatar
{
    Initials = "AM",
    Size = ControlSize.Large,
    Shape = AvatarShape.Circle,
};
```

## Constructors

| Name | Description |
| --- | --- |
| `Avatar()` | Creates an avatar. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AutoColorProperty` | `StyledProperty<bool>` | Identifies the `AutoColor` property. |
| `ColorSeedProperty` | `StyledProperty<string?>` | Identifies the `ColorSeed` property. |
| `DiameterProperty` | `StyledProperty<double>` | Identifies the `Diameter` property. |
| `FallbackContentProperty` | `StyledProperty<object?>` | Identifies the `FallbackContent` property. |
| `FallbackContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `FallbackContentTemplate` property. |
| `ImageStretchProperty` | `StyledProperty<Stretch>` | Identifies the `ImageStretch` property. |
| `InitialsProperty` | `StyledProperty<string?>` | Identifies the `Initials` property. |
| `ShapeProperty` | `StyledProperty<AvatarShape>` | Identifies the `Shape` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `SourceProperty` | `StyledProperty<IImage?>` | Identifies the `Source` property. |
| `StatusProperty` | `StyledProperty<AvatarStatus>` | Identifies the `Status` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AutoColor` | `bool` | Picks the background and text colors from the person, so a list of people without photos is not a row of identical circles. The same name always gets the same color. |
| `ColorSeed` | `string?` | What `AutoColor` chooses from, such as a full name or an id. Unset, it uses `Initials`. |
| `Diameter` | `double` | An exact width and height in pixels, with the text scaled to fit, for sizes between and beyond small, medium and large. Not a number, the default, uses `Size`. |
| `FallbackContent` | `object?` | Content used instead of initials when there is no image. |
| `FallbackContentTemplate` | `IDataTemplate?` | Template for fallback content. |
| `ImageStretch` | `Stretch` | Scaling applied to the avatar image. The default is `UniformToFill`. |
| `Initials` | `string?` | Short textual fallback, usually one or two initials. |
| `Shape` | [`AvatarShape`](/csharp/avatar-shape) | Circle or rounded-square presentation. The default is `Circle`. |
| `Size` | [`ControlSize`](/csharp/control-size) | Diameter and type scale. Defaults to `Medium`. |
| `Source` | `IImage?` | Image rendered when present; initials and content remain fallbacks. |
| `Status` | [`AvatarStatus`](/csharp/avatar-status) | Optional presence indicator. The default is `None`. |

## See also

- [Avatar component](/components/avatar)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
