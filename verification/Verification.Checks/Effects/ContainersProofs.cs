using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Primitives;
using Button = AvaloniaControls.Kit.Controls.Button;
using Carousel = AvaloniaControls.Kit.Controls.Carousel;
using ToolTip = Avalonia.Controls.ToolTip;

namespace AvaloniaControls.Verification.Effects;

public static partial class Proofs
{
    private static IEnumerable<Proof> Containers() =>
    [
        P<Accordion>("AllowMultiple", c => c.AllowMultiple = !c.AllowMultiple, when: s => { s.Control.Expand(0); s.Control.Expand(1); }, see: s => s.All<AccordionItem>().Count(i => i.IsExpanded)),
        P<Accordion>("IsCollapsible", c => c.IsCollapsible = false, when: s => { s.Control.Expand(0); s.Control.Collapse(0); }, see: s => s.All<AccordionItem>().Count(i => i.IsExpanded)),
        P<AccordionItem>("CollapseIcon", c => c.CollapseIcon = "✂", c => c.IsExpanded = true),
        P<AccordionItem>("ContentPadding", c => c.ContentPadding = new Thickness(60), c => c.IsExpanded = true),
        P<AccordionItem>("IsHeaderEnabled", c => c.IsHeaderEnabled = false, when: s => s.ClickPart("PART_HeaderButton"), see: s => s.Control.IsExpanded),
        P<AccordionItem>("ShowDivider", c => c.ShowDivider = !c.ShowDivider, c => c.IsExpanded = true),

        P<Alert>("ActionCommand", c => c.ActionCommand = new Notes(), c => c.ActionText = "Undo", s => s.ClickPart("PART_ActionButton"), s => Calls(s.Control.ActionCommand)),
        P<Alert>("ActionCommandParameter", c => c.ActionCommandParameter = "me", c => { c.ActionText = "Undo"; c.ActionCommand = new Notes(); }, s => s.ClickPart("PART_ActionButton"), s => Calls(s.Control.ActionCommand)),
        P<Alert>("ActionContentTemplate", c => c.ActionContentTemplate = Marked(), c => c.ActionContent = "extra", see: s => s.Text()),
        P<Alert>("AutoHideDuration", c => c.AutoHideDuration = TimeSpan.FromMilliseconds(80), when: s => s.Wait(250), see: s => s.Control.IsOpen),
        P<Alert>("CloseButtonText", c => c.CloseButtonText = "Hide this", c => c.IsClosable = true, see: s => Avalonia.Automation.AutomationProperties.GetName(s.Part("PART_CloseButton"))),
        P<Alert>("CloseOnEscape", c => c.CloseOnEscape = !c.CloseOnEscape, c => c.IsClosable = true, s => s.Focus((InputElement)s.Part("PART_CloseButton")).Press(Key.Escape), s => s.Control.IsOpen),
        P<Alert>("DismissOnAction", c => c.DismissOnAction = !c.DismissOnAction, c => c.ActionText = "Undo", s => s.ClickPart("PART_ActionButton"), s => s.Control.IsOpen),
        P<Alert>("IconTemplate", c => c.IconTemplate = Marked(), c => c.Icon = "icon", see: s => s.Text()),
        P<Alert>("IsFullWidth", c => c.IsFullWidth = true, make: () => new Alert { Content = "Saved", Presentation = AlertPresentation.Snackbar }),
        R<Alert>("LastCloseReason", c => c.LastCloseReason, s => s.Control.Close(AlertCloseReason.Timeout)),
        P<Alert>("PauseOnFocus", c => c.PauseOnFocus = !c.PauseOnFocus, c => { Hiding(c); c.IsClosable = true; }, s => { s.Focus((InputElement)s.Part("PART_CloseButton")); s.Control.RestartAutoHide(); s.Wait(700); }, s => s.Control.IsOpen),
        P<Alert>("PauseOnPointerOver", c => c.PauseOnPointerOver = !c.PauseOnPointerOver, Hiding, s => { s.Hover(s.Control); s.Control.RestartAutoHide(); s.Wait(700); }, s => s.Control.IsOpen),
        P<Alert>("PauseWhenWindowInactive", c => c.PauseWhenWindowInactive = !c.PauseWhenWindowInactive, Hiding,
            s => { s.Deactivate(); s.Control.RestartAutoHide(); s.Wait(700); s.Note(s.Control.IsOpen); }, s => s.Notes),
        P<Alert>("ResumeHideDuration", c => c.ResumeHideDuration = TimeSpan.FromMilliseconds(50), c => c.AutoHideDuration = TimeSpan.FromSeconds(3),
            s => { s.Control.PauseAutoHide(); s.Control.ResumeAutoHide(); s.Wait(400); }, s => s.Control.IsOpen),

        P<Card>("ActionsAlignment", c => c.ActionsAlignment = CardActionsAlignment.Start, c => c.Actions = Mark()),
        P<Card>("BusyContent", c => c.BusyContent = "Working on it", c => c.IsBusy = true, see: s => s.Text()),
        P<Card>("Command", c => c.Command = new Notes(), c => c.IsClickable = true, s => s.Click(s.Control), s => Calls(s.Control.Command)),
        P<Card>("CommandParameter", c => c.CommandParameter = "me", c => { c.IsClickable = true; c.Command = new Notes(); }, s => s.Click(s.Control), s => Calls(s.Control.Command)),
        P<Card>("Elevation", c => c.Elevation = 4, c => { c.Variant = CardVariant.Elevated; c.Margin = new Thickness(40); }, see: s => s.Find<Border>("PART_Root").BoxShadow.ToString()),
        P<Card>("EmptyContent", c => c.EmptyContent = "Nothing yet", c => c.Content = null, see: s => s.Text()),
        P<Card>("ExpandedContent", c => c.ExpandedContent = "More detail", c => { c.Title = "Card"; c.IsExpandable = c.IsExpanded = true; }, see: s => s.Text()),
        P<Card>("ExpandedContentTemplate", c => c.ExpandedContentTemplate = Marked(), c => { c.Title = "Card"; c.ExpandedContent = "more"; c.IsExpandable = c.IsExpanded = true; }, see: s => s.Text()),
        P<Card>("FooterTemplate", c => c.FooterTemplate = Marked(), c => c.Footer = "foot", see: s => s.Text()),
        P<Card>("HeaderTemplate", c => c.HeaderTemplate = Marked(), c => c.Header = "head", see: s => s.Text()),
        P<Card>("IconTemplate", c => c.IconTemplate = Marked(), c => { c.Title = "Card"; c.Icon = "icon"; }, see: s => s.Text()),
        P<Card>("MediaTemplate", c => c.MediaTemplate = Marked(), c => c.Media = "media", see: s => s.Text()),
        P<Card>("IsClickable", c => c.IsClickable = true, when: s => { s.Control.Click += (_, _) => s.Note("clicked"); s.Click(s.Control); }, see: s => s.Notes),
        P<Card>("IsSelectable", c => c.IsSelectable = true, when: s => s.Click(s.Control), see: s => s.Control.IsSelected),
        P<Card>("MediaPlacement", c => c.MediaPlacement = CardMediaPlacement.Left, Pictured),
        P<Card>("MediaSize", c => c.MediaSize = 150, Pictured),

        P<EmptyState>("IconSize", c => c.IconSize = 120, c => c.Icon = "icon"),
        P<EmptyState>("IconTemplate", c => c.IconTemplate = Marked(), c => c.Icon = "icon", see: s => s.Text()),
        P<Divider>("LabelAlignment", c => c.LabelAlignment = HorizontalAlignment.Right, c => c.Label = "or"),

        R<Splitter>("ActualFirstSize", c => c.ActualFirstSize, s => s.Control.FirstSize = 90),
        P<Splitter>("FirstMinSize", c => c.FirstMinSize = 120, when: s => Pull(s, s.Part("PART_Handle"), -300), see: s => s.Control.ActualFirstSize),
        P<Splitter>("SecondMinSize", c => c.SecondMinSize = 120, when: s => Pull(s, s.Part("PART_Handle"), 300), see: s => s.Control.ActualFirstSize),
        P<Splitter>("IsReadOnly", c => c.IsReadOnly = true, when: s => Pull(s, s.Part("PART_Handle"), 60), see: s => s.Control.ActualFirstSize),
        P<Splitter>("KeyboardStep", c => c.KeyboardStep = 40, when: s => s.Focus().Press(Key.Right), see: s => s.Control.ActualFirstSize),

        P<Compare>("FirstLabel", c => c.FirstLabel = "2019", see: s => s.Text()),
        P<Compare>("SecondLabel", c => c.SecondLabel = "2026", see: s => s.Text()),
        P<Compare>("First", c => c.First = Mark("first"), see: s => s.Text()),
        P<Compare>("Second", c => c.Second = Mark("second"), see: s => s.Text()),
        P<Compare>("Position", c => c.Position = .25, see: s => Math.Round(s.BoundsOf(s.Part("PART_Handle")).Center.X)),
        P<Compare>("ShowHandle", c => c.ShowHandle = !c.ShowHandle, see: s => s.Shows("PART_Grip")),
        P<Compare>("IsReadOnly", c => c.IsReadOnly = true, when: s => Pull(s, s.Part("PART_Handle"), 90), see: s => Math.Round(s.Control.Position, 2)),
        P<Compare>("KeyboardStep", c => c.KeyboardStep = .2, when: s => s.Focus().Press(Key.Right), see: s => Math.Round(s.Control.Position, 2)),
        P<Compare>("Orientation", c => c.Orientation = Orientation.Vertical),

        P<ScrollGutter>("Outset", c => c.Outset = new Thickness(-30, 10), c => c.Child = new Border { Background = Brushes.Coral, Height = 60 }),
        P<Skeleton>("Animation", c => c.Animation = SkeletonAnimation.Pulse, c => c.IsAnimated = true, s => s.Wait(500), s => s.Snap(), motion: true),
        P<Skeleton>("IsAnimated", c => c.IsAnimated = !c.IsAnimated, see: Moves, motion: true),
        P<Skeleton>("Variant", c => c.Variant = SkeletonVariant.Circular, c => { c.IsAnimated = false; c.Width = c.Height = 100; c.HorizontalAlignment = HorizontalAlignment.Left; }),

        P<Tooltip>("ShowOnFocus", c => c.ShowOnFocus = false, make: Tipped, host: Beneath, when: s => s.Focus(Target(s)), see: Shown),
        P<Tooltip>("LeaveDelay", c => c.LeaveDelay = 5000, make: Tipped, host: Beneath, when: s => { s.Hover(Target(s)); s.Wait(60); s.Leave(); s.Wait(350); }, see: Shown),
        P<Tooltip>("RecentOpenDelay", c => c.RecentOpenDelay = 0, make: () => Tipped(600), host: Beneath, when: s => { s.Control.ShowFor(Target(s)); s.Hover(Target(s)); s.Leave(); s.Wait(300); s.Hover(Target(s)); s.Wait(60); }, see: Shown),
        P<Tooltip>("TouchEnterDelay", c => c.TouchEnterDelay = 60, make: Tipped, host: Beneath, when: s => { s.TouchDown(Target(s)); s.Wait(250); }, see: Shown),
        P<Tooltip>("TouchLeaveDelay", c => c.TouchLeaveDelay = 30, c => c.TouchEnterDelay = 10, make: Tipped, host: Beneath, when: s => { s.TouchDown(Target(s)); s.Wait(80); s.TouchUp(); s.Wait(250); }, see: Shown),
        P<Tooltip>("AccessibleDescription", c => c.AccessibleDescription = "Saves the file", make: Tipped, host: Beneath, see: s => Avalonia.Automation.AutomationProperties.GetHelpText(Target(s))),

        P<Carousel>("AutoPlayInterval", c => c.AutoPlayInterval = TimeSpan.FromMilliseconds(200), c => { Pages(c); c.AutoPlay = true; }, s => s.Wait(500), s => s.Control.SelectedIndex > 0, motion: true),
        P<Carousel>("CanSelectIndex", c => c.CanSelectIndex = i => i != 1, Pages, s => s.Control.MoveNext(), s => s.Control.SelectedIndex),
        P<Carousel>("IsLooping", c => c.IsLooping = !c.IsLooping, Pages, s => s.Control.MovePrevious(), s => s.Control.SelectedIndex),
        P<Carousel>("IsPaused", c => c.IsPaused = true, c => { Pages(c); c.AutoPlay = true; }, see: s => s.Control.IsPlaying, motion: true),
        R<Carousel>("IsPlaying", c => c.IsPlaying, s => { global::AvaloniaControls.Kit.KitPreferences.SetReduceMotion(s.Window, false); s.Control.AutoPlay = true; }, Pages),

        P<SwipeActionRow>("LeadingActions", c => c.LeadingActions = Mark(), when: s => s.Control.RevealLeading(), see: s => s.Picture()),
        P<SwipeActionRow>("TrailingActions", c => c.TrailingActions = Mark(), when: s => s.Control.RevealTrailing(), see: s => s.Picture()),
        P<SwipeActionRow>("RevealSide", c => c.RevealSide = SwipeRevealSide.Trailing, c => c.TrailingActions = Mark()),
        P<SwipeActionRow>("CanRevealSide", c => c.CanRevealSide = _ => false, c => c.TrailingActions = Mark(), s => s.Control.RevealTrailing(), s => s.Control.RevealSide),

        R<PullToRefresh>("PullProgress", c => c.PullProgress > 0, s => s.Drag(s.At(s.Control, .5, .1), s.At(s.Control, .5, .1) + new Point(0, 40), release: false)),
        P<PullToRefresh>("RefreshCommand", c => c.RefreshCommand = new Notes(), when: s => s.Control.RequestRefresh(), see: s => Calls(s.Control.RefreshCommand)),
        P<PullToRefresh>("RefreshCommandParameter", c => c.RefreshCommandParameter = "me", c => c.RefreshCommand = new Notes(), s => s.Control.RequestRefresh(), s => Calls(s.Control.RefreshCommand)),
        P<PullToRefresh>("Threshold", c => c.Threshold = 200, when: s => s.Drag(s.At(s.Control, .5, .1), s.At(s.Control, .5, .1) + new Point(0, 150)), see: s => s.Control.IsRefreshing),
    ];

    private static void Hiding(Alert alert) { alert.AutoHideDuration = TimeSpan.FromMilliseconds(400); }
    private static void Pictured(Card card) => card.Media = new Border { Background = Brushes.Coral, MinHeight = 60, MinWidth = 60 };
    private static void Pages(Carousel carousel) { carousel.ItemsSource = null; carousel.Items.Clear(); foreach (var name in new[] { "One", "Two", "Three" }) carousel.Items.Add(name); carousel.Height = 160; carousel.SelectedIndex = 0; }
    private static void Pull<T>(Scene<T> scene, Visual handle, double by) where T : class => scene.Drag(scene.At(handle), scene.At(handle) + new Point(by, 0));
    private static object Moves<T>(Scene<T> scene) where T : class { var a = scene.Snap(); scene.Wait(300); return a.LooksLike(scene.Snap()) ? "still" : "moving"; }

    private static Tooltip Tipped() => Tipped(0);
    private static Tooltip Tipped(int delay) => new() { Content = "Tip", Tag = delay };

    /// <summary>A button that owns the tooltip under test.</summary>
    private static Control Beneath(Tooltip tip)
    {
        var target = new Button { Name = "Target", Content = "Target", HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        tip.AttachTo(target, (int)tip.Tag!, PlacementMode.Bottom);
        return target;
    }
    private static Button Target(Scene<Tooltip> scene) => scene.All<Button>().First(b => b.Name == "Target");
    private static object? Shown(Scene<Tooltip> scene) => ToolTip.GetIsOpen(Target(scene));
}
