using Avalonia.Controls;
using Avalonia.Styling;
using Gallery;

namespace Provenance;

public sealed class Demo : DemoApp
{
    public override string Font => "avares://Provenance/Assets/Fonts#Bricolage Grotesque";
    public override IStyle CreateLook() => new Look();
    public override Control CreateView() => new Shell();
}
