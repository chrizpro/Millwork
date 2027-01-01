using System.Collections;
using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Millwork.Controls;

/// <summary>A field you type into that suggests matches, for one value or several, with independent query, highlight and value state.</summary>
public class Autocomplete : UserControl
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(Autocomplete);

    /// <summary>Identifies the validation message shown below the editor.</summary>
    public static readonly StyledProperty<string?> ErrorTextProperty = FieldProperties.ErrorTextProperty.AddOwner<Autocomplete>();
    /// <summary>Validation message forwarded to the query field.</summary>
    public string? ErrorText { get => GetValue(ErrorTextProperty); set => SetValue(ErrorTextProperty, value); }
    /// <summary>Identifies the QueryText property.</summary>
    public static readonly StyledProperty<string?> QueryTextProperty = AvaloniaProperty.Register<Autocomplete, string?>(nameof(QueryText), "", defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Identifies the SelectedItem property.</summary>
    public static readonly StyledProperty<object?> SelectedItemProperty = AvaloniaProperty.Register<Autocomplete, object?>(nameof(SelectedItem), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Identifies the ItemsSource property.</summary>
    public static readonly StyledProperty<IEnumerable?> ItemsSourceProperty = AvaloniaProperty.Register<Autocomplete, IEnumerable?>(nameof(ItemsSource));
    /// <summary>Identifies the IsReadOnly property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty = FieldProperties.IsReadOnlyProperty.AddOwner<Autocomplete>();
    /// <summary>Identifies the IsMultiple property.</summary>
    public static readonly StyledProperty<bool> IsMultipleProperty = AvaloniaProperty.Register<Autocomplete, bool>(nameof(IsMultiple));
    /// <summary>Identifies the AllowCustomText property.</summary>
    public static readonly StyledProperty<bool> AllowCustomTextProperty = AvaloniaProperty.Register<Autocomplete, bool>(nameof(AllowCustomText));
    /// <summary>Identifies the Placeholder property.</summary>
    public static readonly StyledProperty<string?> PlaceholderProperty = AvaloniaProperty.Register<Autocomplete, string?>(nameof(Placeholder));
    /// <summary>Identifies the TokenLimit property.</summary>
    public static readonly StyledProperty<int> TokenLimitProperty = AvaloniaProperty.Register<Autocomplete, int>(nameof(TokenLimit), coerce: (_, value) => Math.Max(0, value));
    /// <summary>Defines the maximum accepted number of selections; zero means unlimited.</summary>
    public static readonly StyledProperty<int> MaximumSelectionsProperty = AvaloniaProperty.Register<Autocomplete, int>(nameof(MaximumSelections), coerce: (_, value) => Math.Max(0, value));
    /// <summary>Defines a custom visual for options.</summary>
    public static readonly StyledProperty<IDataTemplate?> OptionTemplateProperty = AvaloniaProperty.Register<Autocomplete, IDataTemplate?>(nameof(OptionTemplate));
    /// <summary>Identifies the IsLoading property.</summary>
    public static readonly DirectProperty<Autocomplete, bool> IsLoadingProperty = AvaloniaProperty.RegisterDirect<Autocomplete, bool>(nameof(IsLoading), select => select.IsLoading);
    /// <summary>Identifies the LoadError property.</summary>
    public static readonly DirectProperty<Autocomplete, string?> LoadErrorProperty = AvaloniaProperty.RegisterDirect<Autocomplete, string?>(nameof(LoadError), select => select.LoadError);
    /// <summary>Identifies the HighlightedItem property.</summary>
    public static readonly DirectProperty<Autocomplete, object?> HighlightedItemProperty = AvaloniaProperty.RegisterDirect<Autocomplete, object?>(nameof(HighlightedItem), select => select.HighlightedItem);
    /// <summary>What is typed in the field.</summary>
    public string? QueryText { get => GetValue(QueryTextProperty); set => SetValue(QueryTextProperty, value); }
    /// <summary>The chosen value, when one is allowed.</summary>
    public object? SelectedItem { get => GetValue(SelectedItemProperty); set => SetValue(SelectedItemProperty, value); }
    /// <summary>The items to suggest from.</summary>
    public IEnumerable? ItemsSource { get => GetValue(ItemsSourceProperty); set => SetValue(ItemsSourceProperty, value); }
    /// <summary>Shows the choice without letting people change it.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }
    /// <summary>Lets several values be chosen, shown as tokens before the text.</summary>
    public bool IsMultiple { get => GetValue(IsMultipleProperty); set => SetValue(IsMultipleProperty, value); }
    /// <summary>Lets typed text become a value when nothing in the list matches it.</summary>
    public bool AllowCustomText { get => GetValue(AllowCustomTextProperty); set => SetValue(AllowCustomTextProperty, value); }
    /// <summary>The prompt shown while the field is empty.</summary>
    public string? Placeholder { get => GetValue(PlaceholderProperty); set => SetValue(PlaceholderProperty, value); }
    /// <summary>How many tokens are shown before the rest collapse into a count. Zero shows them all.</summary>
    public int TokenLimit { get => GetValue(TokenLimitProperty); set => SetValue(TokenLimitProperty, value); }
    /// <summary>Maximum accepted selections; zero means unlimited. TokenLimit only limits collapsed token presentation.</summary>
    public int MaximumSelections { get => GetValue(MaximumSelectionsProperty); set => SetValue(MaximumSelectionsProperty, value); }
    /// <summary>Custom option presentation, independently of labels used for filtering.</summary>
    public IDataTemplate? OptionTemplate { get => GetValue(OptionTemplateProperty); set => SetValue(OptionTemplateProperty, value); }
    /// <summary>Defines the <see cref="SelectedItems"/> property.</summary>
    public static readonly DirectProperty<Autocomplete, IList<object>> SelectedItemsProperty =
        AvaloniaProperty.RegisterDirect<Autocomplete, IList<object>>(nameof(SelectedItems), owner => owner.SelectedItems, (owner, value) => owner.SelectedItems = value);
    private readonly OwnedList<object> _selectedItems;
    internal event Action? SelectedItemsEdited;
    /// <summary>The chosen values, when <see cref="IsMultiple"/> is on. Edit this list, or bind one of your own.</summary>
    public IList<object> SelectedItems
    {
        get => _selectedItems.Items;
        set { var old = _selectedItems.Items; if (_selectedItems.Use(value)) RaisePropertyChanged(SelectedItemsProperty, old, _selectedItems.Items); }
    }
    /// <summary>Defines the <see cref="ItemKeySelector"/> property.</summary>
    public static readonly StyledProperty<Func<object, object>?> ItemKeySelectorProperty =
        AvaloniaProperty.Register<Autocomplete, Func<object, object>?>(nameof(ItemKeySelector));
    /// <summary>What identifies an item, such as its id. Two items with the same key count as the same choice, which matters when a search returns new objects each time.</summary>
    public Func<object, object>? ItemKeySelector { get => GetValue(ItemKeySelectorProperty); set => SetValue(ItemKeySelectorProperty, value); }
    /// <summary>Defines the <see cref="ItemLabelSelector"/> property.</summary>
    public static readonly StyledProperty<Func<object, string>?> ItemLabelSelectorProperty =
        AvaloniaProperty.Register<Autocomplete, Func<object, string>?>(nameof(ItemLabelSelector));
    /// <summary>The text an item shows and is searched by. Unset, the item's <c>ToString</c> is used.</summary>
    public Func<object, string>? ItemLabelSelector { get => GetValue(ItemLabelSelectorProperty); set => SetValue(ItemLabelSelectorProperty, value); }
    /// <summary>Defines the <see cref="ItemGroupSelector"/> property.</summary>
    public static readonly StyledProperty<Func<object, string?>?> ItemGroupSelectorProperty =
        AvaloniaProperty.Register<Autocomplete, Func<object, string?>?>(nameof(ItemGroupSelector));
    /// <summary>The group an item belongs to. Results are sorted by group and name it before the label.</summary>
    public Func<object, string?>? ItemGroupSelector { get => GetValue(ItemGroupSelectorProperty); set => SetValue(ItemGroupSelectorProperty, value); }
    /// <summary>Defines the <see cref="ItemFilter"/> property.</summary>
    public static readonly StyledProperty<Func<object, string, bool>?> ItemFilterProperty =
        AvaloniaProperty.Register<Autocomplete, Func<object, string, bool>?>(nameof(ItemFilter));
    /// <summary>Decides whether an item matches the typed text. Unset, an item matches when its label contains the text.</summary>
    public Func<object, string, bool>? ItemFilter { get => GetValue(ItemFilterProperty); set => SetValue(ItemFilterProperty, value); }
    /// <summary>Defines the <see cref="CanSelectItem"/> property.</summary>
    public static readonly StyledProperty<Func<object, bool>?> CanSelectItemProperty =
        AvaloniaProperty.Register<Autocomplete, Func<object, bool>?>(nameof(CanSelectItem));
    /// <summary>Decides whether an item can be chosen. An item it refuses stays in the list, dimmed.</summary>
    public Func<object, bool>? CanSelectItem { get => GetValue(CanSelectItemProperty); set => SetValue(CanSelectItemProperty, value); }
    /// <summary>Defines the <see cref="CustomItemFactory"/> property.</summary>
    public static readonly StyledProperty<Func<string, object>?> CustomItemFactoryProperty =
        AvaloniaProperty.Register<Autocomplete, Func<string, object>?>(nameof(CustomItemFactory));
    /// <summary>Turns typed text into an item when <see cref="AllowCustomText"/> is on. Unset, the text itself is the item.</summary>
    public Func<string, object>? CustomItemFactory { get => GetValue(CustomItemFactoryProperty); set => SetValue(CustomItemFactoryProperty, value); }
    /// <summary>Defines the <see cref="LoadItemsAsync"/> property.</summary>
    public static readonly StyledProperty<Func<string, CancellationToken, Task<IReadOnlyList<object>>>?> LoadItemsAsyncProperty =
        AvaloniaProperty.Register<Autocomplete, Func<string, CancellationToken, Task<IReadOnlyList<object>>>?>(nameof(LoadItemsAsync));
    /// <summary>Loads the results for the typed text, for a search that runs elsewhere. It replaces <see cref="ItemsSource"/>, and a newer search cancels an older one.</summary>
    public Func<string, CancellationToken, Task<IReadOnlyList<object>>>? LoadItemsAsync { get => GetValue(LoadItemsAsyncProperty); set => SetValue(LoadItemsAsyncProperty, value); }
    /// <summary>Defines the <see cref="DebounceDelay"/> property.</summary>
    public static readonly StyledProperty<TimeSpan> DebounceDelayProperty =
        AvaloniaProperty.Register<Autocomplete, TimeSpan>(nameof(DebounceDelay), TimeSpan.FromMilliseconds(200));
    /// <summary>How long typing must pause before <see cref="LoadItemsAsync"/> runs. 200 milliseconds by default.</summary>
    public TimeSpan DebounceDelay { get => GetValue(DebounceDelayProperty); set => SetValue(DebounceDelayProperty, value); }
    /// <summary>Defines the <see cref="SelectOnTab"/> property.</summary>
    public static readonly StyledProperty<bool> SelectOnTabProperty =
        AvaloniaProperty.Register<Autocomplete, bool>(nameof(SelectOnTab));
    /// <summary>Whether Tab chooses the highlighted result, as Enter does.</summary>
    public bool SelectOnTab { get => GetValue(SelectOnTabProperty); set => SetValue(SelectOnTabProperty, value); }
    /// <summary>Defines the <see cref="OpenOnFocus"/> property.</summary>
    public static readonly StyledProperty<bool> OpenOnFocusProperty =
        AvaloniaProperty.Register<Autocomplete, bool>(nameof(OpenOnFocus), true);
    /// <summary>Opens results when the editor gains focus.</summary>
    public bool OpenOnFocus { get => GetValue(OpenOnFocusProperty); set => SetValue(OpenOnFocusProperty, value); }
    /// <summary>Defines the <see cref="ClearOnEscape"/> property.</summary>
    public static readonly StyledProperty<bool> ClearOnEscapeProperty =
        AvaloniaProperty.Register<Autocomplete, bool>(nameof(ClearOnEscape));
    /// <summary>Clears query text when Escape is pressed.</summary>
    public bool ClearOnEscape { get => GetValue(ClearOnEscapeProperty); set => SetValue(ClearOnEscapeProperty, value); }
    /// <summary>Defines the <see cref="SelectOnFocus"/> property.</summary>
    public static readonly StyledProperty<bool> SelectOnFocusProperty =
        AvaloniaProperty.Register<Autocomplete, bool>(nameof(SelectOnFocus));
    /// <summary>Selects all query text on focus.</summary>
    public bool SelectOnFocus { get => GetValue(SelectOnFocusProperty); set => SetValue(SelectOnFocusProperty, value); }
    /// <summary>Defines the <see cref="KeepOpenOnSelection"/> property.</summary>
    public static readonly StyledProperty<bool> KeepOpenOnSelectionProperty =
        AvaloniaProperty.Register<Autocomplete, bool>(nameof(KeepOpenOnSelection));
    /// <summary>Keeps single selection results open after choosing an option.</summary>
    public bool KeepOpenOnSelection { get => GetValue(KeepOpenOnSelectionProperty); set => SetValue(KeepOpenOnSelectionProperty, value); }
    /// <summary>Defines the <see cref="AutoHighlight"/> property.</summary>
    public static readonly StyledProperty<bool> AutoHighlightProperty =
        AvaloniaProperty.Register<Autocomplete, bool>(nameof(AutoHighlight));
    /// <summary>Automatically highlights the first available result.</summary>
    public bool AutoHighlight { get => GetValue(AutoHighlightProperty); set => SetValue(AutoHighlightProperty, value); }
    /// <summary>Defines the <see cref="ClearQueryOnSelection"/> property.</summary>
    public static readonly StyledProperty<bool> ClearQueryOnSelectionProperty =
        AvaloniaProperty.Register<Autocomplete, bool>(nameof(ClearQueryOnSelection), true);
    /// <summary>Whether choosing an item replaces the typed text: with the item's label for a single choice, or with nothing when several can be chosen.</summary>
    public bool ClearQueryOnSelection { get => GetValue(ClearQueryOnSelectionProperty); set => SetValue(ClearQueryOnSelectionProperty, value); }
    /// <summary>Defines the <see cref="HideSelectedItems"/> property.</summary>
    public static readonly StyledProperty<bool> HideSelectedItemsProperty =
        AvaloniaProperty.Register<Autocomplete, bool>(nameof(HideSelectedItems), true);
    /// <summary>Whether chosen items leave the list of results when several can be chosen.</summary>
    public bool HideSelectedItems { get => GetValue(HideSelectedItemsProperty); set => SetValue(HideSelectedItemsProperty, value); }
    /// <summary>Defines the <see cref="EmptyText"/> property.</summary>
    public static readonly StyledProperty<string> EmptyTextProperty =
        AvaloniaProperty.Register<Autocomplete, string>(nameof(EmptyText), "No results");
    /// <summary>What the list says when nothing matches.</summary>
    public string EmptyText { get => GetValue(EmptyTextProperty); set => SetValue(EmptyTextProperty, value); }
    /// <summary>Defines the <see cref="LoadingText"/> property.</summary>
    public static readonly StyledProperty<string> LoadingTextProperty =
        AvaloniaProperty.Register<Autocomplete, string>(nameof(LoadingText), "Loading…");
    /// <summary>What the list says while <see cref="LoadItemsAsync"/> is running.</summary>
    public string LoadingText { get => GetValue(LoadingTextProperty); set => SetValue(LoadingTextProperty, value); }
    /// <summary>Whether a request for suggestions is running.</summary>
    public bool IsLoading => _isLoading;
    private void WriteIsLoading(bool value) => SetAndRaise(IsLoadingProperty, ref _isLoading, value);
    /// <summary>What went wrong with the last request, or null.</summary>
    public string? LoadError => _loadError;
    private void WriteLoadError(string? value) => SetAndRaise(LoadErrorProperty, ref _loadError, value);
    /// <summary>The suggestion the keyboard is on.</summary>
    public object? HighlightedItem => _highlightedItem;
    private void WriteHighlightedItem(object? value) => SetAndRaise(HighlightedItemProperty, ref _highlightedItem, value);
    /// <summary>Raised after a value is chosen or removed.</summary>
    public event EventHandler<AutocompleteSelectionEventArgs>? SelectionCommitted;
    /// <summary>Raised when typed text could not become a value.</summary>
    public event EventHandler? CustomTextRejected;
    private bool _isLoading, _syncing, _detached;
    private string? _loadError;
    private object? _highlightedItem;
    private CancellationTokenSource? _queryCancellation;
    private long _queryVersion;
    private IReadOnlyList<object>? _loadedItems;
    private bool _expandedTokens;
    private IDataTemplate? _defaultOptionTemplate;
    private readonly TextField _input = new();
    private readonly Avalonia.Controls.ListBox _results = new() { MaxHeight = 280, MinWidth = 220 };
    private readonly Avalonia.Collections.AvaloniaList<object> _shown = new() { ResetBehavior = Avalonia.Collections.ResetBehavior.Reset };
    private readonly WrapPanel _tokens = new() { Orientation = Avalonia.Layout.Orientation.Horizontal };
    private readonly TextBlock _status = new() { Margin = new Thickness(12, 8), TextWrapping = Avalonia.Media.TextWrapping.Wrap };
    private readonly Button _retry = new() { Content = "Retry", IsVisible = false };
    private readonly Popup _popup;

    /// <summary>Defines the <see cref="Variant"/> property.</summary>
    public static readonly StyledProperty<FieldVariant> VariantProperty =
        AvaloniaProperty.Register<Autocomplete, FieldVariant>(nameof(Variant));

    private static readonly IDisposable VariantHook =
        VariantProperty.Changed.AddClassHandler<Autocomplete>((field, change) => field._input.Variant = change.GetNewValue<FieldVariant>());

    /// <summary>Outlined, filled or flushed, the same treatments as <see cref="TextField"/>.</summary>
    public FieldVariant Variant { get => GetValue(VariantProperty); set => SetValue(VariantProperty, value); }

    /// <summary>Creates an autocomplete.</summary>
    public Autocomplete()
    {
        var options = new StackPanel();
        options.Children.Add(_results); options.Children.Add(_status); options.Children.Add(_retry);
        _popup = new Popup { PlacementTarget = _input, Placement = PlacementMode.BottomEdgeAlignedLeft, IsLightDismissEnabled = true,
            // The list opens by itself when the field gets the focus, so it must not eat the next press, here or anywhere else.
            OverlayInputPassThroughElement = this, OverlayDismissEventPassThrough = true,
            Child = new Border { Padding = new Thickness(4), Background = Avalonia.Media.Brushes.White, BorderBrush = Avalonia.Media.Brushes.Gray, BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(6), Child = options } };
        if (_popup.Child is Border surface)
        {
            surface.Bind(Border.BackgroundProperty, surface.GetResourceObservable("MillworkBrushSurfaceRaised"));
            surface.Bind(Border.BorderBrushProperty, surface.GetResourceObservable("MillworkBrushOutline"));
        }
        var body = new StackPanel { Spacing = 4 };
        body.Children.Add(_tokens); body.Children.Add(_input); body.Children.Add(_popup); Content = body;
        // The list is as wide as the field, and starts where the field starts.
        _popup.Bind(MinWidthProperty, _input.GetObservable(BoundsProperty, bounds => bounds.Width));
        _results.ItemsSource = _shown;
        _results.ItemTemplate = _defaultOptionTemplate = new FuncDataTemplate<object>((item, _) => item is null ? null : new TextBlock { Text = ItemGroupSelector?.Invoke(item) is { Length: > 0 } group ? $"{group} · {Label(item)}" : Label(item), Margin = new Thickness(8, 6) });
        _input.PropertyChanged += (_, change) => { if (!_syncing && change.Property == Avalonia.Controls.TextBox.TextProperty) SetCurrentValue(QueryTextProperty, _input.Text); };
        _input.GotFocus += (_, _) => { if (!IsReadOnly && OpenOnFocus) { if (LoadItemsAsync is null) RefreshResults(); else _ = RefreshAsync(); _popup.IsOpen = true; } };
        // A press places the caret after focus arrives, so with the mouse the selection waits for the release.
        var pressed = false;
        _input.AddHandler(PointerPressedEvent, (_, _) => pressed = !_input.IsKeyboardFocusWithin, Avalonia.Interactivity.RoutingStrategies.Tunnel);
        _input.AddHandler(PointerReleasedEvent, (_, _) => { if (pressed && SelectOnFocus && string.IsNullOrEmpty(_input.SelectedText)) _input.SelectAll(); pressed = false; }, Avalonia.Interactivity.RoutingStrategies.Bubble, handledEventsToo: true);
        _input.GotFocus += (_, _) => { if (SelectOnFocus && !pressed) _input.SelectAll(); };
        _input.AddHandler(KeyDownEvent, OnInputKeyDown, Avalonia.Interactivity.RoutingStrategies.Tunnel);
        _results.SelectionChanged += (_, _) => WriteHighlightedItem(_results.SelectedItem);
        _results.ContainerPrepared += (_, args) => { if (args.Index >= 0 && args.Index < _results.ItemCount && _results.Items[args.Index] is { } item) args.Container.IsEnabled = CanSelectItem?.Invoke(item) != false; };
        // A row is selected on the press of a mouse but on the release of a finger, which the row then marks as handled.
        _results.AddHandler(PointerReleasedEvent, (_, e) => { if ((e.Source as Visual)?.GetSelfAndVisualAncestors().OfType<Avalonia.Controls.ListBoxItem>().Any() == true && _results.SelectedItem is { } item) Select(item); }, Avalonia.Interactivity.RoutingStrategies.Bubble, handledEventsToo: true);
        _results.KeyDown += (_, e) => { if (e.Key == Key.Enter && HighlightedItem is { } item) { Select(item); e.Handled = true; } else if (e.Key == Key.Escape) { _popup.IsOpen = false; _input.Focus(); e.Handled = true; } };
        _retry.Click += async (_, _) => await RefreshAsync();
        _selectedItems = new OwnedList<object>(() => { RebuildTokens(); RefreshResults(); SelectedItemsEdited?.Invoke(); }).Start();
        DetachedFromVisualTree += (_, _) => { _detached = true; _queryCancellation?.Cancel(); ++_queryVersion; _popup.IsOpen = false; };
        AttachedToVisualTree += (_, _) => { _detached = false; RefreshResults(); };
        Avalonia.Automation.AutomationProperties.SetName(_results, "Search results");
        Avalonia.Automation.AutomationProperties.SetLiveSetting(_status, Avalonia.Automation.AutomationLiveSetting.Polite);
        GotFocus += (_, _) => RebuildTokens();
        LostFocus += (_, _) => Dispatcher.UIThread.Post(() => { if (!IsKeyboardFocusWithin) { _expandedTokens = false; RebuildTokens(); } });
    }
    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ErrorTextProperty) { _input.ErrorText = ErrorText; PseudoClasses.Set(":error", !string.IsNullOrWhiteSpace(ErrorText)); }
        if (change.Property == QueryTextProperty)
        {
            _syncing = true; try { _input.Text = QueryText; } finally { _syncing = false; }
            if (LoadItemsAsync is null) RefreshResults(); else _ = RefreshAsync();
        }
        if (change.Property == ItemsSourceProperty || change.Property == IsMultipleProperty || change.Property == SelectedItemProperty) { RefreshResults(); RebuildTokens(); }

        // A value assigned from code or a binding should be visible in the field, as one picked from the list is.
        if (change.Property == SelectedItemProperty && !IsMultiple && ClearQueryOnSelection && !_syncing)
        {
            var shown = SelectedItem is { } chosen ? Label(chosen) : "";
            if (QueryText != shown) SetCurrentValue(QueryTextProperty, shown);
        }
        if (change.Property == OptionTemplateProperty) _results.ItemTemplate = OptionTemplate ?? _defaultOptionTemplate;
        if (change.Property == TokenLimitProperty) RebuildTokens();
        if (change.Property == ItemLabelSelectorProperty || change.Property == ItemKeySelectorProperty) RebuildTokens();
        if (change.Property == ItemLabelSelectorProperty || change.Property == ItemKeySelectorProperty || change.Property == ItemGroupSelectorProperty || change.Property == ItemFilterProperty ||
            change.Property == CanSelectItemProperty || change.Property == AutoHighlightProperty || change.Property == HideSelectedItemsProperty) RefreshResults();
        if (change.Property == LoadItemsAsyncProperty) { _loadedItems = null; if (LoadItemsAsync is null) RefreshResults(); else if (_popup.IsOpen) _ = RefreshAsync(); }
        if (change.Property == EmptyTextProperty || change.Property == LoadingTextProperty) UpdateStatus();
        if (change.Property == MillworkPreferences.StringsProperty) UpdateStatus();
        if (change.Property == PlaceholderProperty) _input.Watermark = Placeholder;
        if (change.Property == IsReadOnlyProperty) { _input.IsReadOnly = IsReadOnly; if (IsReadOnly) _popup.IsOpen = false; RebuildTokens(); }
    }
    private string Label(object item) => ItemLabelSelector?.Invoke(item) ?? item.ToString() ?? "";
    private bool Same(object? left, object? right) => left is null || right is null ? Equals(left, right) : Equals(ItemKeySelector?.Invoke(left) ?? left, ItemKeySelector?.Invoke(right) ?? right);
    private bool Chosen(object item) => IsMultiple ? SelectedItems.Any(selected => Same(selected, item)) : Same(SelectedItem, item);
    /// <summary>Filters the local items again. Call it after changing something the filter reads.</summary>
    public void RefreshResults()
    {
        var query = QueryText ?? "";
        var values = (_loadedItems ?? ItemsSource?.Cast<object>().ToArray() ?? [])
            .Where(item => !(HideSelectedItems && IsMultiple && Chosen(item)) && (ItemFilter?.Invoke(item, query) ?? Label(item).Contains(query, StringComparison.CurrentCultureIgnoreCase)));
        if (ItemGroupSelector is not null) values = values.OrderBy(ItemGroupSelector);
        // One list whose contents are replaced as a whole. Handing the list box a new source while a click on
        // one of its rows is still being handled leaves its row bookkeeping out of step, and it throws.
        var shown = values.ToArray();
        _shown.Clear(); _shown.AddRange(shown);
        WriteHighlightedItem(null);
        if (AutoHighlight)
            for (var i = 0; i < _results.ItemCount; i++)
                if (CanSelectItem?.Invoke(_results.Items[i]!) != false) { _results.SelectedIndex = i; break; }
        UpdateStatus();
    }
    /// <summary>Asks the provider for suggestions for the current text.</summary>
    public async Task RefreshAsync()
    {
        if (LoadItemsAsync is not { } loader || _detached) { RefreshResults(); return; }
        _queryCancellation?.Cancel(); _queryCancellation?.Dispose();
        var cancellation = _queryCancellation = new CancellationTokenSource(); var token = cancellation.Token;
        var version = ++_queryVersion; var query = QueryText ?? "";
        WriteIsLoading(true); WriteLoadError(null); UpdateStatus();
        try
        {
            if (DebounceDelay > TimeSpan.Zero) await Task.Delay(DebounceDelay, token);
            var items = await loader(query, token);
            if (version != _queryVersion || token.IsCancellationRequested || _detached) return;
            _loadedItems = items; RefreshResults();
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception error) { if (version == _queryVersion) WriteLoadError(error.Message); }
        finally { if (version == _queryVersion) { WriteIsLoading(false); UpdateStatus(); } }
    }
    private void UpdateStatus()
    {
        var strings = MillworkPreferences.GetStrings(this);
        _status.Text = IsLoading ? LoadingText == "Loading…" ? strings.Loading : LoadingText : LoadError ?? (_results.ItemCount == 0 ? EmptyText == "No results" ? strings.NoResults : EmptyText : $"{_results.ItemCount} results");
        _retry.Content = strings.Retry; _results.IsEnabled = !IsLoading && !IsReadOnly && LoadError is null;
        _status.IsVisible = _status.Text is not null; _retry.IsVisible = LoadError is not null;
    }
    /// <summary>Chooses an item. Returns false when it is unavailable or the field is read-only.</summary>
    public bool Select(object item)
    {
        if (IsReadOnly || !IsEffectivelyEnabled || CanSelectItem?.Invoke(item) == false || Chosen(item)) return false;
        if (IsMultiple && MaximumSelections > 0 && SelectedItems.Count >= MaximumSelections) return false;
        var previous = SelectedItem;
        if (IsMultiple) { SelectedItems.Add(item); _selectedItems.Edited(); } else SetCurrentValue(SelectedItemProperty, item);
        SelectionCommitted?.Invoke(this, new(previous, item));
        if (ClearQueryOnSelection) SetCurrentValue(QueryTextProperty, IsMultiple ? "" : Label(item));
        _input.Focus(); _popup.IsOpen = IsMultiple || KeepOpenOnSelection; return true;
    }
    /// <summary>Removes a chosen value. Returns false when it was not chosen or the field is read-only.</summary>
    public bool Remove(object item)
    {
        if (IsReadOnly || !IsEffectivelyEnabled) return false;
        var actual = SelectedItems.FirstOrDefault(selected => Same(selected, item));
        if (actual is null) return false;
        SelectedItems.Remove(actual); _selectedItems.Edited(); SelectionCommitted?.Invoke(this, new(actual, null)); return true;
    }
    private void RebuildTokens()
    {
        _tokens.Children.Clear(); _tokens.IsVisible = IsMultiple;
        var visible = IsKeyboardFocusWithin || _expandedTokens || TokenLimit == 0 ? SelectedItems.Count : Math.Min(TokenLimit, SelectedItems.Count);
        foreach (var item in SelectedItems.Take(visible))
        {
            var button = new Button { Content = Label(item) + " ×", Margin = new Thickness(0, 0, 4, 4), IsEnabled = !IsReadOnly };
            Avalonia.Automation.AutomationProperties.SetName(button, "Remove " + Label(item));
            button.Click += (_, _) => Remove(item); _tokens.Children.Add(button);
        }
        if (visible < SelectedItems.Count)
        {
            var surplus = new Button { Content = $"+{SelectedItems.Count - visible}" };
            surplus.Click += (_, _) => { _expandedTokens = true; RebuildTokens(); }; _tokens.Children.Add(surplus);
        }
    }
    private void OnInputKeyDown(object? sender, KeyEventArgs e)
    {
        if (IsReadOnly) return;
        if (e.Key is Key.Down or Key.Up)
        {
            _popup.IsOpen = true;
            var step = e.Key == Key.Down ? 1 : -1;
            for (var index = _results.SelectedIndex + step; index >= 0 && index < _results.ItemCount; index += step)
                if (_results.Items[index] is { } option && CanSelectItem?.Invoke(option) != false) { _results.SelectedIndex = index; _results.ScrollIntoView(option); break; }
            e.Handled = true;
        }
        else if (e.Key == Key.Escape) { _popup.IsOpen = false; if (ClearOnEscape) SetCurrentValue(QueryTextProperty, ""); e.Handled = true; }
        else if (e.Key == Key.Enter || e.Key == Key.Tab && SelectOnTab)
        {
            if (HighlightedItem is { } item) Select(item);
            else if (AllowCustomText && !string.IsNullOrWhiteSpace(QueryText))
            {
                if (!Select(CustomItemFactory?.Invoke(QueryText) ?? QueryText)) CustomTextRejected?.Invoke(this, EventArgs.Empty);
            }
            if (e.Key == Key.Enter) e.Handled = true;
        }
        else if (e.Key == Key.Back && string.IsNullOrEmpty(QueryText) && IsMultiple && SelectedItems.Count > 0)
        { Remove(SelectedItems[^1]); e.Handled = true; }
    }
}

/// <summary>Value changes caused by selecting or removing a search option.</summary>
public sealed class AutocompleteSelectionEventArgs(object? previousValue, object? value) : EventArgs
{
    /// <summary>What was chosen before the change.</summary>
    public object? PreviousValue { get; } = previousValue;
    /// <summary>What is chosen now.</summary>
    public object? Value { get; } = value;
}

/// <summary>Editable tokens with free text enabled by default.</summary>
public class TagsInput : Autocomplete
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(TagsInput);

    /// <summary>Creates a <see cref="TagsInput"/>.</summary>
    public TagsInput() { IsMultiple = true; AllowCustomText = true; }
}
