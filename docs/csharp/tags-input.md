# TagsInput Class

Editable tokens with free text enabled by default.

**Namespace:** `Millwork.Controls`  
**Assembly:** `Millwork.dll`

```csharp
public class TagsInput : Autocomplete
```

**Inheritance:** [Object](https://learn.microsoft.com/dotnet/api/system.object) → [AvaloniaObject](https://api-docs.avaloniaui.net/docs/T_Avalonia_AvaloniaObject) → [Animatable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Animation_Animatable) → [StyledElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_StyledElement) → [Visual](https://api-docs.avaloniaui.net/docs/T_Avalonia_Visual) → [Layoutable](https://api-docs.avaloniaui.net/docs/T_Avalonia_Layout_Layoutable) → [Interactive](https://api-docs.avaloniaui.net/docs/T_Avalonia_Interactivity_Interactive) → [InputElement](https://api-docs.avaloniaui.net/docs/T_Avalonia_Input_InputElement) → [Control](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Control) → [TemplatedControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_Primitives_TemplatedControl) → [ContentControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_ContentControl) → [UserControl](https://api-docs.avaloniaui.net/docs/T_Avalonia_Controls_UserControl) → [Autocomplete](/csharp/autocomplete) → [TagsInput](/csharp/tags-input)

<!-- inherits Avalonia.Controls.UserControl -->

## Constructors

| Name | Description |
| --- | --- |
| `TagsInput()` | Creates a `TagsInput`. |

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AllowCustomTextProperty` | `StyledProperty<bool>` | Identifies the `AllowCustomText` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `AutoHighlightProperty` | `StyledProperty<bool>` | Identifies the `AutoHighlight` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `CanSelectItemProperty` | `StyledProperty<Func<object, bool>?>` | Identifies the `CanSelectItem` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `ClearOnEscapeProperty` | `StyledProperty<bool>` | Identifies the `ClearOnEscape` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `ClearQueryOnSelectionProperty` | `StyledProperty<bool>` | Identifies the `ClearQueryOnSelection` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `CustomItemFactoryProperty` | `StyledProperty<Func<string, object>?>` | Identifies the `CustomItemFactory` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `DebounceDelayProperty` | `StyledProperty<TimeSpan>` | Identifies the `DebounceDelay` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `EmptyTextProperty` | `StyledProperty<string>` | Identifies the `EmptyText` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `ErrorTextProperty` | `StyledProperty<string?>` | Identifies the `ErrorText` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `HideSelectedItemsProperty` | `StyledProperty<bool>` | Identifies the `HideSelectedItems` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `HighlightedItemProperty` | `DirectProperty<Autocomplete, object?>` | Identifies the `HighlightedItem` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `IsLoadingProperty` | `DirectProperty<Autocomplete, bool>` | Identifies the `IsLoading` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `IsMultipleProperty` | `StyledProperty<bool>` | Identifies the `IsMultiple` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `IsReadOnlyProperty` | `StyledProperty<bool>` | Identifies the `IsReadOnly` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `ItemFilterProperty` | `StyledProperty<Func<object, string, bool>?>` | Identifies the `ItemFilter` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `ItemGroupSelectorProperty` | `StyledProperty<Func<object, string?>?>` | Identifies the `ItemGroupSelector` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `ItemKeySelectorProperty` | `StyledProperty<Func<object, object>?>` | Identifies the `ItemKeySelector` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `ItemLabelSelectorProperty` | `StyledProperty<Func<object, string>?>` | Identifies the `ItemLabelSelector` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `ItemsSourceProperty` | `StyledProperty<IEnumerable?>` | Identifies the `ItemsSource` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `KeepOpenOnSelectionProperty` | `StyledProperty<bool>` | Identifies the `KeepOpenOnSelection` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `LoadErrorProperty` | `DirectProperty<Autocomplete, string?>` | Identifies the `LoadError` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `LoadingTextProperty` | `StyledProperty<string>` | Identifies the `LoadingText` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `LoadItemsAsyncProperty` | `StyledProperty<Func<string, CancellationToken, Task<IReadOnlyList<object>>>?>` | Identifies the `LoadItemsAsync` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `MaximumSelectionsProperty` | `StyledProperty<int>` | Identifies the `MaximumSelections` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `OpenOnFocusProperty` | `StyledProperty<bool>` | Identifies the `OpenOnFocus` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `OptionTemplateProperty` | `StyledProperty<IDataTemplate?>` | Identifies the `OptionTemplate` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `PlaceholderProperty` | `StyledProperty<string?>` | Identifies the `Placeholder` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `QueryTextProperty` | `StyledProperty<string?>` | Identifies the `QueryText` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `SelectedItemProperty` | `StyledProperty<object?>` | Identifies the `SelectedItem` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `SelectedItemsProperty` | `DirectProperty<Autocomplete, IList<object>>` | Identifies the `SelectedItems` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `SelectOnFocusProperty` | `StyledProperty<bool>` | Identifies the `SelectOnFocus` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `SelectOnTabProperty` | `StyledProperty<bool>` | Identifies the `SelectOnTab` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `TokenLimitProperty` | `StyledProperty<int>` | Identifies the `TokenLimit` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `VariantProperty` | `StyledProperty<FieldVariant>` | Identifies the `Variant` property. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AllowCustomText` | `bool` | Lets typed text become a value when nothing in the list matches it. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `AutoHighlight` | `bool` | Automatically highlights the first available result. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `CanSelectItem` | `Func<object, bool>?` | Decides whether an item can be chosen. An item it refuses stays in the list, dimmed. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `ClearOnEscape` | `bool` | Clears query text when Escape is pressed. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `ClearQueryOnSelection` | `bool` | Whether choosing an item replaces the typed text: with the item's label for a single choice, or with nothing when several can be chosen. The default is `true`. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `CustomItemFactory` | `Func<string, object>?` | Turns typed text into an item when `AllowCustomText` is on. Unset, the text itself is the item. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `DebounceDelay` | `TimeSpan` | How long typing must pause before `LoadItemsAsync` runs. 200 milliseconds by default. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `EmptyText` | `string` | What the list says when nothing matches. The default is `"No results"`. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `ErrorText` | `string?` | Validation message forwarded to the query field. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `HideSelectedItems` | `bool` | Whether chosen items leave the list of results when several can be chosen. The default is `true`. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `HighlightedItem` | `object?` | The suggestion the keyboard is on. Read-only. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `IsLoading` | `bool` | Whether a request for suggestions is running. Read-only. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `IsMultiple` | `bool` | Lets several values be chosen, shown as tokens before the text. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `IsReadOnly` | `bool` | Shows the choice without letting people change it. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `ItemFilter` | `Func<object, string, bool>?` | Decides whether an item matches the typed text. Unset, an item matches when its label contains the text. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `ItemGroupSelector` | `Func<object, string?>?` | The group an item belongs to. Results are sorted by group and name it before the label. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `ItemKeySelector` | `Func<object, object>?` | What identifies an item, such as its id. Two items with the same key count as the same choice, which matters when a search returns new objects each time. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `ItemLabelSelector` | `Func<object, string>?` | The text an item shows and is searched by. Unset, the item's `ToString` is used. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `ItemsSource` | `IEnumerable?` | The items to suggest from. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `KeepOpenOnSelection` | `bool` | Keeps single selection results open after choosing an option. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `LoadError` | `string?` | What went wrong with the last request, or null. Read-only. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `LoadingText` | `string` | What the list says while `LoadItemsAsync` is running. The default is `"Loading…"`. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `LoadItemsAsync` | `Func<string, CancellationToken, Task<IReadOnlyList<object>>>?` | Loads the results for the typed text, for a search that runs elsewhere. It replaces `ItemsSource`, and a newer search cancels an older one. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `MaximumSelections` | `int` | Maximum accepted selections; zero means unlimited. TokenLimit only limits collapsed token presentation. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `OpenOnFocus` | `bool` | Opens results when the editor gains focus. The default is `true`. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `OptionTemplate` | `IDataTemplate?` | Custom option presentation, independently of labels used for filtering. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `Placeholder` | `string?` | The prompt shown while the field is empty. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `QueryText` | `string?` | What is typed in the field. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `SelectedItem` | `object?` | The chosen value, when one is allowed. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `SelectedItems` | `IList<object>` | The chosen values, when `IsMultiple` is on. Edit this list, or bind one of your own. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `SelectOnFocus` | `bool` | Selects all query text on focus. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `SelectOnTab` | `bool` | Whether Tab chooses the highlighted result, as Enter does. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `TokenLimit` | `int` | How many tokens are shown before the rest collapse into a count. Zero shows them all. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `Variant` | [`FieldVariant`](/csharp/field-variant) | Outlined, filled or flushed, the same treatments as `TextField`. The default is `Outlined`. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |

## Methods

| Name | Returns | Description |
| --- | --- | --- |
| `RefreshAsync()` | `Task` | Asks the provider for suggestions for the current text. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `RefreshResults()` | `void` | Filters the local items again. Call it after changing something the filter reads. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `Remove(object)` | `bool` | Removes a chosen value. Returns false when it was not chosen or the field is read-only. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `Select(object)` | `bool` | Chooses an item. Returns false when it is unavailable or the field is read-only. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |

## Events

| Name | Event data | Description |
| --- | --- | --- |
| `CustomTextRejected` | `EventArgs` | Raised when typed text could not become a value. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |
| `SelectionCommitted` | [`AutocompleteSelectionEventArgs`](/csharp/autocomplete-selection-event-args) | Raised after a value is chosen or removed. <span class="millwork-from">(Inherited from [Autocomplete](/csharp/autocomplete))</span> |

## See also

- [Autocomplete component](/components/autocomplete)
- [Millwork.Controls namespace](/csharp/namespaces/controls)
