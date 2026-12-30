# Button Class

Represents a themed button with variants, sizing, icons, elevation, optional activation feedback, and
loading protection. It retains Avalonia's command and routed-click model.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class Button : Avalonia.Controls.Button
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button) → [Button](/csharp/button)  
**Derived:** [FloatingActionButton](/csharp/floating-action-button)

<!-- inherits Avalonia.Controls.Button -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;
using KitButton = AvaloniaControls.Kit.Controls.Button;

var button = new KitButton
{
    Content = "Save changes",
    Variant = ButtonVariant.Filled,
    Size = ControlSize.Medium,
    Shape = ButtonShape.Pill,
    Elevation = 1,
    IsRippleEnabled = true,
};

button.Click += (_, _) => System.Diagnostics.Debug.WriteLine("Save requested");
bool invoked = button.Invoke();
```

A template can render the icon. A `Control` assigned directly to a slot is already a visual instance,
so do not reuse it in several buttons; a template should create a fresh control each time it builds.

```csharp
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using KitButton = AvaloniaControls.Kit.Controls.Button;

var button = new KitButton
{
    Content = "Publish",
    Icon = "Ready",
    IconTemplate = new FuncDataTemplate<string>((value, _) =>
        new TextBlock { Text = value, FontWeight = Avalonia.Media.FontWeight.SemiBold }),
};
```

## Remarks

Use either `Click` for view-owned interaction or `Command` for application actions. Wiring the same
save operation to both runs it twice. `IsLoading` suppresses click and command activation, but it is
not a persistence or concurrency service; protect long-running work in the command or service too.

Kit and Avalonia both define `Button`. Use a C# alias where both namespaces are imported.

## Constructors

| Name | Description |
| --- | --- |
| `Button()` | Creates a `Button`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ElevationProperty` | `StyledProperty<int>` | Identifies the `Elevation` property. |
| `IconPlacementProperty` | `StyledProperty<IconPlacement>` | Identifies the `IconPlacement` property. |
| `IconProperty` | `StyledProperty<object?>` | Identifies the `Icon` property. |
| `IconTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `IconTemplate` property. |
| `IsAnimationEnabledProperty` | `StyledProperty<bool>` | Identifies the `IsAnimationEnabled` property. |
| `IsFullWidthProperty` | `StyledProperty<bool>` | Identifies the `IsFullWidth` property. |
| `IsLoadingProperty` | `StyledProperty<bool>` | Identifies the `IsLoading` property. |
| `IsRippleEnabledProperty` | `StyledProperty<bool>` | Identifies the `IsRippleEnabled` property. |
| `LoadingContentProperty` | `StyledProperty<object?>` | Identifies the `LoadingContent` property. |
| `LoadingContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `LoadingContentTemplate` property. |
| `LoadingPlacementProperty` | `StyledProperty<IconPlacement>` | Identifies the `LoadingPlacement` property. |
| `LoadingProgressProperty` | `StyledProperty<double?>` | Identifies the `LoadingProgress` property. |
| `LoadingTextProperty` | `StyledProperty<string?>` | Identifies the `LoadingText` property. |
| `RippleBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `RippleBrush` property. |
| `ShapeProperty` | `StyledProperty<ButtonShape>` | Identifies the `Shape` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `VariantProperty` | `StyledProperty<ButtonVariant>` | Identifies the `Variant` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanInvoke` | `bool` | Whether `Invoke()` can activate the button right now. |
| `Elevation` | `int` | Shadow depth from zero (flat) to four. Defaults to zero. |
| `Icon` | `object?` | Content shown beside the label. Any object; a string renders as text, a `Control` renders as-is, anything else goes through `IconTemplate` or the app's data templates. |
| `IconPlacement` | [`IconPlacement`](/csharp/icon-placement) | Which side of the label the icon sits on. Defaults to `Left`. |
| `IconTemplate` | `IDataTemplate?` | Template used to render `Icon`. |
| `IsAnimationEnabled` | `bool` | Enables surface transitions and activation ripples. Disable for reduced motion; focus feedback remains visible. The default is `true`. |
| `IsFullWidth` | `bool` | Stretches the button across the width offered by its parent. |
| `IsLoading` | `bool` | Shows a spinner in place of the icon and dims the label. While set, the button will not raise `Click` or execute its command, so callers do not have to guard against double submission. |
| `IsRippleEnabled` | `bool` | Plays an activation ripple for pointer, keyboard, and Invoke activation. Defaults to false. |
| `LoadingContent` | `object?` | Optional replacement for the loading spinner, without changing activation protection. |
| `LoadingContentTemplate` | `IDataTemplate?` | Template for the optional loading content. |
| `LoadingPlacement` | [`IconPlacement`](/csharp/icon-placement) | Which side of the label the spinner is on while loading. The start, by default. |
| `LoadingProgress` | `double?` | How far along the work is, from 0 to 100, while `IsLoading` is on. Null, the default, shows an indeterminate spinner; a number turns it into a ring that fills. For another look, such as a bar, put a `Progress` in `LoadingContent`. |
| `LoadingText` | `string?` | Replaces the label while `IsLoading` is on, such as "Saving…", and keeps the spinner next to it. Unset, the label stays. |
| `RippleBrush` | `IBrush?` | Overrides the ripple color. The default template uses the foreground when null. |
| `Shape` | [`ButtonShape`](/csharp/button-shape) | Corner treatment. Defaults to `Rounded`. |
| `Size` | [`ControlSize`](/csharp/control-size) | Height, padding and type size of the button. Defaults to `Medium`. |
| `Variant` | [`ButtonVariant`](/csharp/button-variant) | How much visual weight the button carries. Defaults to `Filled`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Invoke()` | `bool` | Activates the button through the same click and command path as pointer or keyboard input. |

## Template parts

| Name | Type | Description |
| --- | --- | --- |
| `PART_Ripple` | `RipplePresenter` | Draws the activation ripple. A replacement control template that omits it has no ripple. Ordinary use does not need to construct it. |

A subclass keeps the default theme because it inherits the Kit style key.

## See also

- [Button component](/components/button)
- [Class index](/csharp/classes)
- [Control themes](/recipes/control-themes)
- [Code-first setup](/csharp/code-first)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
