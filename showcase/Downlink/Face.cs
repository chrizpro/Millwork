using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Gallery;

namespace Downlink;

/// <summary>A member's portrait in a ring, sewn on like a mission patch. The ring is orange when you follow them.</summary>
public sealed class Face : Button
{
    public static readonly StyledProperty<Member?> MemberProperty = AvaloniaProperty.Register<Face, Member?>(nameof(Member));
    public static readonly StyledProperty<double> SizeProperty = AvaloniaProperty.Register<Face, double>(nameof(Size), 44);
    public Member? Member { get => GetValue(MemberProperty); set => SetValue(MemberProperty, value); }
    public double Size { get => GetValue(SizeProperty); set => SetValue(SizeProperty, value); }

    private readonly Photo _photo = new();
    private readonly Border _ring = new() { BorderThickness = new Thickness(2) };

    public Face()
    {
        Template = new Avalonia.Controls.Templates.FuncControlTemplate<Face>((_, _) => { _ring.Child = _photo; return _ring; });
        Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand); VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center;
        _ring.Padding = new Thickness(2);
    }

    protected override Type StyleKeyOverride => typeof(Face);
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == SizeProperty || change.Property == MemberProperty)
        {
            Width = Height = Size; _ring.CornerRadius = new CornerRadius(Size); _photo.CornerRadius = new CornerRadius(Size); _photo.Source = Member?.Face;
            Avalonia.Automation.AutomationProperties.SetName(this, Member?.Name);
            if (change.Property == MemberProperty && VisualRoot is not null) { Watch(change.OldValue as Member, false); Watch(Member, true); }
            ShowRing();
        }
    }

    private void ShowRing() => _ring.Bind(Border.BorderBrushProperty, _ring.GetResourceObservable(Member?.IsFollowed == true ? "MillworkBrushPrimary" : "MillworkBrushOutlineStrong"));
    private void Changed(object? sender, System.ComponentModel.PropertyChangedEventArgs e) => ShowRing();
    private void Watch(Member? member, bool watch) { if (member is null) return; member.PropertyChanged -= Changed; if (watch) member.PropertyChanged += Changed; }
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); Watch(Member, true); ShowRing(); }
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { Watch(Member, false); base.OnDetachedFromVisualTree(e); }
}
