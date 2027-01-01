# Steps

## Overview

A task divided into steps, such as a checkout or an onboarding. It shows the progress at the top and the current step's
content below it. To show progress without content, use a [Timeline as a stepper](/components/timeline#as-a-stepper). For
pages that people can visit in any order, use [Tabs](/components/tabs).

## Examples

### Basic use

```xml
<mw:Steps x:Name="Checkout" IsLinear="True">
  <mw:StepItem Header="Account" Description="Name and email"><views:AccountStep /></mw:StepItem>
  <mw:StepItem Header="Plan" Description="Seats and billing"><views:PlanStep /></mw:StepItem>
  <mw:StepItem Header="Payment" HasError="{Binding PaymentRejected}"><views:PaymentStep /></mw:StepItem>
</mw:Steps>

<mw:Button Content="Back" Command="{Binding #Checkout.BackCommand}" />
<mw:Button Content="Continue" Command="{Binding #Checkout.NextCommand}" />
```

<Example example="steps" poster="/snapshots/fig-steps-light.png" posterDark="/snapshots/fig-steps-dark.png" :height="520" caption="A linear wizard; Continue unlocks the next step and completed steps remain revisitable." />

`IsLinear` means that steps are reached in order. People can go back to any step they have reached, up to `FurthestIndex`,
but cannot skip ahead.

`Steps` is a `TabControl`, so `SelectedIndex` is the current step and `ItemsSource` works as it does there.

### Decide when a step may be left

<Example example="steps-options" poster="/snapshots/fig-steps-options-light.png" posterDark="/snapshots/fig-steps-options-dark.png" :height="520" caption="Switch between the default and customized configuration." />

```csharp
steps.CanMoveTo = index => index != 1 || viewModel.IsDetailsValid;
// If validation state changes without changing the delegate:
steps.RefreshNavigation();
// Next(), Back(), their commands, and direct selection respect the policy.
steps.Next();
```

`CanMoveTo` is asked for every move: buttons, commands and a press on a step. It can only refuse moves; it cannot allow a
step that `IsLinear` has not reached. Keep it quick and without side effects, as it is also asked to work out whether the
buttons are enabled.

### A step with a problem

`HasError` on a `StepItem` marks it in the danger color, for example when a payment was refused after the person moved on.

### On a phone

Four steps do not fit across a phone. When a step would get less than `MinStepWidth`, the steps go under each other, as with `IsVertical`, and the
content goes under the list. Set `MinStepWidth="0"` to keep them across the top.

## Usage notes

- The control has no buttons of its own. Bind yours to `NextCommand` and `BackCommand`, which disable them when there is
  nowhere to go.
- `Reset()` goes back to the first step and forgets which steps were reached.

## API

What the control adds, with the inherited members you are most likely to use. The class pages for [`Steps`](/csharp/steps) and [`StepItem`](/csharp/step-item) list everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `BackCommand` | `ICommand` | `—` | Moves to the previous step. |
| `CanGoBack` | `bool` | `—` | Whether there is a step before the current one. Read-only. |
| `CanGoNext` | `bool` | `—` | Whether there is a step after the current one. Read-only. |
| `CanMoveTo` | `Func<int, bool>?` | `null` | Decides whether people can go to a step. |
| `FurthestIndex` | `int` | `—` | Read-only furthest stage reached. |
| `IsLinear` | `bool` | `true` | Requires steps to be reached in order. |
| `IsVertical` | `bool` | `false` | Lists the steps down the side in place of across the top. |
| `ItemsSource` | `IEnumerable?` | `null` | The collection to show. Use it instead of writing the items in XAML. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `ItemTemplate` | `IDataTemplate?` | `null` | How each item is drawn. <span class="millwork-from millwork-from--avalonia">(Inherited from [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl))</span> |
| `MinStepWidth` | `double` | `110` | The least room for one step across the top. With less, the steps go under each other. 0 keeps them across. |
| `NextCommand` | `ICommand` | `—` | Moves to the next step. Bind a Continue button to it. |
| `SelectedIndex` | `int` | `—` | The position of the selected item, counting from 0. It is -1 when nothing is selected. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `SelectedItem` | `object?` | `—` | The selected item, or null. Binds two-way. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |
| `StepItem.Content` | `object?` | `null` | The page shown while this is the current step. <span class="millwork-from millwork-from--avalonia">(Inherited from [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl))</span> |
| `StepItem.Description` | `string?` | `null` | A line under the title: what the step asks for. |
| `StepItem.HasError` | `bool` | `false` | Marks a step whose input was rejected, so it can be found and fixed. |
| `StepItem.Number` | `string` | `—` | The step's position, from one, as the marker shows it. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Back()` | `bool` | Moves to the previous step, if there is one. |
| `Next()` | `bool` | Moves to the next step, if there is one. |
| `RefreshNavigation()` | `void` | Refreshes command availability after external validation state changes. |
| `Reset()` | `void` | Returns to the first stage and clears reached progress. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `SelectionChanged` | `SelectionChangedEventArgs` | Raised when the selection changes. <span class="millwork-from millwork-from--avalonia">(Inherited from [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl))</span> |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|Steps`. A name with a colon is a state: add it to the type, as in `mw|Steps:first-step`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

| Token or style target | Purpose |
| --- | --- |
| `MillworkBrushForegroundOnStatus` | Text and icons on solid success and danger fills. |

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `Steps:first-step` | The first step is selected. |
| `Steps:last-step` | The last step is selected. |
| `Steps:stacked` | The steps are vertical and too narrow for the content beside them, so it is below them. |
| `Steps:vertical` | `IsVertical` is true. |
| `StepItem:complete` | The step is done. |
| `StepItem:current` | It is the selected step. |
| `StepItem:error` | `HasError` is true. |
| `StepItem:last` | It is the last step. |
| `StepItem:locked` | The steps are linear and this one is not reachable yet. |
| `StepItem:skipped` | `IsSkipped` is true. |
| `StepItem:upcoming` | It comes after the selected step and has not been reached. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushDanger` | Border of the marker in `StepItem:error`. |
| `MillworkBrushDangerSubtle` | Background of the marker in `StepItem:error`. |
| `MillworkBrushDangerText` | Text of the number in `StepItem:error`; text of the header in `StepItem:error`. |
| `MillworkBrushFocusRing` | Border of the marker in `StepItem:focus-visible`. |
| `MillworkBrushForeground` | Text of `StepItem`. |
| `MillworkBrushForegroundMuted` | Text of the number in `StepItem`; text of the header in `StepItem`. |
| `MillworkBrushForegroundOnAccent` | Line of the check in `StepItem`. |
| `MillworkBrushForegroundSubtle` | Background of the dash in `StepItem`; text of the description in `StepItem`; text of the note in `StepItem`. |
| `MillworkBrushOutline` | Background of the connector in `StepItem`; border of the marker in `StepItem:skipped`. |
| `MillworkBrushOutlineStrong` | Border of the marker in `StepItem`. |
| `MillworkBrushPrimary` | Border of the marker in `StepItem:current`, `StepItem:complete`; background of the marker in `StepItem:complete`; background of the connector in `StepItem:complete`. |
| `MillworkBrushPrimarySubtle` | Background of the marker in `StepItem:current`. |
| `MillworkBrushPrimaryText` | Text of the number in `StepItem:current`. |
| `MillworkBrushSurface` | Background of the marker in `StepItem`. |
| `MillworkFontSizeMd` | Text size of `StepItem`. |
| `MillworkFontSizeSm` | Text size of the number in `StepItem`; text size of the description in `StepItem`; text size of the note in `StepItem`. |
| `MillworkTouchTargetMin` | Touch min height of `StepItem`. |
