using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Millwork.Controls;

namespace Backbeat;

/// <summary>Sixteen places in four groups.</summary>
public sealed class Quarters : Panel
{
    private const double Gap = 5, Rest = 12;
    private static double Wide(double all) => (all - 12 * Gap - 3 * Rest) / 16;
    protected override Size MeasureOverride(Size available) { var all = double.IsInfinity(available.Width) ? 800 : available.Width; var wide = Wide(all); var tall = 0d; foreach (var child in Children) { child.Measure(new Size(wide, available.Height)); tall = Math.Max(tall, child.DesiredSize.Height); } return new Size(all, tall); }
    protected override Size ArrangeOverride(Size final) { var wide = Wide(final.Width); var x = 0d; for (var i = 0; i < Children.Count; i++) { Children[i].Arrange(new Rect(x, 0, wide, final.Height)); x += wide + (i % 4 == 3 ? Rest : Gap); } return final; }
}

public partial class Shell : UserControl
{
    private readonly Machine _machine = new();
    private bool? _paint;

    public Shell()
    {
        InitializeComponent(); DataContext = _machine;
        _machine.Said += text => Toasts.Show(text, AlertSeverity.Neutral);
        _machine.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(Machine.IsPlaying)) { PlayButton.Icon = _machine.IsPlaying ? "square" : "play"; PlayButton.Content = _machine.IsPlaying ? "Stop" : "Play"; } };
        Desk.SizeChanged += (_, e) => Panels.Width = Math.Clamp(e.NewSize.Width - 32, 1120, 1500);
        // Painting: the first key says on or off, and every key that is dragged over does the same.
        Rows.AddHandler(PointerPressedEvent, (_, e) => { if (Under(e) is not { } step) return; _machine.Remember(); _paint = !step.IsOn; step.IsOn = _paint.Value; e.Pointer.Capture(Rows); e.Handled = true; }, RoutingStrategies.Tunnel);
        Rows.AddHandler(PointerMovedEvent, (_, e) => { if (_paint is { } on && Under(e) is { } step) step.IsOn = on; }, RoutingStrategies.Tunnel | RoutingStrategies.Bubble, true);
        Rows.AddHandler(PointerReleasedEvent, (_, _) => _paint = null, RoutingStrategies.Tunnel | RoutingStrategies.Bubble, true);
        AddHandler(KeyDownEvent, (_, e) => { if (e.Key != Key.Space || e.Source is Chip or TextBox) return; _machine.PlayCommand.Execute(null); e.Handled = true; }, RoutingStrategies.Tunnel);
    }

    private Step? Under(PointerEventArgs e) => (Rows.InputHitTest(e.GetPosition(Rows)) as Visual)?.GetSelfAndVisualAncestors().OfType<Chip>().FirstOrDefault(c => c.Classes.Contains("key"))?.DataContext as Step;
    protected override void OnLoaded(RoutedEventArgs e) { base.OnLoaded(e); Focus(); }
}
