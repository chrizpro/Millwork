# Dropdown Class

A themed single-select dropdown with an optional label, helper text and error text, a size ramp, two field treatments, a leading icon, a clear button and a loading state.

**Namespace:** `AvaloniaControls.Kit.Controls`  
**Assembly:** `AvaloniaControls.Kit.dll`

```csharp
public class Dropdown : ComboBox
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ItemsControl) → [SelectingItemsControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_SelectingItemsControl) → [ComboBox](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ComboBox) → [Dropdown](/csharp/dropdown)

<!-- inherits Avalonia.Controls.ComboBox -->

## Examples

```csharp
using Avalonia.Controls;
using AvaloniaControls.Kit.Controls;

var country = new Dropdown
{
    Label = "Country",
    ItemsSource = new[] { "Canada", "France", "Japan" },
    IsClearable = true,
};

country.SelectionCommitted += (_, _) => System.Diagnostics.Debug.WriteLine(country.SelectedItem);
country.Open();
```

## Remarks

Item binding, selection, the popup and keyboard navigation come from Avalonia's ComboBox. To let people type to find an item, or choose several, use `Autocomplete`.

## Constructors

| Name | Description |
| --- | --- |
| `Dropdown()` | Creates a `Dropdown`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CanSelectItemProperty` | `StyledProperty<Func<object, bool>?>` | Identifies the `CanSelectItem` property. |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. |
| `HelperTextProperty` | `StyledProperty<string?>` | Identifies the `HelperText` property. |
| `IconProperty` | `StyledProperty<object?>` | Identifies the `Icon` property. |
| `IconTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `IconTemplate` property. |
| `IsClearableProperty` | `StyledProperty<bool>` | Identifies the `IsClearable` property. |
| `IsLoadingProperty` | `StyledProperty<bool>` | Identifies the `IsLoading` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `LabelProperty` | `StyledProperty<string?>` | Identifies the `Label` property. |
| `PresentationProperty` | `StyledProperty<DropdownPresentation>` | Identifies the `Presentation` property. |
| `SheetTitleProperty` | `StyledProperty<string?>` | Identifies the `SheetTitle` property. |
| `SizeProperty` | `StyledProperty<ControlSize>` | Identifies the `Size` property. |
| `VariantProperty` | `StyledProperty<FieldVariant>` | Identifies the `Variant` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `CanSelectItem` | `Func<object, bool>?` | An optional per-instance rule that decides whether an item can be committed. |
| `ErrorText` | `string?` | Validation message. Setting it to a non-empty value puts the field into its error appearance and takes the place of `HelperText`. |
| `HelperText` | `string?` | Guidance rendered below the field. Replaced by `ErrorText` when that is set. |
| `Icon` | `object?` | A glyph, an image or any control at the start of the field. |
| `IconTemplate` | `IDataTemplate?` | Template used to render `Icon`. |
| `IsClearable` | `bool` | Shows a clear button while something is selected, resetting the selection. |
| `IsLoading` | `bool` | Swaps the chevron for a progress ring and stops the field accepting input, for while the item source is being fetched. It does not touch `IsEnabled`, so the caller keeps control of that. |
| `IsReadOnly` | `bool` | Prevents user edits while allowing application bindings to update the displayed value. |
| `Label` | `string?` | Caption rendered above the field. |
| `Presentation` | [`DropdownPresentation`](/csharp/dropdown-presentation) | How the list is presented. `Auto` uses a bottom sheet in a `Compact` window and the anchored popup everywhere else. The default is `Auto`. |
| `SheetTitle` | `string?` | Caption at the top of the sheet. Falls back to `Label`, then to `PlaceholderText` — a sheet covers the field that explained itself, so it has to say what is being chosen. |
| `Size` | [`ControlSize`](/csharp/control-size) | Height, padding and type size. Defaults to `Medium`. |
| `UsesSheet` | `bool` | Whether this dropdown would open a sheet rather than a popup right now. |
| `Variant` | [`FieldVariant`](/csharp/field-variant) | Field treatment. Defaults to `Outlined`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `CanCommitSelection(object)` <span class="kit-access">protected</span> | `bool` | Decides whether an item can be committed. Override for a reusable specialized dropdown. |
| `ClearSelection()` | `void` | Clears the current selection without replacing its bindings. |
| `Close()` | `bool` | Closes the popup or compact sheet. Returns whether a presentation was open. |
| `OnClosed()` <span class="kit-access">protected</span> | `void` | Raises `Closed`. |
| `OnOpened()` <span class="kit-access">protected</span> | `void` | Raises `Opened`. |
| `OnSelectionCommitted(DropdownSelectionEventArgs)` <span class="kit-access">protected</span> | `void` | Raises `SelectionCommitted`. |
| `Open()` | `bool` | Opens the popup or compact sheet. Returns false while loading or when no presenter can open. |

::: details Declarations
```csharp
protected virtual bool CanCommitSelection(object item);
public void ClearSelection();
public bool Close();
protected virtual void OnClosed();
protected virtual void OnOpened();
protected virtual void OnSelectionCommitted(DropdownSelectionEventArgs e);
public bool Open();
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `Closed` | `EventArgs` | Raised when either popup or sheet presentation closes. |
| `Opened` | `EventArgs` | Raised when either popup or sheet presentation opens. |
| `SelectionCommitted` | [`DropdownSelectionEventArgs`](/csharp/dropdown-selection-event-args) | Raised after an allowed selection is committed or cleared. |

## Notes to inheritors

Override these to change what the control does. Call the base method unless you mean to replace it.

| Member | What the base does |
| --- | --- |
| `bool CanCommitSelection(object item)` | Decides whether an item can be committed. Override for a reusable specialized dropdown. |
| `void OnClosed()` | Raises `Closed`. |
| `void OnOpened()` | Raises `Opened`. |
| `void OnSelectionCommitted(DropdownSelectionEventArgs e)` | Raises `SelectionCommitted`. |

## See also

- [Dropdown component](/components/dropdown)
- [AvaloniaControls.Kit.Controls namespace](/csharp/namespaces/controls)
