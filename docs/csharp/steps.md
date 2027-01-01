# Steps Class

A task in numbered steps — a checkout, an onboarding, a form too long for one screen — with the progress through them drawn as a row of markers above the current step's content.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class Steps : TabControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl) → [TabControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_TabControl) → [Steps](/csharp/steps)

<!-- inherits Avalonia.Controls.TabControl -->

## Examples

```csharp
using Avalonia.Controls;
using Millwork.Controls;

var steps = new Steps
{
    IsLinear = true,
    Items =
    {
        new StepItem { Header = "Account" },
        new StepItem { Header = "Plan" },
        new StepItem { Header = "Review" },
    },
};

steps.NextCommand.Execute(null);
```

## Remarks

A step is a tab with another header, so items, selection and the content come from Avalonia's TabControl. With `IsLinear`, people cannot skip a step.

## Constructors

| Name | Description |
| --- | --- |
| `Steps()` | Creates a `Steps`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CanGoBackProperty` | `DirectProperty<Steps, bool>` | Identifies the `CanGoBack` property. |
| `CanGoNextProperty` | `DirectProperty<Steps, bool>` | Identifies the `CanGoNext` property. |
| `CanMoveToProperty` | `StyledProperty<Func<int, bool>?>` | Identifies the `CanMoveTo` property. |
| `FurthestIndexProperty` | `DirectProperty<Steps, int>` | Identifies the `FurthestIndex` property. |
| `IsLinearProperty` | `StyledProperty<bool>` | Identifies the `IsLinear` property. |
| `IsVerticalProperty` | `StyledProperty<bool>` | Identifies the `IsVertical` property. |
| `MinStepWidthProperty` | `StyledProperty<double>` | Identifies the `MinStepWidth` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `BackCommand` | `ICommand` | Moves to the previous step. |
| `CanGoBack` | `bool` | Whether there is a step before the current one. Read-only. |
| `CanGoNext` | `bool` | Whether there is a step after the current one. Read-only. |
| `CanMoveTo` | `Func<int, bool>?` | Decides whether people can go to a step. |
| `FurthestIndex` | `int` | The furthest step reached so far. Steps before it show as complete. Read-only. |
| `IsLinear` | `bool` | Whether steps are taken in order. A step ahead of the furthest one reached cannot be selected by pressing its marker; `Next()` is the way forward. Steps already reached can be revisited. The default is `true`. |
| `IsVertical` | `bool` | Lists the steps down the side in place of across the top. |
| `MinStepWidth` | `double` | The least room for one step across the top. When there is less, as on a phone, the steps go under each other. Set it to 0 to keep them across. The default is `110`. |
| `NextCommand` | `ICommand` | Moves to the next step. Bind a Continue button to it. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `Back()` | `bool` | Moves to the previous step, if there is one. |
| `Next()` | `bool` | Moves to the next step, if there is one. |
| `OnCanMoveTo(int)` <span class="millwork-access">protected</span> | `bool` | Checks the composed navigation policy. Override for reusable validation. |
| `RefreshNavigation()` | `void` | Refreshes command availability after external validation state changes. |
| `Reset()` | `void` | Returns to the first step and forgets how far the task had got. |

::: details Declarations
```csharp
public bool Back();
public bool Next();
protected virtual bool OnCanMoveTo(int index);
public void RefreshNavigation();
public void Reset();
```
:::

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `bool OnCanMoveTo(int index)` | Checks the composed navigation policy. Override for reusable validation. |

## See also

- [Steps component](/components/steps)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
