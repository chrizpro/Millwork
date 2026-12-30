# NavigationDrawer Class

A panel that slides in from the leading edge over a scrim, for top-level destinations.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class NavigationDrawer : ContentControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [NavigationDrawer](/csharp/navigation-drawer)

<!-- inherits Avalonia.Controls.ContentControl -->

## Constructors

| Name | Description |
| --- | --- |
| `NavigationDrawer()` | Creates a drawer with commands that follow its open state. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `DrawerHeightProperty` | `StyledProperty<double>` | Identifies the `DrawerHeight` property. |
| `DrawerProperty` | `StyledProperty<object?>` | Identifies the `Drawer` property. |
| `DrawerTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `DrawerTemplate` property. |
| `DrawerWidthProperty` | `StyledProperty<double>` | Identifies the `DrawerWidth` property. |
| `EnableSwipeProperty` | `StyledProperty<bool>` | Identifies the `EnableSwipe` property. |
| `FinalFocusControlProperty` | `StyledProperty<Control?>` | Identifies the `FinalFocusControl` property. |
| `InitialFocusControlProperty` | `StyledProperty<Control?>` | Identifies the `InitialFocusControl` property. |
| `IsDismissableProperty` | `StyledProperty<bool>` | Identifies the `IsDismissable` property. |
| `IsOpenProperty` | `StyledProperty<bool>` | Identifies the `IsOpen` property. |
| `ModeProperty` | `StyledProperty<NavigationDrawerMode>` | Identifies the `Mode` property. |
| `PlacementProperty` | `StyledProperty<Dock>` | Identifies the `Placement` property. |
| `RailContentProperty` | `StyledProperty<object?>` | Identifies the `RailContent` property. |
| `RailSizeProperty` | `StyledProperty<double>` | Identifies the `RailSize` property. |
| `ResponsiveBreakpointProperty` | `StyledProperty<double?>` | Identifies the `ResponsiveBreakpoint` property. |
| `RestoreFocusProperty` | `StyledProperty<bool>` | Identifies the `RestoreFocus` property. |
| `TrapFocusProperty` | `StyledProperty<bool>` | Identifies the `TrapFocus` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CloseCommand` | `ICommand` | Closes the drawer from an MVVM command. |
| `Drawer` | `object?` | What the drawer holds. The control's own content is the page it slides over. |
| `DrawerHeight` | `double` | How tall the drawer is when it opens from the top or the bottom. The default is `280`. |
| `DrawerTemplate` | `IDataTemplate?` | Builds the drawer from `Drawer` when it is not a control. |
| `DrawerWidth` | `double` | Width of the drawer panel. The default is `288`. |
| `EnableSwipe` | `bool` | Whether a swipe from the edge opens the drawer and a swipe back closes it. |
| `FinalFocusControl` | `Control?` | Optional focus target when the surface closes. |
| `InitialFocusControl` | `Control?` | Optional first focus target inside the open surface. |
| `IsDismissable` | `bool` | Whether a press on the scrim, or Escape, closes the drawer. The default is `true`. |
| `IsOpen` | `bool` | Whether the drawer is showing. Binds two-way. |
| `Mode` | [`NavigationDrawerMode`](/csharp/navigation-drawer-mode) | Whether the drawer covers the page, pushes it aside, stays open, or shrinks to a rail. The default is `Overlay`. |
| `OpenCommand` | `ICommand` | Opens the drawer from an MVVM command. |
| `Placement` | `Dock` | Which side of the window the drawer opens from. The default is `Left`. |
| `RailContent` | `object?` | What the rail shows while the drawer is closed, usually icons. |
| `RailSize` | `double` | How wide the rail is, or how tall at the top or the bottom. The default is `64`. |
| `ResponsiveBreakpoint` | `double?` | Below this control width the drawer slides over the page, whatever `Mode` says. Null, the default, always uses `Mode`. |
| `RestoreFocus` | `bool` | Returns focus to the trigger or FinalFocusControl when closed. The default is `true`. |
| `TrapFocus` | `bool` | Cycles Tab and Shift+Tab within the open surface. The default is `true`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Close()` | `bool` | Closes the drawer regardless of `IsDismissable`. |
| `OnClosed()` <span class="kit-access">protected</span> | `void` | Raises `Closed`. |
| `OnClosing(CancelEventArgs)` <span class="kit-access">protected</span> | `void` | Raises `Closing`. |
| `OnOpened()` <span class="kit-access">protected</span> | `void` | Raises `Opened`. |
| `OnOpening(CancelEventArgs)` <span class="kit-access">protected</span> | `void` | Raises `Opening`. |
| `Open()` | `bool` | Opens the drawer. |
| `Toggle()` | `bool` | Opens or closes the drawer, preserving an existing `IsOpen` binding. |

::: details Declarations
```csharp
public bool Close();
protected virtual void OnClosed();
protected virtual void OnClosing(CancelEventArgs e);
protected virtual void OnOpened();
protected virtual void OnOpening(CancelEventArgs e);
public bool Open();
public bool Toggle();
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Closed` | `EventArgs` | Raised after closing. |
| `Closing` | `CancelEventArgs` | Raised before opening or closing. Set Cancel to reject the transition. |
| `Opened` | `EventArgs` | Raised after opening. |
| `Opening` | `CancelEventArgs` | Raised before opening or closing. Set Cancel to reject the transition. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnClosed()` | Raises `Closed`. |
| `void OnClosing(CancelEventArgs e)` | Raises `Closing`. |
| `void OnOpened()` | Raises `Opened`. |
| `void OnOpening(CancelEventArgs e)` | Raises `Opening`. |

## See also

- [NavigationDrawer component](/components/navigation-drawer)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
