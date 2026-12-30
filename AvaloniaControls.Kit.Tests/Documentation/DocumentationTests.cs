using System.Text.RegularExpressions;
using Avalonia.Headless.XUnit;
using Xunit;

namespace AvaloniaControls.Kit.Tests.Documentation;

/// <summary>Keeps the documentation in step with the library. Run with <c>UPDATE_DOCS=1</c> to write the generated pages again.</summary>
public class DocumentationTests
{
    private static readonly bool Update = Environment.GetEnvironmentVariable("UPDATE_DOCS") == "1";
    internal static readonly string Docs = FindDocs();

    private static string FindDocs()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
            if (File.Exists(Path.Combine(folder.FullName, "docs", "index.md"))) return Path.Combine(folder.FullName, "docs");
        throw new DirectoryNotFoundException("The docs folder is not above " + AppContext.BaseDirectory);
    }

    /// <summary>These sentences are also what an IDE shows, so a comment that only repeats the name helps nobody.</summary>
    [AvaloniaFact]
    public void Every_public_member_has_a_description()
    {
        static string Letters(string text) => Regex.Replace(text.ToLowerInvariant(), "[^a-z0-9]", "");
        var missing = new List<string>();
        foreach (var type in ApiModel.Types)
        {
            if (type.Summary.Length == 0 || type.Summary.StartsWith("Provides ", StringComparison.Ordinal)) missing.Add(type.Name);
            foreach (var member in type.Members.Where(member => member.Kind != "Constructor" && !ApiModel.IsOverride(member.Info) && !ApiModel.IsGenerated(member.Info) && !ApiModel.Inherits(ApiModel.Id(member.Info))))
                if (member.Summary.Length == 0 || member.Summary.StartsWith("Provides ", StringComparison.Ordinal) || Letters(member.Summary) == Letters(member.Name) && !member.Name.EndsWith("Always", StringComparison.Ordinal) && member.Name is not ("Never" or "Always"))
                    missing.Add($"{type.Name}.{member.Name}");
        }
        Assert.True(missing.Count == 0, "Describe these in their XML comments:\n" + string.Join("\n", missing));
    }

    [AvaloniaFact]
    public void The_class_reference_matches_the_library()
    {
        var folder = Path.Combine(Docs, "csharp");
        var stale = new List<string>();
        void Check(string path, Func<string?, string> render)
        {
            var current = File.Exists(path) ? File.ReadAllText(path).Replace("\r\n", "\n") : null;
            var expected = render(current);
            if (current == expected) return;
            if (Update) File.WriteAllText(path, expected);
            else stale.Add(Path.GetRelativePath(Docs, path));
        }
        foreach (var type in ApiModel.Types)
            Check(Path.Combine(folder, ReferencePages.Slug(type.Name) + ".md"), current => ReferencePages.Render(type, current, slug => File.Exists(Path.Combine(Docs, "components", slug + ".md"))));
        foreach (var name in ApiModel.Types.Select(type => type.Type.Namespace!).Distinct())
            Check(Path.Combine(folder, "namespaces", name.Split('.')[^1].ToLowerInvariant() + ".md"), current => ReferencePages.RenderNamespace(name, current ?? ""));
        Check(Path.Combine(folder, "overridable-members.md"), current => ReferencePages.RenderOverridable(current ?? ""));
        Check(ReferencePages.InheritedFile, _ => ReferencePages.RenderInherited());
        Assert.True(stale.Count == 0, "Run the documentation tests with UPDATE_DOCS=1 to bring these up to date:\n" + string.Join("\n", stale));
    }

    /// <summary>The states and theme resources at the end of a component page come from the classes and the control themes.</summary>
    [AvaloniaFact]
    public void Component_pages_list_the_states_and_resources_of_the_theme()
    {
        var stale = new List<string>();
        StylingTables.Unexplained.Clear();
        foreach (var file in Directory.EnumerateFiles(Path.Combine(Docs, "components"), "*.md"))
        {
            var page = Path.GetFileNameWithoutExtension(file);
            var original = File.ReadAllText(file);
            var current = original.Replace("\r\n", "\n");
            if (!current.Contains("\n### Styling\n", StringComparison.Ordinal)) continue;
            var at = current.IndexOf(StylingTables.Marker, StringComparison.Ordinal);
            var expected = (at < 0 ? current : current[..at]).TrimEnd() + "\n\n" + StylingTables.Render(page);
            expected = expected.TrimEnd() + "\n";
            if (expected == current) continue;
            if (Update) File.WriteAllText(file, original.Contains("\r\n", StringComparison.Ordinal) ? expected.Replace("\n", "\r\n") : expected);
            else stale.Add(page);
        }
        Assert.True(StylingTables.Unexplained.Count == 0, "Say when these states apply, in StylingTables.Meanings:\n" + string.Join("\n", StylingTables.Unexplained.Distinct()));
        Assert.True(stale.Count == 0, "Run the documentation tests with UPDATE_DOCS=1 to bring these up to date:\n" + string.Join("\n", stale));
    }

    /// <summary>A resource key is a string, so a misspelled one only shows up as a color that never changes.</summary>
    [AvaloniaFact]
    public void Every_theme_resource_in_the_documentation_exists()
    {
        var known = StylingTables.Resources;
        var missing = new List<string>();
        foreach (var file in Directory.EnumerateFiles(Docs, "*.md", SearchOption.AllDirectories))
        {
            if (file.Contains("node_modules", StringComparison.Ordinal) || file.Contains("superpowers", StringComparison.Ordinal)) continue;
            foreach (Match match in Regex.Matches(File.ReadAllText(file), @"(?<![\w-])Kit(?:Brush|Color|Radius|FontSize|FontFamily|Spacing|ControlHeight|Border|Duration|Shadow|Padding|IconSize|TouchTarget|Slider|Switch|Motion)[A-Z0-9]\w*"))
                if (!known.Contains(match.Value)) missing.Add($"{Path.GetRelativePath(Docs, file)}: {match.Value}");
        }
        Assert.True(missing.Count == 0, "The theme has no such resources:\n" + string.Join("\n", missing.Distinct()));
    }

    private sealed record Row(string Page, string Table, string[] Cells);

    private static IEnumerable<Row> ComponentRows()
    {
        foreach (var file in Directory.EnumerateFiles(Path.Combine(Docs, "components"), "*.md").Order(StringComparer.Ordinal))
        {
            var text = File.ReadAllText(file).Replace("\r\n", "\n");
            var at = text.LastIndexOf("\n## API", StringComparison.Ordinal);
            if (at < 0) continue;
            var table = "";
            foreach (var line in text[at..].Split('\n'))
            {
                if (line.StartsWith('#')) table = line.TrimStart('#', ' ');
                if (!line.StartsWith('|') || Regex.IsMatch(line, @"^\|[\s|:-]+\|\s*$")) continue;
                var cells = Regex.Split(line, @"(?<!\\)\|")[1..^1].Select(cell => cell.Trim().Replace("\\|", "|")).ToArray();
                if (cells[0].StartsWith('`')) yield return new(Path.GetFileNameWithoutExtension(file), table, cells);
            }
        }
    }

    /// <summary>The types a component page is about: the control it is named after, and every type whose class page points back to it.</summary>
    private static ILookup<string, ApiType> Subjects() => ApiModel.Types
        .SelectMany(type => Regex.Matches(File.ReadAllText(Path.Combine(Docs, "csharp", ReferencePages.Slug(type.Name) + ".md")), @"\]\(/components/([\w-]+)\)").Select(match => (Page: match.Groups[1].Value, type)))
        .Distinct().ToLookup(pair => pair.Page, pair => pair.type);

    [AvaloniaFact]
    public void Component_pages_describe_what_exists()
    {
        var subjects = Subjects();
        var problems = new List<string>();
        var origins = new Dictionary<(string Page, string Name), string>();
        foreach (var row in ComponentRows().Where(row => row.Table is "Properties" or "Methods" or "Events"))
        {
            var name = Regex.Match(row.Cells[0], @"`(?:protected |virtual |static )*([\w.<>]+)").Groups[1].Value.Replace("<T>", "");
            var parts = name.Split('.');
            var types = parts.Length > 1 ? ApiModel.Types.Where(type => type.Name.Split('<')[0] == parts[0]) : subjects[row.Page].OrderByDescending(type => ReferencePages.IsNamedAfter(type, row.Page));
            const System.Reflection.BindingFlags all = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.FlattenHierarchy;
            var owner = types.FirstOrDefault(type => type.Type.GetMember(parts[^1], all).Any(member => member is not System.Reflection.FieldInfo && member.MemberType == (row.Table == "Properties" ? System.Reflection.MemberTypes.Property : row.Table == "Methods" ? System.Reflection.MemberTypes.Method : System.Reflection.MemberTypes.Event)));
            if (owner is null) { problems.Add($"{row.Page}: {name} does not exist ({row.Table})"); continue; }
            // As in the class reference: a member that comes from a base class says which one.
            var origin = ReferencePages.InheritedNote(owner.Type, owner.Type.GetMember(parts[^1], all).First(member => member is not System.Reflection.FieldInfo));
            if (!(row.Cells[^1].EndsWith("</span>", StringComparison.Ordinal) ? row.Cells[^1] : "").EndsWith(origin, StringComparison.Ordinal) || origin.Length == 0 && row.Cells[^1].Contains("(Inherited from", StringComparison.Ordinal))
            {
                if (Update) origins[(row.Page, row.Cells[0])] = origin;
                else problems.Add($"{row.Page}: {name} should {(origin.Length == 0 ? "not say it is inherited" : "end with " + origin)}");
            }
            if (row.Table != "Properties") continue;
            var property = owner.Type.GetProperties(all).First(p => p.Name == parts[^1]);
            var type = Regex.Replace(row.Cells[1], @"\[`([^`]+)`\]\([^)]*\)", "$1").Replace("`", "").Trim();
            var actual = ApiModel.TypeOf(property);
            if (type != actual) problems.Add($"{row.Page}: {name} is a {actual}, not a {type}");
            // A default in words, such as "the culture's", has no code marks and is not compared.
            if (Regex.Match(row.Cells[2], @"^`(.+)`$") is not { Success: true, Groups: var groups }) continue;
            var written = groups[1].Value;
            var themed = Regex.Match(written, @"^(.+?)`? \(theme\)$") is { Success: true } match ? match.Groups[1].Value : null;
            if ((themed is null ? ApiModel.DefaultOf(owner.Type, property.Name) : ApiModel.ThemedDefaultOf(owner.Type, property.Name)) is { } value && value != "—" && written != "—" && (themed ?? written) != value)
                problems.Add($"{row.Page}: {name} starts as {value}, not {written}");
        }
        foreach (var page in origins.GroupBy(pair => pair.Key.Page))
        {
            var file = Path.Combine(Docs, "components", page.Key + ".md");
            var text = File.ReadAllText(file);
            var api = text.LastIndexOf("\n## API", StringComparison.Ordinal);
            var tables = text[api..];
            foreach (var ((_, cell), note) in page)
                tables = Regex.Replace(tables, @"(?m)^(\| " + Regex.Escape(cell.Replace("|", "\\|")) + @" \|.*?)(?: <span class=""kit-from[^|]*</span>)? \|(\r?)$", match => match.Groups[1].Value + (note.Length == 0 ? "" : " " + note) + " |" + match.Groups[2].Value);
            File.WriteAllText(file, text[..api] + tables);
        }
        Assert.True(problems.Count == 0, $"{problems.Count} rows are wrong:\n" + string.Join("\n", problems));
    }

    [AvaloniaFact]
    public void Component_pages_leave_nothing_out()
    {
        var subjects = Subjects();
        var rows = ComponentRows().ToLookup(row => row.Page);
        var missing = new List<string>();
        foreach (var page in subjects)
            foreach (var type in page.Where(type => ReferencePages.IsNamedAfter(type, page.Key)))
            {
                var text = File.ReadAllText(Path.Combine(Docs, "components", page.Key + ".md"));
                foreach (var member in type.Members.Where(member => member.Kind is "Property" or "Event" or "Method" && !member.IsProtected && !ApiModel.IsOverride(member.Info) && !ApiModel.IsGenerated(member.Info)))
                    if (!rows[page.Key].Any(row => Regex.IsMatch(row.Cells[0], $@"\b{member.Name}\b"))) missing.Add($"{page.Key}: {type.Name}.{member.Signature} [{member.Kind}, {member.Type}, {member.Summary}]");
            }
        Assert.True(missing.Count == 0, $"{missing.Count} members are missing from their component page:\n" + string.Join("\n", missing));
    }
}
