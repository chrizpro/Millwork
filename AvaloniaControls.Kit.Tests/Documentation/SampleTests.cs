using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Markup.Xaml;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace AvaloniaControls.Kit.Tests.Documentation;

/// <summary>Loads every XAML sample and compiles every C# sample in the documentation, so a page cannot show code that does not work.</summary>
public class SampleTests
{
    private sealed record Sample(string Page, int Line, string Language, string Code);

    private static IEnumerable<Sample> Samples(params string[] languages)
    {
        var docs = DocumentationTests.Docs;
        foreach (var file in Directory.EnumerateFiles(docs, "*.md", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
        {
            var page = Path.GetRelativePath(docs, file).Replace('\\', '/');
            if (page.StartsWith("superpowers/", StringComparison.Ordinal) || page.Contains("node_modules", StringComparison.Ordinal)) continue;
            var text = File.ReadAllText(file).Replace("\r\n", "\n");
            foreach (Match match in Regex.Matches(text, @"^( *)```(\w+)[^\n]*\n(.*?)^\1```", RegexOptions.Multiline | RegexOptions.Singleline))
                // The signatures on a class page are written from the library, and are not samples.
                if (languages.Contains(match.Groups[2].Value) && !text[..match.Index].TrimEnd().EndsWith("::: details Declarations", StringComparison.Ordinal))
                    yield return new(page, text[..match.Index].Count(c => c == '\n') + 2, match.Groups[2].Value, match.Groups[3].Value);
        }
    }

    [AvaloniaFact]
    public void Every_xaml_sample_loads()
    {
        var failures = new List<string>();
        foreach (var sample in Samples("xml", "xaml", "axaml"))
            if (Load(sample.Code) is { } error) failures.Add($"docs/{sample.Page}:{sample.Line} {error}");
        Assert.True(failures.Count == 0, $"{failures.Count} XAML samples do not load:\n" + string.Join("\n", failures));
    }

    /// <summary>The names a sample's handlers and view models would have in the reader's own app are taken out; everything else must load as written.</summary>
    private static string? Load(string code)
    {
        code = Regex.Replace(code, @"<\?xml.*?\?>", "");
        if (Regex.IsMatch(code, "<(Project|PackageReference|ItemGroup|PropertyGroup|configuration|PackageVersion)\\b")) return null;
        code = Regex.Replace(code, "\\s(x:Class|x:DataType|x:CompileBindings|DataType)=\"[^\"]*\"", "");
        code = Regex.Replace(code, "\\sxmlns(:(?!kit|x\\b)\\w+)?=\"[^\"]*\"", "");
        code = Regex.Replace(code, "\\sxmlns:(kit|x)=\"[^\"]*\"", "");
        const string names = "xmlns=\"https://github.com/avaloniaui\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\" xmlns:kit=\"https://schemas.avaloniacontrols.dev/kit\"";
        code = Regex.Replace(code, "<local:\\w+(?:Rule|Scale)\\b[^>]*/>", "");
        // Views and controls of the reader's own stand in as an empty one.
        code = Regex.Replace(code, "<(?:views|local|vm):[\\w.]+[^>]*?(/?)>", "<ContentControl$1>");
        code = Regex.Replace(code, "</(?:views|local|vm):[\\w.]+>", "</ContentControl>");
        code = Regex.Replace(code, "\\s(?:views|local|vm):[\\w.]+=\"[^\"]*\"", "");
        code = Regex.Replace(code, "\\s\\w+=\"\\{(?:views|local|vm):[^\"]*\"", "");
        code = Regex.Replace(code, "\\sSource=\"[^\"]+\\.(?:jpg|png)\"", "").Replace("…", "");
        code = code.Replace("avares://MyApp/", "avares://AvaloniaControls.Kit.Tests/Documentation/Examples/");
        if (!code.Contains('<') || code.Contains("{x:Type local:")) return null; // ExampleTests loads the theme of a derived control.
        var root = Regex.Match(code, @"<([\w:.]+)").Groups[1].Value;
        var wrapped = root switch
        {
            "Application" => Regex.Replace(code, "<Application(?=[\\s>])", "<Application " + names),
            "Window" or "UserControl" or "ResourceDictionary" or "Styles" => new Regex($"<{root}(?=[\\s>])").Replace(code, $"<{root} {names}", 1),
            "Application.Styles" or "Application.Resources" => $"<Application {names}>{code}</Application>",
            "Style" => $"<Styles {names}>{code}</Styles>",
            "ControlTheme" or "DataTemplate" or "SolidColorBrush" or "Color" or "x:Double" or "CornerRadius" or "Thickness" or "StreamGeometry" => $"<ResourceDictionary {names}>{code}</ResourceDictionary>",
            "kit:DataGridColumn" or "kit:DataGridProgressColumn" => $"<kit:DataGrid {names}><kit:DataGrid.Columns>{code}</kit:DataGrid.Columns></kit:DataGrid>",
            _ when root.Contains('.') && root.Split('.')[0] is var owner => $"<{owner} {names}>{code}</{owner}>",
            _ => $"<StackPanel {names}>{code}</StackPanel>",
        };
        for (var attempt = 0; attempt < 12; attempt++)
        {
            try { _ = AvaloniaRuntimeXamlLoader.Load(new RuntimeXamlLoaderDocument(wrapped), new RuntimeXamlLoaderConfiguration { LocalAssembly = typeof(SampleTests).Assembly }); return null; }
            catch (Exception error)
            {
                var message = error.GetBaseException().Message.Split('\n')[0];
                if (Regex.Match(message, @"(?:event|Unable to find suitable setter or adder for property) (\w+).*(?:EventHandler|event|System\.String)") is { Success: true } handler && Regex.IsMatch(wrapped, $"\\s{handler.Groups[1].Value}=\"On\\w+\""))
                { wrapped = Regex.Replace(wrapped, $"\\s{handler.Groups[1].Value}=\"On\\w+\"", ""); continue; }
                return message;
            }
        }
        return "too many event handlers";
    }

    /// <summary>Types that samples use as if they were in the reader's own app, or in a package the page names.</summary>
    private static readonly HashSet<string> ReaderTypes =
    [
        "App", "Assert", "AvaloniaFact", "ObservableObject", "ObservableProperty", "RelayCommand",
        "Customer", "Department", "EditorViewModel", "IAccounts", "Order", "OrderDetailViewModel", "Person", "ProfileViewModel",
        "Project", "ProjectDetailViewModel", "Router", "SavingDialog", "Settings", "ZipCodeRule", "Luhn", "ZipCodes",
        // Members of the reader's own view.
        "BackButton", "EmailField", "RootPanel", "SettingsForm", "ViewModel",
    ];

    [AvaloniaFact]
    public void Every_csharp_sample_uses_members_that_exist()
    {
        var references = AppDomain.CurrentDomain.GetAssemblies().Where(assembly => !assembly.IsDynamic && assembly.Location.Length > 0)
            .Concat(Directory.EnumerateFiles(AppContext.BaseDirectory, "*.dll").Where(path => Path.GetFileName(path).StartsWith("Avalonia", StringComparison.Ordinal)).Select(System.Reflection.Assembly.LoadFrom))
            .Select(assembly => assembly.Location).Distinct().Select(path => MetadataReference.CreateFromFile(path)).ToArray();
        var known = references.Select(reference => reference.Display!).Where(path => Path.GetFileName(path) is { } file && file.StartsWith("Avalonia", StringComparison.Ordinal) && !file.Contains("Tests", StringComparison.Ordinal))
            .SelectMany(path => System.Reflection.Assembly.LoadFrom(path).GetExportedTypes()).Select(type => type.Name.Split('`')[0]).ToHashSet();
        var failures = new List<string>();
        foreach (var sample in Samples("csharp", "cs"))
        {
            if (Regex.IsMatch(sample.Code, @"\Apublic [^{;()]*\z")) continue; // The declaration at the top of a class page.
            // Controls that the page's own XAML names.
            var named = Regex.Matches(File.ReadAllText(Path.Combine(DocumentationTests.Docs, sample.Page)), "\\s(?:x:)?Name=\"(\\w+)\"").Select(match => match.Groups[1].Value).ToHashSet();
            var hasUsings = Regex.IsMatch(sample.Code, @"^using [\w.]+;", RegexOptions.Multiline);
            foreach (var error in Compile(sample.Code, references).Where(d => d.Severity == DiagnosticSeverity.Error))
            {
                var message = error.GetMessage();
                if (error.Id is "CS0103" or "CS0246")
                {
                    // A name the sample does not define. A variable or method of the reader's own is fine. A type has to be one
                    // of the stand-ins below, so that a page cannot show a class the library does not have.
                    var name = Regex.Match(message, @"'(\w+)").Groups[1].Value;
                    var isType = error.Id == "CS0246" || Regex.IsMatch(sample.Code, $@"(?<![\w.]){name}\.");
                    if (known.Contains(name) && !ReaderTypes.Contains(name)) { if (!hasUsings) continue; message = $"'{name}' needs a using directive in this sample."; }
                    else if (!char.IsUpper(name[0]) || !isType || named.Contains(name) || typeof(MyApp.CustomerPicker).Assembly.GetType($"MyApp.{name}") is not null || ReaderTypes.Contains(name.EndsWith("Attribute", StringComparison.Ordinal) ? name[..^9] : name)) continue;
                }
                else if (error.Id is "CS8795" or "CS0305" or "CS0759" or "CS1109" or "CS0751") continue; // Partial members and nesting that the wrapping class causes.
                failures.Add($"docs/{sample.Page}:{sample.Line + error.Location.GetMappedLineSpan().StartLinePosition.Line} {error.Id} {message}");
            }
        }
        Assert.True(failures.Count == 0, $"{failures.Count} C# samples do not compile:\n" + string.Join("\n", failures));
    }

    private static IEnumerable<Diagnostic> Compile(string code, MetadataReference[] references)
    {
        code = code.Replace(".UsePlatformDetect()", ""); // From Avalonia.Desktop, which the tests do not reference.
        var usings = Regex.IsMatch(code, @"^using [\w.]+;", RegexOptions.Multiline) ? "" :
            "using Avalonia; using Avalonia.Layout; using Avalonia.Media; using Avalonia.Data; using Avalonia.Input; using Avalonia.Interactivity; using AvaloniaControls.Kit; using AvaloniaControls.Kit.Adaptive; using AvaloniaControls.Kit.Controls; using AvaloniaControls.Kit.Primitives; using AvaloniaControls.Kit.Text; using AvaloniaControls.Kit.Validation; using AvaloniaControls.Inspector; ";
        const string implicitUsings = "using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Net.Http; using System.Threading; using System.Threading.Tasks; ";
        var member = Regex.IsMatch(code, @"^\s*(protected|private) (override|virtual|async|void|static|readonly)?|^public \w+\(", RegexOptions.Multiline) && !Regex.IsMatch(code, @"^\s*(public |internal )?(sealed |abstract |static |partial )*(class|record|struct) ", RegexOptions.Multiline);
        var lead = implicitUsings + usings;
        var body = member ? (string.Join("\n", Regex.Matches(code, @"^using .*;$", RegexOptions.Multiline)) + " class " + (Regex.Match(code, @"^public (\w+)\(", RegexOptions.Multiline) is { Success: true } constructor ? constructor.Groups[1].Value : "Sample") + " : Avalonia.Controls.UserControl { " + Regex.Replace(code, @"^using .*;$", "", RegexOptions.Multiline) + "\n}").Replace("\n class", " class") : code;
        var tree = CSharpSyntaxTree.ParseText(lead + "\n#line 1\n" + body, new CSharpParseOptions(LanguageVersion.Latest, kind: SourceCodeKind.Script));
        return CSharpCompilation.CreateScriptCompilation("Sample", tree, references, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true, nullableContextOptions: NullableContextOptions.Enable)).GetDiagnostics();
    }
}
