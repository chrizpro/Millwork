using Avalonia.Controls;
using Avalonia.Styling;
using Gallery;

namespace Backbeat;

public sealed class Demo : DemoApp
{
    public override string Font => "avares://Backbeat/Assets/Fonts#Barlow";
    public override IStyle CreateLook() => new Look();
    public override Avalonia.Size WindowSize => new(1280, 800);
    public override bool HasTitleBar => true;
    public override Control CreateView() => new Shell();
}
