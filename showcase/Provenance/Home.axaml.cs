using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;

namespace Provenance;

public partial class Home : UserControl
{
    private readonly DispatcherTimer _clock = new() { Interval = TimeSpan.FromSeconds(1) };

    public Home()
    {
        InitializeComponent();
        _clock.Tick += (_, _) => Tick(); Tick();
        // Four deals side by side on a wide page and two on a phone.
        SizeChanged += (_, _) => { if (DataContext is Shop shop) shop.DealsAtOnce = Bounds.Width < 760 ? 2 : 4; };
    }

    private void Tick() { var left = DateTime.Today.AddDays(1) - DateTime.Now; Countdown.Text = $"Ends in {(int)left.TotalHours}:{left:mm\\:ss}"; }
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) { base.OnAttachedToVisualTree(e); _clock.Start(); }
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) { _clock.Stop(); base.OnDetachedFromVisualTree(e); }
}
