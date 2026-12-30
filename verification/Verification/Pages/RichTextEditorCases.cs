// Editable consumer examples for Millwork.Controls.RichTextEditor.
// Generated once from the installed NuGet API. Regeneration overwrites this file.
#nullable enable
#pragma warning disable CS0618, CS8625, CS8600, CS8601, CS8602, CS8603, CS8604
using Avalonia;
using Avalonia.Controls;
using Millwork.Verification;
namespace Millwork.Verification.Pages;
public static class RichTextEditorCases
{
    public static object Create()
    {
        var control = new global::Millwork.Controls.RichTextEditor();
        SampleSetup.Initialize(control);
        return control;
    }
    public static IEnumerable<VerificationCase> Cases()
    {
        yield return new("Default", "Default", "Scenario", "Interact with the seeded default control. Verify appearance, keyboard focus, and pointer/touch behavior.", "SampleSetup.Initialize(control);", _ => { }, o => o);

        // RichTextEditor.ErrorText
        yield return new(
            "ErrorText/0", "ErrorText", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ErrorText = \u0022Sample text for ErrorText\u0022;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).ErrorText = "Sample text for ErrorText"; },
            o => ((global::Millwork.Controls.RichTextEditor)o).ErrorText);

        // RichTextEditor.ErrorText
        yield return new(
            "ErrorText/1", "ErrorText", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ErrorText = \u0022\u0022;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).ErrorText = ""; },
            o => ((global::Millwork.Controls.RichTextEditor)o).ErrorText);

        // RichTextEditor.ErrorText
        yield return new(
            "ErrorText/2", "ErrorText", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ErrorText = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).ErrorText = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).ErrorText);

        // RichTextEditor.HelperText
        yield return new(
            "HelperText/0", "HelperText", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HelperText = \u0022Sample text for HelperText\u0022;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).HelperText = "Sample text for HelperText"; },
            o => ((global::Millwork.Controls.RichTextEditor)o).HelperText);

        // RichTextEditor.HelperText
        yield return new(
            "HelperText/1", "HelperText", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HelperText = \u0022\u0022;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).HelperText = ""; },
            o => ((global::Millwork.Controls.RichTextEditor)o).HelperText);

        // RichTextEditor.HelperText
        yield return new(
            "HelperText/2", "HelperText", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HelperText = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).HelperText = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).HelperText);

        // RichTextEditor.IsReadOnly
        yield return new(
            "IsReadOnly/0", "IsReadOnly", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsReadOnly = true;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).IsReadOnly = true; },
            o => ((global::Millwork.Controls.RichTextEditor)o).IsReadOnly);

        // RichTextEditor.IsReadOnly
        yield return new(
            "IsReadOnly/1", "IsReadOnly", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsReadOnly = false;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).IsReadOnly = false; },
            o => ((global::Millwork.Controls.RichTextEditor)o).IsReadOnly);

        // RichTextEditor.Label
        yield return new(
            "Label/0", "Label", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Label = \u0022Label sample\u0022;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Label = "Label sample"; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Label);

        // RichTextEditor.Label
        yield return new(
            "Label/1", "Label", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Label = \u0022\u0022;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Label = ""; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Label);

        // RichTextEditor.Label
        yield return new(
            "Label/2", "Label", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Label = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Label = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Label);

        // RichTextEditor.MinLines
        yield return new(
            "MinLines/0", "MinLines", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinLines = 0;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).MinLines = 0; },
            o => ((global::Millwork.Controls.RichTextEditor)o).MinLines);

        // RichTextEditor.Mode
        yield return new(
            "Mode/0", "Mode", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Mode = global::Millwork.Controls.RichTextEditorMode.Edit;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Mode = global::Millwork.Controls.RichTextEditorMode.Edit; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Mode);

        // RichTextEditor.Mode
        yield return new(
            "Mode/1", "Mode", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Mode = global::Millwork.Controls.RichTextEditorMode.Split;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Mode = global::Millwork.Controls.RichTextEditorMode.Split; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Mode);

        // RichTextEditor.Mode
        yield return new(
            "Mode/2", "Mode", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Mode = global::Millwork.Controls.RichTextEditorMode.Preview;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Mode = global::Millwork.Controls.RichTextEditorMode.Preview; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Mode);

        // RichTextEditor.Placeholder
        yield return new(
            "Placeholder/0", "Placeholder", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placeholder = \u0022Placeholder sample\u0022;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Placeholder = "Placeholder sample"; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Placeholder);

        // RichTextEditor.Placeholder
        yield return new(
            "Placeholder/1", "Placeholder", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placeholder = \u0022\u0022;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Placeholder = ""; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Placeholder);

        // RichTextEditor.Placeholder
        yield return new(
            "Placeholder/2", "Placeholder", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Placeholder = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Placeholder = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Placeholder);

        // RichTextEditor.Preview
        yield return new(
            "Preview/0", "Preview", "Millwork Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Preview;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).Preview);

        // RichTextEditor.ShowToolbar
        yield return new(
            "ShowToolbar/0", "ShowToolbar", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowToolbar = true;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).ShowToolbar = true; },
            o => ((global::Millwork.Controls.RichTextEditor)o).ShowToolbar);

        // RichTextEditor.ShowToolbar
        yield return new(
            "ShowToolbar/1", "ShowToolbar", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowToolbar = false;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).ShowToolbar = false; },
            o => ((global::Millwork.Controls.RichTextEditor)o).ShowToolbar);

        // RichTextEditor.Text
        yield return new(
            "Text/0", "Text", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Text = \u0022Sample text for Text\u0022;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Text = "Sample text for Text"; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Text);

        // RichTextEditor.Text
        yield return new(
            "Text/1", "Text", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Text = \u0022\u0022;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Text = ""; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Text);

        // RichTextEditor.Text
        yield return new(
            "Text/2", "Text", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Text = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Text = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Text);

        // RichTextEditor.Tools
        yield return new(
            "Tools/0", "Tools", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tools = global::Millwork.Controls.RichTextTools.None;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Tools = global::Millwork.Controls.RichTextTools.None; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Tools);

        // RichTextEditor.Tools
        yield return new(
            "Tools/1", "Tools", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tools = global::Millwork.Controls.RichTextTools.Bold;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Tools = global::Millwork.Controls.RichTextTools.Bold; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Tools);

        // RichTextEditor.Tools
        yield return new(
            "Tools/2", "Tools", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tools = global::Millwork.Controls.RichTextTools.Italic;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Tools = global::Millwork.Controls.RichTextTools.Italic; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Tools);

        // RichTextEditor.Tools
        yield return new(
            "Tools/3", "Tools", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tools = global::Millwork.Controls.RichTextTools.Strikethrough;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Tools = global::Millwork.Controls.RichTextTools.Strikethrough; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Tools);

        // RichTextEditor.Tools
        yield return new(
            "Tools/4", "Tools", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tools = global::Millwork.Controls.RichTextTools.Code;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Tools = global::Millwork.Controls.RichTextTools.Code; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Tools);

        // RichTextEditor.Tools
        yield return new(
            "Tools/5", "Tools", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tools = global::Millwork.Controls.RichTextTools.Heading;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Tools = global::Millwork.Controls.RichTextTools.Heading; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Tools);

        // RichTextEditor.Tools
        yield return new(
            "Tools/6", "Tools", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tools = global::Millwork.Controls.RichTextTools.Quote;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Tools = global::Millwork.Controls.RichTextTools.Quote; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Tools);

        // RichTextEditor.Tools
        yield return new(
            "Tools/7", "Tools", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tools = global::Millwork.Controls.RichTextTools.BulletList;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Tools = global::Millwork.Controls.RichTextTools.BulletList; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Tools);

        // RichTextEditor.Tools
        yield return new(
            "Tools/8", "Tools", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tools = global::Millwork.Controls.RichTextTools.NumberedList;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Tools = global::Millwork.Controls.RichTextTools.NumberedList; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Tools);

        // RichTextEditor.Tools
        yield return new(
            "Tools/9", "Tools", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tools = global::Millwork.Controls.RichTextTools.Link;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Tools = global::Millwork.Controls.RichTextTools.Link; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Tools);

        // RichTextEditor.Tools
        yield return new(
            "Tools/10", "Tools", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tools = global::Millwork.Controls.RichTextTools.All;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Tools = global::Millwork.Controls.RichTextTools.All; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Tools);

        // RichTextEditor.WordCount
        yield return new(
            "WordCount/0", "WordCount", "Millwork Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.WordCount;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).WordCount);

        // StyledElement.ActualThemeVariant
        yield return new(
            "ActualThemeVariant/0", "ActualThemeVariant", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ActualThemeVariant;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).ActualThemeVariant);

        // TemplatedControl.Background
        yield return new(
            "Background/0", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = Avalonia.Media.Brushes.Coral;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Background = Avalonia.Media.Brushes.Coral; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Background);

        // TemplatedControl.Background
        yield return new(
            "Background/1", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Background = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Background);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/0", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge; },
            o => ((global::Millwork.Controls.RichTextEditor)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/1", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge; },
            o => ((global::Millwork.Controls.RichTextEditor)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/2", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder; },
            o => ((global::Millwork.Controls.RichTextEditor)o).BackgroundSizing);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/0", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = Avalonia.Media.Brushes.Coral;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).BorderBrush = Avalonia.Media.Brushes.Coral; },
            o => ((global::Millwork.Controls.RichTextEditor)o).BorderBrush);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/1", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).BorderBrush = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).BorderBrush);

        // TemplatedControl.BorderThickness
        yield return new(
            "BorderThickness/0", "BorderThickness", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderThickness = new Thickness(12);",
            o => { ((global::Millwork.Controls.RichTextEditor)o).BorderThickness = new Thickness(12); },
            o => ((global::Millwork.Controls.RichTextEditor)o).BorderThickness);

        // Visual.Bounds
        yield return new(
            "Bounds/0", "Bounds", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Bounds;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).Bounds);

        // StyledElement.Classes
        yield return new(
            "Classes/0", "Classes", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Classes;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).Classes);

        // Visual.Clip
        yield return new(
            "Clip/0", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = Avalonia.Media.Geometry.Parse(\u0022M 0,0 L 24,0 L 12,24 Z\u0022);",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Clip = Avalonia.Media.Geometry.Parse("M 0,0 L 24,0 L 12,24 Z"); },
            o => ((global::Millwork.Controls.RichTextEditor)o).Clip);

        // Visual.Clip
        yield return new(
            "Clip/1", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Clip = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Clip);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/0", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = true;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).ClipToBounds = true; },
            o => ((global::Millwork.Controls.RichTextEditor)o).ClipToBounds);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/1", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = false;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).ClipToBounds = false; },
            o => ((global::Millwork.Controls.RichTextEditor)o).ClipToBounds);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/0", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = \u0022Flyout content\u0022 } };",
            o => { ((global::Millwork.Controls.RichTextEditor)o).ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = "Flyout content" } }; },
            o => ((global::Millwork.Controls.RichTextEditor)o).ContextFlyout);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/1", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).ContextFlyout = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).ContextFlyout);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/0", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = \u0022Context action\u0022 } } };",
            o => { ((global::Millwork.Controls.RichTextEditor)o).ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = "Context action" } } }; },
            o => ((global::Millwork.Controls.RichTextEditor)o).ContextMenu);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/1", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).ContextMenu = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).ContextMenu);

        // TemplatedControl.CornerRadius
        yield return new(
            "CornerRadius/0", "CornerRadius", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CornerRadius = new Avalonia.CornerRadius(16);",
            o => { ((global::Millwork.Controls.RichTextEditor)o).CornerRadius = new Avalonia.CornerRadius(16); },
            o => ((global::Millwork.Controls.RichTextEditor)o).CornerRadius);

        // InputElement.Cursor
        yield return new(
            "Cursor/0", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand);",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand); },
            o => ((global::Millwork.Controls.RichTextEditor)o).Cursor);

        // InputElement.Cursor
        yield return new(
            "Cursor/1", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Cursor = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Cursor);

        // StyledElement.DataContext
        yield return new(
            "DataContext/0", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = new SampleRow(\u0022Beta\u0022, 42, \u0022Group B\u0022);",
            o => { ((global::Millwork.Controls.RichTextEditor)o).DataContext = new SampleRow("Beta", 42, "Group B"); },
            o => ((global::Millwork.Controls.RichTextEditor)o).DataContext);

        // StyledElement.DataContext
        yield return new(
            "DataContext/1", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).DataContext = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).DataContext);

        // Control.DataTemplates
        yield return new(
            "DataTemplates/0", "DataTemplates", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DataTemplates;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).DataTemplates);

        // Layoutable.DesiredSize
        yield return new(
            "DesiredSize/0", "DesiredSize", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DesiredSize;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).DesiredSize);

        // Visual.Effect
        yield return new(
            "Effect/0", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = new Avalonia.Media.BlurEffect { Radius = 2 };",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Effect = new Avalonia.Media.BlurEffect { Radius = 2 }; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Effect);

        // Visual.Effect
        yield return new(
            "Effect/1", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Effect = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Effect);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/0", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FlowDirection);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/1", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FlowDirection);

        // InputElement.Focusable
        yield return new(
            "Focusable/0", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = true;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Focusable = true; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Focusable);

        // InputElement.Focusable
        yield return new(
            "Focusable/1", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = false;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Focusable = false; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Focusable);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/0", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate\u003CAvalonia.Controls.Control\u003E(() =\u003E new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) });",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate<Avalonia.Controls.Control>(() => new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) }); },
            o => ((global::Millwork.Controls.RichTextEditor)o).FocusAdorner);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/1", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FocusAdorner = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FocusAdorner);

        // TemplatedControl.FontFamily
        yield return new(
            "FontFamily/0", "FontFamily", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFamily = new Avalonia.Media.FontFamily(\u0022monospace\u0022);",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontFamily = new Avalonia.Media.FontFamily("monospace"); },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontFamily);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/0", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse(\u0022tnum\u0022) };",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse("tnum") }; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontFeatures);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/1", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontFeatures = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontFeatures);

        // TemplatedControl.FontSize
        yield return new(
            "FontSize/0", "FontSize", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontSize = 22d;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontSize = 22d; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontSize);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/0", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/1", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/2", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Condensed;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontStretch = global::Avalonia.Media.FontStretch.Condensed; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/3", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/4", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Normal;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontStretch = global::Avalonia.Media.FontStretch.Normal; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/5", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/6", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Expanded;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontStretch = global::Avalonia.Media.FontStretch.Expanded; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/7", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/8", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontStretch);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/0", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Normal;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontStyle = global::Avalonia.Media.FontStyle.Normal; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/1", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Italic;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontStyle = global::Avalonia.Media.FontStyle.Italic; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/2", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Oblique;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontStyle = global::Avalonia.Media.FontStyle.Oblique; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontStyle);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/0", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Thin;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontWeight = global::Avalonia.Media.FontWeight.Thin; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/1", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraLight;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraLight; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/2", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraLight;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontWeight = global::Avalonia.Media.FontWeight.UltraLight; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/3", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Light;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontWeight = global::Avalonia.Media.FontWeight.Light; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/4", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiLight;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontWeight = global::Avalonia.Media.FontWeight.SemiLight; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/5", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Normal;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontWeight = global::Avalonia.Media.FontWeight.Normal; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/6", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Regular;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontWeight = global::Avalonia.Media.FontWeight.Regular; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/7", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Medium;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontWeight = global::Avalonia.Media.FontWeight.Medium; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/8", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.DemiBold;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontWeight = global::Avalonia.Media.FontWeight.DemiBold; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/9", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiBold;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontWeight = global::Avalonia.Media.FontWeight.SemiBold; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/10", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Bold;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontWeight = global::Avalonia.Media.FontWeight.Bold; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/11", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBold;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBold; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/12", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBold;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBold; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/13", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Black;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontWeight = global::Avalonia.Media.FontWeight.Black; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/14", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Heavy;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontWeight = global::Avalonia.Media.FontWeight.Heavy; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/15", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Solid;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontWeight = global::Avalonia.Media.FontWeight.Solid; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/16", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/17", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBlack;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBlack; },
            o => ((global::Millwork.Controls.RichTextEditor)o).FontWeight);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/0", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = Avalonia.Media.Brushes.Coral;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Foreground = Avalonia.Media.Brushes.Coral; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Foreground);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/1", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Foreground = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Foreground);

        // InputElement.GestureRecognizers
        yield return new(
            "GestureRecognizers/0", "GestureRecognizers", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.GestureRecognizers;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).GestureRecognizers);

        // Visual.HasMirrorTransform
        yield return new(
            "HasMirrorTransform/0", "HasMirrorTransform", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.HasMirrorTransform;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).HasMirrorTransform);

        // Layoutable.Height
        yield return new(
            "Height/0", "Height", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Height = 160d;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Height = 160d; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Height);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/0", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch; },
            o => ((global::Millwork.Controls.RichTextEditor)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/1", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left; },
            o => ((global::Millwork.Controls.RichTextEditor)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/2", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center; },
            o => ((global::Millwork.Controls.RichTextEditor)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/3", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right; },
            o => ((global::Millwork.Controls.RichTextEditor)o).HorizontalAlignment);

        // Layoutable.IsArrangeValid
        yield return new(
            "IsArrangeValid/0", "IsArrangeValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsArrangeValid;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).IsArrangeValid);

        // InputElement.IsEffectivelyEnabled
        yield return new(
            "IsEffectivelyEnabled/0", "IsEffectivelyEnabled", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyEnabled;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).IsEffectivelyEnabled);

        // Visual.IsEffectivelyVisible
        yield return new(
            "IsEffectivelyVisible/0", "IsEffectivelyVisible", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyVisible;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).IsEffectivelyVisible);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/0", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = true;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).IsEnabled = true; },
            o => ((global::Millwork.Controls.RichTextEditor)o).IsEnabled);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/1", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = false;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).IsEnabled = false; },
            o => ((global::Millwork.Controls.RichTextEditor)o).IsEnabled);

        // InputElement.IsFocused
        yield return new(
            "IsFocused/0", "IsFocused", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsFocused;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).IsFocused);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/0", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = true;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).IsHitTestVisible = true; },
            o => ((global::Millwork.Controls.RichTextEditor)o).IsHitTestVisible);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/1", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = false;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).IsHitTestVisible = false; },
            o => ((global::Millwork.Controls.RichTextEditor)o).IsHitTestVisible);

        // StyledElement.IsInitialized
        yield return new(
            "IsInitialized/0", "IsInitialized", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsInitialized;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).IsInitialized);

        // InputElement.IsKeyboardFocusWithin
        yield return new(
            "IsKeyboardFocusWithin/0", "IsKeyboardFocusWithin", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsKeyboardFocusWithin;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).IsKeyboardFocusWithin);

        // Control.IsLoaded
        yield return new(
            "IsLoaded/0", "IsLoaded", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsLoaded;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).IsLoaded);

        // Layoutable.IsMeasureValid
        yield return new(
            "IsMeasureValid/0", "IsMeasureValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsMeasureValid;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).IsMeasureValid);

        // InputElement.IsPointerOver
        yield return new(
            "IsPointerOver/0", "IsPointerOver", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsPointerOver;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).IsPointerOver);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/0", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = true;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).IsTabStop = true; },
            o => ((global::Millwork.Controls.RichTextEditor)o).IsTabStop);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/1", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = false;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).IsTabStop = false; },
            o => ((global::Millwork.Controls.RichTextEditor)o).IsTabStop);

        // Visual.IsVisible
        yield return new(
            "IsVisible/0", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = true;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).IsVisible = true; },
            o => ((global::Millwork.Controls.RichTextEditor)o).IsVisible);

        // Visual.IsVisible
        yield return new(
            "IsVisible/1", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = false;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).IsVisible = false; },
            o => ((global::Millwork.Controls.RichTextEditor)o).IsVisible);

        // InputElement.KeyBindings
        yield return new(
            "KeyBindings/0", "KeyBindings", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.KeyBindings;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).KeyBindings);

        // Layoutable.Margin
        yield return new(
            "Margin/0", "Margin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Margin = new Thickness(12);",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Margin = new Thickness(12); },
            o => ((global::Millwork.Controls.RichTextEditor)o).Margin);

        // Layoutable.MaxHeight
        yield return new(
            "MaxHeight/0", "MaxHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxHeight = 800d;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).MaxHeight = 800d; },
            o => ((global::Millwork.Controls.RichTextEditor)o).MaxHeight);

        // Layoutable.MaxWidth
        yield return new(
            "MaxWidth/0", "MaxWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxWidth = 800d;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).MaxWidth = 800d; },
            o => ((global::Millwork.Controls.RichTextEditor)o).MaxWidth);

        // Layoutable.MinHeight
        yield return new(
            "MinHeight/0", "MinHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinHeight = 0d;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).MinHeight = 0d; },
            o => ((global::Millwork.Controls.RichTextEditor)o).MinHeight);

        // Layoutable.MinWidth
        yield return new(
            "MinWidth/0", "MinWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinWidth = 0d;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).MinWidth = 0d; },
            o => ((global::Millwork.Controls.RichTextEditor)o).MinWidth);

        // StyledElement.Name
        yield return new(
            "Name/0", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new RichTextEditor { Name = \u0022Name sample\u0022 };",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).Name, () => SampleSetup.Prepared(new global::Millwork.Controls.RichTextEditor { Name = "Name sample" }));

        // StyledElement.Name
        yield return new(
            "Name/1", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new RichTextEditor { Name = \u0022\u0022 };",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).Name, () => SampleSetup.Prepared(new global::Millwork.Controls.RichTextEditor { Name = "" }));

        // StyledElement.Name
        yield return new(
            "Name/2", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new RichTextEditor { Name = null };",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).Name, () => SampleSetup.Prepared(new global::Millwork.Controls.RichTextEditor { Name = null }));

        // Visual.Opacity
        yield return new(
            "Opacity/0", "Opacity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Opacity = 0.45d;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Opacity = 0.45d; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Opacity);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/0", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = Avalonia.Media.Brushes.Coral;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).OpacityMask = Avalonia.Media.Brushes.Coral; },
            o => ((global::Millwork.Controls.RichTextEditor)o).OpacityMask);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/1", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).OpacityMask = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).OpacityMask);

        // TemplatedControl.Padding
        yield return new(
            "Padding/0", "Padding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Padding = new Thickness(12);",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Padding = new Thickness(12); },
            o => ((global::Millwork.Controls.RichTextEditor)o).Padding);

        // StyledElement.Parent
        yield return new(
            "Parent/0", "Parent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Parent;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).Parent);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/0", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = new Avalonia.Media.RotateTransform(12);",
            o => { ((global::Millwork.Controls.RichTextEditor)o).RenderTransform = new Avalonia.Media.RotateTransform(12); },
            o => ((global::Millwork.Controls.RichTextEditor)o).RenderTransform);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/1", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).RenderTransform = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).RenderTransform);

        // Visual.RenderTransformOrigin
        yield return new(
            "RenderTransformOrigin/0", "RenderTransformOrigin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative);",
            o => { ((global::Millwork.Controls.RichTextEditor)o).RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative); },
            o => ((global::Millwork.Controls.RichTextEditor)o).RenderTransformOrigin);

        // StyledElement.Resources
        yield return new(
            "Resources/0", "Resources", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Resources = new Avalonia.Controls.ResourceDictionary { [\u0022VerificationAccent\u0022] = Avalonia.Media.Brushes.Coral };",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Resources = new Avalonia.Controls.ResourceDictionary { ["VerificationAccent"] = Avalonia.Media.Brushes.Coral }; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Resources);

        // StyledElement.StyleKey
        yield return new(
            "StyleKey/0", "StyleKey", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.StyleKey;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).StyleKey);

        // StyledElement.Styles
        yield return new(
            "Styles/0", "Styles", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Styles;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).Styles);

        // InputElement.TabIndex
        yield return new(
            "TabIndex/0", "TabIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TabIndex = 0;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).TabIndex = 0; },
            o => ((global::Millwork.Controls.RichTextEditor)o).TabIndex);

        // Control.Tag
        yield return new(
            "Tag/0", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = \u0022Beta\u0022;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Tag = "Beta"; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Tag);

        // Control.Tag
        yield return new(
            "Tag/1", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Tag = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Tag);

        // TemplatedControl.Template
        yield return new(
            "Template/0", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)control);",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)o); },
            o => ((global::Millwork.Controls.RichTextEditor)o).Template);

        // TemplatedControl.Template
        yield return new(
            "Template/1", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Template = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Template);

        // StyledElement.TemplatedParent
        yield return new(
            "TemplatedParent/0", "TemplatedParent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.TemplatedParent;",
            o => {  },
            o => ((global::Millwork.Controls.RichTextEditor)o).TemplatedParent);

        // StyledElement.Theme
        yield return new(
            "Theme/0", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = SampleData.Theme((Avalonia.StyledElement)control);",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Theme = SampleData.Theme((Avalonia.StyledElement)o); },
            o => ((global::Millwork.Controls.RichTextEditor)o).Theme);

        // StyledElement.Theme
        yield return new(
            "Theme/1", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Theme = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Theme);

        // Animatable.Transitions
        yield return new(
            "Transitions/0", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } };",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } }; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Transitions);

        // Animatable.Transitions
        yield return new(
            "Transitions/1", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = null;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Transitions = null; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Transitions);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/0", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = true;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).UseLayoutRounding = true; },
            o => ((global::Millwork.Controls.RichTextEditor)o).UseLayoutRounding);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/1", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = false;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).UseLayoutRounding = false; },
            o => ((global::Millwork.Controls.RichTextEditor)o).UseLayoutRounding);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/0", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch; },
            o => ((global::Millwork.Controls.RichTextEditor)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/1", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top; },
            o => ((global::Millwork.Controls.RichTextEditor)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/2", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center; },
            o => ((global::Millwork.Controls.RichTextEditor)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/3", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom; },
            o => ((global::Millwork.Controls.RichTextEditor)o).VerticalAlignment);

        // Layoutable.Width
        yield return new(
            "Width/0", "Width", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Width = 280d;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).Width = 280d; },
            o => ((global::Millwork.Controls.RichTextEditor)o).Width);

        // Visual.ZIndex
        yield return new(
            "ZIndex/0", "ZIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ZIndex = 0;",
            o => { ((global::Millwork.Controls.RichTextEditor)o).ZIndex = 0; },
            o => ((global::Millwork.Controls.RichTextEditor)o).ZIndex);
    }
    public static void WireEvents(object instance, Action<string> log)
    {
        var control = (global::Millwork.Controls.RichTextEditor)instance;
        control.FormattingApplied += (arg0, arg1) => log("FormattingApplied");
        control.PreviewRebuilt += (arg0, arg1) => log("PreviewRebuilt");
        control.GotFocus += (arg0, arg1) => log("GotFocus");
        control.LostFocus += (arg0, arg1) => log("LostFocus");
    }
}
