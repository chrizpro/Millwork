using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Millwork.Playground.Views.Docs;

public partial class DropdownPageView : UserControl
{
    public DropdownPageView() => InitializeComponent();

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
}
