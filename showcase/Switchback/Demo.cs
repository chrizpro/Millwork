using Avalonia.Controls;
using Avalonia.Styling;
using Gallery;

namespace Switchback;

public sealed class Demo : DemoApp
{
    public override string Font => "avares://Switchback/Assets/Fonts#National Park";
    public override IStyle CreateLook() => new Look();
    public override Avalonia.Size WindowSize => new(390, 844);
    public override Control CreateView() => new Shell();
}
