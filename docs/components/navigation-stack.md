# Navigation Stack

## Overview

Pages on top of each other. Push a page to go forward and pop it to go back, with a slide between them. It is the usual
way to move through a phone app: a list, then an item, then its details.

For areas that people switch between, use [Bottom Navigation](/components/bottom-navigation) or
[Tabs](/components/tabs). They combine well: each area can hold a stack of its own.

## Examples

### Basic use

<Example
  example="navigation-stack"
  poster="/snapshots/fig-navigation-stack-light.png"
  posterDark="/snapshots/fig-navigation-stack-dark.png"
  :height="600"
  caption="Open a project, go a level deeper, then come back with the bar button."
  phoneOnly />

```xml
<mw:NavigationStack x:Name="Stack">
    <views:ProjectListView />
</mw:NavigationStack>
```

```csharp
Stack.Push(new ProjectDetailViewModel(project));   // forward
Stack.Pop();                                       // back
BackButton.Command = Stack.BackCommand;            // disables itself on the root
```

The content in XAML is the first page. A page can be a control or a view model. For a view model, the stack finds the view
through `PageTemplate` or the data templates of your app.

`Replace()` swaps the current page, and `PopToRoot()` goes back to the first one.

### Going back

Three things take people back:

- a button bound to `BackCommand`, usually in a [Top App Bar](/components/top-app-bar). It disables itself on the first page
- the back button or back gesture of the phone. On the first page the stack leaves it to the system, so the app closes as people expect
- <kbd>Alt</kbd> + <kbd>←</kbd>, or the back key of the keyboard, while focus is inside the stack

### Asking before leaving

Set `NavigationGuard`, or handle `Navigating` and cancel it, to keep people on a page with unsaved changes:

```csharp
Stack.Navigating += (_, e) =>
{
    if (Stack.CurrentPage is EditorViewModel { HasChanges: true }) e.Cancel = true;
};
```

`Push()`, `Pop()`, `Replace()` and `PopToRoot()` return false when the change was refused.

## Usage notes

- **To react after the page changed**, handle `NavigationCompleted`. It says which page people came from and which they went
  to.
- Dragging the page back with a finger is not supported. The slide plays by itself.

## API

What the control adds, with the inherited members you are most likely to use. The class page for [`NavigationStack`](/csharp/navigation-stack) lists everything, and what you can override. A default of `—` is worked out while the app runs.

### Properties

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `BackCommand` | `ICommand` | `—` | Pops one page. Bind a back button to it; it disables itself on the root. |
| `CanGoBack` | `bool` | `—` | Whether there is a page under the current one. |
| `CurrentPage` | `object?` | `—` | The page on top. |
| `Depth` | `int` | `—` | How many pages are stacked, the root included. |
| `NavigationGuard` | `Func<`[`NavigationStackEventArgs`](/csharp/navigation-stack-event-args)`, bool>?` | `null` | Decides whether a page can be pushed, popped or replaced. Return false to stay on the current page. |
| `Pages` | `IReadOnlyList<object>` | `—` | The stacked pages, root first. |
| `PageTemplate` | `IDataTemplate?` | `null` | Builds the view for a page that is not already a control. |
| `Root` | `object?` | `null` | The first page, and the XAML content. Setting it discards everything stacked above. |

### Methods

| Method | Returns | Description |
| --- | --- | --- |
| `Pop()` | `bool` | Removes the top page. Returns false on the root. |
| `PopToRoot()` | `bool` | Removes every page above the root. |
| `Push(object page)` | `bool` | Puts a page on top and reports whether navigation committed. |
| `Replace(object page)` | `bool` | Swaps the top page without growing the stack. |

### Events

| Event | Arguments | Description |
| --- | --- | --- |
| `Navigated` | `EventArgs` | The page on top changed. |
| `Navigating` | [`NavigationStackEventArgs`](/csharp/navigation-stack-event-args) | Raised before a page is pushed, popped or replaced. Set Cancel to stay where you are. |
| `NavigationCompleted` | [`NavigationStackEventArgs`](/csharp/navigation-stack-event-args) | Detailed notification after a stack mutation. |

### Styling

<!-- styling-reference-note -->

Style the control through its type, `mw|NavigationStack`. A name with a colon is a state: add it to the type, as in `mw|NavigationStack:can-go-back`. A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`. The [Styling guide](/guide/styling) has complete examples.

<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->

#### States

| State | When |
| --- | --- |
| `:can-go-back` | `CanGoBack` is true. |

#### Theme resources

| Resource | Where it is used |
| --- | --- |
| `MillworkBrushSurface` | Background. |
