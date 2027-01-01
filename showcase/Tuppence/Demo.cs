using Avalonia.Controls;
using Avalonia.Styling;
using Gallery;

namespace Tuppence;

public sealed class Demo : DemoApp
{
    public override string Font => "avares://Tuppence/Assets/Fonts#Gabarito";
    public override IStyle CreateLook() => new Look();
    public override Avalonia.Size WindowSize => new(390, 844);
    public override Control CreateView() => new Shell();
}
