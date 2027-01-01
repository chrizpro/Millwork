using Avalonia.Controls;
using Avalonia.Styling;
using Gallery;

namespace Frontrunner;

public sealed class Demo : DemoApp
{
    public override string Font => "avares://Frontrunner/Assets/Fonts#Archivo";
    public override IStyle CreateLook() => new Look();
    public override Control CreateView() => new Shell();
}
