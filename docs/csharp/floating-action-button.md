# FloatingActionButton Class

A high-emphasis mobile action that can collapse to its icon.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class FloatingActionButton : Button
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Avalonia.Controls.Button](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Button) → [Button](/csharp/button) → [FloatingActionButton](/csharp/floating-action-button)

<!-- inherits Avalonia.Controls.Button -->

## Constructors

| Name | Description |
| --- | --- |
| `FloatingActionButton()` | Creates a `FloatingActionButton`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `ElevationProperty` | `StyledProperty<int>` | Identifies the `Elevation` property. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `IconPlacementProperty` | `StyledProperty<IconPlacement>` | Identifies the `IconPlacement` property. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `IconProperty` | `StyledProperty<object?>` | Identifies the `Icon` property. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `IconTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `IconTemplate` property. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `IsAnimationEnabledProperty` | `StyledProperty<bool>` | Identifies the `IsAnimationEnabled` property. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `IsExtendedProperty` | `StyledProperty<bool>` | Identifies the `IsExtended` property. |
| `IsFullWidthProperty` | `StyledProperty<bool>` | Identifies the `IsFullWidth` property. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `IsLoadingProperty` | `StyledProperty<bool>` | Identifies the `IsLoading` property. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `IsRippleEnabledProperty` | `StyledProperty<bool>` | Identifies the `IsRippleEnabled` property. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `LoadingContentProperty` | `StyledProperty<object?>` | Identifies the `LoadingContent` property. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `LoadingContentTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `LoadingContentTemplate` property. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `LoadingPlacementProperty` | `StyledProperty<IconPlacement>` | Identifies the `LoadingPlacement` property. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `LoadingProgressProperty` | `StyledProperty<double?>` | Identifies the `LoadingProgress` property. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `LoadingTextProperty` | `StyledProperty<string?>` | Identifies the `LoadingText` property. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `RippleBrushProperty` | `StyledProperty<IBrush?>` | Identifies the `RippleBrush` property. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `ShapeProperty` | `StyledProperty<ButtonShape>` | Identifies the `Shape` property. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `VariantProperty` | `StyledProperty<ButtonVariant>` | Identifies the `Variant` property. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanInvoke` | `bool` | Whether `Invoke()` can activate the button right now. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `Elevation` | `int` | Shadow depth from zero (flat) to four. Defaults to zero. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `Icon` | `object?` | Content shown beside the label. Any object; a string renders as text, a `Control` renders as-is, anything else goes through `IconTemplate` or the app's data templates. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `IconPlacement` | [`IconPlacement`](/csharp/icon-placement) | Which side of the label the icon sits on. Defaults to `Left`. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `IconTemplate` | `IDataTemplate?` | Template used to render `Icon`. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `IsAnimationEnabled` | `bool` | Enables surface transitions and activation ripples. Disable for reduced motion; focus feedback remains visible. The default is `true`. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `IsExtended` | `bool` | Shows the label beside the icon. Off, only the icon is shown. The default is `true`. |
| `IsFullWidth` | `bool` | Stretches the button across the width offered by its parent. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `IsLoading` | `bool` | Shows a spinner in place of the icon and dims the label. While set, the button will not raise `Click` or execute its command, so callers do not have to guard against double submission. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `IsRippleEnabled` | `bool` | Plays an activation ripple for pointer, keyboard, and Invoke activation. Defaults to false. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `LoadingContent` | `object?` | Optional replacement for the loading spinner, without changing activation protection. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `LoadingContentTemplate` | `IDataTemplate?` | Template for the optional loading content. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `LoadingPlacement` | [`IconPlacement`](/csharp/icon-placement) | Which side of the label the spinner is on while loading. The start, by default. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `LoadingProgress` | `double?` | How far along the work is, from 0 to 100, while `IsLoading` is on. Null, the default, shows an indeterminate spinner; a number turns it into a ring that fills. For another look, such as a bar, put a `Progress` in `LoadingContent`. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `LoadingText` | `string?` | Replaces the label while `IsLoading` is on, such as "Saving…", and keeps the spinner next to it. Unset, the label stays. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `RippleBrush` | `IBrush?` | Overrides the ripple color. The default template uses the foreground when null. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `Shape` | [`ButtonShape`](/csharp/button-shape) | Corner treatment. Defaults to `Rounded`. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `Size` | [`ControlSize`](/csharp/control-size) | Height, padding and type size of the button. Defaults to `Medium`. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |
| `Variant` | [`ButtonVariant`](/csharp/button-variant) | How much visual weight the button carries. Defaults to `Filled`. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Invoke()` | `bool` | Activates the button through the same click and command path as pointer or keyboard input. <span class="millwork-from">(Inherited from [Button](/csharp/button))</span> |

## See also

- [FloatingActionButton component](/components/floating-action-button)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
