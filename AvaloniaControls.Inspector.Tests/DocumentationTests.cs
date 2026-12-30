using System.Text.RegularExpressions;
using Xunit;

namespace AvaloniaControls.Inspector.Tests;

/// <summary>Keeps the Inspector pages in docs/inspector true. Their C# samples are compiled by the Kit's documentation tests.</summary>
public class DocumentationTests
{
    private static string Root
    {
        get
        {
            var folder = new DirectoryInfo(AppContext.BaseDirectory);
            while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "docs", "index.md"))) folder = folder.Parent;
            return folder!.FullName;
        }
    }

    private static string Page(string name) => File.ReadAllText(Path.Combine(Root, "docs", "inspector", name)).Replace("\r\n", "\n");

    [Fact]
    public void Every_mock_in_the_documentation_is_accepted()
    {
        var samples = Regex.Matches(Page("network.md"), "```json\n(.*?)```", RegexOptions.Singleline);
        Assert.NotEmpty(samples);
        Assert.All(samples, sample => Assert.True(new InspectorHttpMocks().SetRules(sample.Groups[1].Value) > 0));
    }

    [Fact]
    public void The_documentation_names_the_current_version()
    {
        var project = File.ReadAllText(Path.Combine(Root, "AvaloniaControls.Inspector", "AvaloniaControls.Inspector.csproj"));
        var version = Regex.Match(project, "<Version>(.*?)</Version>").Groups[1].Value;
        Assert.NotEmpty(version);
        Assert.All(Regex.Matches(Page("index.md"), @"\b\d+\.\d+\.\d+\b").Select(match => match.Value).Where(found => found != "11.3.20"), found => Assert.Equal(version, found));
    }

    [Fact]
    public void The_documentation_lists_every_option()
    {
        var listed = Regex.Matches(Page("options.md"), @"^\| `(\w+)` \|", RegexOptions.Multiline).Select(match => match.Groups[1].Value);
        Assert.Equal(typeof(InspectorOptions).GetProperties().Select(property => property.Name).Order(), listed.Order());
    }
}
