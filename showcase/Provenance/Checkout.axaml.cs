using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Provenance;

public partial class Checkout : UserControl
{
    public Checkout()
    {
        InitializeComponent();
        DataContextChanged += (_, _) => { if (DataContext is Shop shop) shop.Moved += () => { if (shop.IsCheckout) { Path.Reset(); Slide.IsConfirmed = false; } }; };
    }

    private void Next(object? sender, RoutedEventArgs e) { if (Path.SelectedIndex != 0 || AddressForm.Validate()) Path.Next(); }

    private void Order(object? sender, EventArgs e)
    {
        if (CardForm.Validate()) ((Shop)DataContext!).Order(); else Slide.IsConfirmed = false;
    }
}
