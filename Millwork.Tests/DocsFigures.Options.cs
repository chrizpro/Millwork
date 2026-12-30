using Avalonia.Headless.XUnit;
using Millwork.Playground.ViewModels.Docs;
using Millwork.Playground.Views.Docs;
using Xunit;

namespace Millwork.Tests;

public partial class DocsFigures
{
    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Presentation_and_navigation_options(string theme)
    {
        string[] names = ["avatar", "badge", "alert", "divider", "progress", "skeleton", "rating", "tooltip", "list-item", "empty-state", "timeline", "breadcrumb", "steps"];
        foreach (var kind in Enum.GetValues<ComponentOptionsKind>())
        {
            Figure(names[(int)kind] + "-options", theme, 720, () => Column(
                Example("Default", ComponentOptionsSamples.Build(kind, false)),
                Example("Customized", ComponentOptionsSamples.Build(kind, true))));
        }
    }
}
