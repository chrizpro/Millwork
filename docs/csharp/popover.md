# Popover Class

An anchored surface built on Avalonia's native light-dismiss and placement handling.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class Popover : Flyout
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [FlyoutBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_FlyoutBase) → [PopupFlyoutBase](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_PopupFlyoutBase) → [Flyout](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Flyout) → [Popover](/csharp/popover)

<!-- inherits Avalonia.Controls.Flyout -->

## Constructors

| Name | Description |
| --- | --- |
| `Popover()` | Creates a `Popover`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `OpenFor(Control)` | `void` | Opens the popover beside a control. |

::: details Declarations
```csharp
public void OpenFor(Control target);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `CloseRequested` | `CancelEventArgs` | Raised before the popover closes. Set `Cancel` to keep it open. |
| `OpenedForTarget` | `EventArgs` | Raised after the popover opens. |

## See also

- [Popover component](/components/popover)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
