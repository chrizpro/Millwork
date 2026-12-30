using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Millwork.Playground.Views.Docs;

public partial class ButtonPageView : UserControl
{
    public ButtonPageView() => InitializeComponent();

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);
}
