using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace Fairweather.Controls;

/// <summary>
/// A page that opens with a strip of sky. The page's name is drawn up there, among the clouds, and
/// the solid sheet with the content slides over it as you scroll.
/// </summary>
[TemplatePart("PART_Scroll", typeof(ScrollViewer))]
[PseudoClasses(":narrow", ":actions")]
public class SkyPage : ContentControl
{
    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<SkyPage, string>(nameof(Title), "");
    public static readonly StyledProperty<string?> LeadProperty = AvaloniaProperty.Register<SkyPage, string?>(nameof(Lead));
    public static readonly StyledProperty<object?> ActionsProperty = AvaloniaProperty.Register<SkyPage, object?>(nameof(Actions));
    public static readonly StyledProperty<double> SkyHeightProperty = AvaloniaProperty.Register<SkyPage, double>(nameof(SkyHeight), 250);

    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    /// <summary>One sentence under the page's name, saying what it is for.</summary>
    public string? Lead { get => GetValue(LeadProperty); set => SetValue(LeadProperty, value); }
    public object? Actions { get => GetValue(ActionsProperty); set => SetValue(ActionsProperty, value); }
    public double SkyHeight { get => GetValue(SkyHeightProperty); set => SetValue(SkyHeightProperty, value); }

    protected override Type StyleKeyOverride => typeof(SkyPage);

    public event EventHandler? Scrolled;
    public ScrollViewer? Scroller { get; private set; }
    public double Offset => Scroller?.Offset.Y ?? 0;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        Scroller = e.NameScope.Find<ScrollViewer>("PART_Scroll");
        if (Scroller is not null) Scroller.ScrollChanged += (_, _) => Scrolled?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ActionsProperty) PseudoClasses.Set(":actions", Actions is not null);
    }

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        PseudoClasses.Set(":narrow", e.NewSize.Width < 720);
    }
}
