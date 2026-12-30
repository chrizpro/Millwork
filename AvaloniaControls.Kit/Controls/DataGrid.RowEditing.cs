using System.ComponentModel;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;

namespace AvaloniaControls.Kit.Controls;

/// <summary>The edited values of one row, before they are saved.</summary>
public sealed class DataGridRowDraft(object item, Dictionary<DataGridColumn, object?> values) : INotifyPropertyChanged
{
    /// <summary>The row being edited.</summary>
    public object Item { get; } = item;
    /// <summary>The draft value of each column that can be written to.</summary>
    public IReadOnlyDictionary<DataGridColumn, object?> Values => _values;
    /// <summary>Raised when a draft value changes.</summary>
    public event PropertyChangedEventHandler? PropertyChanged;
    private readonly Dictionary<DataGridColumn, object?> _values = values;
    /// <summary>Changes one draft value.</summary>
    public void SetValue(DataGridColumn column, object? value) { _values[column] = value; PropertyChanged?.Invoke(this, new(nameof(Values))); }
    internal Dictionary<DataGridColumn, string> Errors { get; } = [];
}
public partial class DataGridColumn
{
    /// <summary>Optional copy strategy for mutable cell values in a row edit session.</summary>
    public Func<object?, object?>? EditValueCopy { get; set; }
}
public partial class DataGrid
{
    /// <summary>Defines the <see cref="SaveRowAsync"/> property.</summary>
    public static readonly StyledProperty<Func<DataGridRowDraft, CancellationToken, Task<string?>>?> SaveRowAsyncProperty =
        AvaloniaProperty.Register<DataGrid, Func<DataGridRowDraft, CancellationToken, Task<string?>>?>(nameof(SaveRowAsync));
    /// <summary>Optional whole-row transaction callback. It owns persistence and updating the row model.</summary>
    public Func<DataGridRowDraft, CancellationToken, Task<string?>>? SaveRowAsync { get => GetValue(SaveRowAsyncProperty); set => SetValue(SaveRowAsyncProperty, value); }
    /// <summary>Builds an editor for a whole row from the columns that can be written to.</summary>
    public RecordEditor CreateRowEditor(object item)
    {
        var writable = Columns.Where(column => !column.IsReadOnly && column.ValueSetter is not null).ToArray();
        var session = new EditSession<DataGridRowDraft>(new(item, writable.ToDictionary(column => column, column => column.GetCellValue(item))), draft =>
        {
            var copy = new DataGridRowDraft(draft.Item, draft.Values.ToDictionary(pair => pair.Key, pair => pair.Key.EditValueCopy is { } clone ? clone(pair.Value) : pair.Value));
            foreach (var error in draft.Errors) copy.Errors.Add(error.Key, error.Value);
            return copy;
        });
        session.IsReadOnly = IsSaving || !CanUserEdit || !IsEffectivelyEnabled;
        session.ValidateAsync = (draft, _) => Task.FromResult(draft.Errors.Values.FirstOrDefault() ?? draft.Values.Select(pair => pair.Key.EditValidator?.Invoke(draft.Item, pair.Value)).FirstOrDefault(error => !string.IsNullOrEmpty(error)));
        session.SaveDraftAsync = async (draft, token) =>
        {
            if (IsSaving || !CanUserEdit || !IsEffectivelyEnabled || draft.Values.Keys.Any(column => !Columns.Contains(column) || column.IsReadOnly || column.ValueSetter is null)) return "The row is no longer writable.";
            IsSaving = true;
            try {
            if (SaveRowAsync is { } save) { var error = await save(draft, token); if (error is not null) return error; }
            else
            {
                if (DataSource is not null || SaveEditAsync is not null) return "Configure SaveRowAsync for a whole-row remote save.";
                foreach (var pair in draft.Values) { token.ThrowIfCancellationRequested(); pair.Key.ValueSetter!(item, pair.Value); }
            }
            token.ThrowIfCancellationRequested();
            InvalidateRemoteCache(); Refresh(); return null;
            } finally { IsSaving = false; }
        };
        return new RecordEditor
        {
            Session = session,
            EditorTemplate = new FuncDataTemplate<DataGridRowDraft>((draft, _) =>
            {
                if (draft is null) return null;
                var fields = new StackPanel { Spacing = 8 };
                foreach (var pair in draft.Values)
                {
                    var column = pair.Key;
                    if (column.EditTemplate is { } template)
                    {
                        var context = new DataGridEditContext(this, item, column, pair.Value);
                        context.PropertyChanged += (_, change) => { if (change.Property == DataGridEditContext.ValueProperty) draft.SetValue(column, context.Value); };
                        if (template.Build(context) is { } editor) { editor.DataContext = context; fields.Children.Add(new TextBlock { Text = column.Header?.ToString() }); fields.Children.Add(editor); }
                    }
                    else
                    {
                        var field = new TextField { Label = column.Header?.ToString(), Text = column.FormatValue(pair.Value) };
                        field.PropertyChanged += (_, change) =>
                        {
                            if (change.Property != TextField.TextProperty) return;
                            try { var value = column.PasteParser is { } parse ? parse(field.Text ?? "") : ParseCell(field.Text ?? "", pair.Value); draft.Errors.Remove(column); field.ErrorText = null; draft.SetValue(column, value); }
                            catch (Exception error) when (error is FormatException or OverflowException or ArgumentException) { draft.Errors[column] = field.ErrorText = error.Message; session.MarkChanged(); }
                        };
                        fields.Children.Add(field);
                    }
                }
                return fields;
            }),
        };
    }
    private static object? ParseCell(string text, object? original) => original switch
    {
        int => int.Parse(text, CultureInfo.CurrentCulture), long => long.Parse(text, CultureInfo.CurrentCulture), short => short.Parse(text, CultureInfo.CurrentCulture),
        double => double.Parse(text, CultureInfo.CurrentCulture), float => float.Parse(text, CultureInfo.CurrentCulture), decimal => decimal.Parse(text, CultureInfo.CurrentCulture),
        bool => bool.Parse(text), DateTime => DateTime.Parse(text, CultureInfo.CurrentCulture), DateTimeOffset => DateTimeOffset.Parse(text, CultureInfo.CurrentCulture),
        DateOnly => DateOnly.Parse(text, CultureInfo.CurrentCulture), TimeSpan => TimeSpan.Parse(text, CultureInfo.CurrentCulture), Guid => Guid.Parse(text),
        string or null => text, _ => throw new ArgumentException("Configure PasteParser for this cell type."),
    };
}
