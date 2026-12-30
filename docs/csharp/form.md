# Form Class

Groups the fields inside it so they can be checked, submitted and reset together, and keeps the list of what is wrong.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class Form : ContentControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [Form](/csharp/form)

<!-- inherits Avalonia.Controls.ContentControl -->

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var form = new Form
{
    FocusFirstInvalid = true,
    Content = new TextField { Label = "Name" },
};

form.SubmitCommand.Execute(null);
bool anyErrors = form.HasErrors;
```

## Remarks

A field joins the form it sits in by having Validation.Rules; there is nothing to register. SubmitCommand checks every field, waits for asynchronous rules, and then either runs Command or moves focus to the first field with a problem.

## Constructors

| Name | Description |
| --- | --- |
| `Form()` | Creates a `Form`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CommandParameterProperty` | `StyledProperty<object?>` | Identifies the `CommandParameter` property. |
| `CommandProperty` | `StyledProperty<ICommand?>` | Identifies the `Command` property. |
| `ErrorCountProperty` | `DirectProperty<Form, int>` | Identifies the `ErrorCount` property. |
| `FocusFirstInvalidProperty` | `StyledProperty<bool>` | Identifies the `FocusFirstInvalid` property. |
| `HasErrorsProperty` | `DirectProperty<Form, bool>` | Identifies the `HasErrors` property. |
| `HasSubmittedProperty` | `DirectProperty<Form, bool>` | Identifies the `HasSubmitted` property. |
| `IsDirtyProperty` | `DirectProperty<Form, bool>` | Identifies the `IsDirty` property. |
| `IsSubmittingProperty` | `DirectProperty<Form, bool>` | Identifies the `IsSubmitting` property. |
| `IsValidProperty` | `DirectProperty<Form, bool>` | Identifies the `IsValid` property. |
| `ProblemsProperty` | `DirectProperty<Form, IReadOnlyList<ValidationError>>` | Identifies the `Problems` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Command` | `ICommand?` | Run with `CommandParameter` when a submit finds every field valid. |
| `CommandParameter` | `object?` | Passed to `Command`. |
| `DirtyFields` | `IReadOnlyList<Control>` | The fields whose value differs from what it was when the form was loaded, or last `Reset()`. |
| `ErrorCount` | `int` | How many fields show a message. Read-only. |
| `Errors` | `ObservableCollection<ValidationError>` | What is wrong, in the order the fields appear. |
| `Fields` | `IReadOnlyList<Control>` | The fields in this form, in the order they appear. |
| `FocusFirstInvalid` | `bool` | Whether a failed submit moves focus to the first field with a problem. The default is `true`. |
| `HasErrors` | `bool` | Whether any field shows a message. Read-only. |
| `HasSubmitted` | `bool` | Whether a submit has been attempted. After one, every field re-checks as it changes. Read-only. |
| `IsDirty` | `bool` | Whether any field's value has changed: the cue to ask before leaving. Read-only. |
| `IsSubmitting` | `bool` | Whether a submit is waiting on asynchronous rules. Read-only. |
| `IsValid` | `bool` | Whether every field passes its synchronous rules right now, whether or not any message is showing. Unlike `HasErrors`, it is false for a form whose required fields are still empty: bind a Submit button's `IsEnabled` to it. Asynchronous rules are not counted; a message from `SetError()` is. Read-only. |
| `Problems` | `IReadOnlyList<ValidationError>` | Everything wrong right now, in the order the fields appear, including the problems no field is showing yet. `Errors` is only what is on screen. Read-only. |
| `ResetCommand` | `ICommand` | Clears every message and forgets what was touched. Bind a cancel or clear button to it. |
| `SubmitCommand` | `ICommand` | Checks everything and, if it passes, runs `Command`. Bind the submit button to it. |
| `TouchedFields` | `IReadOnlyList<Control>` | The fields that have had focus and lost it. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `ClearError(string)` | `void` | Takes away a message put on the field with `SetError()`. |
| `ClearErrors()` | `void` | Takes away every message put on a field with `SetError()`. |
| `GetField(string)` | `Control?` | Finds a field by name: its `Name`, its `Validation.Name` or its label, without regard to case. |
| `GetValue(string)` | `object?` | The value of the named field, or null when there is no such field. |
| `GetValues(bool)` | `IReadOnlyDictionary<string, object?>` | Every field value by name, for sending to a server. A field is keyed by its `Name`, or failing that its `Validation.Name` or label; a field with none of them is left out. |
| `Reset()` | `void` | Clears every message and forgets that anything was touched, changed or submitted. The values stay, and become the starting point that `DirtyFields` and `Restore()` refer to: call it after loading data or saving. |
| `Reset(IReadOnlyDictionary<string, object?>)` | `void` | Sets the named fields to these values and takes them as the new starting point: nothing is dirty, touched or submitted afterwards. The way to fill a form from a loaded record. Names that match no field are skipped. |
| `Restore()` | `void` | Puts every field back to the value it had at the starting point and clears every message and flag: the Cancel button. The starting point is when the form loaded, or the last `Reset()`. A field that holds a list edited in place (files, a pick list) keeps its contents. |
| `Restore(string[])` | `void` | Puts the named fields back to their starting values, and clears their messages and flags. |
| `RestoreDirty()` | `void` | Puts only the fields that changed back to their starting values. |
| `SetError(string, string)` | `bool` | Puts a message on the named field: the answer from a server that the name is taken, say. It shows where the field's own messages show, counts against `IsValid` and `SubmitAsync()`, and goes away when the value of the field changes. |
| `SetErrors(IEnumerable<KeyValuePair<string, string>>)` | `int` | Puts a message on each named field, as `SetError()` does, and moves focus to the first of them when `FocusFirstInvalid` is on. Names that match no field are skipped. |
| `SetValue(string, object?)` | `bool` | Sets the named field to a value, as if the user had. Nothing happens when there is no such field. |
| `SubmitAsync()` | `Task<bool>` | Checks every field and, if all pass, raises `Submitted` and runs `Command`. |
| `Validate()` | `bool` | Checks every field's synchronous rules now and shows the results. |
| `Validate(string)` | `bool` | Checks one field now, whatever its mode, and shows the result. |
| `ValidateAsync()` | `Task<bool>` | Checks every field, waiting for asynchronous rules, and shows the results. |
| `ValidateAsync(string)` | `Task<bool>` | Checks one field now, waiting for asynchronous rules, and shows the result. |

::: details Declarations
```csharp
public void ClearError(string name);
public void ClearErrors();
public Control? GetField(string name);
public object? GetValue(string name);
public IReadOnlyDictionary<string, object?> GetValues(bool dirtyOnly = false);
public void Reset();
public void Reset(IReadOnlyDictionary<string, object?> values);
public void Restore();
public void Restore(params string[] names);
public void RestoreDirty();
public bool SetError(string name, string message);
public int SetErrors(IEnumerable<KeyValuePair<string, string>> errors);
public bool SetValue(string name, object? value);
public Task<bool> SubmitAsync();
public bool Validate();
public bool Validate(string name);
public Task<bool> ValidateAsync();
public Task<bool> ValidateAsync(string name);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `SubmitFailed` | `IReadOnlyList<ValidationError>` | Raised when a submit finds problems. |
| `Submitted` | `EventArgs` | Raised when a submit finds every field valid, before `Command` runs. |

## Used by

- [`ValidationSummary.Form`](/csharp/validation-summary)

## See also

- [Forms](/validation/forms)
- [Form API](/validation/api/form)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
