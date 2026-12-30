# Splitter Class

Two panes with a divider the person drags to give more room to one.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class Splitter : TemplatedControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [Splitter](/csharp/splitter)

<!-- inherits Avalonia.Controls.Primitives.TemplatedControl -->

## Examples

```csharp
using AvaloniaControls.Kit.Controls;

var splitter = new Splitter
{
    First = sidebar,
    Second = content,
    FirstSize = 220,
    IsCollapsible = true,
};
splitter.ResizeCompleted += (_, e) => settings.SidebarWidth = e.FirstSize;
```

## Remarks

`SplitterEventArgs` carries `FirstSize` and `IsFirstCollapsed`. Put a splitter in a pane of another for three or more panes.

## Constructors

| Name | Description |
| --- | --- |
| `Splitter()` | Creates a `Splitter`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `FirstMinSizeProperty` | `StyledProperty<double>` | Identifies the `FirstMinSize` property. |
| `FirstProperty` | `StyledProperty<object?>` | Identifies the `First` property. |
| `FirstSizeProperty` | `StyledProperty<double>` | Identifies the `FirstSize` property. |
| `IsCollapsibleProperty` | `StyledProperty<bool>` | Identifies the `IsCollapsible` property. |
| `IsFirstCollapsedProperty` | `StyledProperty<bool>` | Identifies the `IsFirstCollapsed` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `KeyboardStepProperty` | `StyledProperty<double>` | Identifies the `KeyboardStep` property. |
| `OrientationProperty` | `StyledProperty<Orientation>` | Identifies the `Orientation` property. |
| `SecondMinSizeProperty` | `StyledProperty<double>` | Identifies the `SecondMinSize` property. |
| `SecondProperty` | `StyledProperty<object?>` | Identifies the `Second` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ActualFirstSize` | `double` | The size the first pane has now, whether or not `FirstSize` has been set. Zero while collapsed. |
| `First` | `object?` | The pane on the left, or on the top when the `Orientation` is vertical. |
| `FirstMinSize` | `double` | The smallest the first pane can be dragged to. The default is `48`. |
| `FirstSize` | `double` | The width of the first pane, or its height when vertical, in pixels. Not a number, the default, splits the space evenly until the divider is first moved. Binds two-way, so the size can be saved and restored. |
| `IsCollapsible` | `bool` | Shows a button on the divider, and lets a double press, or Enter, collapse and restore the first pane. |
| `IsFirstCollapsed` | `bool` | True while the first pane is hidden. The size it had comes back when this is cleared. Binds two-way. |
| `IsReadOnly` | `bool` | Keeps the divider where it is, whatever the pointer and keyboard do. Bindings can still move it. |
| `KeyboardStep` | `double` | How far an arrow key moves the divider, in pixels. Page Up and Page Down move it five times as far. The default is `16`. |
| `Orientation` | `Orientation` | `Horizontal`, the default, puts the panes side by side with an upright divider. `Vertical` stacks them with a flat divider. |
| `Second` | `object?` | The pane on the right, or on the bottom. It takes the space the first pane leaves. |
| `SecondMinSize` | `double` | The smallest the second pane can be dragged to. The default is `48`. |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `ResizeCompleted` | [`SplitterEventArgs`](/csharp/splitter-event-args) | Raised when a drag or a key press finishes moving the divider. |

## See also

- [Splitter component](/components/splitter)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
