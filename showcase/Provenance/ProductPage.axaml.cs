using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data.Converters;
using Avalonia.Input;
using Millwork.Controls;

namespace Provenance;

public static class Converters
{
    public static readonly IValueConverter Initial = new FuncValueConverter<string?, string?>(name => name?[..1]);
}

public partial class ProductPage : UserControl
{
    public ProductPage()
    {
        InitializeComponent();
        Closer.PropertyChanged += (_, e) => { if (e.Property == RangeBase.ValueProperty) Picture.Zoom = Closer.Value; };
        // The part of the photograph under the pointer stays in view.
        Picture.PointerMoved += (_, e) => { var at = e.GetPosition(Picture); Picture.Center = new Point(at.X / Picture.Bounds.Width, at.Y / Picture.Bounds.Height); };
        Picture.PointerExited += (_, _) => Picture.Center = new Point(0.5, 0.5);
        Picture.Cursor = new Cursor(StandardCursorType.Cross);
        DataContextChanged += (_, _) =>
        {
            if (DataContext is not Shop shop) return;
            shop.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(Shop.Product)) ShowProduct(shop); };
            ShowProduct(shop);
        };
    }

    private void ShowProduct(Shop shop)
    {
        Closer.Value = 1;
        var department = Shop.Departments.First(d => d.Name == shop.Product.Department);
        Path.Items.Clear();
        Path.Items.Add(new BreadcrumbItem { Content = "Provenance", Command = shop.HomeCommand });
        Path.Items.Add(new BreadcrumbItem { Content = department.Name, Command = shop.OpenDepartmentCommand, CommandParameter = department });
        Path.Items.Add(new BreadcrumbItem { Content = shop.Product.Name });
    }
}
