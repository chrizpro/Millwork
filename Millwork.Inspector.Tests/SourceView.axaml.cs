using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Millwork.Inspector.Tests;

public partial class SourceView : UserControl
{
    public SourceView() => AvaloniaXamlLoader.Load(this);
}

public sealed class SourceViewModel
{
    public string Title => "Settings";
}
