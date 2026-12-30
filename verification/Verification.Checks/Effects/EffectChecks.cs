using System.Diagnostics;
using System.Reflection;
using Avalonia.Controls;
using K = global::AvaloniaControls.Kit.Controls;

namespace AvaloniaControls.Verification.Effects;

/// <summary>
/// Checks that every public property the Kit adds to a control does something. A property passes when one
/// of its verification examples changes the picture, or when a written proof in this folder does.
/// </summary>
public static class EffectChecks
{
    public static int Run(string[] args)
    {
        var component = Option(args, "component");
        var property = Option(args, "property");
        if (Option(args, "shard") is { } shard)
        {
            var parts = shard.Split('/').Select(int.Parse).ToArray();
            return Report(Check(component, property, parts[0], parts[1], args.Contains("--proofs")), true);
        }
        // Each control needs its own window and real time to settle, so the work is shared between processes.
        var count = component is null ? Math.Clamp(Environment.ProcessorCount - 2, 1, 12) : 1;
        if (count == 1) return Report(Check(component, property, 0, 1, args.Contains("--proofs")), false);
        var clock = Stopwatch.StartNew();
        var workers = Enumerable.Range(0, count).Select(i =>
        {
            var start = new ProcessStartInfo(Environment.ProcessPath!) { RedirectStandardOutput = true, UseShellExecute = false };
            if (Path.GetFileNameWithoutExtension(Environment.ProcessPath) == "dotnet") start.ArgumentList.Add(Assembly.GetExecutingAssembly().Location);
            foreach (var arg in args.Append($"--shard={i}/{count}")) start.ArgumentList.Add(arg);
            return Process.Start(start)!;
        }).ToArray();
        var output = Task.WhenAll(workers.Select(w => w.StandardOutput.ReadToEndAsync())).Result;
        foreach (var worker in workers) worker.WaitForExit();
        var lines = output.SelectMany(o => o.Split('\n', StringSplitOptions.RemoveEmptyEntries)).Select(l => l.TrimEnd('\r')).ToArray();
        var failures = lines.Where(l => l.StartsWith("FAIL ")).Order().ToArray();
        var passed = lines.Where(l => l.StartsWith("PASSED ")).Sum(l => int.Parse(l.Split(' ')[1]));
        var crashed = workers.Count(w => w.ExitCode > 1);
        foreach (var failure in failures) Console.WriteLine(failure[5..]);
        Console.WriteLine($"{passed} properties have an effect; {failures.Length} failure(s){(crashed > 0 ? $"; {crashed} worker(s) CRASHED" : "")}, in {clock.Elapsed.TotalSeconds:0} s.");
        return failures.Length + crashed == 0 ? 0 : 1;
    }

    private static string? Option(string[] args, string name) => args.FirstOrDefault(a => a.StartsWith($"--{name}="))?.Split('=', 2)[1];

    private static int Report((int Passed, List<string> Failures) result, bool worker)
    {
        foreach (var failure in result.Failures) Console.WriteLine((worker ? "FAIL " : "") + failure);
        Console.WriteLine(worker ? $"PASSED {result.Passed}" : $"{result.Passed} properties have an effect; {result.Failures.Count} failure(s).");
        return result.Failures.Count == 0 ? 0 : 1;
    }

    /// <summary>The properties the Kit itself declares; Avalonia's own are Avalonia's to test.</summary>
    private static IEnumerable<PropertyInfo> PropertiesOf(Type type) => type
        .GetProperties(BindingFlags.Public | BindingFlags.Instance)
        .Where(p => p.DeclaringType!.Assembly == typeof(K.Button).Assembly && p.GetIndexParameters().Length == 0 && p.GetMethod?.IsPublic == true)
        .GroupBy(p => p.Name).Select(g => g.First());

    private static (int, List<string>) Check(string? component, string? property, int shard, int shards, bool proofsOnly)
    {
        var failures = new List<string>();
        var passed = 0;
        var index = 0;
        foreach (var definition in ComponentCatalog.All.Where(c => component is null || component.Split(',').Contains(c.Name)))
        {
            Picture? plain = null;
            var examples = definition.Cases().ToLookup(e => e.Property);
            foreach (var member in PropertiesOf(definition.Type).Where(p => property is null || p.Name == property))
            {
                if (index++ % shards != shard) continue;
                var name = $"{definition.Name}.{member.Name}";
                if (Exceptions.Find(definition.Name, member.Name) is not null) continue;
                string? problem;
                try
                {
                    var proof = Proofs.All.Where(p => p.Covers(definition, member.Name)).OrderByDescending(p => p.Only is not null).ThenByDescending(p => Depth(p.Owner)).FirstOrDefault();
                    if (proof is not null) problem = proof.Check(definition);
                    else if (proofsOnly) continue;
                    else if (member.SetMethod?.IsPublic != true) problem = "is read-only and has no proof that it reports anything.";
                    else problem = CheckExamples(definition, examples[member.Name], ref plain);
                }
                catch (Exception error) { if (Environment.GetEnvironmentVariable("EFFECT_TRACE") is not null) Console.WriteLine(error); problem = $"{error.GetBaseException().GetType().Name}: {error.GetBaseException().Message.ReplaceLineEndings(" ")}"; }
                if (problem is null) passed++; else failures.Add($"{name} {problem}");
            }
        }
        foreach (var type in Proofs.PartTypes.Where(t => component is null || component.Split(',').Contains(t.Name)))
        foreach (var member in type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly).Where(p => property is null || p.Name == property))
        {
            if (index++ % shards != shard) continue;
            var name = $"{type.Name}.{member.Name}";
            if (Exceptions.Find(type.Name, member.Name) is not null) continue;
            string? problem;
            try
            {
                var proof = Proofs.Parts.FirstOrDefault(p => p.Property == name);
                problem = proof is null ? "has no proof of what it does." : proof.Check(ComponentCatalog.All.First(c => c.Type == proof.Owner));
            }
            catch (Exception error) { problem = $"{error.GetBaseException().GetType().Name}: {error.GetBaseException().Message.ReplaceLineEndings(" ")}"; }
            if (problem is null) passed++; else failures.Add($"{name} {problem}");
        }
        return (passed, failures);
    }

    private static int Depth(Type type) { var depth = 0; for (var t = type; t is not null; t = t.BaseType) depth++; return depth; }

    private static string? CheckExamples(ComponentDefinition component, IEnumerable<VerificationCase> examples, ref Picture? plain)
    {
        plain ??= Shoot(component, null, null, null);
        var effect = false;
        foreach (var example in examples)
        {
            var before = Shoot(component, example, example.Apply, null);
            if (example.CreateOverride is not null) { effect |= !before.LooksLike(plain); continue; }
            var after = Shoot(component, example, null, example.Apply);
            if (!after.Matches(before, plain)) return $"{example.Id} looks different when set after load{(after.LooksLike(plain) ? " (ignored)" : before.LooksLike(plain) ? " (only works after load)" : "")}.";
            effect |= !before.LooksLike(plain);
        }
        return effect ? null : "has no visible effect in its examples and no proof of what it does.";
    }

    private static Picture Shoot(ComponentDefinition component, VerificationCase? example, Action<object>? before, Action<object>? after)
    {
        var picture = Once(400);
        return picture;
        Picture Once(int time) => (Picture)Stage.Run(example?.CreateOverride?.Invoke() ?? component.Create(), false, c => before?.Invoke(c), scene =>
        {
            Open(scene.Control);
            scene.Settle(time);
            if (after is not null) { after(scene.Control); scene.Settle(time); }
            return scene.Picture();
        })!;
    }

    // Overlays are judged while open; opening them is what their own IsOpen proof covers.
    private static void Open(object control)
    {
        if (control is K.Sheet sheet) sheet.IsOpen = true;
        if (control is K.Dialog dialog) dialog.IsOpen = true;
    }
}

/// <summary>Properties that are meant to do nothing on a given control, and why.</summary>
public static class Exceptions
{
    private static readonly (string Components, string Property, string Reason)[] All =
    [
        ("BoxPlot BubbleMap HeatMap ScatterPlot", "Values", "These charts draw Boxes, Points or Cells. Values belongs to charts with one number per category."),
        ("BoxPlot BubbleMap RadarChart", "EnableZoom", "There is no long category axis to zoom along."),
        ("BoxPlot BubbleMap RadarChart", "EnableBrushSelection", "There is no long category axis to select a part of."),
        ("PieChart", "TooltipMode", "A pie has one slice per category, so both modes describe the same slice."),
        ("DataGridCell DataGridColumnHeader", "Column", "Says which column the grid built the part for, and never changes."),
        ("DataGridCell", "Value", "Filled by the grid from the column's binding; the DataGrid proofs read the cells it draws."),
        ("DataGridGroupBoundaryPresenter", "IsFooter", "Set once in the grid's row template; the GroupHeaderTemplate and GroupFooterTemplate proofs cover both settings."),
        ("FileUploadEntry", "Name", "Given to the constructor. Every file proof reads it in the list."),
        ("FileUploadEntry", "Size", "Given to the constructor and shown through SizeText."),
        ("FileUploadEntry", "SizeText", "Written from Size, which never changes; StatusText shows it."),
        ("FileUploadEntry", "File", "The platform's file. Only a real file picker supplies one."),
        ("HierarchyNode", "Key", "Given to the constructor; every selection and expansion proof goes by it."),
        ("HierarchyNode", "Data", "Carries the application's own object. The Kit never reads it."),
        ("ToastItem", "Lifetime", "Set by the toast host when it makes the item; the host's Duration is what an app sets."),
    ];

    public static string? Find(string component, string property) =>
        All.FirstOrDefault(e => e.Property == property && e.Components.Split(' ').Contains(component)).Reason;
}
