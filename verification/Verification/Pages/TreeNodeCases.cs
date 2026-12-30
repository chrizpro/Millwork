// Editable consumer examples for Millwork.Controls.TreeNode.
// Generated once from the installed NuGet API. Regeneration overwrites this file.
#nullable enable
#pragma warning disable CS0618, CS8625, CS8600, CS8601, CS8602, CS8603, CS8604
using Avalonia;
using Avalonia.Controls;
using Millwork.Verification;
namespace Millwork.Verification.Pages;
public static class TreeNodeCases
{
    public static object Create()
    {
        var control = new global::Millwork.Controls.TreeNode();
        SampleSetup.Initialize(control);
        return control;
    }
    public static IEnumerable<VerificationCase> Cases()
    {
        yield return new("Default", "Default", "Scenario", "Interact with the seeded default control. Verify appearance, keyboard focus, and pointer/touch behavior.", "SampleSetup.Initialize(control);", _ => { }, o => o);

        // TreeNode.CanReceiveNode
        yield return new(
            "CanReceiveNode/0", "CanReceiveNode", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CanReceiveNode = (arg0, arg1) =\u003E false;",
            o => { ((global::Millwork.Controls.TreeNode)o).CanReceiveNode = (arg0, arg1) => false; },
            o => ((global::Millwork.Controls.TreeNode)o).CanReceiveNode);

        // TreeNode.CanReceiveNode
        yield return new(
            "CanReceiveNode/1", "CanReceiveNode", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CanReceiveNode = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).CanReceiveNode = null; },
            o => ((global::Millwork.Controls.TreeNode)o).CanReceiveNode);

        // TreeNode.CanRename
        yield return new(
            "CanRename/0", "CanRename", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CanRename = true;",
            o => { ((global::Millwork.Controls.TreeNode)o).CanRename = true; },
            o => ((global::Millwork.Controls.TreeNode)o).CanRename);

        // TreeNode.CanRename
        yield return new(
            "CanRename/1", "CanRename", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CanRename = false;",
            o => { ((global::Millwork.Controls.TreeNode)o).CanRename = false; },
            o => ((global::Millwork.Controls.TreeNode)o).CanRename);

        // TreeNode.Icon
        yield return new(
            "Icon/0", "Icon", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Icon = SampleData.Icon();",
            o => { ((global::Millwork.Controls.TreeNode)o).Icon = SampleData.Icon(); },
            o => ((global::Millwork.Controls.TreeNode)o).Icon);

        // TreeNode.Icon
        yield return new(
            "Icon/1", "Icon", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Icon = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).Icon = null; },
            o => ((global::Millwork.Controls.TreeNode)o).Icon);

        // TreeNode.Indent
        yield return new(
            "Indent/0", "Indent", "Millwork Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Indent;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).Indent);

        // TreeNode.IsChecked
        yield return new(
            "IsChecked/0", "IsChecked", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsChecked = true;",
            o => { ((global::Millwork.Controls.TreeNode)o).IsChecked = true; },
            o => ((global::Millwork.Controls.TreeNode)o).IsChecked);

        // TreeNode.IsChecked
        yield return new(
            "IsChecked/1", "IsChecked", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsChecked = false;",
            o => { ((global::Millwork.Controls.TreeNode)o).IsChecked = false; },
            o => ((global::Millwork.Controls.TreeNode)o).IsChecked);

        // TreeNode.IsChecked
        yield return new(
            "IsChecked/2", "IsChecked", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsChecked = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).IsChecked = null; },
            o => ((global::Millwork.Controls.TreeNode)o).IsChecked);

        // TreeNode.IsLoading
        yield return new(
            "IsLoading/0", "IsLoading", "Millwork Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsLoading;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).IsLoading);

        // TreeNode.IsRenaming
        yield return new(
            "IsRenaming/0", "IsRenaming", "Millwork Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsRenaming;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).IsRenaming);

        // TreeNode.Key
        yield return new(
            "Key/0", "Key", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Key = \u0022Beta\u0022;",
            o => { ((global::Millwork.Controls.TreeNode)o).Key = "Beta"; },
            o => ((global::Millwork.Controls.TreeNode)o).Key);

        // TreeNode.Key
        yield return new(
            "Key/1", "Key", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Key = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).Key = null; },
            o => ((global::Millwork.Controls.TreeNode)o).Key);

        // TreeNode.LoadChildrenAsync
        yield return new(
            "LoadChildrenAsync/0", "LoadChildrenAsync", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.LoadChildrenAsync = (arg0, arg1) =\u003E System.Threading.Tasks.Task.FromResult\u003Cglobal::System.Collections.Generic.IReadOnlyList\u003Cglobal::System.Object\u003E\u003E(new global::System.Collections.Generic.List\u003Cglobal::System.Object\u003E { \u0022Beta\u0022 });",
            o => { ((global::Millwork.Controls.TreeNode)o).LoadChildrenAsync = (arg0, arg1) => System.Threading.Tasks.Task.FromResult<global::System.Collections.Generic.IReadOnlyList<global::System.Object>>(new global::System.Collections.Generic.List<global::System.Object> { "Beta" }); },
            o => ((global::Millwork.Controls.TreeNode)o).LoadChildrenAsync);

        // TreeNode.LoadChildrenAsync
        yield return new(
            "LoadChildrenAsync/1", "LoadChildrenAsync", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.LoadChildrenAsync = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).LoadChildrenAsync = null; },
            o => ((global::Millwork.Controls.TreeNode)o).LoadChildrenAsync);

        // TreeNode.LoadError
        yield return new(
            "LoadError/0", "LoadError", "Millwork Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.LoadError;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).LoadError);

        // TreeNode.PropagateChecks
        yield return new(
            "PropagateChecks/0", "PropagateChecks", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PropagateChecks = true;",
            o => { ((global::Millwork.Controls.TreeNode)o).PropagateChecks = true; },
            o => ((global::Millwork.Controls.TreeNode)o).PropagateChecks);

        // TreeNode.PropagateChecks
        yield return new(
            "PropagateChecks/1", "PropagateChecks", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PropagateChecks = false;",
            o => { ((global::Millwork.Controls.TreeNode)o).PropagateChecks = false; },
            o => ((global::Millwork.Controls.TreeNode)o).PropagateChecks);

        // TreeNode.RenameValidator
        yield return new(
            "RenameValidator/0", "RenameValidator", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenameValidator = (arg0) =\u003E \u0022Sample callback result\u0022;",
            o => { ((global::Millwork.Controls.TreeNode)o).RenameValidator = (arg0) => "Sample callback result"; },
            o => ((global::Millwork.Controls.TreeNode)o).RenameValidator);

        // TreeNode.RenameValidator
        yield return new(
            "RenameValidator/1", "RenameValidator", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenameValidator = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).RenameValidator = null; },
            o => ((global::Millwork.Controls.TreeNode)o).RenameValidator);

        // TreeNode.SaveLabelAsync
        yield return new(
            "SaveLabelAsync/0", "SaveLabelAsync", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SaveLabelAsync = (arg0, arg1) =\u003E System.Threading.Tasks.Task.FromResult\u003Cstring?\u003E((string?)null);",
            o => { ((global::Millwork.Controls.TreeNode)o).SaveLabelAsync = (arg0, arg1) => System.Threading.Tasks.Task.FromResult<string?>((string?)null); },
            o => ((global::Millwork.Controls.TreeNode)o).SaveLabelAsync);

        // TreeNode.SaveLabelAsync
        yield return new(
            "SaveLabelAsync/1", "SaveLabelAsync", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SaveLabelAsync = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).SaveLabelAsync = null; },
            o => ((global::Millwork.Controls.TreeNode)o).SaveLabelAsync);

        // TreeNode.ShowCheckBox
        yield return new(
            "ShowCheckBox/0", "ShowCheckBox", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowCheckBox = true;",
            o => { ((global::Millwork.Controls.TreeNode)o).ShowCheckBox = true; },
            o => ((global::Millwork.Controls.TreeNode)o).ShowCheckBox);

        // TreeNode.ShowCheckBox
        yield return new(
            "ShowCheckBox/1", "ShowCheckBox", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowCheckBox = false;",
            o => { ((global::Millwork.Controls.TreeNode)o).ShowCheckBox = false; },
            o => ((global::Millwork.Controls.TreeNode)o).ShowCheckBox);

        // StyledElement.ActualThemeVariant
        yield return new(
            "ActualThemeVariant/0", "ActualThemeVariant", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ActualThemeVariant;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).ActualThemeVariant);

        // TemplatedControl.Background
        yield return new(
            "Background/0", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = Avalonia.Media.Brushes.Coral;",
            o => { ((global::Millwork.Controls.TreeNode)o).Background = Avalonia.Media.Brushes.Coral; },
            o => ((global::Millwork.Controls.TreeNode)o).Background);

        // TemplatedControl.Background
        yield return new(
            "Background/1", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).Background = null; },
            o => ((global::Millwork.Controls.TreeNode)o).Background);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/0", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge;",
            o => { ((global::Millwork.Controls.TreeNode)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge; },
            o => ((global::Millwork.Controls.TreeNode)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/1", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge;",
            o => { ((global::Millwork.Controls.TreeNode)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge; },
            o => ((global::Millwork.Controls.TreeNode)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/2", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder;",
            o => { ((global::Millwork.Controls.TreeNode)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder; },
            o => ((global::Millwork.Controls.TreeNode)o).BackgroundSizing);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/0", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = Avalonia.Media.Brushes.Coral;",
            o => { ((global::Millwork.Controls.TreeNode)o).BorderBrush = Avalonia.Media.Brushes.Coral; },
            o => ((global::Millwork.Controls.TreeNode)o).BorderBrush);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/1", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).BorderBrush = null; },
            o => ((global::Millwork.Controls.TreeNode)o).BorderBrush);

        // TemplatedControl.BorderThickness
        yield return new(
            "BorderThickness/0", "BorderThickness", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderThickness = new Thickness(12);",
            o => { ((global::Millwork.Controls.TreeNode)o).BorderThickness = new Thickness(12); },
            o => ((global::Millwork.Controls.TreeNode)o).BorderThickness);

        // Visual.Bounds
        yield return new(
            "Bounds/0", "Bounds", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Bounds;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).Bounds);

        // StyledElement.Classes
        yield return new(
            "Classes/0", "Classes", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Classes;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).Classes);

        // Visual.Clip
        yield return new(
            "Clip/0", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = Avalonia.Media.Geometry.Parse(\u0022M 0,0 L 24,0 L 12,24 Z\u0022);",
            o => { ((global::Millwork.Controls.TreeNode)o).Clip = Avalonia.Media.Geometry.Parse("M 0,0 L 24,0 L 12,24 Z"); },
            o => ((global::Millwork.Controls.TreeNode)o).Clip);

        // Visual.Clip
        yield return new(
            "Clip/1", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).Clip = null; },
            o => ((global::Millwork.Controls.TreeNode)o).Clip);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/0", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = true;",
            o => { ((global::Millwork.Controls.TreeNode)o).ClipToBounds = true; },
            o => ((global::Millwork.Controls.TreeNode)o).ClipToBounds);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/1", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = false;",
            o => { ((global::Millwork.Controls.TreeNode)o).ClipToBounds = false; },
            o => ((global::Millwork.Controls.TreeNode)o).ClipToBounds);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/0", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = \u0022Flyout content\u0022 } };",
            o => { ((global::Millwork.Controls.TreeNode)o).ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = "Flyout content" } }; },
            o => ((global::Millwork.Controls.TreeNode)o).ContextFlyout);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/1", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).ContextFlyout = null; },
            o => ((global::Millwork.Controls.TreeNode)o).ContextFlyout);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/0", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = \u0022Context action\u0022 } } };",
            o => { ((global::Millwork.Controls.TreeNode)o).ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = "Context action" } } }; },
            o => ((global::Millwork.Controls.TreeNode)o).ContextMenu);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/1", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).ContextMenu = null; },
            o => ((global::Millwork.Controls.TreeNode)o).ContextMenu);

        // TemplatedControl.CornerRadius
        yield return new(
            "CornerRadius/0", "CornerRadius", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CornerRadius = new Avalonia.CornerRadius(16);",
            o => { ((global::Millwork.Controls.TreeNode)o).CornerRadius = new Avalonia.CornerRadius(16); },
            o => ((global::Millwork.Controls.TreeNode)o).CornerRadius);

        // InputElement.Cursor
        yield return new(
            "Cursor/0", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand);",
            o => { ((global::Millwork.Controls.TreeNode)o).Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand); },
            o => ((global::Millwork.Controls.TreeNode)o).Cursor);

        // InputElement.Cursor
        yield return new(
            "Cursor/1", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).Cursor = null; },
            o => ((global::Millwork.Controls.TreeNode)o).Cursor);

        // StyledElement.DataContext
        yield return new(
            "DataContext/0", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = new SampleRow(\u0022Beta\u0022, 42, \u0022Group B\u0022);",
            o => { ((global::Millwork.Controls.TreeNode)o).DataContext = new SampleRow("Beta", 42, "Group B"); },
            o => ((global::Millwork.Controls.TreeNode)o).DataContext);

        // StyledElement.DataContext
        yield return new(
            "DataContext/1", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).DataContext = null; },
            o => ((global::Millwork.Controls.TreeNode)o).DataContext);

        // Control.DataTemplates
        yield return new(
            "DataTemplates/0", "DataTemplates", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DataTemplates;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).DataTemplates);

        // Layoutable.DesiredSize
        yield return new(
            "DesiredSize/0", "DesiredSize", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DesiredSize;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).DesiredSize);

        // ItemsControl.DisplayMemberBinding
        yield return new(
            "DisplayMemberBinding/0", "DisplayMemberBinding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DisplayMemberBinding = new Avalonia.Data.Binding(\u0022Name\u0022);",
            o => { ((global::Millwork.Controls.TreeNode)o).DisplayMemberBinding = new Avalonia.Data.Binding("Name"); },
            o => ((global::Millwork.Controls.TreeNode)o).DisplayMemberBinding);

        // ItemsControl.DisplayMemberBinding
        yield return new(
            "DisplayMemberBinding/1", "DisplayMemberBinding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DisplayMemberBinding = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).DisplayMemberBinding = null; },
            o => ((global::Millwork.Controls.TreeNode)o).DisplayMemberBinding);

        // Visual.Effect
        yield return new(
            "Effect/0", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = new Avalonia.Media.BlurEffect { Radius = 2 };",
            o => { ((global::Millwork.Controls.TreeNode)o).Effect = new Avalonia.Media.BlurEffect { Radius = 2 }; },
            o => ((global::Millwork.Controls.TreeNode)o).Effect);

        // Visual.Effect
        yield return new(
            "Effect/1", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).Effect = null; },
            o => ((global::Millwork.Controls.TreeNode)o).Effect);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/0", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight;",
            o => { ((global::Millwork.Controls.TreeNode)o).FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight; },
            o => ((global::Millwork.Controls.TreeNode)o).FlowDirection);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/1", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft;",
            o => { ((global::Millwork.Controls.TreeNode)o).FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft; },
            o => ((global::Millwork.Controls.TreeNode)o).FlowDirection);

        // InputElement.Focusable
        yield return new(
            "Focusable/0", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = true;",
            o => { ((global::Millwork.Controls.TreeNode)o).Focusable = true; },
            o => ((global::Millwork.Controls.TreeNode)o).Focusable);

        // InputElement.Focusable
        yield return new(
            "Focusable/1", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = false;",
            o => { ((global::Millwork.Controls.TreeNode)o).Focusable = false; },
            o => ((global::Millwork.Controls.TreeNode)o).Focusable);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/0", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate\u003CAvalonia.Controls.Control\u003E(() =\u003E new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) });",
            o => { ((global::Millwork.Controls.TreeNode)o).FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate<Avalonia.Controls.Control>(() => new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) }); },
            o => ((global::Millwork.Controls.TreeNode)o).FocusAdorner);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/1", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).FocusAdorner = null; },
            o => ((global::Millwork.Controls.TreeNode)o).FocusAdorner);

        // TemplatedControl.FontFamily
        yield return new(
            "FontFamily/0", "FontFamily", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFamily = new Avalonia.Media.FontFamily(\u0022monospace\u0022);",
            o => { ((global::Millwork.Controls.TreeNode)o).FontFamily = new Avalonia.Media.FontFamily("monospace"); },
            o => ((global::Millwork.Controls.TreeNode)o).FontFamily);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/0", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse(\u0022tnum\u0022) };",
            o => { ((global::Millwork.Controls.TreeNode)o).FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse("tnum") }; },
            o => ((global::Millwork.Controls.TreeNode)o).FontFeatures);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/1", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontFeatures = null; },
            o => ((global::Millwork.Controls.TreeNode)o).FontFeatures);

        // TemplatedControl.FontSize
        yield return new(
            "FontSize/0", "FontSize", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontSize = 22d;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontSize = 22d; },
            o => ((global::Millwork.Controls.TreeNode)o).FontSize);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/0", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed; },
            o => ((global::Millwork.Controls.TreeNode)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/1", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed; },
            o => ((global::Millwork.Controls.TreeNode)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/2", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Condensed;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontStretch = global::Avalonia.Media.FontStretch.Condensed; },
            o => ((global::Millwork.Controls.TreeNode)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/3", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed; },
            o => ((global::Millwork.Controls.TreeNode)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/4", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Normal;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontStretch = global::Avalonia.Media.FontStretch.Normal; },
            o => ((global::Millwork.Controls.TreeNode)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/5", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded; },
            o => ((global::Millwork.Controls.TreeNode)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/6", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Expanded;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontStretch = global::Avalonia.Media.FontStretch.Expanded; },
            o => ((global::Millwork.Controls.TreeNode)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/7", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded; },
            o => ((global::Millwork.Controls.TreeNode)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/8", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded; },
            o => ((global::Millwork.Controls.TreeNode)o).FontStretch);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/0", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Normal;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontStyle = global::Avalonia.Media.FontStyle.Normal; },
            o => ((global::Millwork.Controls.TreeNode)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/1", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Italic;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontStyle = global::Avalonia.Media.FontStyle.Italic; },
            o => ((global::Millwork.Controls.TreeNode)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/2", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Oblique;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontStyle = global::Avalonia.Media.FontStyle.Oblique; },
            o => ((global::Millwork.Controls.TreeNode)o).FontStyle);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/0", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Thin;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontWeight = global::Avalonia.Media.FontWeight.Thin; },
            o => ((global::Millwork.Controls.TreeNode)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/1", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraLight;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraLight; },
            o => ((global::Millwork.Controls.TreeNode)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/2", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraLight;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontWeight = global::Avalonia.Media.FontWeight.UltraLight; },
            o => ((global::Millwork.Controls.TreeNode)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/3", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Light;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontWeight = global::Avalonia.Media.FontWeight.Light; },
            o => ((global::Millwork.Controls.TreeNode)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/4", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiLight;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontWeight = global::Avalonia.Media.FontWeight.SemiLight; },
            o => ((global::Millwork.Controls.TreeNode)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/5", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Normal;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontWeight = global::Avalonia.Media.FontWeight.Normal; },
            o => ((global::Millwork.Controls.TreeNode)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/6", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Regular;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontWeight = global::Avalonia.Media.FontWeight.Regular; },
            o => ((global::Millwork.Controls.TreeNode)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/7", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Medium;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontWeight = global::Avalonia.Media.FontWeight.Medium; },
            o => ((global::Millwork.Controls.TreeNode)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/8", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.DemiBold;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontWeight = global::Avalonia.Media.FontWeight.DemiBold; },
            o => ((global::Millwork.Controls.TreeNode)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/9", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiBold;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontWeight = global::Avalonia.Media.FontWeight.SemiBold; },
            o => ((global::Millwork.Controls.TreeNode)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/10", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Bold;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontWeight = global::Avalonia.Media.FontWeight.Bold; },
            o => ((global::Millwork.Controls.TreeNode)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/11", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBold;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBold; },
            o => ((global::Millwork.Controls.TreeNode)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/12", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBold;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBold; },
            o => ((global::Millwork.Controls.TreeNode)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/13", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Black;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontWeight = global::Avalonia.Media.FontWeight.Black; },
            o => ((global::Millwork.Controls.TreeNode)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/14", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Heavy;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontWeight = global::Avalonia.Media.FontWeight.Heavy; },
            o => ((global::Millwork.Controls.TreeNode)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/15", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Solid;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontWeight = global::Avalonia.Media.FontWeight.Solid; },
            o => ((global::Millwork.Controls.TreeNode)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/16", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack; },
            o => ((global::Millwork.Controls.TreeNode)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/17", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBlack;",
            o => { ((global::Millwork.Controls.TreeNode)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBlack; },
            o => ((global::Millwork.Controls.TreeNode)o).FontWeight);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/0", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = Avalonia.Media.Brushes.Coral;",
            o => { ((global::Millwork.Controls.TreeNode)o).Foreground = Avalonia.Media.Brushes.Coral; },
            o => ((global::Millwork.Controls.TreeNode)o).Foreground);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/1", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).Foreground = null; },
            o => ((global::Millwork.Controls.TreeNode)o).Foreground);

        // InputElement.GestureRecognizers
        yield return new(
            "GestureRecognizers/0", "GestureRecognizers", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.GestureRecognizers;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).GestureRecognizers);

        // Visual.HasMirrorTransform
        yield return new(
            "HasMirrorTransform/0", "HasMirrorTransform", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.HasMirrorTransform;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).HasMirrorTransform);

        // HeaderedItemsControl.Header
        yield return new(
            "Header/0", "Header", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Header = \u0022Beta\u0022;",
            o => { ((global::Millwork.Controls.TreeNode)o).Header = "Beta"; },
            o => ((global::Millwork.Controls.TreeNode)o).Header);

        // HeaderedItemsControl.Header
        yield return new(
            "Header/1", "Header", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Header = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).Header = null; },
            o => ((global::Millwork.Controls.TreeNode)o).Header);

        // HeaderedItemsControl.HeaderPresenter
        yield return new(
            "HeaderPresenter/0", "HeaderPresenter", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.HeaderPresenter;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).HeaderPresenter);

        // HeaderedItemsControl.HeaderTemplate
        yield return new(
            "HeaderTemplate/0", "HeaderTemplate", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HeaderTemplate = SampleData.ItemTemplate();",
            o => { ((global::Millwork.Controls.TreeNode)o).HeaderTemplate = SampleData.ItemTemplate(); },
            o => ((global::Millwork.Controls.TreeNode)o).HeaderTemplate);

        // HeaderedItemsControl.HeaderTemplate
        yield return new(
            "HeaderTemplate/1", "HeaderTemplate", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HeaderTemplate = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).HeaderTemplate = null; },
            o => ((global::Millwork.Controls.TreeNode)o).HeaderTemplate);

        // Layoutable.Height
        yield return new(
            "Height/0", "Height", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Height = 160d;",
            o => { ((global::Millwork.Controls.TreeNode)o).Height = 160d; },
            o => ((global::Millwork.Controls.TreeNode)o).Height);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/0", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch;",
            o => { ((global::Millwork.Controls.TreeNode)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch; },
            o => ((global::Millwork.Controls.TreeNode)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/1", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left;",
            o => { ((global::Millwork.Controls.TreeNode)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left; },
            o => ((global::Millwork.Controls.TreeNode)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/2", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center;",
            o => { ((global::Millwork.Controls.TreeNode)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center; },
            o => ((global::Millwork.Controls.TreeNode)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/3", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right;",
            o => { ((global::Millwork.Controls.TreeNode)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right; },
            o => ((global::Millwork.Controls.TreeNode)o).HorizontalAlignment);

        // Layoutable.IsArrangeValid
        yield return new(
            "IsArrangeValid/0", "IsArrangeValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsArrangeValid;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).IsArrangeValid);

        // InputElement.IsEffectivelyEnabled
        yield return new(
            "IsEffectivelyEnabled/0", "IsEffectivelyEnabled", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyEnabled;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).IsEffectivelyEnabled);

        // Visual.IsEffectivelyVisible
        yield return new(
            "IsEffectivelyVisible/0", "IsEffectivelyVisible", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyVisible;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).IsEffectivelyVisible);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/0", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = true;",
            o => { ((global::Millwork.Controls.TreeNode)o).IsEnabled = true; },
            o => ((global::Millwork.Controls.TreeNode)o).IsEnabled);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/1", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = false;",
            o => { ((global::Millwork.Controls.TreeNode)o).IsEnabled = false; },
            o => ((global::Millwork.Controls.TreeNode)o).IsEnabled);

        // TreeViewItem.IsExpanded
        yield return new(
            "IsExpanded/0", "IsExpanded", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsExpanded = true;",
            o => { ((global::Millwork.Controls.TreeNode)o).IsExpanded = true; },
            o => ((global::Millwork.Controls.TreeNode)o).IsExpanded);

        // TreeViewItem.IsExpanded
        yield return new(
            "IsExpanded/1", "IsExpanded", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsExpanded = false;",
            o => { ((global::Millwork.Controls.TreeNode)o).IsExpanded = false; },
            o => ((global::Millwork.Controls.TreeNode)o).IsExpanded);

        // InputElement.IsFocused
        yield return new(
            "IsFocused/0", "IsFocused", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsFocused;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).IsFocused);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/0", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = true;",
            o => { ((global::Millwork.Controls.TreeNode)o).IsHitTestVisible = true; },
            o => ((global::Millwork.Controls.TreeNode)o).IsHitTestVisible);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/1", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = false;",
            o => { ((global::Millwork.Controls.TreeNode)o).IsHitTestVisible = false; },
            o => ((global::Millwork.Controls.TreeNode)o).IsHitTestVisible);

        // StyledElement.IsInitialized
        yield return new(
            "IsInitialized/0", "IsInitialized", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsInitialized;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).IsInitialized);

        // InputElement.IsKeyboardFocusWithin
        yield return new(
            "IsKeyboardFocusWithin/0", "IsKeyboardFocusWithin", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsKeyboardFocusWithin;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).IsKeyboardFocusWithin);

        // Control.IsLoaded
        yield return new(
            "IsLoaded/0", "IsLoaded", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsLoaded;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).IsLoaded);

        // Layoutable.IsMeasureValid
        yield return new(
            "IsMeasureValid/0", "IsMeasureValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsMeasureValid;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).IsMeasureValid);

        // InputElement.IsPointerOver
        yield return new(
            "IsPointerOver/0", "IsPointerOver", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsPointerOver;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).IsPointerOver);

        // TreeViewItem.IsSelected
        yield return new(
            "IsSelected/0", "IsSelected", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsSelected = true;",
            o => { ((global::Millwork.Controls.TreeNode)o).IsSelected = true; },
            o => ((global::Millwork.Controls.TreeNode)o).IsSelected);

        // TreeViewItem.IsSelected
        yield return new(
            "IsSelected/1", "IsSelected", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsSelected = false;",
            o => { ((global::Millwork.Controls.TreeNode)o).IsSelected = false; },
            o => ((global::Millwork.Controls.TreeNode)o).IsSelected);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/0", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = true;",
            o => { ((global::Millwork.Controls.TreeNode)o).IsTabStop = true; },
            o => ((global::Millwork.Controls.TreeNode)o).IsTabStop);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/1", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = false;",
            o => { ((global::Millwork.Controls.TreeNode)o).IsTabStop = false; },
            o => ((global::Millwork.Controls.TreeNode)o).IsTabStop);

        // Visual.IsVisible
        yield return new(
            "IsVisible/0", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = true;",
            o => { ((global::Millwork.Controls.TreeNode)o).IsVisible = true; },
            o => ((global::Millwork.Controls.TreeNode)o).IsVisible);

        // Visual.IsVisible
        yield return new(
            "IsVisible/1", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = false;",
            o => { ((global::Millwork.Controls.TreeNode)o).IsVisible = false; },
            o => ((global::Millwork.Controls.TreeNode)o).IsVisible);

        // ItemsControl.ItemContainerGenerator
        yield return new(
            "ItemContainerGenerator/0", "ItemContainerGenerator", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ItemContainerGenerator;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).ItemContainerGenerator);

        // ItemsControl.ItemContainerTheme
        yield return new(
            "ItemContainerTheme/0", "ItemContainerTheme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemContainerTheme = new Avalonia.Styling.ControlTheme(typeof(Avalonia.Controls.Control)) { Setters = { new Avalonia.Styling.Setter(Avalonia.Visual.OpacityProperty, 0.6d) } };",
            o => { ((global::Millwork.Controls.TreeNode)o).ItemContainerTheme = new Avalonia.Styling.ControlTheme(typeof(Avalonia.Controls.Control)) { Setters = { new Avalonia.Styling.Setter(Avalonia.Visual.OpacityProperty, 0.6d) } }; },
            o => ((global::Millwork.Controls.TreeNode)o).ItemContainerTheme);

        // ItemsControl.ItemContainerTheme
        yield return new(
            "ItemContainerTheme/1", "ItemContainerTheme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemContainerTheme = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).ItemContainerTheme = null; },
            o => ((global::Millwork.Controls.TreeNode)o).ItemContainerTheme);

        // ItemsControl.ItemCount
        yield return new(
            "ItemCount/0", "ItemCount", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ItemCount;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).ItemCount);

        // ItemsControl.Items
        yield return new(
            "Items/0", "Items", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Items;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).Items);

        // ItemsControl.ItemsPanel
        yield return new(
            "ItemsPanel/0", "ItemsPanel", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemsPanel = new Avalonia.Controls.Templates.FuncTemplate\u003CAvalonia.Controls.Panel?\u003E(() =\u003E new Avalonia.Controls.WrapPanel());",
            o => { ((global::Millwork.Controls.TreeNode)o).ItemsPanel = new Avalonia.Controls.Templates.FuncTemplate<Avalonia.Controls.Panel?>(() => new Avalonia.Controls.WrapPanel()); },
            o => ((global::Millwork.Controls.TreeNode)o).ItemsPanel);

        // ItemsControl.ItemsPanelRoot
        yield return new(
            "ItemsPanelRoot/0", "ItemsPanelRoot", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ItemsPanelRoot;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).ItemsPanelRoot);

        // ItemsControl.ItemsSource
        yield return new(
            "ItemsSource/0", "ItemsSource", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemsSource = null; control.Items.Clear(); control.ItemsSource = SampleData.Rows();",
            o => { ((global::Millwork.Controls.TreeNode)o).ItemsSource = null; ((global::Millwork.Controls.TreeNode)o).Items.Clear(); ((global::Millwork.Controls.TreeNode)o).ItemsSource = SampleData.Rows(); },
            o => ((global::Millwork.Controls.TreeNode)o).ItemsSource);

        // ItemsControl.ItemsSource
        yield return new(
            "ItemsSource/1", "ItemsSource", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemsSource = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).ItemsSource = null; },
            o => ((global::Millwork.Controls.TreeNode)o).ItemsSource);

        // ItemsControl.ItemsView
        yield return new(
            "ItemsView/0", "ItemsView", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ItemsView;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).ItemsView);

        // ItemsControl.ItemTemplate
        yield return new(
            "ItemTemplate/0", "ItemTemplate", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemTemplate = SampleData.ItemTemplate();",
            o => { ((global::Millwork.Controls.TreeNode)o).ItemTemplate = SampleData.ItemTemplate(); },
            o => ((global::Millwork.Controls.TreeNode)o).ItemTemplate);

        // ItemsControl.ItemTemplate
        yield return new(
            "ItemTemplate/1", "ItemTemplate", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ItemTemplate = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).ItemTemplate = null; },
            o => ((global::Millwork.Controls.TreeNode)o).ItemTemplate);

        // InputElement.KeyBindings
        yield return new(
            "KeyBindings/0", "KeyBindings", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.KeyBindings;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).KeyBindings);

        // TreeViewItem.Level
        yield return new(
            "Level/0", "Level", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Level;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).Level);

        // Layoutable.Margin
        yield return new(
            "Margin/0", "Margin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Margin = new Thickness(12);",
            o => { ((global::Millwork.Controls.TreeNode)o).Margin = new Thickness(12); },
            o => ((global::Millwork.Controls.TreeNode)o).Margin);

        // Layoutable.MaxHeight
        yield return new(
            "MaxHeight/0", "MaxHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxHeight = 800d;",
            o => { ((global::Millwork.Controls.TreeNode)o).MaxHeight = 800d; },
            o => ((global::Millwork.Controls.TreeNode)o).MaxHeight);

        // Layoutable.MaxWidth
        yield return new(
            "MaxWidth/0", "MaxWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxWidth = 800d;",
            o => { ((global::Millwork.Controls.TreeNode)o).MaxWidth = 800d; },
            o => ((global::Millwork.Controls.TreeNode)o).MaxWidth);

        // Layoutable.MinHeight
        yield return new(
            "MinHeight/0", "MinHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinHeight = 0d;",
            o => { ((global::Millwork.Controls.TreeNode)o).MinHeight = 0d; },
            o => ((global::Millwork.Controls.TreeNode)o).MinHeight);

        // Layoutable.MinWidth
        yield return new(
            "MinWidth/0", "MinWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinWidth = 0d;",
            o => { ((global::Millwork.Controls.TreeNode)o).MinWidth = 0d; },
            o => ((global::Millwork.Controls.TreeNode)o).MinWidth);

        // StyledElement.Name
        yield return new(
            "Name/0", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new TreeNode { Name = \u0022Name sample\u0022 };",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).Name, () => SampleSetup.Prepared(new global::Millwork.Controls.TreeNode { Name = "Name sample" }));

        // StyledElement.Name
        yield return new(
            "Name/1", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new TreeNode { Name = \u0022\u0022 };",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).Name, () => SampleSetup.Prepared(new global::Millwork.Controls.TreeNode { Name = "" }));

        // StyledElement.Name
        yield return new(
            "Name/2", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new TreeNode { Name = null };",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).Name, () => SampleSetup.Prepared(new global::Millwork.Controls.TreeNode { Name = null }));

        // Visual.Opacity
        yield return new(
            "Opacity/0", "Opacity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Opacity = 0.45d;",
            o => { ((global::Millwork.Controls.TreeNode)o).Opacity = 0.45d; },
            o => ((global::Millwork.Controls.TreeNode)o).Opacity);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/0", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = Avalonia.Media.Brushes.Coral;",
            o => { ((global::Millwork.Controls.TreeNode)o).OpacityMask = Avalonia.Media.Brushes.Coral; },
            o => ((global::Millwork.Controls.TreeNode)o).OpacityMask);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/1", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).OpacityMask = null; },
            o => ((global::Millwork.Controls.TreeNode)o).OpacityMask);

        // TemplatedControl.Padding
        yield return new(
            "Padding/0", "Padding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Padding = new Thickness(12);",
            o => { ((global::Millwork.Controls.TreeNode)o).Padding = new Thickness(12); },
            o => ((global::Millwork.Controls.TreeNode)o).Padding);

        // StyledElement.Parent
        yield return new(
            "Parent/0", "Parent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Parent;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).Parent);

        // ItemsControl.Presenter
        yield return new(
            "Presenter/0", "Presenter", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Presenter;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).Presenter);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/0", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = new Avalonia.Media.RotateTransform(12);",
            o => { ((global::Millwork.Controls.TreeNode)o).RenderTransform = new Avalonia.Media.RotateTransform(12); },
            o => ((global::Millwork.Controls.TreeNode)o).RenderTransform);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/1", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).RenderTransform = null; },
            o => ((global::Millwork.Controls.TreeNode)o).RenderTransform);

        // Visual.RenderTransformOrigin
        yield return new(
            "RenderTransformOrigin/0", "RenderTransformOrigin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative);",
            o => { ((global::Millwork.Controls.TreeNode)o).RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative); },
            o => ((global::Millwork.Controls.TreeNode)o).RenderTransformOrigin);

        // StyledElement.Resources
        yield return new(
            "Resources/0", "Resources", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Resources = new Avalonia.Controls.ResourceDictionary { [\u0022VerificationAccent\u0022] = Avalonia.Media.Brushes.Coral };",
            o => { ((global::Millwork.Controls.TreeNode)o).Resources = new Avalonia.Controls.ResourceDictionary { ["VerificationAccent"] = Avalonia.Media.Brushes.Coral }; },
            o => ((global::Millwork.Controls.TreeNode)o).Resources);

        // StyledElement.StyleKey
        yield return new(
            "StyleKey/0", "StyleKey", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.StyleKey;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).StyleKey);

        // StyledElement.Styles
        yield return new(
            "Styles/0", "Styles", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Styles;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).Styles);

        // InputElement.TabIndex
        yield return new(
            "TabIndex/0", "TabIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TabIndex = 0;",
            o => { ((global::Millwork.Controls.TreeNode)o).TabIndex = 0; },
            o => ((global::Millwork.Controls.TreeNode)o).TabIndex);

        // Control.Tag
        yield return new(
            "Tag/0", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = \u0022Beta\u0022;",
            o => { ((global::Millwork.Controls.TreeNode)o).Tag = "Beta"; },
            o => ((global::Millwork.Controls.TreeNode)o).Tag);

        // Control.Tag
        yield return new(
            "Tag/1", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).Tag = null; },
            o => ((global::Millwork.Controls.TreeNode)o).Tag);

        // TemplatedControl.Template
        yield return new(
            "Template/0", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)control);",
            o => { ((global::Millwork.Controls.TreeNode)o).Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)o); },
            o => ((global::Millwork.Controls.TreeNode)o).Template);

        // TemplatedControl.Template
        yield return new(
            "Template/1", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).Template = null; },
            o => ((global::Millwork.Controls.TreeNode)o).Template);

        // StyledElement.TemplatedParent
        yield return new(
            "TemplatedParent/0", "TemplatedParent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.TemplatedParent;",
            o => {  },
            o => ((global::Millwork.Controls.TreeNode)o).TemplatedParent);

        // StyledElement.Theme
        yield return new(
            "Theme/0", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = SampleData.Theme((Avalonia.StyledElement)control);",
            o => { ((global::Millwork.Controls.TreeNode)o).Theme = SampleData.Theme((Avalonia.StyledElement)o); },
            o => ((global::Millwork.Controls.TreeNode)o).Theme);

        // StyledElement.Theme
        yield return new(
            "Theme/1", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).Theme = null; },
            o => ((global::Millwork.Controls.TreeNode)o).Theme);

        // Animatable.Transitions
        yield return new(
            "Transitions/0", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } };",
            o => { ((global::Millwork.Controls.TreeNode)o).Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } }; },
            o => ((global::Millwork.Controls.TreeNode)o).Transitions);

        // Animatable.Transitions
        yield return new(
            "Transitions/1", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = null;",
            o => { ((global::Millwork.Controls.TreeNode)o).Transitions = null; },
            o => ((global::Millwork.Controls.TreeNode)o).Transitions);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/0", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = true;",
            o => { ((global::Millwork.Controls.TreeNode)o).UseLayoutRounding = true; },
            o => ((global::Millwork.Controls.TreeNode)o).UseLayoutRounding);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/1", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = false;",
            o => { ((global::Millwork.Controls.TreeNode)o).UseLayoutRounding = false; },
            o => ((global::Millwork.Controls.TreeNode)o).UseLayoutRounding);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/0", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch;",
            o => { ((global::Millwork.Controls.TreeNode)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch; },
            o => ((global::Millwork.Controls.TreeNode)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/1", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top;",
            o => { ((global::Millwork.Controls.TreeNode)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top; },
            o => ((global::Millwork.Controls.TreeNode)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/2", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center;",
            o => { ((global::Millwork.Controls.TreeNode)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center; },
            o => ((global::Millwork.Controls.TreeNode)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/3", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom;",
            o => { ((global::Millwork.Controls.TreeNode)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom; },
            o => ((global::Millwork.Controls.TreeNode)o).VerticalAlignment);

        // Layoutable.Width
        yield return new(
            "Width/0", "Width", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Width = 280d;",
            o => { ((global::Millwork.Controls.TreeNode)o).Width = 280d; },
            o => ((global::Millwork.Controls.TreeNode)o).Width);

        // Visual.ZIndex
        yield return new(
            "ZIndex/0", "ZIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ZIndex = 0;",
            o => { ((global::Millwork.Controls.TreeNode)o).ZIndex = 0; },
            o => ((global::Millwork.Controls.TreeNode)o).ZIndex);
    }
    public static void WireEvents(object instance, Action<string> log)
    {
        var control = (global::Millwork.Controls.TreeNode)instance;
        control.CheckChanged += (arg0, arg1) => log("CheckChanged");
        control.LabelChanged += (arg0, arg1) => log("LabelChanged");
        control.ChildrenLoaded += (arg0, arg1) => log("ChildrenLoaded");
        control.GotFocus += (arg0, arg1) => log("GotFocus");
        control.LostFocus += (arg0, arg1) => log("LostFocus");
    }
}
