using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using AvaloniaControls.Kit.Controls;

namespace AvaloniaControls.Verification.Effects;

public static partial class Proofs
{
    private static IEnumerable<Proof> Collections() =>
    [
        P<List>("HeaderTemplate", c => c.HeaderTemplate = Marked(), c => c.Header = "head", see: s => s.Text()),
        P<ListItem>("DividerInset", c => c.DividerInset = new Thickness(80, 0), c => c.HasDivider = true),
        P<ListItem>("HasDivider", c => c.HasDivider = true),
        P<ListItem>("LeadingContentTemplate", c => c.LeadingContentTemplate = Marked(), c => c.LeadingContent = "lead", see: s => s.Text()),
        P<ListItem>("TrailingContentTemplate", c => c.TrailingContentTemplate = Marked(), c => c.TrailingContent = "trail", see: s => s.Text()),
        P<ListItem>("ValueContentTemplate", c => c.ValueContentTemplate = Marked(), c => c.ValueContent = "value", see: s => s.Text()),

        P<SectionedList>("EmptyContent", c => c.EmptyContent = "Nothing here", c => c.Items.Clear(), see: s => s.Text()),
        P<SectionedList>("IsLoadingMore", c => c.IsLoadingMore = true),
        P<SectionedList>("LoadMoreCommand", c => c.LoadMoreCommand = new Notes(), when: s => s.Control.RequestLoadMore(), see: s => Calls(s.Control.LoadMoreCommand)),
        P<SectionedList>("LoadMoreCommandParameter", c => c.LoadMoreCommandParameter = "me", c => c.LoadMoreCommand = new Notes(), s => s.Control.RequestLoadMore(), s => Calls(s.Control.LoadMoreCommand)),
        P<SectionedList>("LoadMoreThreshold", c => c.LoadMoreThreshold = 0, c => { c.Items.Clear(); c.Items.Add(new ListSection { Header = "Long", ItemsSource = Enumerable.Range(0, 100).ToArray() }); c.Height = 300; c.LoadMoreThreshold = 400; },
            s => { s.Control.LoadMoreRequested += (_, _) => s.Note("more"); var scroll = s.Find<ScrollViewer>("PART_ScrollViewer"); scroll.Offset = new Vector(0, scroll.Extent.Height - scroll.Viewport.Height - 200); s.Settle(); }, s => s.Notes.Length > 0),

        P<TreeNode>("CanReceiveNode", c => c.CanReceiveNode = (_, _) => false, when: s => s.Note(NodeBeside(s).MoveTo(s.Control, 0)), see: s => s.Notes),
        P<TreeNode>("CanRename", c => c.CanRename = !c.CanRename, when: s => s.Note(s.Control.BeginRename()), see: s => s.Notes),
        P<TreeNode>("IsChecked", c => c.IsChecked = true, c => c.ShowCheckBox = true),
        P<TreeNode>("PropagateChecks", c => c.PropagateChecks = !c.PropagateChecks, c => { c.ShowCheckBox = true; c.IsExpanded = true; c.Items.Add(new TreeNode { Header = "Child", ShowCheckBox = true }); },
            s => s.Control.IsChecked = true, s => s.Control.Items.OfType<TreeNode>().First().IsChecked),
        P<TreeNode>("LoadChildrenAsync", c => c.LoadChildrenAsync = (_, _) => Task.FromResult<IReadOnlyList<object>>([new TreeNode { Header = "Loaded" }]), when: s => { s.Control.IsExpanded = true; s.Wait(60); }, see: s => s.Text()),
        P<TreeNode>("RenameValidator", c => c.RenameValidator = _ => "Too short", c => c.CanRename = true, s => Rename(s, "New"), s => s.Control.IsRenaming),
        P<TreeNode>("SaveLabelAsync", c => c.SaveLabelAsync = (_, _) => Task.FromResult<string?>("Refused"), c => c.CanRename = true, s => Rename(s, "New"), s => s.Control.IsRenaming),
        P<TreeNode>("Key", c => c.Key = "id-1", see: s => s.Control.Key),
        R<TreeNode>("Indent", c => c.Items.OfType<TreeNode>().FirstOrDefault()?.Indent, s => { s.Control.IsExpanded = true; s.Control.Items.Add(new TreeNode { Header = "Child" }); }),
        R<TreeNode>("IsLoading", c => c.IsLoading, s => s.Control.IsExpanded = true, c => c.LoadChildrenAsync = async (_, t) => { await Task.Delay(5000, t); return []; }),
        R<TreeNode>("LoadError", c => c.LoadError, s => { s.Control.IsExpanded = true; s.Wait(60); }, c => c.LoadChildrenAsync = (_, _) => throw new InvalidOperationException("Offline")),
        R<TreeNode>("IsRenaming", c => c.IsRenaming, s => s.Control.BeginRename(), c => c.CanRename = true),

        P<HierarchicalTree>("Model", c => c.Model = OtherTree(), see: s => s.Text()),
        P<TreeSelect>("Model", c => c.Model = OtherTree(), when: s => s.Click("Choose a node"), see: s => s.Text()),
        P<TreeSelect>("IsReadOnly", c => c.IsReadOnly = true, when: s => s.Click("Choose a node"), see: s => s.All<HierarchicalTree>().Any()),
        P<TreeSelect>("SelectionMode", c => c.SelectionMode = HierarchySelectionMode.Independent, when: s => { s.Control.Model.Select(s.Control.Model.Find("a")!, true); s.Control.Model.Select(s.Control.Model.Find("b")!, true); }, see: s => s.Control.Model.SelectedKeys.Count),

        P<PickList>("ItemTextSelector", c => c.ItemTextSelector = i => i.ToString() == "Alpha" ? "zebra" : "other", c => { c.ShowFilters = true; c.SourceFilter = "zebra"; }, see: s => s.Text()),
        P<PickList>("SourceFilter", c => c.SourceFilter = "Alp", c => c.ShowFilters = true, see: s => s.Text()),
        P<PickList>("TargetFilter", c => c.TargetFilter = "nothing", c => c.ShowFilters = true, see: s => s.Text()),
        P<PickList>("SourceItems", c => c.SourceItems = new System.Collections.ArrayList { "Kiwi" }, see: s => s.Text()),
        P<PickList>("TargetItems", c => c.TargetItems = new System.Collections.ArrayList { "Kiwi" }, see: s => s.Text()),

        P<DataPaginator>("HasNextPage", c => c.HasNextPage = true, c => { c.TotalCount = null; c.HasNextPage = false; }),
        P<DataPaginator>("PageIndex", c => c.PageIndex = 2),
        P<DataPaginator>("PageSize", c => c.PageSize = 20),
        P<DataPaginator>("PageSizes", c => { c.PageSizes.Clear(); c.PageSizes.Add(7); }, see: s => string.Join(',', s.All<ComboBox>().First().Items)),

        P<DataView>("Model", c => c.Model = new DataCollectionModel { ItemsSource = new[] { "Kiwi" } }, see: s => s.Text()),
        P<DataView>("IsReadOnly", c => c.IsReadOnly = true, when: s => s.Click(s.All<ListItem>().First()), see: s => s.Control.Model.SelectedKeys.Count),
        P<DataView>("IsMultiple", c => c.IsMultiple = true, when: s => { s.Click(s.All<ListItem>().First()); s.Click(s.All<ListItem>().ElementAt(1)); }, see: s => s.Control.Model.SelectedKeys.Count),
        P<DataView>("AutoLoadThreshold", c => c.AutoLoadThreshold = 50, c => { c.Height = 300; c.IncrementalLoading = true; c.Model = new DataCollectionModel { ItemsSource = Enumerable.Range(0, 60).Cast<object>().ToArray(), PageSize = 15 }; },
            s => { var scroll = s.Find<List>().Scroll!; scroll.Offset = new Vector(0, 10000); s.Wait(60); }, s => s.Control.Model.Items.Count),

        P<Timeline>("CanMoveTo", c => c.CanMoveTo = _ => false, Stepping, s => s.Note(s.Control.MoveTo(1)), s => s.Notes),
        P<Timeline>("CurrentIndex", c => c.CurrentIndex = 1, Stepping),
        P<Timeline>("IsInteractive", c => c.IsInteractive = true, Stepping, s => s.Click("Second"), s => s.Control.CurrentIndex),
        P<Timeline>("Orientation", c => c.Orientation = Orientation.Horizontal, Stepping, see: s => s.BoundsOf(s.Labelled("Second")).X > s.BoundsOf(s.Labelled("First")).Right),
        P<Timeline>("TimeWidth", c => c.TimeWidth = 160, TimedEvents),
        P<Timeline>("ItemSpacing", c => c.ItemSpacing = 70, see: s => s.BoundsOf(s.Labelled("Second")).Y - s.BoundsOf(s.Labelled("First")).Y),
        P<Timeline>("Alignment", c => c.Alignment = TimelineAlignment.AlternateReverse),
        R<Timeline>("CanGoBack", c => c.CanGoBack, s => s.Control.CurrentIndex = 1, Stepping),
        R<Timeline>("CanGoNext", c => c.CanGoNext, s => s.Control.CurrentIndex = 1, Stepping),

        P<TimelineItem>("HasError", c => c.HasError = true, make: () => InTimeline(t => t.Mode = TimelineMode.Stepper)),
        P<TimelineItem>("HeaderTemplate", c => c.HeaderTemplate = Marked(), c => c.Header = "head", see: s => s.Text()),
        P<TimelineItem>("ItemSpacing", c => c.ItemSpacing = 70, make: () => InTimeline(_ => { })),
        P<TimelineItem>("ShowConnectors", c => c.ShowConnectors = false, make: () => InTimeline(_ => { })),
        P<TimelineItem>("MarkerTemplate", c => c.MarkerTemplate = Marked(), c => c.Marker = "m", see: s => s.Text()),
        P<TimelineItem>("OppositeContentTemplate", c => c.OppositeContentTemplate = Marked(), c => c.OppositeContent = "side", see: s => s.Text()),
        P<TimelineItem>("TimeWidth", c => c.TimeWidth = 160, c => { c.Time = "09:00"; }),
        R<TimelineItem>("BodyMargin", c => c.BodyMargin, s => { s.Control.ItemSpacing = 70; s.Settle(); }, make: () => InTimeline(_ => { })),
        R<TimelineItem>("StepText", c => c.StepText, s => { ((Timeline)s.Control.Parent!).CurrentIndex = 1; s.Settle(); }, make: () => InTimeline(t => t.Mode = TimelineMode.Stepper)),

        R<Steps>("BackCommand", c => c.SelectedIndex, s => s.Control.BackCommand.Execute(null), c => c.SelectedIndex = 1),
        R<Steps>("NextCommand", c => c.SelectedIndex, s => s.Control.NextCommand.Execute(null)),
        R<Steps>("CanGoBack", c => c.CanGoBack, s => s.Control.Next()),
        R<Steps>("CanGoNext", c => c.CanGoNext, s => s.Control.Next()),
        R<Steps>("FurthestIndex", c => c.FurthestIndex, s => s.Control.Next()),
        P<Steps>("CanMoveTo", c => c.CanMoveTo = _ => false, when: s => s.Control.Next(), see: s => s.Control.SelectedIndex),
        P<Steps>("IsLinear", c => c.IsLinear = !c.IsLinear, when: s => s.Click(s.All<StepItem>().ElementAt(1), .1), see: s => s.Control.SelectedIndex),
        P<StepItem>("IsOptional", c => c.IsOptional = true),
        P<StepItem>("IsSkipped", c => c.IsSkipped = true),
        R<StepItem>("Number", c => c.Number, s => { var steps = (Steps)s.Control.Parent!; steps.Items.Insert(0, new StepItem { Header = "New" }); s.Settle(); }),

        R<CommandPalette>("Commands", c => c.Commands.Count, s => s.Control.Commands.RemoveAt(0)),
        R<CommandPalette>("Error", c => c.Error, s => Run(s, (_, _) => throw new InvalidOperationException("No"))),
        R<CommandPalette>("IsExecuting", c => c.IsExecuting, s => Run(s, (_, t) => Task.Delay(5000, t))),
        P<CommandPalette>("Score", c => c.Score = (e, _) => e.Label.StartsWith('S') ? 1 : 0, see: s => s.Text()),
    ];

    private static TreeNode NodeBeside(Scene<TreeNode> scene) { var other = new TreeNode { Header = "Other" }; ((Tree)scene.Control.Parent!).Items.Add(other); scene.Settle(); return other; }
    private static void Rename(Scene<TreeNode> scene, string label) { scene.Control.BeginRename(); scene.Settle(); scene.Find<TextField>().Text = label; _ = scene.Control.CommitRename(); scene.Wait(60); }
    private static HierarchyModel OtherTree() { var model = new HierarchyModel(); model.Roots.Add(new HierarchyNode("k", "Kiwi")); model.Refresh(); return model; }
    private static void Run(Scene<CommandPalette> scene, Func<object?, CancellationToken, Task> action)
    {
        var entry = new CommandEntry("x", "X", ExecuteAsync: action);
        scene.Control.Commands.Add(entry);
        _ = scene.Control.ExecuteAsync(entry);
    }
    private static void Stepping(Timeline line) { line.Mode = TimelineMode.Stepper; line.CurrentIndex = 0; }
    private static void TimedEvents(Timeline line) { foreach (var item in line.Items.OfType<TimelineItem>()) item.Time = "09:00"; }
    private static TimelineItem InTimeline(Action<Timeline> setup)
    {
        var item = new TimelineItem { Header = "First", Content = "First event" };
        var line = new Timeline { Items = { item, new TimelineItem { Header = "Second", Content = "Second event" } } };
        setup(line);
        return item;
    }
}
