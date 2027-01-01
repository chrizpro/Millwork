using Avalonia.Controls;
using Avalonia.Styling;
using Gallery;

namespace Downlink;

public sealed class Demo : DemoApp
{
    public override string Font => "avares://Downlink/Assets/Fonts#Geologica";
    public override IStyle CreateLook() => new Look();
    public override Control CreateView() => new Shell();
}
