# Tooltip Class

A descriptive tooltip surface, optionally installed through Avalonia's native tooltip service.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class Tooltip : ContentControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Tooltip](/csharp/tooltip)

<!-- inherits Avalonia.Controls.ContentControl -->

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var tip = new Tooltip
{
    Content = "Saved to your library",
    ShowArrow = true,
};
```

## Constructors

| Name | Description |
| --- | --- |
| `Tooltip()` | Creates a tooltip surface without an arrow. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AccessibleDescriptionProperty` | `StyledProperty<string?>` | Identifies the `AccessibleDescription` property. |
| `LeaveDelayProperty` | `StyledProperty<int>` | Identifies the `LeaveDelay` property. |
| `RecentOpenDelayProperty` | `StyledProperty<int>` | Identifies the `RecentOpenDelay` property. |
| `ShowArrowProperty` | `StyledProperty<bool>` | Identifies the `ShowArrow` property. |
| `ShowOnFocusProperty` | `StyledProperty<bool>` | Identifies the `ShowOnFocus` property. |
| `TouchEnterDelayProperty` | `StyledProperty<int>` | Identifies the `TouchEnterDelay` property. |
| `TouchLeaveDelayProperty` | `StyledProperty<int>` | Identifies the `TouchLeaveDelay` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AccessibleDescription` | `string?` | What assistive technology reads for the target. Unset, a tip that is plain text is read as it is. |
| `LeaveDelay` | `int` | How long the tip stays after the pointer leaves, in milliseconds. The default is `150`. |
| `RecentOpenDelay` | `int` | For how long after one tip closes the next one opens without waiting, in milliseconds. The default is `800`. |
| `ShowArrow` | `bool` | Shows a downward-pointing arrow on the tooltip surface. |
| `ShowOnFocus` | `bool` | Whether the tip shows when its target gets keyboard focus. The default is `true`. |
| `TouchEnterDelay` | `int` | How long a finger must rest on the target before the tip shows, in milliseconds. The default is `700`. |
| `TouchLeaveDelay` | `int` | How long the tip stays after the finger lifts, in milliseconds. The default is `1500`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `AttachTo(Control, int, PlacementMode)` | `void` | Installs this surface using Avalonia's native hover service. Delay is in milliseconds. |
| `Detach()` | `void` | Takes the tooltip off the control it was attached to. |
| `HideFor(Control)` | `bool` | Hides this tooltip without interfering with a replacement tooltip. |
| `ShowFor(Control)` | `bool` | Shows this tooltip for an attached target through Avalonia's popup service. |

::: details Declarations
```csharp
public void AttachTo(Control target, int showDelay = 400, PlacementMode placement = PlacementMode.Top);
public void Detach();
public bool HideFor(Control target);
public bool ShowFor(Control target);
```
:::

## See also

- [Tooltip component](/components/tooltip)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
