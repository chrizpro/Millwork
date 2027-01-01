using Avalonia.Controls;
using Millwork.Controls;

namespace Provenance;

public partial class Shell : UserControl
{
    public Shell()
    {
        InitializeComponent();
        var shop = new Shop();
        shop.Said += text => Toasts.Show(text, AlertSeverity.Success, null, "Open basket", () => shop.IsBasketOpen = true);
        shop.Moved += () => Scroller.ScrollToHome();
        DataContext = shop;
    }
}
