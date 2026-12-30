using Avalonia;
using Avalonia.Controls;

namespace Millwork.Controls;

/// <summary>A data-page footer with row counts, page sizes, and support for an unknown total.</summary>
public class DataPaginator : UserControl
{
    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(DataPaginator);

    /// <summary>Identifies the PageIndex property.</summary>
    public static readonly StyledProperty<int> PageIndexProperty = AvaloniaProperty.Register<DataPaginator, int>(nameof(PageIndex), coerce: (_, value) => Math.Max(0, value), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Identifies the PageSize property.</summary>
    public static readonly StyledProperty<int> PageSizeProperty = AvaloniaProperty.Register<DataPaginator, int>(nameof(PageSize), 10, coerce: (_, value) => Math.Max(1, value), defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);
    /// <summary>Identifies the TotalCount property.</summary>
    public static readonly StyledProperty<int?> TotalCountProperty = AvaloniaProperty.Register<DataPaginator, int?>(nameof(TotalCount), validate: value => value is null || value >= 0);
    /// <summary>Identifies the HasNextPage property.</summary>
    public static readonly StyledProperty<bool> HasNextPageProperty = AvaloniaProperty.Register<DataPaginator, bool>(nameof(HasNextPage));
    /// <summary>The current page, starting at 0.</summary>
    public int PageIndex { get => GetValue(PageIndexProperty); set => SetValue(PageIndexProperty, value); }
    /// <summary>How many rows a page holds.</summary>
    public int PageSize { get => GetValue(PageSizeProperty); set => SetValue(PageSizeProperty, value); }
    /// <summary>How many rows there are in all, or null when you do not know.</summary>
    public int? TotalCount { get => GetValue(TotalCountProperty); set => SetValue(TotalCountProperty, value); }
    /// <summary>Whether another page follows. Only read when the total is unknown.</summary>
    public bool HasNextPage { get => GetValue(HasNextPageProperty); set => SetValue(HasNextPageProperty, value); }
    /// <summary>Raised when another page or page size is chosen.</summary>
    public event EventHandler? PageRequested;
    /// <summary>The page sizes people can choose from.</summary>
    public System.Collections.ObjectModel.ObservableCollection<int> PageSizes { get; } = [10, 25, 50, 100];
    private readonly TextBlock _summary = new() { VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center };
    private readonly Dropdown _sizes = new() { MinWidth = 84, Size = ControlSize.Small };
    private readonly Button _first = new() { FontFamily = Primitives.MillworkSymbols.Font, Content = "«", Size = ControlSize.Small, Variant = ButtonVariant.Outlined }, _previous = new() { FontFamily = Primitives.MillworkSymbols.Font, Content = "‹", Size = ControlSize.Small, Variant = ButtonVariant.Outlined }, _next = new() { FontFamily = Primitives.MillworkSymbols.Font, Content = "›", Size = ControlSize.Small, Variant = ButtonVariant.Outlined }, _last = new() { FontFamily = Primitives.MillworkSymbols.Font, Content = "»", Size = ControlSize.Small, Variant = ButtonVariant.Outlined };
    private bool _syncing;
    /// <summary>Creates a <see cref="DataPaginator"/>.</summary>
    public DataPaginator()
    {
        var body = new WrapPanel { Orientation = Avalonia.Layout.Orientation.Horizontal };
        foreach (var control in new Control[] { _summary, _sizes, _first, _previous, _next, _last }) { control.Margin = new Thickness(0, 0, 6, 6); body.Children.Add(control); }
        Content = body; _sizes.ItemsSource = PageSizes;
        _sizes.SelectionChanged += (_, _) => { if (!_syncing && _sizes.SelectedItem is int size) { SetCurrentValue(PageSizeProperty, size); SetCurrentValue(PageIndexProperty, 0); PageRequested?.Invoke(this, EventArgs.Empty); } };
        _first.Click += (_, _) => RequestPage(0); _previous.Click += (_, _) => RequestPage(PageIndex - 1);
        _next.Click += (_, _) => RequestPage(PageIndex + 1); _last.Click += (_, _) => { if (TotalCount is { } count) RequestPage(Math.Max(0, (count - 1) / PageSize)); };
        Avalonia.Automation.AutomationProperties.SetName(_sizes, "Rows per page");
        Avalonia.Automation.AutomationProperties.SetName(_first, "First page"); Avalonia.Automation.AutomationProperties.SetName(_previous, "Previous page");
        Avalonia.Automation.AutomationProperties.SetName(_next, "Next page"); Avalonia.Automation.AutomationProperties.SetName(_last, "Last page"); Update();
    }
    /// <summary>Goes to a page as if its button had been pressed. Returns false when there is no such page.</summary>
    public bool RequestPage(int page)
    {
        if (!IsEffectivelyEnabled || page < 0 || TotalCount is { } count && page > Math.Max(0, (count - 1) / PageSize) || TotalCount is null && page > PageIndex && !HasNextPage || page == PageIndex) return false;
        SetCurrentValue(PageIndexProperty, page); PageRequested?.Invoke(this, EventArgs.Empty); return true;
    }
    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    { base.OnPropertyChanged(change); if (change.Property == PageIndexProperty || change.Property == PageSizeProperty || change.Property == TotalCountProperty || change.Property == HasNextPageProperty) Update(); }
    private void Update()
    {
        if (_syncing) return;
        _syncing = true;
        try
        {
            if (TotalCount is { } known) SetCurrentValue(PageIndexProperty, Math.Min(PageIndex, Math.Max(0, (known - 1) / PageSize)));
            if (!PageSizes.Contains(PageSize))
            {
                var at = 0;
                while (at < PageSizes.Count && PageSizes[at] < PageSize) at++;
                PageSizes.Insert(at, PageSize);
            }

            _sizes.SelectedItem = PageSize;
            var first = PageIndex * (long)PageSize;
            _summary.Text = TotalCount is { } count ? count == 0 ? "0 of 0" : $"{Math.Min(first + 1, count)}–{Math.Min(first + PageSize, count)} of {count}" : $"Page {PageIndex + 1} · total unknown";
            _first.IsEnabled = _previous.IsEnabled = PageIndex > 0;
            _next.IsEnabled = TotalCount is { } total ? first + PageSize < total : HasNextPage;
            _last.IsEnabled = TotalCount is not null && _next.IsEnabled;
        }
        finally { _syncing = false; }
    }
}
