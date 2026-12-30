# NavigationStack Class

A stack of pages with push and pop, a slide between them, and the platform back gesture wired to Pop.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class NavigationStack : TemplatedControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [NavigationStack](/csharp/navigation-stack)

<!-- inherits Avalonia.Controls.Primitives.TemplatedControl -->

## Remarks

A page can be any object. A control is shown as it is. For anything else, the view comes from `PageTemplate` or from the data templates of your app.

## Constructors

| Name | Description |
| --- | --- |
| `NavigationStack()` | Creates an empty `NavigationStack`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CanGoBackProperty` | `DirectProperty<NavigationStack, bool>` | Identifies the `CanGoBack` property. |
| `CurrentPageProperty` | `DirectProperty<NavigationStack, object?>` | Identifies the `CurrentPage` property. |
| `DepthProperty` | `DirectProperty<NavigationStack, int>` | Identifies the `Depth` property. |
| `NavigationGuardProperty` | `StyledProperty<Func<NavigationStackEventArgs, bool>?>` | Identifies the `NavigationGuard` property. |
| `PageTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `PageTemplate` property. |
| `RootProperty` | `StyledProperty<object?>` | Identifies the `Root` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `BackCommand` | `ICommand` | Pops one page. Bind a back button to it; it disables itself on the root. |
| `CanGoBack` | `bool` | Whether there is a page under the current one. Read-only. |
| `CurrentPage` | `object?` | The page on top of the stack. Read-only. |
| `Depth` | `int` | How many pages are stacked, the root included. Read-only. |
| `NavigationGuard` | `Func<NavigationStackEventArgs, bool>?` | Decides whether a page can be pushed, popped or replaced. Return false to stay on the current page. |
| `Pages` | `IReadOnlyList<object>` | The stacked pages, root first. |
| `PageTemplate` | `IDataTemplate?` | Builds the view for a page that is not already a control. |
| `Root` | `object?` | The first page. Setting it discards whatever was stacked above the old one. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `OnNavigated(NavigationStackEventArgs)` <span class="kit-access">protected</span> | `void` | Raises the detailed and compatibility completion events. |
| `OnNavigating(NavigationStackEventArgs)` <span class="kit-access">protected</span> | `void` | Raises `Navigating`. Override to apply a reusable navigation policy. |
| `Pop()` | `bool` | Removes the top page. Does nothing, and returns false, on the root. |
| `PopToRoot()` | `bool` | Removes every page above the root. |
| `Push(object)` | `bool` | Puts a page on top of the stack. |
| `Replace(object)` | `bool` | Swaps the top page for another without growing the stack. |

::: details Declarations
```csharp
protected virtual void OnNavigated(NavigationStackEventArgs e);
protected virtual void OnNavigating(NavigationStackEventArgs e);
public bool Pop();
public bool PopToRoot();
public bool Push(object page);
public bool Replace(object page);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Navigated` | `EventArgs` | Raised after the page on top changes. |
| `Navigating` | [`NavigationStackEventArgs`](/csharp/navigation-stack-event-args) | Raised before a page is pushed, popped or replaced. Set Cancel to stay where you are. |
| `NavigationCompleted` | [`NavigationStackEventArgs`](/csharp/navigation-stack-event-args) | Raised after a stack mutation with its source, destination, and operation. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `void OnNavigated(NavigationStackEventArgs e)` | Raises the detailed and compatibility completion events. |
| `void OnNavigating(NavigationStackEventArgs e)` | Raises `Navigating`. Override to apply a reusable navigation policy. |

## See also

- [NavigationStack component](/components/navigation-stack)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
