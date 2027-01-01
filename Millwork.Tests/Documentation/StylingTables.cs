using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Avalonia.Controls.Metadata;
using Millwork.Controls;

namespace Millwork.Tests.Documentation;

/// <summary>
/// Writes the states and theme resources at the end of every component page: the states from the classes, and where each
/// resource is used from the control themes themselves.
/// </summary>
internal static partial class StylingTables
{
    public const string Marker = "<!-- styling-tables: written from the control themes by the documentation tests (UPDATE_DOCS=1) -->";
    private static readonly string Themes = Path.Combine(DocumentationTests.Docs, "..", "Millwork", "Themes");

    /// <param name="State">The states in the selector, the control's and the part's.</param>
    /// <param name="Own">The control's own states only.</param>
    private sealed record Usage(string Resource, string Property, string Part, string State, string Own);

    private static readonly Dictionary<string, XElement> ControlThemes = Directory
        .EnumerateFiles(Path.Combine(Themes, "Controls"), "*.axaml").Order(StringComparer.Ordinal)
        .SelectMany(file => XDocument.Load(file).Descendants().Where(element => element.Name.LocalName == "ControlTheme"))
        .GroupBy(Key).ToDictionary(group => group.Key, group => group.First());

    /// <summary>Every key the theme defines, so a page cannot name a resource that does not exist.</summary>
    public static readonly HashSet<string> Resources = Directory.EnumerateFiles(Themes, "*.axaml", SearchOption.AllDirectories)
        .SelectMany(file => XDocument.Load(file).Descendants()).SelectMany(element => element.Attributes())
        .Where(attribute => attribute.Name.LocalName == "Key").Select(attribute => attribute.Value).ToHashSet();

    private static string Key(XElement theme) => TypeName().Match(theme.Attributes().First(attribute => attribute.Name.LocalName == "Key").Value) is { Success: true } match
        ? match.Groups[1].Value : theme.Attributes().First(attribute => attribute.Name.LocalName == "Key").Value;

    [GeneratedRegex(@"\{x:Type \w+:(\w+)\}")] private static partial Regex TypeName();
    [GeneratedRegex(@"\{DynamicResource (Millwork\w+)\}")] private static partial Regex Dynamic();
    [GeneratedRegex(@"\{TemplateBinding (\w+)")] private static partial Regex Bound();
    [GeneratedRegex("(?<=[a-z0-9])(?=[A-Z])")] private static partial Regex Words();

    /// <summary>The generated end of a page's Styling section.</summary>
    public static string Render(string page)
    {
        var types = ApiModel.Types.Where(type => !type.Type.IsAbstract && typeof(Avalonia.StyledElement).IsAssignableFrom(type.Type) && ReferencePages.ComponentPage(type) == page)
            .OrderBy(type => !ReferencePages.IsNamedAfter(type, page)).ThenBy(type => type.Name, StringComparer.Ordinal).Select(type => type.Type).ToArray();
        var text = new StringBuilder(Marker).Append('\n');
        // A type adds only what the one it derives from does not say already on this page.
        bool Repeats(Type type) => types.Any(other => other != type && other.IsAssignableFrom(type));
        var states = types.SelectMany(type => States(type).Where(row => !Repeats(type) || !types.Where(other => other != type && other.IsAssignableFrom(type)).SelectMany(States).Any(known => known.Names.SequenceEqual(row.Names))).Select(row => (Type: type, row.Names, row.Meaning))).ToArray();
        if (states.Length > 0)
        {
            text.Append("\n#### States\n\n| State | When |\n| --- | --- |\n");
            foreach (var (type, names, meaning) in states)
                text.Append("| ").Append(string.Join(", ", names.Select(name => $"`{(types.Length > 1 ? Plain(type) : "")}{name}`"))).Append(" | ").Append(meaning).Append(" |\n");
        }
        var usages = types.Where(type => !Repeats(type) || ControlThemes.ContainsKey(Plain(type))).SelectMany(type => ThemeOf(type).Select(usage => (Type: type, Usage: usage))).ToArray();
        var coded = types.SelectMany(type => Coded(type)).Distinct().ToArray();
        var resources = usages.Select(usage => usage.Usage.Resource).Concat(coded.Select(item => item.Resource)).Distinct().OrderBy(name => !name.StartsWith("MillworkBrush", StringComparison.Ordinal)).ThenBy(name => name, StringComparer.Ordinal).ToArray();
        if (resources.Length > 0)
        {
            text.Append("\n#### Theme resources\n\n| Resource | Where it is used |\n| --- | --- |\n");
            foreach (var resource in resources)
            {
                var phrases = usages.Where(item => item.Usage.Resource == resource)
                    .GroupBy(item => (Owner: types.Length > 1 ? Plain(item.Type) : "", item.Usage.Property, item.Usage.Part))
                    .Select(group => Phrase(group.Key.Owner, group.Key.Property, group.Key.Part, group.Select(item => item.Usage.State).Distinct().ToArray()))
                    .Concat(coded.Where(item => item.Resource == resource).Select(item => item.Where)).Distinct().ToArray();
                var shown = string.Join("; ", phrases.Take(4)) + (phrases.Length > 4 ? $"; and {phrases.Length - 4} more" : "");
                text.Append($"| `{resource}` | {char.ToUpperInvariant(shown[0])}{shown[1..]}. |\n");
            }
        }
        return states.Length + resources.Length == 0 ? "" : text.ToString().TrimEnd('\n') + "\n";
    }

    private static string Plain(Type type) => type.Name.Split('`')[0];

    private static string Phrase(string owner, string property, string part, string[] states)
    {
        var where = property switch
        {
            "Background" => "background", "Foreground" => "text", "BorderBrush" => "border", "CornerRadius" => "corners", "FontSize" => "text size", "BoxShadow" => "shadow",
            "CaretBrush" => "text cursor", "SelectionBrush" => "selected text", "Stroke" => "line", "BorderThickness" => "border thickness", "MinHeight" => "minimum height", "TouchMinHeight" => "minimum height for a finger", "TouchMinWidth" => "minimum width for a finger", "MinWidth" => "minimum width",
            _ => Words().Replace(property.Split('.')[^1], " ").ToLowerInvariant(),
        };
        if (part.Length > 0) where += " of the " + part;
        var named = states.Where(state => state.Length > 0).ToArray();
        // Used in the control's ordinary state too: the special states add nothing.
        var always = named.Length < states.Length || named.Length == 0;
        if (always && owner.Length == 0) return where;
        return where + (part.Length > 0 || owner.Length == 0 ? " in " : " of ") + (always ? $"`{owner}`"
            : string.Join(", ", named.Take(3).Select(state => $"`{owner}{state}`")) + (named.Length > 3 ? $" and {named.Length - 3} more states" : ""));
    }

    private static List<Usage> ThemeOf(Type type)
    {
        var usages = new List<Usage>();
        for (Type? current = type; current is not null && current.Assembly == typeof(Card).Assembly; current = current.BaseType)
        {
            if (!ControlThemes.TryGetValue(Plain(current), out var theme)) continue;
            while (theme is not null)
            {
                Walk(theme, "", "", "", usages);
                var based = theme.Attribute("BasedOn")?.Value ?? "";
                var next = TypeName().Match(based) is { Success: true } match ? match.Groups[1].Value : Regex.Match(based, @"StaticResource (\w+)\}").Groups[1].Value;
                theme = next.Length > 0 && ControlThemes.TryGetValue(next, out var parent) && parent != theme ? parent : null;
            }
            break;
        }
        return usages;
    }

    private static void Walk(XElement element, string part, string state, string control, List<Usage> found)
    {
        var name = element.Name.LocalName;
        if (name is "Transitions" or "ControlTheme" && element.Parent is not null && found.Count > 0 && part.Length > 0) return;
        if (name == "Style" && element.Attribute("Selector")?.Value is { } selector)
        {
            foreach (var option in SplitSelector(Regex.Replace(selector, @":not\([^)]*\)", "")))
            {
                var words = option.Replace("/template/", " ").Split([' ', '>'], StringSplitOptions.RemoveEmptyEntries);
                if (words.Length == 0) continue;
                static string StatesOf(string selector) => string.Concat(Regex.Matches(selector, @":[a-z][a-z0-9-]*(?![a-z0-9-]*\()").Select(match => match.Value));
                var root = control + (words[0].StartsWith('^') || words[0].Contains('|') ? StatesOf(words[0]) : "");
                var target = part;
                var states = state + string.Concat(words.Select(StatesOf));
                if (words.Length > 1) target = PartName(Regex.Match(words[^1], "[#.](?:PART_)?([\\w-]+)").Groups[1].Value, Regex.Match(words[^1], @"^(?:\w+\|)?(\w+)").Groups[1].Value);
                foreach (var child in element.Elements()) Walk(child, target, states, root, found);
            }
            return;
        }
        if (name == "Setter")
        {
            var property = element.Attribute("Property")?.Value ?? "";
            if (property == "Template") { foreach (var child in element.Elements()) Walk(child, "", state, control, found); return; }
            if (property is "Transitions" or "Theme") return;
            foreach (var value in element.DescendantsAndSelf().SelectMany(item => item.Attributes()))
                foreach (Match match in Dynamic().Matches(value.Value)) Add(match.Groups[1].Value, property, part, state);
            return;
        }
        var own = name is "ControlTheme" or "ControlTemplate" or "Setter" || name.Contains('.') ? part
            : PartName((element.Attribute("Name") ?? element.Attributes().FirstOrDefault(attribute => attribute.Name.LocalName == "Name"))?.Value.Replace("PART_", "") ?? "", name, element);
        foreach (var attribute in element.Attributes())
            if (attribute.Name.LocalName != "Theme") foreach (Match match in Dynamic().Matches(attribute.Value)) Add(match.Groups[1].Value, attribute.Name.LocalName, own, state);
        foreach (var child in element.Elements()) Walk(child, own, state, control, found);

        void Add(string resource, string property, string target, string states)
        {
            if (Resources.Contains(resource) && !resource.StartsWith("MillworkMotion", StringComparison.Ordinal)) found.Add(new(resource, property, target, states, control));
        }
    }

    private static IEnumerable<string> SplitSelector(string selector)
    {
        var depth = 0; var start = 0;
        for (var index = 0; index < selector.Length; index++)
        {
            if (selector[index] == '(') depth++;
            else if (selector[index] == ')') depth--;
            else if (selector[index] == ',' && depth == 0) { yield return selector[start..index]; start = index + 1; }
        }
        yield return selector[start..];
    }

    private static string PartName(string part, string type, XElement? element = null)
    {
        if (part == "Root") return "";
        if (part.Length > 0) return Words().Replace(part, " ").Replace('-', ' ').ToLowerInvariant();
        // A presenter without a name is known by what it shows.
        if (element is not null && (element.Attribute("Text") ?? element.Attribute("Content"))?.Value is { } shown && Bound().Match(shown) is { Success: true } match) return Words().Replace(match.Groups[1].Value, " ").ToLowerInvariant();
        return type switch { "ContentPresenter" => "content", "TextBlock" => "text", "Border" or "Panel" or "Grid" or "StackPanel" or "DockPanel" => "frame", "Path" or "PathIcon" => "icon", _ => Words().Replace(type, " ").ToLowerInvariant() };
    }

    /// <summary>The states of a control, with the values of one property on one row.</summary>
    private static IEnumerable<(string[] Names, string Meaning)> States(Type type)
    {
        var declared = new List<string>();
        for (Type? current = type; current is not null && current.Assembly == typeof(Card).Assembly; current = current.BaseType)
            foreach (var attribute in current.GetCustomAttributes<PseudoClassesAttribute>(false)) declared.AddRange(attribute.PseudoClasses);
        // States the theme reacts to that the class does not declare, apart from Avalonia's own.
        declared.AddRange(ThemeOf(type).SelectMany(usage => usage.Own.Split(':', StringSplitOptions.RemoveEmptyEntries)).Select(name => ":" + name)
            .Except([":pointerover", ":pressed", ":disabled", ":focus", ":focus-visible", ":focus-within", ":selected", ":checked", ":unchecked", ":indeterminate", ":nth-child", ":is", ":dropdownopen", ":empty", ":flyout-open"]));
        var states = declared.Distinct().Order(StringComparer.Ordinal).ToArray();
        return states.Select(state => (State: state, Meaning: Meaning(type, state))).GroupBy(row => row.Meaning).Select(group => (group.Select(row => row.State).ToArray(), group.Key));
    }

    public static readonly List<string> Unexplained = [];

    private static string Meaning(Type type, string state)
    {
        for (Type? current = type; current is not null; current = current.BaseType)
            if (Meanings.TryGetValue(Plain(current) + state, out var specific)) return specific;
        var pascal = string.Concat(state[1..].Split('-').Select(word => char.ToUpperInvariant(word[0]) + word[1..]));
        foreach (var property in type.GetProperties().Where(property => property.PropertyType.IsEnum && property.PropertyType.Assembly == typeof(Card).Assembly || property.Name == "Orientation"))
            foreach (var value in Enum.GetNames(property.PropertyType))
                if (value == pascal || pascal == property.Name + value || pascal == "Field" + value && property.Name == "Variant" || pascal == "Media" + value && property.Name == "MediaPlacement")
                    return property.Name == "Size" ? "`Size` has this value." : $"`{property.Name}` has this value.";
        if (Meanings.TryGetValue(state, out var general)) return general;
        if (type.GetProperty("Is" + pascal)?.PropertyType == typeof(bool)) return $"`Is{pascal}` is true.";
        if (pascal.StartsWith("Has", StringComparison.Ordinal) && type.GetProperty(pascal[3..]) is not null) return $"`{pascal[3..]}` is set.";
        if (pascal.StartsWith("No", StringComparison.Ordinal) && type.GetProperty("Show" + pascal[2..]) is not null) return $"`Show{pascal[2..]}` is false.";
        if (type.GetProperty(pascal)?.PropertyType == typeof(bool)) return $"`{pascal}` is true.";
        Unexplained.Add(Plain(type) + state);
        return "?";
    }

    private static readonly Dictionary<string, string> Meanings = new()
    {
        [":width-compact"] = "The window is 600 wide or less.",
        [":width-medium"] = "The window is between 600 and 1024 wide.",
        [":width-expanded"] = "The window is wider than 1024.",
        [":touch"] = "The last input was a finger.",
        [":pointer"] = "The last input was a mouse or a pen.",
        [":dragging"] = "Someone is dragging it.",
        [":error"] = "`ErrorText` is set.",
        [":has-helper"] = "`HelperText` or `ErrorText` is set.",
        [":readonly"] = "`IsReadOnly` is true.",
        [":clearable"] = "`IsClearable` is true and there is something to clear.",
        [":dismissible"] = "`IsDismissible` and `ShowCloseButton` are both true.",
        [":elev-0"] = "`Elevation` has this value.",
        [":elev-1"] = "`Elevation` has this value.",
        [":elev-2"] = "`Elevation` has this value.",
        [":elev-3"] = "`Elevation` has this value.",
        [":elev-4"] = "`Elevation` has this value.",
        ["Alert:closed"] = "`IsOpen` is false.",
        ["Alert:custom-action"] = "`ActionContent` is set.",
        ["Alert:custom-icon"] = "`Icon` is set.",
        ["Alert:has-action"] = "`ActionText` is set.",
        ["Avatar:has-fallback"] = "`FallbackContent` is set.",
        ["Avatar:has-status"] = "`Status` is anything but `None`.",
        ["Avatar:tone-1"] = "`AutoColor` picked this one of its colors.",
        ["Avatar:tone-2"] = "`AutoColor` picked this one of its colors.",
        ["Avatar:tone-3"] = "`AutoColor` picked this one of its colors.",
        ["Avatar:tone-4"] = "`AutoColor` picked this one of its colors.",
        ["Badge:hidden"] = "`IsInvisible` is true, or the count is zero and `ShowZero` is false.",
        ["Button:custom-background"] = "`Background` is not the one of the theme.",
        ["Button:custom-loading"] = "`LoadingContent` is set.",
        ["Button:icon-only"] = "There is an icon and no content.",
        ["Button:icon-right"] = "`IconPlacement` is `Right`.",
        ["Button:no-animation"] = "`IsAnimationEnabled` is false.",
        ["Card:empty"] = "There is no content and it is not loading.",
        ["Card:has-header"] = "`Header`, `Title`, `Subtitle` or `Icon` is set.",
        ["Card:busy"] = "`IsBusy` is true.",
        ["DataGrid:empty"] = "There are no rows to show.",
        ["DataGrid:paged"] = "`PageSize` is more than zero.",
        ["Dialog:full-screen"] = "`IsFullScreen` is true, or `Size` is `Full`.",
        ["Dropdown:has-value"] = "Something is selected.",
        ["EmptyState:has-action"] = "`Content` or `ActionText` is set.",
        ["FileUpload:drag-over"] = "Files are held over it and can be dropped.",
        ["FileUpload:has-files"] = "At least one file is listed.",
        ["OtpField:complete"] = "Every cell is filled.",
        ["OtpField:error"] = "`HasError` is true.",
        ["StepItem:error"] = "`HasError` is true.",
        ["TimelineItem:error"] = "`HasError` is true, in a stepper.",
        ["DataGridCell:active-cell"] = "It is the cell the keyboard is on.",
        ["DataGridCell:cell-selected"] = "It is in the selected range of cells.",
        ["MenuItem:open"] = "Its submenu is open.",
        ["MenuItem:separator"] = "It is a separator line, written as a header of `-`.",
        ["Slider:track-inverted"] = "`TrackMode` is `Inverted`.",
        ["PickList:reorderable"] = "`CanReorder` is true.",
        ["SpeedDial:at-left"] = "It is at the left (`HorizontalAlignment`) and opens up or down.",
        ["SpeedDialAction:at-left"] = "The dial is at the left, so the label comes after the round button.",
        ["DataGridCell:row-control"] = "It holds the checkbox or the radio button that selects the row.",
        ["DataGridCell:row-expander"] = "It holds the arrow that opens the details of the row.",
        ["DataGridColumnHeader:grip-left"] = "The column stays at the right, so it is resized by its left edge.",
        ["Progress:custom-stroke"] = "`StrokeThickness` is set.",
        ["Progress:custom-track"] = "`TrackBrush` is set.",
        ["Steps:stacked"] = "The steps are vertical and too narrow for the content beside them, so it is below them.",
        ["TreeNode:checkable"] = "`ShowCheckBox` is true.",
        ["TreeNode:load-failed"] = "`LoadError` is set.",
        ["Progress:animated"] = "`IsAnimationEnabled` is true and motion is not reduced.",
        ["Progress:has-header"] = "A bar has a `Label` or shows its value.",
        ["Progress:spinning"] = "A ring is indeterminate and animating.",
        ["PullToRefresh:pulling"] = "The content is pulled down.",
        ["PickList:stacked"] = "The control is less than 480 wide, so its lists are under each other.",
        ["RichTextEditor:stacked"] = "The editor and the preview are above each other, because there is no room side by side.",
        ["RichTextEditor:toolbar"] = "The toolbar is shown and has tools.",
        ["SearchBar:search"] = "Always. It tells a search bar from a text field.",
        ["Skeleton:animated"] = "The wave animation is on and motion is not reduced.",
        ["SlideToConfirm:holding"] = "The handle is held at the end until `HoldDuration` has passed.",
        ["Slider:value-tooltip"] = "`ShowValueTooltip` is true.",
        ["SpeedDial:horizontal"] = "`Direction` is `Left` or `Right`.",
        ["Splitter:collapsed"] = "Either pane is collapsed.",
        ["StepItem:complete"] = "The step is done.",
        ["StepItem:locked"] = "The steps are linear and this one is not reachable yet.",
        ["Steps:first-step"] = "The first step is selected.",
        ["Steps:last-step"] = "The last step is selected.",
        ["TextArea:multiline"] = "Always. It tells a text area from a text field.",
        [":over-limit"] = "The text is as long as `MaxLength` allows.",
        [":reveal-button"] = "It is a password field and `ShowRevealButton` is true.",
        [":revealed"] = "It is a password field and the password is shown.",
        [":show-count"] = "`ShowCharacterCount` is true.",
        ["AccordionItem:no-indicator"] = "`ShowExpandIcon` is false.",
        ["BreadcrumbItem:collapsed"] = "It is folded into the button that shows the hidden items.",
        ["BreadcrumbItem:first"] = "It is the first item.",
        ["Button:loading-right"] = "`LoadingPlacement` is `Right`.",
        ["Button:loading-text"] = "`LoadingText` is set.",
        ["Carousel:arrows"] = "`ShowArrows` is true.",
        ["Carousel:autoplay"] = "`AutoPlay` is true.",
        ["DataGridCell:divided"] = "The grid draws lines between columns.",
        ["DataGridColumnHeader:asc"] = "The rows are sorted by this column.",
        ["DataGridColumnHeader:desc"] = "The rows are sorted by this column.",
        ["DataGridColumnHeader:divided"] = "The grid draws lines between columns.",
        ["DataGridColumnHeader:resizable"] = "The column can be resized.",
        ["DataGridColumnHeader:sortable"] = "The column can be sorted.",
        ["DataGridRow:alt"] = "It is every other row, when the grid shades them.",
        ["DataGridRow:lines"] = "The grid draws lines between rows.",
        ["DataGridRow:small"] = "The grid's `Size` has this value.",
        ["DataGridRow:large"] = "The grid's `Size` has this value.",
        ["ListItem:custom-value"] = "`ValueContent` is set.",
        ["ListItem:divided"] = "A line is drawn under it.",
        ["ListItem:has-leading"] = "There is something before the text.",
        ["ListItem:has-supporting"] = "There is a second line of text.",
        ["ListItem:has-trailing"] = "There is something after the text.",
        ["ListItem:no-gutters"] = "`DisableGutters` is true.",
        ["Switch:state-content"] = "`OnContent` or `OffContent` is set.",
        ["Progress:show-center"] = "A ring shows its value in the middle.",
        ["SegmentedControlItem:small"] = "The segmented control's `Size` has this value.",
        ["SegmentedControlItem:medium"] = "The segmented control's `Size` has this value.",
        ["SegmentedControlItem:large"] = "The segmented control's `Size` has this value.",
        ["SegmentedControlItem:outlined"] = "The segmented control's `Variant` is `Outlined`.",
        ["Slider:origin-offset"] = "The fill does not start at the beginning, because `Origin` is `Center` or `End`.",
        ["SpeedDialAction:labeled"] = "It has a label beside it.",
        ["StepItem:current"] = "It is the selected step.",
        ["StepItem:last"] = "It is the last step.",
        ["StepItem:upcoming"] = "It comes after the selected step and has not been reached.",
        ["Tab:strip-bottom"] = "The tabs' `TabStripPlacement` has this value.",
        ["Tab:strip-left"] = "The tabs' `TabStripPlacement` has this value.",
        ["Tab:strip-right"] = "The tabs' `TabStripPlacement` has this value.",
        ["TimelineItem:completed"] = "The timeline is a stepper and the item is before, at or after the current step.",
        ["TimelineItem:current"] = "The timeline is a stepper and the item is before, at or after the current step.",
        ["TimelineItem:upcoming"] = "The timeline is a stepper and the item is before, at or after the current step.",
        ["TimelineItem:horizontal"] = "The timeline is a stepper that runs across.",
        ["TimelineItem:interactive"] = "The item can be pressed.",
        ["TimelineItem:last"] = "It is the last item.",
        ["TimelineItem:stepper"] = "The timeline's `Mode` is `Stepper`.",
        ["TimelineItem:timed"] = "The timeline has a column for times.",
        ["ToastItem:has-action"] = "The toast has an action.",
        ["Tooltip:arrow"] = "`ShowArrow` is true.",
        ["TopAppBar:has-navigation"] = "`NavigationContent` is set.",
    };

    /// <summary>What a control draws or composes in code, where the themes have nothing to read.</summary>
    private static IEnumerable<(string Resource, string Where)> Coded(Type type)
    {
        bool Is<T>() => typeof(T).IsAssignableFrom(type);
        const string danger = "MillworkBrushDanger", foreground = "MillworkBrushForeground", info = "MillworkBrushInfo", muted = "MillworkBrushForegroundMuted", outline = "MillworkBrushOutline", outlineStrong = "MillworkBrushOutlineStrong",
            primary = "MillworkBrushPrimary", raised = "MillworkBrushSurfaceRaised", subtle = "MillworkBrushPrimarySubtle", success = "MillworkBrushSuccess", surface = "MillworkBrushSurface", sunken = "MillworkBrushSurfaceSunken", variant = "MillworkBrushSurfaceVariant", warning = "MillworkBrushWarning";
        if (Is<CategoryChartBase>() || Is<PieChart>())
        {
            var one = Is<PieChart>() ? "slice" : "series";
            yield return (primary, Is<PieChart>() ? "the first slice, unless `Accent` or `Palette` is set" : "the first series, unless `Accent` or the series' `Brush` is set");
            yield return (success, $"the second {one}");
            yield return (warning, $"the third {one}");
            yield return (danger, $"the fourth {one}");
            yield return (info, $"the fifth {one}; after it the colors start again");
        }
        else if (Is<HeatMap>()) yield return (primary, "the cells with the highest values, unless `HighBrush` or `Accent` is set");
        else if (Is<ChartBase>()) yield return (primary, "the marks, unless `Accent` is set");
        if (Is<HeatMap>()) yield return (subtle, "the cells with the lowest values, unless `LowBrush` is set");
        else if (Is<AreaChart>() || Is<BoxPlot>()) yield return (subtle, "the soft fill, when none is set");
        if (Is<PieChart>()) yield return (surface, "the line between slices, unless `SliceOutline` is set");
        if (Is<ScatterPlot>()) yield return (subtle, "the outline of a marker, unless `MarkerOutline` is set");
        if (Is<BubbleMap>()) yield return (surface, "the outline of a bubble, unless `BubbleOutline` is set");
        if (Is<CartesianChartBase>() && !Is<RadarChart>()) yield return (outline, "grid lines, unless `GridLineBrush` is set");
        if (Is<CartesianChartBase>()) yield return (muted, "axis labels");
        if (Is<DateRangeField>() || Is<TimeRangeField>() || Is<DateTimeRangeField>() || Is<TreeSelect>() || Is<Autocomplete>()) yield return ("MillworkBrushDangerText", "the error message under the field");
        if (Is<TreeSelect>() || Is<Autocomplete>())
        {
            yield return (raised, "background of the popup");
            yield return (outline, "border of the popup");
        }
        if (Is<TreeSelect>()) yield return (muted, "the placeholder, and nodes that cannot be selected");
        if (Is<HierarchicalTree>()) { yield return (primary, "the name of the selected node"); yield return (muted, "nodes that cannot be selected"); }
        if (Is<TreeSelect>() || Is<HierarchicalTree>()) yield return (foreground, "the names of the nodes");
        if (Is<AvatarGroup>()) yield return (surface, "the ring that keeps overlapping avatars apart");
        if (Is<MeterGroup>())
        {
            yield return (primary, "the first item, unless it has a `Brush`");
            yield return (success, "the second item"); yield return (warning, "the third item"); yield return (danger, "the fourth item"); yield return (info, "the fifth item");
            yield return (muted, "the values in the legend"); yield return (variant, "the empty part of the bar");
        }
        if (Is<PageIndicator>()) { yield return (primary, "the current page"); yield return (outlineStrong, "the other pages"); }
        if (Is<Rating>()) { yield return (primary, "filled stars"); yield return (outlineStrong, "empty stars"); }
        if (Is<DataGrid>()) yield return (sunken, "background of the summary rows");
    }
}
