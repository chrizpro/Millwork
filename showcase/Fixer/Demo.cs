using Avalonia.Controls;
using Avalonia.Styling;
using Gallery;

namespace Fixer;

public sealed class Demo : DemoApp
{
    public override string Font => "avares://Fixer/Assets/Fonts#Instrument Sans";
    public override IStyle CreateLook() => new Look();
    public override Avalonia.Size WindowSize => new(1280, 800);
    public override bool HasTitleBar => true;
    public override Control CreateView() => new Shell();
}
