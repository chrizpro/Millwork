using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Layout;

namespace AvaloniaControls.Kit.Controls;

/// <summary>A draft being edited, with the members an editor such as <see cref="RecordEditor"/> needs. <see cref="EditSession{T}"/> implements it.</summary>
public interface IEditSession : INotifyPropertyChanged
{
    /// <summary>The isolated editable record.</summary>
    object Draft { get; }
    /// <summary>Whether a draft is open for editing.</summary>
    bool IsEditing { get; }
    /// <summary>Whether the draft differs from accepted state.</summary>
    bool IsDirty { get; }
    /// <summary>Whether validation or persistence is pending.</summary>
    bool IsSaving { get; }
    /// <summary>Whether user edits and saves are prevented.</summary>
    bool IsReadOnly { get; }
    /// <summary>The current validation or persistence error.</summary>
    string? Error { get; }
    /// <summary>Start a fresh copy of accepted state.</summary>
    bool BeginEdit();
    /// <summary>Validate and persist the draft, then accept only on success.</summary>
    Task<bool> SaveAsync(CancellationToken cancellationToken = default);
    /// <summary>Cancel a pending save and restore accepted state.</summary>
    void Cancel();
    /// <summary>Notify the session about changes to a nonobservable draft.</summary>
    void MarkChanged();
}
/// <summary>Isolated record draft with asynchronous validation/persistence and accepted-value restoration.</summary>
public sealed class EditSession<T> : IEditSession, IDisposable where T : notnull
{
    /// <summary>Raised when one of the session's properties changes.</summary>
    public event PropertyChangedEventHandler? PropertyChanged;
    /// <summary>Raised after a draft has been saved and accepted.</summary>
    public event EventHandler? Accepted;
    /// <summary>Raised after the draft is abandoned.</summary>
    public event EventHandler? Canceled;
    /// <summary>Application supplied copy strategy; mutable members must be copied as deeply as editing requires.</summary>
    public Func<T, T> Copy { get; }
    /// <summary>Compares the draft with the accepted value, so undoing a change by hand counts as unchanged.</summary>
    public Func<T, T, bool>? AreEqual { get; set; }
    /// <summary>Checks the draft before it is saved. Return what is wrong, or null.</summary>
    public Func<T, CancellationToken, Task<string?>>? ValidateAsync { get; set; }
    /// <summary>Return an error on failure; the application owns persistence. Acceptance waits for success.</summary>
    public Func<T, CancellationToken, Task<string?>>? SaveDraftAsync { get; set; }
    /// <summary>The last accepted value.</summary>
    public T Value { get; private set; }
    /// <summary>The copy being edited.</summary>
    public T Draft { get => _draft; set { if (IsSaving || IsReadOnly || !IsEditing) return; SetDraft(value); MarkChanged(); } }
    object IEditSession.Draft => Draft;
    /// <summary>Whether the draft is being edited.</summary>
    public bool IsEditing { get; private set; }
    /// <summary>Whether the draft differs from the accepted value.</summary>
    public bool IsDirty => IsEditing && (AreEqual is { } equal ? !equal(Value, Draft) : _changed);
    /// <summary>Whether the draft is being saved.</summary>
    public bool IsSaving { get; private set; }
    /// <summary>Stops the draft from being edited or saved.</summary>
    public bool IsReadOnly { get => _readOnly; set { if (_readOnly == value) return; _readOnly = value; Notify(nameof(IsReadOnly)); } }
    /// <summary>Why the last save did not work, or null.</summary>
    public string? Error { get; private set; }
    private T _draft;
    private bool _changed, _readOnly, _disposed;
    private long _version, _revision;
    private CancellationTokenSource? _pending;
    /// <summary>Starts a session, already editing, with a copy of the value as its draft.</summary>
    public EditSession(T value, Func<T, T> copy)
    {
        ArgumentNullException.ThrowIfNull(copy); Copy = copy; Value = Copy(value); _draft = Copy(Value); IsEditing = true; Watch(_draft);
    }
    private void Watch(T value) { if (value is INotifyPropertyChanged observable) observable.PropertyChanged += DraftChanged; }
    private void Unwatch(T value) { if (value is INotifyPropertyChanged observable) observable.PropertyChanged -= DraftChanged; }
    private void DraftChanged(object? sender, PropertyChangedEventArgs e) => MarkChanged();
    private void SetDraft(T value) { ArgumentNullException.ThrowIfNull(value); Unwatch(_draft); _draft = value; Watch(_draft); Notify(nameof(Draft)); }
    private void Notify(string name) => PropertyChanged?.Invoke(this, new(name));
    private void StateChanged() { Notify(nameof(IsEditing)); Notify(nameof(IsDirty)); Notify(nameof(IsSaving)); Notify(nameof(Error)); }
    /// <summary>Says that the draft changed. Only needed when the draft does not report its own changes.</summary>
    public void MarkChanged() { if (_disposed || !IsEditing) return; ++_revision; _changed = true; Error = null; Notify(nameof(IsDirty)); Notify(nameof(Error)); }
    /// <summary>Starts again with a fresh copy of the accepted value.</summary>
    public bool BeginEdit()
    {
        if (_disposed || IsReadOnly || IsSaving) return false;
        SetDraft(Copy(Value)); _changed = false; Error = null; IsEditing = true; StateChanged(); return true;
    }
    /// <summary>Checks the draft, saves it and accepts it. Returns false, with <see cref="Error"/> set, when either step fails.</summary>
    public async Task<bool> SaveAsync(CancellationToken cancellationToken = default)
    {
        if (_disposed || !IsEditing || IsSaving || IsReadOnly) return false;
        _pending?.Dispose(); var pending = _pending = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken); var token = pending.Token; var version = ++_version;
        IsSaving = true; Error = null; StateChanged();
        try
        {
            var revision = _revision; var candidate = Copy(Draft);
            var error = ValidateAsync is { } validate ? await validate(candidate, token) : null;
            if (version != _version || token.IsCancellationRequested || _disposed || IsReadOnly) return false;
            if (revision != _revision) { Error = "The draft changed during saving. Review it and save again."; return false; }
            if (error is null && SaveDraftAsync is { } save) error = await save(candidate, token);
            if (version != _version || token.IsCancellationRequested || _disposed || IsReadOnly) return false;
            if (revision != _revision) { Error = "The draft changed during saving. Review it and save again."; return false; }
            if (error is not null) { Error = error; return false; }
            Value = Copy(candidate); Notify(nameof(Value)); SetDraft(Copy(Value)); IsEditing = false; _changed = false; Accepted?.Invoke(this, EventArgs.Empty); return true;
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { if (version == _version) Error = "Save canceled."; return false; }
        catch (Exception error) { if (version == _version && !_disposed) Error = error.Message; return false; }
        finally { if (version == _version && !_disposed) { IsSaving = false; StateChanged(); } }
    }
    /// <summary>Puts the draft back to the accepted value and ignores a save in progress.</summary>
    public void Cancel()
    {
        if (_disposed) return; ++_version; _pending?.Cancel(); IsSaving = false; SetDraft(Copy(Value)); IsEditing = false; _changed = false; Error = null; StateChanged(); Canceled?.Invoke(this, EventArgs.Empty);
    }
    /// <summary>Replace accepted state after an application reload; active saves are canceled.</summary>
    public void ResetValue(T value) { Cancel(); Value = Copy(value); Notify(nameof(Value)); SetDraft(Copy(Value)); StateChanged(); }
    /// <summary>Stops any save and stops watching the draft.</summary>
    public void Dispose() { if (_disposed) return; _disposed = true; ++_version; _pending?.Cancel(); _pending?.Dispose(); Unwatch(_draft); }
}
/// <summary>Template-driven record editing actions for any IEditSession.</summary>
public class RecordEditor : UserControl
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(RecordEditor);

    /// <summary>Identifies session property.</summary>
    public static readonly StyledProperty<IEditSession?> SessionProperty = AvaloniaProperty.Register<RecordEditor, IEditSession?>(nameof(Session));
    /// <summary>Identifies editor template property.</summary>
    public static readonly StyledProperty<IDataTemplate?> EditorTemplateProperty = AvaloniaProperty.Register<RecordEditor, IDataTemplate?>(nameof(EditorTemplate));
    /// <summary>The draft to edit. The editor's buttons start, save and cancel it.</summary>
    public IEditSession? Session { get => GetValue(SessionProperty); set => SetValue(SessionProperty, value); }
    /// <summary>The fields to show, bound to the draft.</summary>
    public IDataTemplate? EditorTemplate { get => GetValue(EditorTemplateProperty); set => SetValue(EditorTemplateProperty, value); }
    private readonly ContentControl _editor = new();
    private readonly TextBlock _error = new() { TextWrapping = Avalonia.Media.TextWrapping.Wrap };
    private readonly Button _edit = new() { Content = "Edit", Variant = ButtonVariant.Outlined }, _save = new() { Content = "Save" }, _cancel = new() { Content = "Cancel", Variant = ButtonVariant.Text };
    private IEditSession? _observed;
    /// <summary>Creates a <see cref="RecordEditor"/>.</summary>
    public RecordEditor()
    {
        var body = new StackPanel { Spacing = 8 }; body.Children.Add(_editor); body.Children.Add(_error);
        var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 }; actions.Children.Add(_edit); actions.Children.Add(_save); actions.Children.Add(_cancel); body.Children.Add(actions); Content = body;
        _edit.Click += (_, _) => Session?.BeginEdit(); _save.Click += async (_, _) => { if (Session is { } session) await session.SaveAsync(); }; _cancel.Click += (_, _) => Session?.Cancel();
        Avalonia.Automation.AutomationProperties.SetLiveSetting(_error, Avalonia.Automation.AutomationLiveSetting.Polite);
    }
    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    { base.OnPropertyChanged(change); if (change.Property == SessionProperty) Observe(Session); if (change.Property == EditorTemplateProperty) BuildEditor(); }
    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); Observe(Session); }
    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { Observe(null); base.OnDetachedFromVisualTree(e); }
    private void Observe(IEditSession? session)
    { if (_observed is not null) _observed.PropertyChanged -= Changed; _observed = session; if (session is not null) session.PropertyChanged += Changed; BuildEditor(); Update(); }
    private void Changed(object? sender, PropertyChangedEventArgs e) { if (e.PropertyName is nameof(IEditSession.Draft) or null) BuildEditor(); Update(); }
    private void BuildEditor() { _editor.Content = Session is { } session ? EditorTemplate?.Build(session.Draft) : null; _editor.DataContext = Session?.Draft; }
    private void Update()
    {
        var session = Session; _editor.IsEnabled = session is { IsEditing: true, IsSaving: false, IsReadOnly: false };
        _edit.IsVisible = session is { IsEditing: false }; _edit.IsEnabled = session is { IsReadOnly: false };
        _save.IsVisible = _cancel.IsVisible = session is { IsEditing: true }; _save.IsEnabled = session is { IsSaving: false, IsReadOnly: false };
        _save.Content = session?.IsSaving == true ? "Saving…" : "Save"; _error.Text = session?.Error;
    }
}
