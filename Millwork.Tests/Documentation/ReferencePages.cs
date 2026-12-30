using System.Text;
using System.Text.RegularExpressions;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Millwork.Tests.Documentation;

/// <summary>
/// Writes the class pages under docs/csharp from the assembly and its XML comments. The tables, the inheritance line and
/// the links are generated; examples, remarks and any section with a heading of its own are written by hand and kept.
/// The pages follow the reference on Microsoft Learn: one alphabetical table for each kind of member, where a member
/// that comes from a base class says so. Those of Millwork's own base classes are written into the page. Those of
/// Avalonia's are the same on a hundred pages, so they are written once, to <see cref="InheritedFile"/>, and the site
/// merges them into the tables when it is built (docs/.vitepress/inheritedMembers.ts).
/// </summary>
internal static partial class ReferencePages
{
    private static readonly string[] Order = ["Examples", "Remarks", "*", "Constructors", "Fields", "Properties", "Attached properties", "Methods", "Events", "Notes to inheritors", "Template parts", "Used by", "See also"];
    private static readonly HashSet<string> Generated = ["Constructors", "Fields", "Members", "Properties", "Attached properties", "Methods", "Events", "Notes to inheritors", "Inherited members", "Used by"];

    public static string InheritedFile => Path.Combine(DocumentationTests.Docs, ".vitepress", "inheritedMembers.json");

    /// <summary>The component page of each type that is not named after one.</summary>
    private static readonly Dictionary<string, string> ComponentPages = new()
    {
        ["AvatarGroup"] = "composition-helpers", ["BadgeDecorator"] = "composition-helpers", ["ButtonGroup"] = "composition-helpers", ["CompositionItemsControl"] = "composition-helpers",
        ["BottomNavigationLabelPolicy"] = "bottom-navigation", ["BoxPlotItem"] = "box-plot", ["BubbleMapPoint"] = "bubble-map", ["ChartPoint"] = "scatter-plot", ["HeatMapCell"] = "heat-map",
        ["ChartAxis"] = "composed-chart", ["ChartItemEventArgs"] = "line-chart", ["ChartLegend"] = "line-chart", ["ChartReferenceLine"] = "line-chart", ["ChartRegionEventArgs"] = "line-chart",
        ["ChartSeriesKind"] = "composed-chart", ["ChartTooltipMode"] = "line-chart", ["CategoryChartBase"] = "line-chart", ["TrendChartBase"] = "line-chart",
        ["ColumnFilter"] = "data-grid", ["ColumnFilterEditor"] = "data-grid", ["FilterChoice"] = "data-grid", ["FilterJoin"] = "data-grid", ["FilterOperator"] = "data-grid", ["FilterRule"] = "data-grid", ["FilterValue"] = "data-grid", ["FilterValueKind"] = "data-grid",
        ["DataGridCellAddress"] = "data-grid", ["DataGridColumnState"] = "data-grid", ["DataGridPage"] = "data-grid", ["DataGridQuery"] = "data-grid", ["DataGridQueryFilter"] = "data-grid", ["DataGridQuerySort"] = "data-grid", ["DataGridRowDraft"] = "data-grid", ["DataGridViewState"] = "data-grid", ["DataGridRowControl"] = "data-grid",
        ["RecordEditor"] = "data-grid", ["EditSession<T>"] = "data-grid", ["IEditSession"] = "data-grid",
        ["CommandEntry"] = "command-palette", ["CommandEntryEventArgs"] = "command-palette", ["DataCollectionModel"] = "data-view",
        ["DateRange"] = "temporal-ranges", ["DateRangeField"] = "temporal-ranges", ["DateTimeRange"] = "temporal-ranges", ["DateTimeRangeField"] = "temporal-ranges", ["TimeRange"] = "temporal-ranges", ["TimeRangeField"] = "temporal-ranges",
        ["HierarchicalTree"] = "tree-select", ["HierarchyModel"] = "tree-select", ["HierarchyNode"] = "tree-select", ["HierarchyNodeEventArgs"] = "tree-select", ["HierarchyRow"] = "tree-select", ["HierarchySelectionMode"] = "tree-select",
        ["AlertClosingEventArgs"] = "alert", ["DialogCloseReason"] = "dialog", ["SheetCloseReason"] = "sheet", ["FileRejectionReason"] = "file-upload", ["ToastDismissReason"] = "toast-host",
        ["InputChangeSource"] = "date-time-field", ["PickerShortcut<T>"] = "date-time-field", ["PickerValueEventArgs<T>"] = "date-time-field", ["SelectionValidationEventArgs"] = "date-time-field", ["SelectionValidationReason"] = "date-time-field", ["TimeChoice"] = "time-field",
        ["LogarithmicSliderScale"] = "slider", ["ISliderScale"] = "slider", ["SliderMark"] = "slider", ["SliderMarksPresenter"] = "slider", ["SliderRange"] = "slider", ["SliderTrackMode"] = "slider", ["SliderValueLabelMode"] = "slider",
        ["MarkdownEdit"] = "rich-text-editor", ["NavigationDrawerMode"] = "navigation-drawer", ["NavigationOperation"] = "navigation-stack", ["NavigationDiagnostics"] = "navigation-stack",
        ["OverflowButtonVisibility"] = "tabs", ["PageIndicatorMode"] = "page-indicator", ["PickListDirection"] = "pick-list", ["PopoverPresenter"] = "popover", ["SkeletonAnimation"] = "skeleton", ["TagsInput"] = "autocomplete", ["TimelineAlignment"] = "timeline",
        ["AccordionItem"] = "accordion", ["ActionSheetItem"] = "action-sheet", ["AlertDialog"] = "dialog", ["BottomNavigationItem"] = "bottom-navigation", ["BreadcrumbItem"] = "breadcrumb", ["ColorField"] = "color-picker", ["ColorPalette"] = "color-picker", ["ColorSpectrum"] = "color-picker", ["ColorSwatch"] = "color-picker", ["ColorTrack"] = "color-picker", ["DataGridCell"] = "data-grid", ["DataGridColumnHeader"] = "data-grid", ["DataGridRow"] = "data-grid", ["DialFace"] = "dial", ["DialGauge"] = "dial", ["KnobFace"] = "knob", ["ListItem"] = "list", ["ListSection"] = "sectioned-list", ["MenuFlyoutPresenter"] = "context-menu", ["MenuItem"] = "context-menu", ["SegmentedControlItem"] = "segmented-control", ["SpeedDialAction"] = "speed-dial", ["StepItem"] = "steps", ["Tab"] = "tabs", ["TimelineItem"] = "timeline", ["ToastItem"] = "toast-host", ["TreeNode"] = "tree",
    };

    public static string Slug(string name) => Words().Replace(name.Split('<')[0], "-").ToLowerInvariant();

    [GeneratedRegex("(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])")]
    private static partial Regex Words();

    /// <summary>Whether a component page is named after a type: `check-box` and `checkbox` both are after CheckBox.</summary>
    public static bool IsNamedAfter(ApiType type, string page) => Slug(type.Name).Replace("-", "") == page.Replace("-", "");

    /// <summary>The component page that covers a type, or null.</summary>
    public static string? ComponentPage(ApiType type) => ComponentPages.GetValueOrDefault(type.Name) ?? ComponentPageNames.Value.FirstOrDefault(page => IsNamedAfter(type, page));

    private static readonly Lazy<string[]> ComponentPageNames = new(() => Directory.EnumerateFiles(Path.Combine(DocumentationTests.Docs, "components"), "*.md").Select(file => Path.GetFileNameWithoutExtension(file)!).ToArray());

    /// <summary>The page for a type, keeping what was written by hand in the current one.</summary>
    public static string Render(ApiType type, string? current, Func<string, bool> componentExists)
    {
        var (intro, sections) = Split(current);
        var page = new StringBuilder();
        page.Append("# ").Append(type.Name.Replace("<", "&lt;").Replace(">", "&gt;")).Append(' ').Append(KindOf(type.Type)).Append("\n\n");
        page.Append(intro.Length > 0 ? intro : Prose(type.Summary)).Append("\n\n");
        page.Append("**Namespace:** `").Append(type.Type.Namespace).Append("`  \n**Assembly:** `Millwork.dll`\n\n");
        page.Append("```csharp\n").Append(Declaration(type.Type)).Append("\n```\n\n");
        var facts = new List<string>();
        if (Chain(type.Type) is { Length: > 0 } chain) facts.Add("**Inheritance:** " + chain);
        var derived = ApiModel.Types.Where(other => BaseOf(other.Type) == type.Type).Select(LinkTo).ToArray();
        if (derived.Length > 0) facts.Add("**Derived:** " + string.Join(", ", derived));
        if (Interfaces(type.Type).ToArray() is { Length: > 0 } interfaces) facts.Add("**Implements:** " + string.Join(", ", interfaces.Select(Link)));
        if (facts.Count > 0) page.Append(string.Join("  \n", facts)).Append('\n');

        if (type.Remarks.Length > 0 && !sections.ContainsKey("Remarks")) sections["Remarks"] = Prose(type.Remarks);
        foreach (var name in Generated) sections.Remove(name);
        var ours = MillworkBases(type.Type).ToArray();
        var members = ApiModel.Declared(type.Type).Select(member => (Member: member, From: (Type?)null)).ToList();
        var seen = members.Select(pair => ApiModel.Key(pair.Member)).ToHashSet();
        foreach (var parent in ours)
            members.AddRange(ApiModel.Declared(parent).Where(m => IsInherited(m) && seen.Add(ApiModel.Key(m))).Select(m => (m, (Type?)parent)));

        void Table(string section, string header, IEnumerable<string> rows, string after = "")
        {
            var lines = rows.ToArray();
            if (lines.Length > 0) sections[section] = header + "\n" + Regex.Replace(header, "[^|]+", " --- ") + "\n" + string.Join("\n", lines) + after;
        }
        IEnumerable<string> Rows(string kind) => members.Where(pair => pair.Member.Kind == kind).OrderBy(pair => pair.Member.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(pair => pair.Member.Signature.Length).Select(pair => Row(pair.From is null ? type : ApiModel.Of(pair.From), pair.Member, pair.From));
        // The table names a method the way .NET does, by its parameter types. This is where their names and defaults are.
        string Signatures(params string[] kinds)
        {
            var own = members.Where(pair => pair.From is null && kinds.Contains(pair.Member.Kind)).Select(pair => pair.Member).ToArray();
            return own.All(m => ((System.Reflection.MethodBase)m.Info).GetParameters().Length == 0) ? ""
                : "\n\n::: details Declarations\n```csharp\n" + string.Join("\n", own.OrderBy(m => m.Name, StringComparer.OrdinalIgnoreCase).ThenBy(m => m.Signature.Length).Select(ApiModel.Declaration)) + "\n```\n:::";
        }

        Table("Constructors", Headers["Constructor"], Rows("Constructor"), Signatures("Constructor"));
        Table("Fields", type.Type.IsEnum ? "| Name | Value | Description |" : Headers["Field"], type.Type.IsEnum ? type.Of("Value").Select(m => $"| `{m.Name}` | {m.Type} | {Text(m.Summary)} |") : Rows("Field"));
        Table("Properties", Headers["Property"], Rows("Property"));
        Table("Attached properties", Headers["Property"], members.Where(pair => IsAttached(pair.Member)).OrderBy(pair => pair.Member.Name, StringComparer.OrdinalIgnoreCase).Select(pair => AttachedRow(type, pair.Member)));
        Table("Methods", Headers["Method"], Rows("Method"), Signatures("Method"));
        Table("Events", Headers["Event"], Rows("Event"));
        if (type.Type is { IsClass: true, IsSealed: false })
        {
            var hooks = members.Select(pair => pair.Member).Where(IsHook).OrderBy(m => m.Name, StringComparer.OrdinalIgnoreCase).ToArray();
            if (hooks.Length > 0) sections["Notes to inheritors"] = Hooks(hooks);
        }

        var used = ApiModel.Types.Where(other => other.Type != type.Type)
            .SelectMany(other => other.Members.Where(m => m.Kind == "Property" && !m.IsProtected && !ApiModel.IsOverride(m.Info) && Mentions(((System.Reflection.PropertyInfo)m.Info).PropertyType, type.Type)).Select(m => $"- [`{other.Name}.{m.Name}`](/csharp/{Slug(other.Name)})"))
            .ToArray();
        if (used.Length > 0) sections["Used by"] = string.Join("\n", used);
        sections["See also"] = SeeAlso(type, sections.GetValueOrDefault("See also"), componentExists);

        if (OutsideBase(type.Type) is { } outside) page.Append("\n<!-- inherits ").Append(FileKey(outside)).Append(" -->\n");
        foreach (var name in Order)
            foreach (var section in name == "*" ? sections.Keys.Where(key => !Order.Contains(key)).ToArray() : sections.ContainsKey(name) ? [name] : [])
                page.Append("\n## ").Append(section).Append("\n\n").Append(sections[section].Trim('\n')).Append('\n');
        return page.ToString();
    }

    private static readonly Dictionary<string, string> Headers = new()
    {
        ["Constructor"] = "| Name | Description |", ["Field"] = "| Name | Type | Description |", ["Property"] = "| Name | Type | Description |",
        ["Method"] = "| Name | Returns | Description |", ["Event"] = "| Name | Event data | Description |",
    };

    /// <summary>A member's line in its table.</summary>
    private static string Row(ApiType owner, ApiMember m, Type? from)
    {
        var name = $"`{Cell(ApiModel.ShortSignature(m))}`" + Tag(m);
        var text = m.Kind switch
        {
            "Constructor" => m.Summary.Length > 0 ? m.Summary : $"Creates a `{owner.Name.Split('<')[0]}`.",
            "Field" => m.Name.EndsWith("Property", StringComparison.Ordinal) ? $"Identifies the `{m.Name[..^8]}` property." : m.Summary,
            "Property" when owner.Type.Assembly == typeof(Millwork.Controls.Button).Assembly => Property(owner, m),
            "Property" when owner.Type == typeof(System.ComponentModel.CancelEventArgs) => "Whether to stop the change. Set it to `true` in a handler.",
            _ => m.Summary,
        };
        var description = Text(text) + (from is null ? "" : " " + From(from));
        return m.Kind switch
        {
            "Constructor" => $"| {name} | {description.Trim()} |",
            "Field" => $"| {name} | `{Cell(m.Type)}` | {description.Trim()} |",
            _ => $"| {name} | {TypeCell(m.Type)} | {description.Trim()} |",
        };
    }

    private static string Tag(ApiMember member) =>
        (member.IsStatic && member.Kind is "Method" or "Property" && member.IsStatic ? " <span class=\"millwork-access\">static</span>" : "") + (member.IsProtected ? " <span class=\"millwork-access\">protected</span>" : "");

    private static string From(Type type) => $"<span class=\"millwork-from{(IsMillwork(type) ? "" : " millwork-from--avalonia")}\">(Inherited from {Link(type)})</span>";

    /// <summary>What a member's description ends with when the member comes from a base class of <paramref name="type"/>, and nothing otherwise.</summary>
    public static string InheritedNote(Type type, System.Reflection.MemberInfo member)
    {
        var declaring = member switch
        {
            System.Reflection.PropertyInfo { GetMethod: { } get } => get.GetBaseDefinition().DeclaringType!,
            System.Reflection.MethodInfo method => method.GetBaseDefinition().DeclaringType!,
            _ => member.DeclaringType!,
        };
        return declaring == type || !declaring.IsAssignableFrom(type) ? "" : From(declaring);
    }

    /// <summary>Every member of Millwork there is to override, by the class that introduces it.</summary>
    public static string RenderOverridable(string current)
    {
        var intro = current.Replace("\r\n", "\n").Split("\n<!-- generated -->\n")[0].TrimEnd();
        var page = new StringBuilder(intro).Append("\n\n<!-- generated -->\n");
        foreach (var type in ApiModel.Types.Where(type => type.Type is { IsClass: true, IsSealed: false }))
        {
            var hooks = ApiModel.Declared(type.Type).Where(IsHook).OrderBy(m => m.Name, StringComparer.OrdinalIgnoreCase).ToArray();
            if (hooks.Length == 0) continue;
            page.Append($"\n### {type.Name.Replace("<", "&lt;").Replace(">", "&gt;")}\n\n");
            var derived = ApiModel.Types.Where(other => other != type && type.Type.IsAssignableFrom(other.Type)).Select(LinkTo).ToArray();
            page.Append(LinkTo(type)).Append(derived.Length > 0 ? ", and what derives from it: " + string.Join(", ", derived) + "." : ".").Append("\n\n| Member | What the base does |\n| --- | --- |\n").Append(HookRows(hooks)).Append('\n');
        }
        return page.ToString();
    }

    private static bool IsMillwork(Type type) => type.Assembly == typeof(Millwork.Controls.Button).Assembly;

    /// <summary>Whether a base class passes a member on. Its constructors stay behind, and nobody calls its static methods through another class.</summary>
    private static bool IsInherited(ApiMember member) => member.Kind != "Constructor" && !(member.IsStatic && member.Kind == "Method") && !IsAttached(member);

    private static bool IsAttached(ApiMember member) => member.Info is System.Reflection.FieldInfo { FieldType: { IsGenericType: true } field } && field.GetGenericTypeDefinition() == typeof(Avalonia.AttachedProperty<>);

    private static string AttachedRow(ApiType type, ApiMember field)
    {
        var name = field.Name[..^8];
        var text = new[] { field.Summary }.Concat(type.Members.Where(m => m.Kind == "Method" && (m.Name == "Set" + name || m.Name == "Get" + name)).OrderByDescending(m => m.Name).Select(m => m.Summary)).FirstOrDefault(summary => summary.Length > 0) ?? "";
        return $"| `{name}` | {TypeCell(field.Type["AttachedProperty<".Length..^1])} | {Text(text)} |";
    }

    /// <summary>Whether a member is there to be overridden.</summary>
    private static bool IsHook(ApiMember member) => member.Info is System.Reflection.MethodInfo { IsVirtual: true, IsFinal: false } method && IsMillwork(method.DeclaringType!) && !method.DeclaringType!.IsInterface
        || member.Info is System.Reflection.PropertyInfo { GetMethod: { IsVirtual: true, IsFinal: false } get } && IsMillwork(get.DeclaringType!);

    private static string Hooks(ApiMember[] hooks) =>
        "Override these to change what the control does. Call the base method unless you mean to replace it.\n\n| Member | What the base does |\n| --- | --- |\n" + HookRows(hooks);

    private static string HookRows(ApiMember[] hooks) =>
        string.Join("\n", hooks.Select(m => $"| `{Cell(m.Info is System.Reflection.MethodInfo ? $"{m.Type} {m.Signature}" : $"{m.Type} {m.Name}")}` | {Text(m.Summary)}{(m.Info is System.Reflection.MethodInfo { IsAbstract: true } or System.Reflection.PropertyInfo { GetMethod.IsAbstract: true } ? " You have to override it." : "")} |"));

    /// <summary>The Millwork classes a type derives from, nearest first.</summary>
    private static IEnumerable<Type> MillworkBases(Type type)
    {
        for (var parent = BaseOf(type); parent is not null && IsMillwork(parent); parent = BaseOf(parent)) yield return parent;
    }

    /// <summary>The first class above a type that is not Millwork's.</summary>
    private static Type? OutsideBase(Type type)
    {
        var parent = BaseOf(type);
        while (parent is not null && IsMillwork(parent)) parent = BaseOf(parent);
        return parent is null || parent == typeof(object) || type.IsEnum || type.IsValueType || type.IsInterface ? null : parent;
    }

    private static string FileKey(Type type) => (type.IsGenericType ? type.GetGenericTypeDefinition() : type).FullName!;

    /// <summary>The members of every Avalonia class Millwork derives from, as finished table rows.</summary>
    public static string RenderInherited()
    {
        var types = new SortedDictionary<string, object>(StringComparer.Ordinal);
        foreach (var start in ApiModel.Types.Select(type => OutsideBase(type.Type)).OfType<Type>())
            for (var parent = start; parent is not null && parent != typeof(object); parent = BaseOf(parent))
            {
                if (types.ContainsKey(FileKey(parent))) break;
                var owner = ApiModel.Of(parent);
                var tables = new SortedDictionary<string, string[]>(StringComparer.Ordinal);
                foreach (var (kind, heading) in new[] { ("Field", "Fields"), ("Property", "Properties"), ("Method", "Methods"), ("Event", "Events") })
                    if (ApiModel.Declared(parent).Where(m => m.Kind == kind && IsInherited(m)).OrderBy(m => m.Name, StringComparer.OrdinalIgnoreCase).Select(m => Row(owner, m, parent)).ToArray() is { Length: > 0 } rows)
                        tables[heading] = rows;
                types[FileKey(parent)] = new { @base = BaseOf(parent) is { } next && next != typeof(object) ? FileKey(next) : null, tables };
            }
        return System.Text.Json.JsonSerializer.Serialize(types, new System.Text.Json.JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }).Replace("\r\n", "\n") + "\n";
    }

    /// <summary>The namespace's list of types.</summary>
    public static string RenderNamespace(string name, string current)
    {
        var intro = Split(current).Intro;
        var page = new StringBuilder($"# {name} Namespace\n\n{intro}\n");
        var types = ApiModel.Types.Where(type => type.Type.Namespace == name).ToArray();
        void List(string heading, Func<ApiType, bool> belongs)
        {
            var rows = types.Where(belongs).Select(type => $"| {LinkTo(type)} | {Text(type.Summary)} |").ToArray();
            if (rows.Length > 0) page.Append($"\n## {heading}\n\n| Name | Description |\n| --- | --- |\n").Append(string.Join("\n", rows)).Append('\n');
        }
        List("Classes", type => type.Type.IsClass);
        List("Structs", type => type.Type.IsValueType && !type.Type.IsEnum);
        List("Interfaces", type => type.Type.IsInterface);
        List("Enums", type => type.Type.IsEnum);
        return page.ToString();
    }

    private static bool Mentions(Type used, Type type) => used == type || (Nullable.GetUnderlyingType(used) ?? used) is var plain && (plain == type || plain.IsGenericType && plain.GetGenericArguments().Any(argument => Mentions(argument, type)) || plain.IsGenericType && type.IsGenericTypeDefinition && plain.GetGenericTypeDefinition() == type);

    private static string Property(ApiType type, ApiMember member)
    {
        var text = member.Summary;
        if (!member.CanWrite && !type.Type.IsValueType && !type.Type.IsInterface && IsBindable(type, member)) text = text.TrimEnd() + " Read-only.";
        if (member.IsProtected || !member.CanWrite || member.IsStatic || text.Contains("default", StringComparison.OrdinalIgnoreCase)) return text;
        return ApiModel.DefaultOf(type.Type, member.Name) is { } value and not ("null" or "false" or "0" or "—" or "empty" or "NaN") ? $"{text} The default is `{value}`." : text;
    }

    private static bool IsBindable(ApiType type, ApiMember member) => type.Members.Any(field => field.Kind == "Field" && field.Name == member.Name + "Property");

    private static string SeeAlso(ApiType type, string? current, Func<string, bool> componentExists)
    {
        var links = new List<string>();
        foreach (Match match in Regex.Matches(current ?? "", @"\[[^\]]+\]\([^)]+\)")) if (!match.Value.Contains("/csharp/namespaces/")) links.Add(match.Value);
        var slug = ComponentPages.GetValueOrDefault(type.Name) ?? Slug(type.Name);
        if (componentExists(slug) && !links.Any(link => link.Contains($"/components/{slug})", StringComparison.Ordinal))) links.Insert(0, $"[{Title(slug)} component](/components/{slug})");
        links.Add($"[{type.Type.Namespace} namespace](/csharp/namespaces/{type.Type.Namespace!.Split('.')[^1].ToLowerInvariant()})");
        return string.Join("\n", links.Select(link => "- " + link));
    }

    private static string Title(string slug) => string.Concat(slug.Split('-').Select(word => char.ToUpperInvariant(word[0]) + word[1..]));

    private static string KindOf(Type type) => type.IsEnum ? "Enum" : type.IsInterface ? "Interface" : type.IsValueType ? "Struct" : typeof(Delegate).IsAssignableFrom(type) ? "Delegate" : IsRecord(type) ? "Record" : "Class";
    private static bool IsRecord(Type type) => type.GetMethod("<Clone>$") is not null;

    private static string Declaration(Type type)
    {
        var name = ApiModel.NameOf(type);
        if (type.IsEnum) return "public enum " + name;
        if (type.IsInterface) return "public interface " + name;
        if (type.IsValueType) return "public readonly record struct " + name;
        var modifiers = type is { IsAbstract: true, IsSealed: true } ? "static " : type.IsAbstract ? "abstract " : type.IsSealed ? "sealed " : "";
        var parent = BaseOf(type);
        var bases = new List<string>();
        if (parent is not null && parent != typeof(object)) bases.Add(parent.Name == type.Name ? parent.FullName! : ApiModel.NameOf(parent));
        bases.AddRange(Interfaces(type).Select(ApiModel.NameOf));
        return $"public {modifiers}{(IsRecord(type) ? "record" : "class")} {name}" + (bases.Count > 0 ? " : " + string.Join(", ", bases) : "");
    }

    /// <summary>The interfaces a type adds to those of its base class.</summary>
    private static IEnumerable<Type> Interfaces(Type type) => type.IsEnum || type.IsValueType || type.IsInterface ? [] : (type.GetInterfaces().Except(type.BaseType?.GetInterfaces() ?? []).Where(i => i.IsPublic && !i.Name.StartsWith("IEquatable", StringComparison.Ordinal) && !type.GetInterfaces().Any(other => other != i && i.IsAssignableFrom(other)))).OrderBy(ApiModel.NameOf, StringComparer.Ordinal);

    private static Type? BaseOf(Type type)
    {
        var parent = type.BaseType;
        while (parent is { IsPublic: false }) parent = parent.BaseType;
        return parent is { IsGenericType: true } && parent.Assembly == type.Assembly ? parent.GetGenericTypeDefinition() : parent;
    }

    private static string Chain(Type type)
    {
        var names = new List<string>();
        for (var current = type; current is not null; current = BaseOf(current)) names.Insert(0, Link(current));
        return names.Count > 1 ? string.Join(" → ", names) : "";
    }

    private static string LinkTo(ApiType type) => $"[{type.Name.Replace("<", "&lt;").Replace(">", "&gt;")}](/csharp/{Slug(type.Name)})";

    private static string Link(Type type)
    {
        if (ApiModel.Types.FirstOrDefault(known => known.Type == type) is { } ours) return LinkTo(ours);
        var name = ApiModel.Find(type.Name) is null ? ApiModel.NameOf(type) : type.FullName!;
        if (type == typeof(object)) name = "Object";
        name = name.Replace("<", "&lt;").Replace(">", "&gt;");
        var full = (type.IsGenericType ? type.GetGenericTypeDefinition() : type).FullName!;
        return type.Namespace!.StartsWith("Avalonia", StringComparison.Ordinal)
            ? $"[{name}](https://api-docs.avaloniaui.net/docs/T_{full.Replace('.', '_').Replace('`', '_')})"
            : $"[{name}](https://learn.microsoft.com/dotnet/api/{full.ToLowerInvariant().Replace('`', '-')})";
    }

    private static string TypeCell(string name)
    {
        var plain = name.TrimEnd('?');
        if (ApiModel.Find(plain) is { } ours) return $"[`{plain}`](/csharp/{Slug(ours.Name)})" + (plain == name ? "" : "`?`");
        // PickerValueEventArgs<DateTimeOffset> is on the page of PickerValueEventArgs<T>.
        if (plain.Contains('<') && ApiModel.Types.FirstOrDefault(type => type.Type.IsGenericType && type.Name.Split('<')[0] == plain.Split('<')[0]) is { } open)
            return $"[`{Cell(plain)}`](/csharp/{Slug(open.Name)})" + (plain == name ? "" : "`?`");
        return "`" + Cell(name) + "`";
    }

    private static string Cell(string text) => text.Replace("|", "\\|");

    /// <summary>Text for a table: one line, with the characters Markdown would read as markup escaped outside code.</summary>
    private static string Text(string text) => Prose(text).Replace("|", "\\|");

    private static string Prose(string text) => string.Join("`", text.Split('`').Select((part, index) => index % 2 == 1 ? part : part.Replace("<", "&lt;").Replace("{{", "{ {")));

    private static (string Intro, Dictionary<string, string> Sections) Split(string? page)
    {
        var sections = new Dictionary<string, string>();
        if (page is null) return ("", sections);
        var lines = page.Replace("\r\n", "\n").Split('\n');
        var fence = false;
        var name = "";
        var body = new StringBuilder();
        void Close() { if (body.ToString().Trim('\n') is { Length: > 0 } text || name.Length > 0) sections[name] = body.ToString().Trim('\n'); body.Clear(); }
        foreach (var line in lines)
        {
            if (line.StartsWith("```", StringComparison.Ordinal)) fence = !fence;
            if (!fence && line.StartsWith("## ", StringComparison.Ordinal)) { Close(); name = line[3..].Trim(); continue; }
            body.Append(line).Append('\n');
        }
        Close();
        var head = sections.Remove("", out var start) ? start : "";
        var intro = Regex.Match(head, @"\A# [^\n]*\n(.*?)(?=\n\*\*Namespace:|\z)", RegexOptions.Singleline).Groups[1].Value.Trim('\n', ' ');
        return (Regex.IsMatch(intro, @"\AProvides [a-z .]+\z") ? "" : intro, sections);
    }
}
