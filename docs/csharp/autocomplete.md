# Autocomplete Class

A field you type into that suggests matches, for one value or several, with independent query, highlight and value state.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class Autocomplete : UserControl
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [UserControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_UserControl) → [Autocomplete](/csharp/autocomplete)  
**Derived:** [TagsInput](/csharp/tags-input)

<!-- inherits Avalonia.Controls.UserControl -->

## Constructors

| Name | Description |
| --- | --- |
| `Autocomplete()` | Creates an autocomplete. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AllowCustomTextProperty` | `StyledProperty<bool>` | Identifies the `AllowCustomText` property. |
| `AutoHighlightProperty` | `StyledProperty<bool>` | Identifies the `AutoHighlight` property. |
| `CanSelectItemProperty` | `StyledProperty<Func<object, bool>?>` | Identifies the `CanSelectItem` property. |
| `ClearOnEscapeProperty` | `StyledProperty<bool>` | Identifies the `ClearOnEscape` property. |
| `ClearQueryOnSelectionProperty` | `StyledProperty<bool>` | Identifies the `ClearQueryOnSelection` property. |
| `CustomItemFactoryProperty` | `StyledProperty<Func<string, object>?>` | Identifies the `CustomItemFactory` property. |
| `DebounceDelayProperty` | `StyledProperty<TimeSpan>` | Identifies the `DebounceDelay` property. |
| `EmptyTextProperty` | `StyledProperty<string>` | Identifies the `EmptyText` property. |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. |
| `HideSelectedItemsProperty` | `StyledProperty<bool>` | Identifies the `HideSelectedItems` property. |
| `HighlightedItemProperty` | `DirectProperty<Autocomplete, object?>` | Identifies the `HighlightedItem` property. |
| `IsLoadingProperty` | `DirectProperty<Autocomplete, bool>` | Identifies the `IsLoading` property. |
| `IsMultipleProperty` | `StyledProperty<bool>` | Identifies the `IsMultiple` property. |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. |
| `ItemFilterProperty` | `StyledProperty<Func<object, string, bool>?>` | Identifies the `ItemFilter` property. |
| `ItemGroupSelectorProperty` | `StyledProperty<Func<object, string?>?>` | Identifies the `ItemGroupSelector` property. |
| `ItemKeySelectorProperty` | `StyledProperty<Func<object, object>?>` | Identifies the `ItemKeySelector` property. |
| `ItemLabelSelectorProperty` | `StyledProperty<Func<object, string>?>` | Identifies the `ItemLabelSelector` property. |
| `ItemsSourceProperty` | `StyledProperty<IEnumerable?>` | Identifies the `ItemsSource` property. |
| `KeepOpenOnSelectionProperty` | `StyledProperty<bool>` | Identifies the `KeepOpenOnSelection` property. |
| `LoadErrorProperty` | `DirectProperty<Autocomplete, string?>` | Identifies the `LoadError` property. |
| `LoadingTextProperty` | `StyledProperty<string>` | Identifies the `LoadingText` property. |
| `LoadItemsAsyncProperty` | `StyledProperty<Func<string, CancellationToken, Task<IReadOnlyList<object>>>?>` | Identifies the `LoadItemsAsync` property. |
| `MaximumSelectionsProperty` | `StyledProperty<int>` | Identifies the `MaximumSelections` property. |
| `OpenOnFocusProperty` | `StyledProperty<bool>` | Identifies the `OpenOnFocus` property. |
| `OptionTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `OptionTemplate` property. |
| `PlaceholderProperty` | `StyledProperty<string?>` | Identifies the `Placeholder` property. |
| `QueryTextProperty` | `StyledProperty<string?>` | Identifies the `QueryText` property. |
| `SelectedItemProperty` | `StyledProperty<object?>` | Identifies the `SelectedItem` property. |
| `SelectedItemsProperty` | `DirectProperty<Autocomplete, IList<object>>` | Identifies the `SelectedItems` property. |
| `SelectOnFocusProperty` | `StyledProperty<bool>` | Identifies the `SelectOnFocus` property. |
| `SelectOnTabProperty` | `StyledProperty<bool>` | Identifies the `SelectOnTab` property. |
| `TokenLimitProperty` | `StyledProperty<int>` | Identifies the `TokenLimit` property. |
| `VariantProperty` | `StyledProperty<FieldVariant>` | Identifies the `Variant` property. |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AllowCustomText` | `bool` | Lets typed text become a value when nothing in the list matches it. |
| `AutoHighlight` | `bool` | Automatically highlights the first available result. |
| `CanSelectItem` | `Func<object, bool>?` | Decides whether an item can be chosen. An item it refuses stays in the list, dimmed. |
| `ClearOnEscape` | `bool` | Clears query text when Escape is pressed. |
| `ClearQueryOnSelection` | `bool` | Whether choosing an item replaces the typed text: with the item's label for a single choice, or with nothing when several can be chosen. The default is `true`. |
| `CustomItemFactory` | `Func<string, object>?` | Turns typed text into an item when `AllowCustomText` is on. Unset, the text itself is the item. |
| `DebounceDelay` | `TimeSpan` | How long typing must pause before `LoadItemsAsync` runs. 200 milliseconds by default. |
| `EmptyText` | `string` | What the list says when nothing matches. The default is `"No results"`. |
| `ErrorText` | `string?` | Validation message forwarded to the query field. |
| `HideSelectedItems` | `bool` | Whether chosen items leave the list of results when several can be chosen. The default is `true`. |
| `HighlightedItem` | `object?` | The suggestion the keyboard is on. Read-only. |
| `IsLoading` | `bool` | Whether a request for suggestions is running. Read-only. |
| `IsMultiple` | `bool` | Lets several values be chosen, shown as tokens before the text. |
| `IsReadOnly` | `bool` | Shows the choice without letting people change it. |
| `ItemFilter` | `Func<object, string, bool>?` | Decides whether an item matches the typed text. Unset, an item matches when its label contains the text. |
| `ItemGroupSelector` | `Func<object, string?>?` | The group an item belongs to. Results are sorted by group and name it before the label. |
| `ItemKeySelector` | `Func<object, object>?` | What identifies an item, such as its id. Two items with the same key count as the same choice, which matters when a search returns new objects each time. |
| `ItemLabelSelector` | `Func<object, string>?` | The text an item shows and is searched by. Unset, the item's `ToString` is used. |
| `ItemsSource` | `IEnumerable?` | The items to suggest from. |
| `KeepOpenOnSelection` | `bool` | Keeps single selection results open after choosing an option. |
| `LoadError` | `string?` | What went wrong with the last request, or null. Read-only. |
| `LoadingText` | `string` | What the list says while `LoadItemsAsync` is running. The default is `"Loading…"`. |
| `LoadItemsAsync` | `Func<string, CancellationToken, Task<IReadOnlyList<object>>>?` | Loads the results for the typed text, for a search that runs elsewhere. It replaces `ItemsSource`, and a newer search cancels an older one. |
| `MaximumSelections` | `int` | Maximum accepted selections; zero means unlimited. TokenLimit only limits collapsed token presentation. |
| `OpenOnFocus` | `bool` | Opens results when the editor gains focus. The default is `true`. |
| `OptionTemplate` | `IDataTemplate?` | Custom option presentation, independently of labels used for filtering. |
| `Placeholder` | `string?` | The prompt shown while the field is empty. |
| `QueryText` | `string?` | What is typed in the field. |
| `SelectedItem` | `object?` | The chosen value, when one is allowed. |
| `SelectedItems` | `IList<object>` | The chosen values, when `IsMultiple` is on. Edit this list, or bind one of your own. |
| `SelectOnFocus` | `bool` | Selects all query text on focus. |
| `SelectOnTab` | `bool` | Whether Tab chooses the highlighted result, as Enter does. |
| `TokenLimit` | `int` | How many tokens are shown before the rest collapse into a count. Zero shows them all. |
| `Variant` | [`FieldVariant`](/csharp/field-variant) | Outlined, filled or flushed, the same treatments as `TextField`. The default is `Outlined`. |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `RefreshAsync()` | `Task` | Asks the provider for suggestions for the current text. |
| `RefreshResults()` | `void` | Filters the local items again. Call it after changing something the filter reads. |
| `Remove(object)` | `bool` | Removes a chosen value. Returns false when it was not chosen or the field is read-only. |
| `Select(object)` | `bool` | Chooses an item. Returns false when it is unavailable or the field is read-only. |

::: details Declarations
```csharp
public Task RefreshAsync();
public void RefreshResults();
public bool Remove(object item);
public bool Select(object item);
```
:::

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `CustomTextRejected` | `EventArgs` | Raised when typed text could not become a value. |
| `SelectionCommitted` | [`AutocompleteSelectionEventArgs`](/csharp/autocomplete-selection-event-args) | Raised after a value is chosen or removed. |

## See also

- [Autocomplete component](/components/autocomplete)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
