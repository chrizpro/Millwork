using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace Millwork.Controls;

public partial class TreeNode
{
    /// <summary>Identifies the ShowCheckBox property.</summary>
    public static readonly StyledProperty<bool> ShowCheckBoxProperty = AvaloniaProperty.Register<TreeNode, bool>(nameof(ShowCheckBox), inherits: true);
    /// <summary>Identifies the IsChecked property.</summary>
    public static readonly StyledProperty<bool?> IsCheckedProperty = AvaloniaProperty.Register<TreeNode, bool?>(nameof(IsChecked), false, defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Identifies the PropagateChecks property.</summary>
    public static readonly StyledProperty<bool> PropagateChecksProperty = AvaloniaProperty.Register<TreeNode, bool>(nameof(PropagateChecks), true, inherits: true);
    /// <summary>Identifies the CanRename property.</summary>
    public static readonly StyledProperty<bool> CanRenameProperty = AvaloniaProperty.Register<TreeNode, bool>(nameof(CanRename));
    /// <summary>Identifies the IsLoading property.</summary>
    public static readonly DirectProperty<TreeNode, bool> IsLoadingProperty = AvaloniaProperty.RegisterDirect<TreeNode, bool>(nameof(IsLoading), node => node.IsLoading);
    /// <summary>Identifies the LoadError property.</summary>
    public static readonly DirectProperty<TreeNode, string?> LoadErrorProperty = AvaloniaProperty.RegisterDirect<TreeNode, string?>(nameof(LoadError), node => node.LoadError);
    /// <summary>Shows a checkbox before the label.</summary>
    public bool ShowCheckBox { get => GetValue(ShowCheckBoxProperty); set => SetValue(ShowCheckBoxProperty, value); }
    /// <summary>Whether the checkbox is checked. Null means that only some of the nodes below it are.</summary>
    public bool? IsChecked { get => GetValue(IsCheckedProperty); set => SetValue(IsCheckedProperty, value); }
    /// <summary>Makes checking a node check the nodes below it, and keeps the nodes above it in step.</summary>
    public bool PropagateChecks { get => GetValue(PropagateChecksProperty); set => SetValue(PropagateChecksProperty, value); }
    /// <summary>Lets the label be edited, with F2 or <see cref="BeginRename"/>.</summary>
    public bool CanRename { get => GetValue(CanRenameProperty); set => SetValue(CanRenameProperty, value); }
    /// <summary>Defines the <see cref="Key"/> property.</summary>
    public static readonly StyledProperty<object?> KeyProperty =
        AvaloniaProperty.Register<TreeNode, object?>(nameof(Key));
    /// <summary>What identifies the node to your code, such as a record's id.</summary>
    public object? Key { get => GetValue(KeyProperty); set => SetValue(KeyProperty, value); }
    /// <summary>Defines the <see cref="LoadChildrenAsync"/> property.</summary>
    public static readonly StyledProperty<Func<TreeNode, CancellationToken, Task<IReadOnlyList<object>>>?> LoadChildrenAsyncProperty =
        AvaloniaProperty.Register<TreeNode, Func<TreeNode, CancellationToken, Task<IReadOnlyList<object>>>?>(nameof(LoadChildrenAsync));
    /// <summary>Loads children on expansion; a placeholder preserves the native expand affordance.</summary>
    public Func<TreeNode, CancellationToken, Task<IReadOnlyList<object>>>? LoadChildrenAsync { get => GetValue(LoadChildrenAsyncProperty); set => SetValue(LoadChildrenAsyncProperty, value); }
    private void LoaderChanged()
    {
        _childrenLoaded = false;
        if (LoadChildrenAsync is not null && Items.Count == 0 && ItemsSource is null) Items.Add(_placeholder = new TreeNode { Header = MillworkPreferences.GetStrings(this).Loading, IsEnabled = false });
    }
    // Stands in for the children until they are there, so that the node can be opened.
    private TreeNode? _placeholder;
    private Avalonia.Controls.Button? _retryButton;
    private void OnRetry(object? sender, Avalonia.Interactivity.RoutedEventArgs e) { e.Handled = true; _ = LoadChildren(true); }
    /// <summary>Defines the <see cref="RenameValidator"/> property.</summary>
    public static readonly StyledProperty<Func<string, string?>?> RenameValidatorProperty =
        AvaloniaProperty.Register<TreeNode, Func<string, string?>?>(nameof(RenameValidator));
    /// <summary>Checks a new label. Return an error message to refuse it, or null to accept it.</summary>
    public Func<string, string?>? RenameValidator { get => GetValue(RenameValidatorProperty); set => SetValue(RenameValidatorProperty, value); }
    /// <summary>Defines the <see cref="SaveLabelAsync"/> property.</summary>
    public static readonly StyledProperty<Func<string, CancellationToken, Task<string?>>?> SaveLabelAsyncProperty =
        AvaloniaProperty.Register<TreeNode, Func<string, CancellationToken, Task<string?>>?>(nameof(SaveLabelAsync));
    /// <summary>Saves a new label. Return an error message to keep the editor open, or null when it was saved.</summary>
    public Func<string, CancellationToken, Task<string?>>? SaveLabelAsync { get => GetValue(SaveLabelAsyncProperty); set => SetValue(SaveLabelAsyncProperty, value); }
    /// <summary>Defines the <see cref="CanReceiveNode"/> property.</summary>
    public static readonly StyledProperty<Func<TreeNode, int, bool>?> CanReceiveNodeProperty =
        AvaloniaProperty.Register<TreeNode, Func<TreeNode, int, bool>?>(nameof(CanReceiveNode));
    /// <summary>Decides whether a dragged or moved node can be placed in this one, at the given position.</summary>
    public Func<TreeNode, int, bool>? CanReceiveNode { get => GetValue(CanReceiveNodeProperty); set => SetValue(CanReceiveNodeProperty, value); }
    /// <summary>Whether the children are being loaded.</summary>
    public bool IsLoading => _isLoading;
    private void WriteIsLoading(bool value) => SetAndRaise(IsLoadingProperty, ref _isLoading, value);
    /// <summary>Why loading the children failed, or null.</summary>
    public string? LoadError => _loadError;
    private void WriteLoadError(string? value)
    {
        SetAndRaise(LoadErrorProperty, ref _loadError, value);
        PseudoClasses.Set(":load-failed", value is not null); if (_placeholder is not null) _placeholder.IsVisible = value is null;
    }
    /// <summary>Defines the <see cref="IsRenaming"/> property.</summary>
    public static readonly DirectProperty<TreeNode, bool> IsRenamingProperty =
        AvaloniaProperty.RegisterDirect<TreeNode, bool>(nameof(IsRenaming), owner => owner.IsRenaming);
    private bool _isRenaming;
    /// <summary>Whether the label is being edited.</summary>
    public bool IsRenaming => _isRenaming;
    private void WriteIsRenaming(bool value) => SetAndRaise(IsRenamingProperty, ref _isRenaming, value);
    /// <summary>Raised when the checkbox changes.</summary>
    public event EventHandler? CheckChanged;
    /// <summary>Raised after the node is renamed.</summary>
    public event EventHandler? LabelChanged;
    /// <summary>Raised after the children have been loaded.</summary>
    public event EventHandler? ChildrenLoaded;
    private bool _isLoading, _childrenLoaded, _syncingChecks;
    private string? _loadError;
    private CancellationTokenSource? _childrenCancellation, _renameCancellation;
    private TextField? _renameEntry;
    private bool _parentCheck;
    private IEnumerable<TreeNode> ChildNodes => Items.OfType<TreeNode>().Concat(GetRealizedContainers().OfType<TreeNode>()).Distinct();
    /// <summary>Loads the children, again if asked to. It happens by itself when the node is first expanded.</summary>
    public async Task LoadChildren(bool reload = false)
    {
        if (IsLoading || _childrenLoaded && !reload || LoadChildrenAsync is not { } loader) return;
        _childrenCancellation?.Cancel(); _childrenCancellation?.Dispose();
        var token = (_childrenCancellation = new CancellationTokenSource()).Token;
        WriteIsLoading(true); WriteLoadError(null);
        try
        {
            var items = await loader(this, token);
            if (token.IsCancellationRequested) return;
            if (ItemsSource is null) Items.Clear(); _placeholder = null;
            SetCurrentValue(ItemsSourceProperty, items); _childrenLoaded = true;
            if (PropagateChecks && IsChecked is { } value) foreach (var child in ChildNodes) child.SetCurrentValue(IsCheckedProperty, value);
            ChildrenLoaded?.Invoke(this, EventArgs.Empty);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception error) { WriteLoadError(error.Message); }
        finally { WriteIsLoading(false); }
    }
    private void UpdateTreeDepth(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == LoadChildrenAsyncProperty) LoaderChanged();
        if (change.Property == MillworkPreferences.StringsProperty && _placeholder is not null) _placeholder.Header = MillworkPreferences.GetStrings(this).Loading;
        if ((change.Property == IsExpandedProperty || change.Property == LoadChildrenAsyncProperty) && IsExpanded) _ = LoadChildren();
        if (change.Property == ShowCheckBoxProperty) PseudoClasses.Set(":checkable", ShowCheckBox);
        if (change.Property != IsCheckedProperty || _syncingChecks) return;
        _syncingChecks = true;
        try
        {
            if (PropagateChecks && !_parentCheck && IsChecked is { } value)
                foreach (var child in ChildNodes) child.SetCurrentValue(IsCheckedProperty, value);
            var parent = this.FindAncestorOfType<TreeNode>();
            if (PropagateChecks && parent is not null && !parent._syncingChecks) parent.UpdateCheckFromChildren();
        }
        finally { _syncingChecks = false; }
        CheckChanged?.Invoke(this, EventArgs.Empty);
    }
    private void UpdateCheckFromChildren()
    {
        var children = ChildNodes.ToArray(); if (children.Length == 0) return;
        _parentCheck = true;
        try { SetCurrentValue(IsCheckedProperty, children.All(child => child.IsChecked == true) ? true : children.All(child => child.IsChecked == false) ? false : null); }
        finally { _parentCheck = false; }
    }
    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        if (_renameEntry is not null) _renameEntry.KeyDown -= OnRenameKeyDown;
        _renameEntry = e.NameScope.Find<TextField>("PART_Rename");
        if (_renameEntry is not null) _renameEntry.KeyDown += OnRenameKeyDown;
        if (_retryButton is not null) _retryButton.Click -= OnRetry;
        _retryButton = e.NameScope.Find<Avalonia.Controls.Button>("PART_Retry");
        if (_retryButton is not null) _retryButton.Click += OnRetry;
        PseudoClasses.Set(":checkable", ShowCheckBox);
    }
    /// <summary>Turns the label into a text field. Returns false when the node cannot be renamed.</summary>
    public bool BeginRename()
    {
        if (!CanRename || !IsEffectivelyEnabled || _renameEntry is null) return false;
        WriteIsRenaming(true); PseudoClasses.Set(":renaming", true);
        _renameEntry.Text = Header?.ToString(); _renameEntry.ErrorText = null; _renameEntry.Focus(); _renameEntry.SelectAll(); return true;
    }
    /// <summary>Keeps the new label. Returns false when it is refused.</summary>
    public async Task<bool> CommitRename(CancellationToken cancellationToken = default)
    {
        if (!IsRenaming || !CanRename || !IsEffectivelyEnabled || _renameEntry is null) return false;
        var label = _renameEntry.Text ?? ""; var error = RenameValidator?.Invoke(label);
        if (!string.IsNullOrEmpty(error)) { _renameEntry.ErrorText = error; return false; }
        _renameCancellation?.Cancel(); _renameCancellation?.Dispose();
        var token = (_renameCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken)).Token;
        try
        {
            if (SaveLabelAsync is { } save) error = await save(label, token);
            if (token.IsCancellationRequested || !IsRenaming || _renameEntry.Text != label) return false;
            if (!string.IsNullOrEmpty(error)) { _renameEntry.ErrorText = error; return false; }
            SetCurrentValue(HeaderProperty, label); CancelRename(); LabelChanged?.Invoke(this, EventArgs.Empty); return true;
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { return false; }
        catch (Exception exception) { _renameEntry.ErrorText = exception.Message; return false; }
    }
    /// <summary>Puts the old label back.</summary>
    public void CancelRename() { _renameCancellation?.Cancel(); WriteIsRenaming(false); PseudoClasses.Set(":renaming", false); Focus(); }
    private async void OnRenameKeyDown(object? sender, KeyEventArgs e)
    { if (e.Key == Avalonia.Input.Key.Escape) { CancelRename(); e.Handled = true; } else if (e.Key == Avalonia.Input.Key.Enter) { e.Handled = true; await CommitRename(); } }
    /// <inheritdoc/>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Avalonia.Input.Key.F2 && !IsRenaming) { e.Handled = BeginRename(); return; }
        if (e.Key == Avalonia.Input.Key.Space && ShowCheckBox && !IsRenaming) { SetCurrentValue(IsCheckedProperty, IsChecked != true); e.Handled = true; return; }
        // A press puts the focus on the row inside the node, and the tree would only move it to the node on the first Left.
        if (e.Key == Avalonia.Input.Key.Left && e.KeyModifiers == KeyModifiers.None && IsExpanded && ItemCount > 0 && e.Source is Border { Name: "PART_LayoutRoot" } row && row.TemplatedParent == this)
        { SetCurrentValue(IsExpandedProperty, false); e.Handled = true; return; }
        base.OnKeyDown(e);
    }
    /// <inheritdoc/>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        // Leaving the page stops a load, so an open node starts it again when the page comes back.
        if (IsExpanded && LoadError is null) _ = LoadChildren();
    }
    /// <inheritdoc/>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    { _childrenCancellation?.Cancel(); _renameCancellation?.Cancel(); base.OnDetachedFromVisualTree(e); }
    /// <summary>Moves the node under another one. Returns false when that would put it inside itself.</summary>
    public bool MoveTo(TreeNode newParent, int index)
    {
        ArgumentNullException.ThrowIfNull(newParent);
        if (!IsEffectivelyEnabled || !newParent.IsEffectivelyEnabled || ContainsNode(this, newParent) || newParent.GetVisualAncestors().Contains(this) || newParent.CanReceiveNode?.Invoke(this, index) == false || newParent.ItemsSource is not null) return false;
        // Data-bound hierarchies must move through their model; mutable node collections can be moved directly.
        var oldParent = this.FindAncestorOfType<TreeNode>(); var tree = this.FindAncestorOfType<Tree>();
        if (oldParent?.ItemsSource is not null || oldParent is null && tree?.ItemsSource is not null) return false;
        var oldItems = oldParent?.Items ?? tree?.Items;
        if (oldItems is null || !oldItems.Contains(this) || index < 0 || index > newParent.Items.Count) return false;
        oldItems.Remove(this); newParent.Items.Insert(Math.Min(index, newParent.Items.Count), this);
        oldParent?.UpdateCheckFromChildren(); newParent.UpdateCheckFromChildren(); return true;
    }
    private static bool ContainsNode(TreeNode root, TreeNode candidate)
    {
        var pending = new Stack<TreeNode>(); var seen = new HashSet<TreeNode>(); pending.Push(root);
        while (pending.TryPop(out var node))
        {
            if (!seen.Add(node)) continue;
            if (ReferenceEquals(node, candidate)) return true;
            foreach (var child in node.Items.OfType<TreeNode>()) pending.Push(child);
        }
        return false;
    }
}

