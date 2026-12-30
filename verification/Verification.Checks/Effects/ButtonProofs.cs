using Avalonia.Headless;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using AvaloniaControls.Kit.Controls;
using AvaloniaControls.Kit.Primitives;
using Button = AvaloniaControls.Kit.Controls.Button;
using CheckBox = AvaloniaControls.Kit.Controls.CheckBox;
using RadioButton = AvaloniaControls.Kit.Controls.RadioButton;

namespace AvaloniaControls.Verification.Effects;

public static partial class Proofs
{
    private static IEnumerable<Proof> Buttons() =>
    [
        R<Button>("CanInvoke", c => c.CanInvoke, s => s.Control.IsLoading = true),
        P<Button>("IconPlacement", c => c.IconPlacement = IconPlacement.Right, c => c.Icon = SampleData.Icon()),
        P<Button>("IconTemplate", c => c.IconTemplate = Marked(), c => c.Icon = "icon"),
        P<Button>("IsAnimationEnabled", c => c.IsAnimationEnabled = false, c => { c.IsRippleEnabled = true; c.RippleBrush = Brushes.Lime; }, RippleOut, s => s.Notes, motion: true),
        P<Button>("IsRippleEnabled", c => c.IsRippleEnabled = true, c => c.RippleBrush = Brushes.Lime, RippleOut, s => s.Notes, motion: true),
        P<Button>("RippleBrush", c => c.RippleBrush = Brushes.Lime, c => c.IsRippleEnabled = true, RippleOut, s => s.Notes, motion: true),
        P<Button>("IsFullWidth", c => c.IsFullWidth = true, c => c.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left),
        P<Button>("LoadingContent", c => c.LoadingContent = Mark(), c => c.IsLoading = true, see: s => s.Text()),
        P<Button>("LoadingContentTemplate", c => c.LoadingContentTemplate = Marked(), c => { c.LoadingContent = "busy"; c.IsLoading = true; }, see: s => s.Text()),
        P<Button>("LoadingPlacement", c => c.LoadingPlacement = IconPlacement.Right, c => { c.LoadingProgress = 60; c.IsLoading = true; }),
        P<Button>("LoadingProgress", c => c.LoadingProgress = 60, c => c.IsLoading = true),
        P<Button>("LoadingText", c => c.LoadingText = "Saving…", c => c.IsLoading = true, see: s => s.Text()),

        P<Chip>("IconTemplate", c => c.IconTemplate = Marked(), c => c.Icon = "icon"),
        P<Chip>("IsClickable", c => c.IsClickable = !c.IsClickable, c => c.IsSelectable = true, s => s.Click(s.Control), s => s.Control.IsChecked),
        P<Chip>("IsSelectable", c => c.IsSelectable = !c.IsSelectable, when: s => s.Click(s.Control), see: s => s.Control.IsChecked),
        P<Chip>("RemoveCommand", c => c.RemoveCommand = new Notes(), c => c.IsRemovable = true, s => s.ClickPart("PART_RemoveButton"), s => Calls(s.Control.RemoveCommand)),
        P<Chip>("RemoveCommandParameter", c => c.RemoveCommandParameter = "me", c => { c.IsRemovable = true; c.RemoveCommand = new Notes(); }, s => s.ClickPart("PART_RemoveButton"), s => Calls(s.Control.RemoveCommand)),
        P<Chip>("RemoveIcon", c => c.RemoveIcon = "✂", c => c.IsRemovable = true),
        P<Chip>("RemoveIconTemplate", c => c.RemoveIconTemplate = Marked(), c => c.IsRemovable = true),

        P<CheckBox>("IsReadOnly", c => c.IsReadOnly = true, when: s => s.Click(s.Control, .05), see: s => s.Control.IsChecked),
        P<RadioButton>("IsReadOnly", c => c.IsReadOnly = true, when: s => s.Click(s.Control, .05), see: s => s.Control.IsChecked),
        P<Switch>("IsReadOnly", c => c.IsReadOnly = true, when: s => s.Focus().Press(Key.Space), see: s => s.Control.IsChecked),
        P<SegmentedControl>("IsReadOnly", c => c.IsReadOnly = true, when: s => s.Click("Second"), see: s => s.Control.SelectedIndex),
        P<SegmentedControl>("CanSelectIndex", c => c.CanSelectIndex = i => i != 1, when: s => s.Click("Second"), see: s => s.Control.SelectedIndex),

        P<Badge>("CountFormatter", c => c.CountFormatter = n => n + "!", c => { c.Content = null; c.Count = 5; }),
        P<Badge>("MaxCount", c => c.MaxCount = 9, c => { c.Content = null; c.Count = 50; }),
        P<Badge>("ShowZero", c => c.ShowZero = true, c => { c.Content = null; c.Count = 0; }),

        P<Avatar>("Initials", c => c.Initials = "ZQ", c => c.Content = null),
        P<Avatar>("ColorSeed", c => c.ColorSeed = "Someone else entirely", c => { c.Content = null; c.AutoColor = true; }),
        P<Avatar>("FallbackContentTemplate", c => c.FallbackContentTemplate = Marked(), c => { c.Content = null; c.Initials = null; c.FallbackContent = "someone"; }),
        P<Avatar>("ImageStretch", c => c.ImageStretch = Stretch.None, c => { c.Content = null; c.Diameter = 120; c.Source = SampleData.Image(); }),
        P<AvatarGroup>("SurplusFormatter", c => c.SurplusFormatter = n => n + " more"),
        P<CompositionItemsControl>("Items", c => c.Items.Insert(0, "Extra")),

        P<RipplePresenter>("RippleBrush", c => c.RippleBrush = Brushes.Magenta, make: Rippled, when: Ripple, see: s => s.Snap(), motion: true),
        P<RipplePresenter>("FallbackBrush", c => c.FallbackBrush = Brushes.Magenta, make: Rippled, when: Ripple, see: s => s.Snap(), motion: true),
        P<RipplePresenter>("CornerRadius", c => c.CornerRadius = new CornerRadius(70), c => c.RippleBrush = Brushes.Lime, make: Rippled, motion: true, when: s =>
            {
                var corner = new Rect(s.BoundsOf(s.Control).TopLeft + new Point(1, 1), new Size(9, 9)); var seen = false;
                Play(s);
                for (var i = 0; i < 25 && !seen; i++) seen = s.Snap().HasGreen(corner);
                s.Note(seen ? "reaches the corner" : "stays inside");
            }, see: s => s.Notes),

        P<SlideToConfirm>("AutoReset", c => c.AutoReset = true, when: s => { s.Control.Confirm(); s.Wait(2600); }, see: s => s.Control.IsConfirmed),
        P<SlideToConfirm>("Command", c => c.Command = new Notes(), when: s => s.Control.Confirm(), see: s => Calls(s.Control.Command)),
        P<SlideToConfirm>("CommandParameter", c => c.CommandParameter = "order", c => c.Command = new Notes(), s => s.Control.Confirm(), s => Calls(s.Control.Command)),
        P<SlideToConfirm>("ConfirmedContent", c => c.ConfirmedContent = "All done", when: s => { s.Control.Confirm(); s.Settle(); }, see: s => s.Text()),
        P<SlideToConfirm>("HoldDuration", c => c.HoldDuration = TimeSpan.FromSeconds(5), c => c.HoldDuration = TimeSpan.Zero, s => { Slide(s); s.Wait(80); }, s => s.Control.IsConfirmed),
        P<SlideToConfirm>("IsConfirmed", c => c.IsConfirmed = true),
        P<SlideToConfirm>("Size", c => c.Size = ControlSize.Large),
        R<SlideToConfirm>("Progress", c => c.Progress > .3, s => { var t = s.Part("PART_Thumb"); s.Drag(s.At(t), s.At(t) + new Point(200, 0), release: false); }),

        P<SpeedDial>("CloseOnAction", c => c.CloseOnAction = !c.CloseOnAction, Dialled, s => { s.Control.Open(); s.Settle(); s.Click(s.All<SpeedDialAction>().First()); }, s => s.Control.IsOpen),
        P<SpeedDial>("OpenIcon", c => c.OpenIcon = "✂", Dialled, s => s.Control.Open()),
        P<SpeedDial>("OpenOnFocus", c => c.OpenOnFocus = true, Dialled, s => s.Focus(s.All<Avalonia.Controls.Button>().First()), s => s.Control.IsOpen),
        P<SpeedDial>("OpenOnHover", c => c.OpenOnHover = true, Dialled, s => s.Hover(s.All<Avalonia.Controls.Button>().First()), s => s.Control.IsOpen),
    ];

    private static void Dialled(SpeedDial dial)
    {
        dial.ItemsSource = null;
        dial.Items.Clear();
        dial.Items.Add(new SpeedDialAction { Content = "Copy" });
        dial.Items.Add(new SpeedDialAction { Content = "Share" });
    }

    private static void Slide(Scene<SlideToConfirm> scene)
    {
        var thumb = scene.Part("PART_Thumb");
        scene.Drag(scene.At(thumb), scene.At(thumb) + new Point(500, 0), release: false);
    }

    /// <summary>A ripple surface needs a button around it to press.</summary>
    private static RipplePresenter Rippled()
    {
        var ripple = new RipplePresenter { Width = 200, Height = 140 };
        _ = new Border { Width = 200, Height = 140, Child = ripple };
        return ripple;
    }

    private static void Ripple(Scene<RipplePresenter> scene) { Play(scene); scene.Wait(260); }
    private static void Play(Scene<RipplePresenter> scene)
    {
        var start = typeof(RipplePresenter).GetMethods(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic)
            .First(m => m.DeclaringType == typeof(RipplePresenter) && m.Name == "Play");
        start.Invoke(scene.Control, [new Point(20, 20)]);
    }

    /// <summary>Presses the button and watches a moment for a green ripple.</summary>
    private static void RippleOut<T>(Scene<T> scene) where T : Button
    {
        var at = scene.At(scene.Control);
        scene.Down(scene.Control);
        scene.Window.MouseUp(at, MouseButton.Left);
        var seen = false;
        for (var i = 0; i < 15 && !seen; i++) seen = scene.Snap().HasGreen();
        scene.Note(seen ? "green ripple" : "no green");
    }
}
