// Editable consumer examples for Millwork.Controls.Alert.
// Generated once from the installed NuGet API. Regeneration overwrites this file.
#nullable enable
#pragma warning disable CS0618, CS8625, CS8600, CS8601, CS8602, CS8603, CS8604
using Avalonia;
using Avalonia.Controls;
using Millwork.Verification;
namespace Millwork.Verification.Pages;
public static class AlertCases
{
    public static object Create()
    {
        var control = new global::Millwork.Controls.Alert();
        SampleSetup.Initialize(control);
        return control;
    }
    public static IEnumerable<VerificationCase> Cases()
    {
        yield return new("Default", "Default", "Scenario", "Interact with the seeded default control. Verify appearance, keyboard focus, and pointer/touch behavior.", "SampleSetup.Initialize(control);", _ => { }, o => o);

        // Alert.ActionCommand
        yield return new(
            "ActionCommand/0", "ActionCommand", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ActionCommand = new SampleCommand(\u0022ActionCommand\u0022);",
            o => { ((global::Millwork.Controls.Alert)o).ActionCommand = new SampleCommand("ActionCommand"); },
            o => ((global::Millwork.Controls.Alert)o).ActionCommand);

        // Alert.ActionCommand
        yield return new(
            "ActionCommand/1", "ActionCommand", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ActionCommand = null;",
            o => { ((global::Millwork.Controls.Alert)o).ActionCommand = null; },
            o => ((global::Millwork.Controls.Alert)o).ActionCommand);

        // Alert.ActionCommandParameter
        yield return new(
            "ActionCommandParameter/0", "ActionCommandParameter", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ActionCommandParameter = \u0022Beta\u0022;",
            o => { ((global::Millwork.Controls.Alert)o).ActionCommandParameter = "Beta"; },
            o => ((global::Millwork.Controls.Alert)o).ActionCommandParameter);

        // Alert.ActionCommandParameter
        yield return new(
            "ActionCommandParameter/1", "ActionCommandParameter", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ActionCommandParameter = null;",
            o => { ((global::Millwork.Controls.Alert)o).ActionCommandParameter = null; },
            o => ((global::Millwork.Controls.Alert)o).ActionCommandParameter);

        // Alert.ActionContent
        yield return new(
            "ActionContent/0", "ActionContent", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ActionContent = \u0022Beta\u0022;",
            o => { ((global::Millwork.Controls.Alert)o).ActionContent = "Beta"; },
            o => ((global::Millwork.Controls.Alert)o).ActionContent);

        // Alert.ActionContent
        yield return new(
            "ActionContent/1", "ActionContent", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ActionContent = null;",
            o => { ((global::Millwork.Controls.Alert)o).ActionContent = null; },
            o => ((global::Millwork.Controls.Alert)o).ActionContent);

        // Alert.ActionContentTemplate
        yield return new(
            "ActionContentTemplate/0", "ActionContentTemplate", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ActionContentTemplate = SampleData.ItemTemplate();",
            o => { ((global::Millwork.Controls.Alert)o).ActionContentTemplate = SampleData.ItemTemplate(); },
            o => ((global::Millwork.Controls.Alert)o).ActionContentTemplate);

        // Alert.ActionContentTemplate
        yield return new(
            "ActionContentTemplate/1", "ActionContentTemplate", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ActionContentTemplate = null;",
            o => { ((global::Millwork.Controls.Alert)o).ActionContentTemplate = null; },
            o => ((global::Millwork.Controls.Alert)o).ActionContentTemplate);

        // Alert.ActionText
        yield return new(
            "ActionText/0", "ActionText", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ActionText = \u0022Sample text for ActionText\u0022;",
            o => { ((global::Millwork.Controls.Alert)o).ActionText = "Sample text for ActionText"; },
            o => ((global::Millwork.Controls.Alert)o).ActionText);

        // Alert.ActionText
        yield return new(
            "ActionText/1", "ActionText", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ActionText = \u0022\u0022;",
            o => { ((global::Millwork.Controls.Alert)o).ActionText = ""; },
            o => ((global::Millwork.Controls.Alert)o).ActionText);

        // Alert.ActionText
        yield return new(
            "ActionText/2", "ActionText", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ActionText = null;",
            o => { ((global::Millwork.Controls.Alert)o).ActionText = null; },
            o => ((global::Millwork.Controls.Alert)o).ActionText);

        // Alert.Appearance
        yield return new(
            "Appearance/0", "Appearance", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Appearance = global::Millwork.Controls.Appearance.Solid;",
            o => { ((global::Millwork.Controls.Alert)o).Appearance = global::Millwork.Controls.Appearance.Solid; },
            o => ((global::Millwork.Controls.Alert)o).Appearance);

        // Alert.Appearance
        yield return new(
            "Appearance/1", "Appearance", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Appearance = global::Millwork.Controls.Appearance.Subtle;",
            o => { ((global::Millwork.Controls.Alert)o).Appearance = global::Millwork.Controls.Appearance.Subtle; },
            o => ((global::Millwork.Controls.Alert)o).Appearance);

        // Alert.Appearance
        yield return new(
            "Appearance/2", "Appearance", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Appearance = global::Millwork.Controls.Appearance.Outline;",
            o => { ((global::Millwork.Controls.Alert)o).Appearance = global::Millwork.Controls.Appearance.Outline; },
            o => ((global::Millwork.Controls.Alert)o).Appearance);

        // Alert.AutoHideDuration
        yield return new(
            "AutoHideDuration/0", "AutoHideDuration", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AutoHideDuration = TimeSpan.FromMilliseconds(800);",
            o => { ((global::Millwork.Controls.Alert)o).AutoHideDuration = TimeSpan.FromMilliseconds(800); },
            o => ((global::Millwork.Controls.Alert)o).AutoHideDuration);

        // Alert.CloseButtonText
        yield return new(
            "CloseButtonText/0", "CloseButtonText", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CloseButtonText = \u0022Sample text for CloseButtonText\u0022;",
            o => { ((global::Millwork.Controls.Alert)o).CloseButtonText = "Sample text for CloseButtonText"; },
            o => ((global::Millwork.Controls.Alert)o).CloseButtonText);

        // Alert.CloseButtonText
        yield return new(
            "CloseButtonText/1", "CloseButtonText", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CloseButtonText = \u0022\u0022;",
            o => { ((global::Millwork.Controls.Alert)o).CloseButtonText = ""; },
            o => ((global::Millwork.Controls.Alert)o).CloseButtonText);

        // Alert.CloseOnEscape
        yield return new(
            "CloseOnEscape/0", "CloseOnEscape", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CloseOnEscape = true;",
            o => { ((global::Millwork.Controls.Alert)o).CloseOnEscape = true; },
            o => ((global::Millwork.Controls.Alert)o).CloseOnEscape);

        // Alert.CloseOnEscape
        yield return new(
            "CloseOnEscape/1", "CloseOnEscape", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CloseOnEscape = false;",
            o => { ((global::Millwork.Controls.Alert)o).CloseOnEscape = false; },
            o => ((global::Millwork.Controls.Alert)o).CloseOnEscape);

        // Alert.DismissOnAction
        yield return new(
            "DismissOnAction/0", "DismissOnAction", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DismissOnAction = true;",
            o => { ((global::Millwork.Controls.Alert)o).DismissOnAction = true; },
            o => ((global::Millwork.Controls.Alert)o).DismissOnAction);

        // Alert.DismissOnAction
        yield return new(
            "DismissOnAction/1", "DismissOnAction", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DismissOnAction = false;",
            o => { ((global::Millwork.Controls.Alert)o).DismissOnAction = false; },
            o => ((global::Millwork.Controls.Alert)o).DismissOnAction);

        // Alert.Icon
        yield return new(
            "Icon/0", "Icon", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Icon = SampleData.Icon();",
            o => { ((global::Millwork.Controls.Alert)o).Icon = SampleData.Icon(); },
            o => ((global::Millwork.Controls.Alert)o).Icon);

        // Alert.Icon
        yield return new(
            "Icon/1", "Icon", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Icon = null;",
            o => { ((global::Millwork.Controls.Alert)o).Icon = null; },
            o => ((global::Millwork.Controls.Alert)o).Icon);

        // Alert.IconTemplate
        yield return new(
            "IconTemplate/0", "IconTemplate", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IconTemplate = SampleData.ItemTemplate();",
            o => { ((global::Millwork.Controls.Alert)o).IconTemplate = SampleData.ItemTemplate(); },
            o => ((global::Millwork.Controls.Alert)o).IconTemplate);

        // Alert.IconTemplate
        yield return new(
            "IconTemplate/1", "IconTemplate", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IconTemplate = null;",
            o => { ((global::Millwork.Controls.Alert)o).IconTemplate = null; },
            o => ((global::Millwork.Controls.Alert)o).IconTemplate);

        // Alert.IsClosable
        yield return new(
            "IsClosable/0", "IsClosable", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsClosable = true;",
            o => { ((global::Millwork.Controls.Alert)o).IsClosable = true; },
            o => ((global::Millwork.Controls.Alert)o).IsClosable);

        // Alert.IsClosable
        yield return new(
            "IsClosable/1", "IsClosable", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsClosable = false;",
            o => { ((global::Millwork.Controls.Alert)o).IsClosable = false; },
            o => ((global::Millwork.Controls.Alert)o).IsClosable);

        // Alert.IsFullWidth
        yield return new(
            "IsFullWidth/0", "IsFullWidth", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsFullWidth = true;",
            o => { ((global::Millwork.Controls.Alert)o).IsFullWidth = true; },
            o => ((global::Millwork.Controls.Alert)o).IsFullWidth);

        // Alert.IsFullWidth
        yield return new(
            "IsFullWidth/1", "IsFullWidth", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsFullWidth = false;",
            o => { ((global::Millwork.Controls.Alert)o).IsFullWidth = false; },
            o => ((global::Millwork.Controls.Alert)o).IsFullWidth);

        // Alert.IsLoading
        yield return new(
            "IsLoading/0", "IsLoading", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsLoading = true;",
            o => { ((global::Millwork.Controls.Alert)o).IsLoading = true; },
            o => ((global::Millwork.Controls.Alert)o).IsLoading);

        // Alert.IsLoading
        yield return new(
            "IsLoading/1", "IsLoading", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsLoading = false;",
            o => { ((global::Millwork.Controls.Alert)o).IsLoading = false; },
            o => ((global::Millwork.Controls.Alert)o).IsLoading);

        // Alert.IsOpen
        yield return new(
            "IsOpen/0", "IsOpen", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsOpen = true;",
            o => { ((global::Millwork.Controls.Alert)o).IsOpen = true; },
            o => ((global::Millwork.Controls.Alert)o).IsOpen);

        // Alert.IsOpen
        yield return new(
            "IsOpen/1", "IsOpen", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsOpen = false;",
            o => { ((global::Millwork.Controls.Alert)o).IsOpen = false; },
            o => ((global::Millwork.Controls.Alert)o).IsOpen);

        // Alert.LastCloseReason
        yield return new(
            "LastCloseReason/0", "LastCloseReason", "Millwork Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.LastCloseReason;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).LastCloseReason);

        // Alert.PauseOnFocus
        yield return new(
            "PauseOnFocus/0", "PauseOnFocus", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PauseOnFocus = true;",
            o => { ((global::Millwork.Controls.Alert)o).PauseOnFocus = true; },
            o => ((global::Millwork.Controls.Alert)o).PauseOnFocus);

        // Alert.PauseOnFocus
        yield return new(
            "PauseOnFocus/1", "PauseOnFocus", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PauseOnFocus = false;",
            o => { ((global::Millwork.Controls.Alert)o).PauseOnFocus = false; },
            o => ((global::Millwork.Controls.Alert)o).PauseOnFocus);

        // Alert.PauseOnPointerOver
        yield return new(
            "PauseOnPointerOver/0", "PauseOnPointerOver", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PauseOnPointerOver = true;",
            o => { ((global::Millwork.Controls.Alert)o).PauseOnPointerOver = true; },
            o => ((global::Millwork.Controls.Alert)o).PauseOnPointerOver);

        // Alert.PauseOnPointerOver
        yield return new(
            "PauseOnPointerOver/1", "PauseOnPointerOver", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PauseOnPointerOver = false;",
            o => { ((global::Millwork.Controls.Alert)o).PauseOnPointerOver = false; },
            o => ((global::Millwork.Controls.Alert)o).PauseOnPointerOver);

        // Alert.PauseWhenWindowInactive
        yield return new(
            "PauseWhenWindowInactive/0", "PauseWhenWindowInactive", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PauseWhenWindowInactive = true;",
            o => { ((global::Millwork.Controls.Alert)o).PauseWhenWindowInactive = true; },
            o => ((global::Millwork.Controls.Alert)o).PauseWhenWindowInactive);

        // Alert.PauseWhenWindowInactive
        yield return new(
            "PauseWhenWindowInactive/1", "PauseWhenWindowInactive", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.PauseWhenWindowInactive = false;",
            o => { ((global::Millwork.Controls.Alert)o).PauseWhenWindowInactive = false; },
            o => ((global::Millwork.Controls.Alert)o).PauseWhenWindowInactive);

        // Alert.Presentation
        yield return new(
            "Presentation/0", "Presentation", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Presentation = global::Millwork.Controls.AlertPresentation.Inline;",
            o => { ((global::Millwork.Controls.Alert)o).Presentation = global::Millwork.Controls.AlertPresentation.Inline; },
            o => ((global::Millwork.Controls.Alert)o).Presentation);

        // Alert.Presentation
        yield return new(
            "Presentation/1", "Presentation", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Presentation = global::Millwork.Controls.AlertPresentation.Snackbar;",
            o => { ((global::Millwork.Controls.Alert)o).Presentation = global::Millwork.Controls.AlertPresentation.Snackbar; },
            o => ((global::Millwork.Controls.Alert)o).Presentation);

        // Alert.ResumeHideDuration
        yield return new(
            "ResumeHideDuration/0", "ResumeHideDuration", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ResumeHideDuration = TimeSpan.FromMilliseconds(800);",
            o => { ((global::Millwork.Controls.Alert)o).ResumeHideDuration = TimeSpan.FromMilliseconds(800); },
            o => ((global::Millwork.Controls.Alert)o).ResumeHideDuration);

        // Alert.Severity
        yield return new(
            "Severity/0", "Severity", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Severity = global::Millwork.Controls.AlertSeverity.Info;",
            o => { ((global::Millwork.Controls.Alert)o).Severity = global::Millwork.Controls.AlertSeverity.Info; },
            o => ((global::Millwork.Controls.Alert)o).Severity);

        // Alert.Severity
        yield return new(
            "Severity/1", "Severity", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Severity = global::Millwork.Controls.AlertSeverity.Success;",
            o => { ((global::Millwork.Controls.Alert)o).Severity = global::Millwork.Controls.AlertSeverity.Success; },
            o => ((global::Millwork.Controls.Alert)o).Severity);

        // Alert.Severity
        yield return new(
            "Severity/2", "Severity", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Severity = global::Millwork.Controls.AlertSeverity.Warning;",
            o => { ((global::Millwork.Controls.Alert)o).Severity = global::Millwork.Controls.AlertSeverity.Warning; },
            o => ((global::Millwork.Controls.Alert)o).Severity);

        // Alert.Severity
        yield return new(
            "Severity/3", "Severity", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Severity = global::Millwork.Controls.AlertSeverity.Error;",
            o => { ((global::Millwork.Controls.Alert)o).Severity = global::Millwork.Controls.AlertSeverity.Error; },
            o => ((global::Millwork.Controls.Alert)o).Severity);

        // Alert.Severity
        yield return new(
            "Severity/4", "Severity", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Severity = global::Millwork.Controls.AlertSeverity.Neutral;",
            o => { ((global::Millwork.Controls.Alert)o).Severity = global::Millwork.Controls.AlertSeverity.Neutral; },
            o => ((global::Millwork.Controls.Alert)o).Severity);

        // Alert.ShowIcon
        yield return new(
            "ShowIcon/0", "ShowIcon", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowIcon = true;",
            o => { ((global::Millwork.Controls.Alert)o).ShowIcon = true; },
            o => ((global::Millwork.Controls.Alert)o).ShowIcon);

        // Alert.ShowIcon
        yield return new(
            "ShowIcon/1", "ShowIcon", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowIcon = false;",
            o => { ((global::Millwork.Controls.Alert)o).ShowIcon = false; },
            o => ((global::Millwork.Controls.Alert)o).ShowIcon);

        // Alert.Title
        yield return new(
            "Title/0", "Title", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Title = \u0022Title sample\u0022;",
            o => { ((global::Millwork.Controls.Alert)o).Title = "Title sample"; },
            o => ((global::Millwork.Controls.Alert)o).Title);

        // Alert.Title
        yield return new(
            "Title/1", "Title", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Title = \u0022\u0022;",
            o => { ((global::Millwork.Controls.Alert)o).Title = ""; },
            o => ((global::Millwork.Controls.Alert)o).Title);

        // Alert.Title
        yield return new(
            "Title/2", "Title", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Title = null;",
            o => { ((global::Millwork.Controls.Alert)o).Title = null; },
            o => ((global::Millwork.Controls.Alert)o).Title);

        // StyledElement.ActualThemeVariant
        yield return new(
            "ActualThemeVariant/0", "ActualThemeVariant", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ActualThemeVariant;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).ActualThemeVariant);

        // TemplatedControl.Background
        yield return new(
            "Background/0", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = Avalonia.Media.Brushes.Coral;",
            o => { ((global::Millwork.Controls.Alert)o).Background = Avalonia.Media.Brushes.Coral; },
            o => ((global::Millwork.Controls.Alert)o).Background);

        // TemplatedControl.Background
        yield return new(
            "Background/1", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = null;",
            o => { ((global::Millwork.Controls.Alert)o).Background = null; },
            o => ((global::Millwork.Controls.Alert)o).Background);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/0", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge;",
            o => { ((global::Millwork.Controls.Alert)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge; },
            o => ((global::Millwork.Controls.Alert)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/1", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge;",
            o => { ((global::Millwork.Controls.Alert)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge; },
            o => ((global::Millwork.Controls.Alert)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/2", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder;",
            o => { ((global::Millwork.Controls.Alert)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder; },
            o => ((global::Millwork.Controls.Alert)o).BackgroundSizing);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/0", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = Avalonia.Media.Brushes.Coral;",
            o => { ((global::Millwork.Controls.Alert)o).BorderBrush = Avalonia.Media.Brushes.Coral; },
            o => ((global::Millwork.Controls.Alert)o).BorderBrush);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/1", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = null;",
            o => { ((global::Millwork.Controls.Alert)o).BorderBrush = null; },
            o => ((global::Millwork.Controls.Alert)o).BorderBrush);

        // TemplatedControl.BorderThickness
        yield return new(
            "BorderThickness/0", "BorderThickness", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderThickness = new Thickness(12);",
            o => { ((global::Millwork.Controls.Alert)o).BorderThickness = new Thickness(12); },
            o => ((global::Millwork.Controls.Alert)o).BorderThickness);

        // Visual.Bounds
        yield return new(
            "Bounds/0", "Bounds", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Bounds;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).Bounds);

        // StyledElement.Classes
        yield return new(
            "Classes/0", "Classes", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Classes;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).Classes);

        // Visual.Clip
        yield return new(
            "Clip/0", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = Avalonia.Media.Geometry.Parse(\u0022M 0,0 L 24,0 L 12,24 Z\u0022);",
            o => { ((global::Millwork.Controls.Alert)o).Clip = Avalonia.Media.Geometry.Parse("M 0,0 L 24,0 L 12,24 Z"); },
            o => ((global::Millwork.Controls.Alert)o).Clip);

        // Visual.Clip
        yield return new(
            "Clip/1", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = null;",
            o => { ((global::Millwork.Controls.Alert)o).Clip = null; },
            o => ((global::Millwork.Controls.Alert)o).Clip);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/0", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = true;",
            o => { ((global::Millwork.Controls.Alert)o).ClipToBounds = true; },
            o => ((global::Millwork.Controls.Alert)o).ClipToBounds);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/1", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = false;",
            o => { ((global::Millwork.Controls.Alert)o).ClipToBounds = false; },
            o => ((global::Millwork.Controls.Alert)o).ClipToBounds);

        // ContentControl.Content
        yield return new(
            "Content/0", "Content", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Content = \u0022Beta\u0022;",
            o => { ((global::Millwork.Controls.Alert)o).Content = "Beta"; },
            o => ((global::Millwork.Controls.Alert)o).Content);

        // ContentControl.Content
        yield return new(
            "Content/1", "Content", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Content = null;",
            o => { ((global::Millwork.Controls.Alert)o).Content = null; },
            o => ((global::Millwork.Controls.Alert)o).Content);

        // ContentControl.ContentTemplate
        yield return new(
            "ContentTemplate/0", "ContentTemplate", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContentTemplate = SampleData.ItemTemplate();",
            o => { ((global::Millwork.Controls.Alert)o).ContentTemplate = SampleData.ItemTemplate(); },
            o => ((global::Millwork.Controls.Alert)o).ContentTemplate);

        // ContentControl.ContentTemplate
        yield return new(
            "ContentTemplate/1", "ContentTemplate", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContentTemplate = null;",
            o => { ((global::Millwork.Controls.Alert)o).ContentTemplate = null; },
            o => ((global::Millwork.Controls.Alert)o).ContentTemplate);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/0", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = \u0022Flyout content\u0022 } };",
            o => { ((global::Millwork.Controls.Alert)o).ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = "Flyout content" } }; },
            o => ((global::Millwork.Controls.Alert)o).ContextFlyout);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/1", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = null;",
            o => { ((global::Millwork.Controls.Alert)o).ContextFlyout = null; },
            o => ((global::Millwork.Controls.Alert)o).ContextFlyout);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/0", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = \u0022Context action\u0022 } } };",
            o => { ((global::Millwork.Controls.Alert)o).ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = "Context action" } } }; },
            o => ((global::Millwork.Controls.Alert)o).ContextMenu);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/1", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = null;",
            o => { ((global::Millwork.Controls.Alert)o).ContextMenu = null; },
            o => ((global::Millwork.Controls.Alert)o).ContextMenu);

        // TemplatedControl.CornerRadius
        yield return new(
            "CornerRadius/0", "CornerRadius", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CornerRadius = new Avalonia.CornerRadius(16);",
            o => { ((global::Millwork.Controls.Alert)o).CornerRadius = new Avalonia.CornerRadius(16); },
            o => ((global::Millwork.Controls.Alert)o).CornerRadius);

        // InputElement.Cursor
        yield return new(
            "Cursor/0", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand);",
            o => { ((global::Millwork.Controls.Alert)o).Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand); },
            o => ((global::Millwork.Controls.Alert)o).Cursor);

        // InputElement.Cursor
        yield return new(
            "Cursor/1", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = null;",
            o => { ((global::Millwork.Controls.Alert)o).Cursor = null; },
            o => ((global::Millwork.Controls.Alert)o).Cursor);

        // StyledElement.DataContext
        yield return new(
            "DataContext/0", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = new SampleRow(\u0022Beta\u0022, 42, \u0022Group B\u0022);",
            o => { ((global::Millwork.Controls.Alert)o).DataContext = new SampleRow("Beta", 42, "Group B"); },
            o => ((global::Millwork.Controls.Alert)o).DataContext);

        // StyledElement.DataContext
        yield return new(
            "DataContext/1", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = null;",
            o => { ((global::Millwork.Controls.Alert)o).DataContext = null; },
            o => ((global::Millwork.Controls.Alert)o).DataContext);

        // Control.DataTemplates
        yield return new(
            "DataTemplates/0", "DataTemplates", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DataTemplates;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).DataTemplates);

        // Layoutable.DesiredSize
        yield return new(
            "DesiredSize/0", "DesiredSize", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DesiredSize;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).DesiredSize);

        // Visual.Effect
        yield return new(
            "Effect/0", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = new Avalonia.Media.BlurEffect { Radius = 2 };",
            o => { ((global::Millwork.Controls.Alert)o).Effect = new Avalonia.Media.BlurEffect { Radius = 2 }; },
            o => ((global::Millwork.Controls.Alert)o).Effect);

        // Visual.Effect
        yield return new(
            "Effect/1", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = null;",
            o => { ((global::Millwork.Controls.Alert)o).Effect = null; },
            o => ((global::Millwork.Controls.Alert)o).Effect);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/0", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight;",
            o => { ((global::Millwork.Controls.Alert)o).FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight; },
            o => ((global::Millwork.Controls.Alert)o).FlowDirection);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/1", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft;",
            o => { ((global::Millwork.Controls.Alert)o).FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft; },
            o => ((global::Millwork.Controls.Alert)o).FlowDirection);

        // InputElement.Focusable
        yield return new(
            "Focusable/0", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = true;",
            o => { ((global::Millwork.Controls.Alert)o).Focusable = true; },
            o => ((global::Millwork.Controls.Alert)o).Focusable);

        // InputElement.Focusable
        yield return new(
            "Focusable/1", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = false;",
            o => { ((global::Millwork.Controls.Alert)o).Focusable = false; },
            o => ((global::Millwork.Controls.Alert)o).Focusable);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/0", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate\u003CAvalonia.Controls.Control\u003E(() =\u003E new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) });",
            o => { ((global::Millwork.Controls.Alert)o).FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate<Avalonia.Controls.Control>(() => new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) }); },
            o => ((global::Millwork.Controls.Alert)o).FocusAdorner);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/1", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = null;",
            o => { ((global::Millwork.Controls.Alert)o).FocusAdorner = null; },
            o => ((global::Millwork.Controls.Alert)o).FocusAdorner);

        // TemplatedControl.FontFamily
        yield return new(
            "FontFamily/0", "FontFamily", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFamily = new Avalonia.Media.FontFamily(\u0022monospace\u0022);",
            o => { ((global::Millwork.Controls.Alert)o).FontFamily = new Avalonia.Media.FontFamily("monospace"); },
            o => ((global::Millwork.Controls.Alert)o).FontFamily);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/0", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse(\u0022tnum\u0022) };",
            o => { ((global::Millwork.Controls.Alert)o).FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse("tnum") }; },
            o => ((global::Millwork.Controls.Alert)o).FontFeatures);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/1", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = null;",
            o => { ((global::Millwork.Controls.Alert)o).FontFeatures = null; },
            o => ((global::Millwork.Controls.Alert)o).FontFeatures);

        // TemplatedControl.FontSize
        yield return new(
            "FontSize/0", "FontSize", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontSize = 22d;",
            o => { ((global::Millwork.Controls.Alert)o).FontSize = 22d; },
            o => ((global::Millwork.Controls.Alert)o).FontSize);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/0", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed;",
            o => { ((global::Millwork.Controls.Alert)o).FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed; },
            o => ((global::Millwork.Controls.Alert)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/1", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed;",
            o => { ((global::Millwork.Controls.Alert)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed; },
            o => ((global::Millwork.Controls.Alert)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/2", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Condensed;",
            o => { ((global::Millwork.Controls.Alert)o).FontStretch = global::Avalonia.Media.FontStretch.Condensed; },
            o => ((global::Millwork.Controls.Alert)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/3", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed;",
            o => { ((global::Millwork.Controls.Alert)o).FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed; },
            o => ((global::Millwork.Controls.Alert)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/4", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Normal;",
            o => { ((global::Millwork.Controls.Alert)o).FontStretch = global::Avalonia.Media.FontStretch.Normal; },
            o => ((global::Millwork.Controls.Alert)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/5", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded;",
            o => { ((global::Millwork.Controls.Alert)o).FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded; },
            o => ((global::Millwork.Controls.Alert)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/6", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Expanded;",
            o => { ((global::Millwork.Controls.Alert)o).FontStretch = global::Avalonia.Media.FontStretch.Expanded; },
            o => ((global::Millwork.Controls.Alert)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/7", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded;",
            o => { ((global::Millwork.Controls.Alert)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded; },
            o => ((global::Millwork.Controls.Alert)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/8", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded;",
            o => { ((global::Millwork.Controls.Alert)o).FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded; },
            o => ((global::Millwork.Controls.Alert)o).FontStretch);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/0", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Normal;",
            o => { ((global::Millwork.Controls.Alert)o).FontStyle = global::Avalonia.Media.FontStyle.Normal; },
            o => ((global::Millwork.Controls.Alert)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/1", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Italic;",
            o => { ((global::Millwork.Controls.Alert)o).FontStyle = global::Avalonia.Media.FontStyle.Italic; },
            o => ((global::Millwork.Controls.Alert)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/2", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Oblique;",
            o => { ((global::Millwork.Controls.Alert)o).FontStyle = global::Avalonia.Media.FontStyle.Oblique; },
            o => ((global::Millwork.Controls.Alert)o).FontStyle);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/0", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Thin;",
            o => { ((global::Millwork.Controls.Alert)o).FontWeight = global::Avalonia.Media.FontWeight.Thin; },
            o => ((global::Millwork.Controls.Alert)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/1", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraLight;",
            o => { ((global::Millwork.Controls.Alert)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraLight; },
            o => ((global::Millwork.Controls.Alert)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/2", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraLight;",
            o => { ((global::Millwork.Controls.Alert)o).FontWeight = global::Avalonia.Media.FontWeight.UltraLight; },
            o => ((global::Millwork.Controls.Alert)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/3", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Light;",
            o => { ((global::Millwork.Controls.Alert)o).FontWeight = global::Avalonia.Media.FontWeight.Light; },
            o => ((global::Millwork.Controls.Alert)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/4", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiLight;",
            o => { ((global::Millwork.Controls.Alert)o).FontWeight = global::Avalonia.Media.FontWeight.SemiLight; },
            o => ((global::Millwork.Controls.Alert)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/5", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Normal;",
            o => { ((global::Millwork.Controls.Alert)o).FontWeight = global::Avalonia.Media.FontWeight.Normal; },
            o => ((global::Millwork.Controls.Alert)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/6", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Regular;",
            o => { ((global::Millwork.Controls.Alert)o).FontWeight = global::Avalonia.Media.FontWeight.Regular; },
            o => ((global::Millwork.Controls.Alert)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/7", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Medium;",
            o => { ((global::Millwork.Controls.Alert)o).FontWeight = global::Avalonia.Media.FontWeight.Medium; },
            o => ((global::Millwork.Controls.Alert)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/8", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.DemiBold;",
            o => { ((global::Millwork.Controls.Alert)o).FontWeight = global::Avalonia.Media.FontWeight.DemiBold; },
            o => ((global::Millwork.Controls.Alert)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/9", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiBold;",
            o => { ((global::Millwork.Controls.Alert)o).FontWeight = global::Avalonia.Media.FontWeight.SemiBold; },
            o => ((global::Millwork.Controls.Alert)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/10", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Bold;",
            o => { ((global::Millwork.Controls.Alert)o).FontWeight = global::Avalonia.Media.FontWeight.Bold; },
            o => ((global::Millwork.Controls.Alert)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/11", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBold;",
            o => { ((global::Millwork.Controls.Alert)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBold; },
            o => ((global::Millwork.Controls.Alert)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/12", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBold;",
            o => { ((global::Millwork.Controls.Alert)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBold; },
            o => ((global::Millwork.Controls.Alert)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/13", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Black;",
            o => { ((global::Millwork.Controls.Alert)o).FontWeight = global::Avalonia.Media.FontWeight.Black; },
            o => ((global::Millwork.Controls.Alert)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/14", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Heavy;",
            o => { ((global::Millwork.Controls.Alert)o).FontWeight = global::Avalonia.Media.FontWeight.Heavy; },
            o => ((global::Millwork.Controls.Alert)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/15", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Solid;",
            o => { ((global::Millwork.Controls.Alert)o).FontWeight = global::Avalonia.Media.FontWeight.Solid; },
            o => ((global::Millwork.Controls.Alert)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/16", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack;",
            o => { ((global::Millwork.Controls.Alert)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack; },
            o => ((global::Millwork.Controls.Alert)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/17", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBlack;",
            o => { ((global::Millwork.Controls.Alert)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBlack; },
            o => ((global::Millwork.Controls.Alert)o).FontWeight);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/0", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = Avalonia.Media.Brushes.Coral;",
            o => { ((global::Millwork.Controls.Alert)o).Foreground = Avalonia.Media.Brushes.Coral; },
            o => ((global::Millwork.Controls.Alert)o).Foreground);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/1", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = null;",
            o => { ((global::Millwork.Controls.Alert)o).Foreground = null; },
            o => ((global::Millwork.Controls.Alert)o).Foreground);

        // InputElement.GestureRecognizers
        yield return new(
            "GestureRecognizers/0", "GestureRecognizers", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.GestureRecognizers;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).GestureRecognizers);

        // Visual.HasMirrorTransform
        yield return new(
            "HasMirrorTransform/0", "HasMirrorTransform", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.HasMirrorTransform;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).HasMirrorTransform);

        // Layoutable.Height
        yield return new(
            "Height/0", "Height", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Height = 160d;",
            o => { ((global::Millwork.Controls.Alert)o).Height = 160d; },
            o => ((global::Millwork.Controls.Alert)o).Height);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/0", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch;",
            o => { ((global::Millwork.Controls.Alert)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch; },
            o => ((global::Millwork.Controls.Alert)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/1", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left;",
            o => { ((global::Millwork.Controls.Alert)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left; },
            o => ((global::Millwork.Controls.Alert)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/2", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center;",
            o => { ((global::Millwork.Controls.Alert)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center; },
            o => ((global::Millwork.Controls.Alert)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/3", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right;",
            o => { ((global::Millwork.Controls.Alert)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right; },
            o => ((global::Millwork.Controls.Alert)o).HorizontalAlignment);

        // ContentControl.HorizontalContentAlignment
        yield return new(
            "HorizontalContentAlignment/0", "HorizontalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch;",
            o => { ((global::Millwork.Controls.Alert)o).HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch; },
            o => ((global::Millwork.Controls.Alert)o).HorizontalContentAlignment);

        // ContentControl.HorizontalContentAlignment
        yield return new(
            "HorizontalContentAlignment/1", "HorizontalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Left;",
            o => { ((global::Millwork.Controls.Alert)o).HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Left; },
            o => ((global::Millwork.Controls.Alert)o).HorizontalContentAlignment);

        // ContentControl.HorizontalContentAlignment
        yield return new(
            "HorizontalContentAlignment/2", "HorizontalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Center;",
            o => { ((global::Millwork.Controls.Alert)o).HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Center; },
            o => ((global::Millwork.Controls.Alert)o).HorizontalContentAlignment);

        // ContentControl.HorizontalContentAlignment
        yield return new(
            "HorizontalContentAlignment/3", "HorizontalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Right;",
            o => { ((global::Millwork.Controls.Alert)o).HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Right; },
            o => ((global::Millwork.Controls.Alert)o).HorizontalContentAlignment);

        // Layoutable.IsArrangeValid
        yield return new(
            "IsArrangeValid/0", "IsArrangeValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsArrangeValid;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).IsArrangeValid);

        // InputElement.IsEffectivelyEnabled
        yield return new(
            "IsEffectivelyEnabled/0", "IsEffectivelyEnabled", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyEnabled;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).IsEffectivelyEnabled);

        // Visual.IsEffectivelyVisible
        yield return new(
            "IsEffectivelyVisible/0", "IsEffectivelyVisible", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyVisible;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).IsEffectivelyVisible);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/0", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = true;",
            o => { ((global::Millwork.Controls.Alert)o).IsEnabled = true; },
            o => ((global::Millwork.Controls.Alert)o).IsEnabled);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/1", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = false;",
            o => { ((global::Millwork.Controls.Alert)o).IsEnabled = false; },
            o => ((global::Millwork.Controls.Alert)o).IsEnabled);

        // InputElement.IsFocused
        yield return new(
            "IsFocused/0", "IsFocused", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsFocused;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).IsFocused);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/0", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = true;",
            o => { ((global::Millwork.Controls.Alert)o).IsHitTestVisible = true; },
            o => ((global::Millwork.Controls.Alert)o).IsHitTestVisible);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/1", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = false;",
            o => { ((global::Millwork.Controls.Alert)o).IsHitTestVisible = false; },
            o => ((global::Millwork.Controls.Alert)o).IsHitTestVisible);

        // StyledElement.IsInitialized
        yield return new(
            "IsInitialized/0", "IsInitialized", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsInitialized;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).IsInitialized);

        // InputElement.IsKeyboardFocusWithin
        yield return new(
            "IsKeyboardFocusWithin/0", "IsKeyboardFocusWithin", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsKeyboardFocusWithin;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).IsKeyboardFocusWithin);

        // Control.IsLoaded
        yield return new(
            "IsLoaded/0", "IsLoaded", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsLoaded;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).IsLoaded);

        // Layoutable.IsMeasureValid
        yield return new(
            "IsMeasureValid/0", "IsMeasureValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsMeasureValid;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).IsMeasureValid);

        // InputElement.IsPointerOver
        yield return new(
            "IsPointerOver/0", "IsPointerOver", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsPointerOver;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).IsPointerOver);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/0", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = true;",
            o => { ((global::Millwork.Controls.Alert)o).IsTabStop = true; },
            o => ((global::Millwork.Controls.Alert)o).IsTabStop);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/1", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = false;",
            o => { ((global::Millwork.Controls.Alert)o).IsTabStop = false; },
            o => ((global::Millwork.Controls.Alert)o).IsTabStop);

        // Visual.IsVisible
        yield return new(
            "IsVisible/0", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = true;",
            o => { ((global::Millwork.Controls.Alert)o).IsVisible = true; },
            o => ((global::Millwork.Controls.Alert)o).IsVisible);

        // Visual.IsVisible
        yield return new(
            "IsVisible/1", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = false;",
            o => { ((global::Millwork.Controls.Alert)o).IsVisible = false; },
            o => ((global::Millwork.Controls.Alert)o).IsVisible);

        // InputElement.KeyBindings
        yield return new(
            "KeyBindings/0", "KeyBindings", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.KeyBindings;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).KeyBindings);

        // Layoutable.Margin
        yield return new(
            "Margin/0", "Margin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Margin = new Thickness(12);",
            o => { ((global::Millwork.Controls.Alert)o).Margin = new Thickness(12); },
            o => ((global::Millwork.Controls.Alert)o).Margin);

        // Layoutable.MaxHeight
        yield return new(
            "MaxHeight/0", "MaxHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxHeight = 800d;",
            o => { ((global::Millwork.Controls.Alert)o).MaxHeight = 800d; },
            o => ((global::Millwork.Controls.Alert)o).MaxHeight);

        // Layoutable.MaxWidth
        yield return new(
            "MaxWidth/0", "MaxWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxWidth = 800d;",
            o => { ((global::Millwork.Controls.Alert)o).MaxWidth = 800d; },
            o => ((global::Millwork.Controls.Alert)o).MaxWidth);

        // Layoutable.MinHeight
        yield return new(
            "MinHeight/0", "MinHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinHeight = 0d;",
            o => { ((global::Millwork.Controls.Alert)o).MinHeight = 0d; },
            o => ((global::Millwork.Controls.Alert)o).MinHeight);

        // Layoutable.MinWidth
        yield return new(
            "MinWidth/0", "MinWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinWidth = 0d;",
            o => { ((global::Millwork.Controls.Alert)o).MinWidth = 0d; },
            o => ((global::Millwork.Controls.Alert)o).MinWidth);

        // StyledElement.Name
        yield return new(
            "Name/0", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new Alert { Name = \u0022Name sample\u0022 };",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).Name, () => SampleSetup.Prepared(new global::Millwork.Controls.Alert { Name = "Name sample" }));

        // StyledElement.Name
        yield return new(
            "Name/1", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new Alert { Name = \u0022\u0022 };",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).Name, () => SampleSetup.Prepared(new global::Millwork.Controls.Alert { Name = "" }));

        // StyledElement.Name
        yield return new(
            "Name/2", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new Alert { Name = null };",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).Name, () => SampleSetup.Prepared(new global::Millwork.Controls.Alert { Name = null }));

        // Visual.Opacity
        yield return new(
            "Opacity/0", "Opacity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Opacity = 0.45d;",
            o => { ((global::Millwork.Controls.Alert)o).Opacity = 0.45d; },
            o => ((global::Millwork.Controls.Alert)o).Opacity);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/0", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = Avalonia.Media.Brushes.Coral;",
            o => { ((global::Millwork.Controls.Alert)o).OpacityMask = Avalonia.Media.Brushes.Coral; },
            o => ((global::Millwork.Controls.Alert)o).OpacityMask);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/1", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = null;",
            o => { ((global::Millwork.Controls.Alert)o).OpacityMask = null; },
            o => ((global::Millwork.Controls.Alert)o).OpacityMask);

        // TemplatedControl.Padding
        yield return new(
            "Padding/0", "Padding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Padding = new Thickness(12);",
            o => { ((global::Millwork.Controls.Alert)o).Padding = new Thickness(12); },
            o => ((global::Millwork.Controls.Alert)o).Padding);

        // StyledElement.Parent
        yield return new(
            "Parent/0", "Parent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Parent;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).Parent);

        // ContentControl.Presenter
        yield return new(
            "Presenter/0", "Presenter", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Presenter;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).Presenter);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/0", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = new Avalonia.Media.RotateTransform(12);",
            o => { ((global::Millwork.Controls.Alert)o).RenderTransform = new Avalonia.Media.RotateTransform(12); },
            o => ((global::Millwork.Controls.Alert)o).RenderTransform);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/1", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = null;",
            o => { ((global::Millwork.Controls.Alert)o).RenderTransform = null; },
            o => ((global::Millwork.Controls.Alert)o).RenderTransform);

        // Visual.RenderTransformOrigin
        yield return new(
            "RenderTransformOrigin/0", "RenderTransformOrigin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative);",
            o => { ((global::Millwork.Controls.Alert)o).RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative); },
            o => ((global::Millwork.Controls.Alert)o).RenderTransformOrigin);

        // StyledElement.Resources
        yield return new(
            "Resources/0", "Resources", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Resources = new Avalonia.Controls.ResourceDictionary { [\u0022VerificationAccent\u0022] = Avalonia.Media.Brushes.Coral };",
            o => { ((global::Millwork.Controls.Alert)o).Resources = new Avalonia.Controls.ResourceDictionary { ["VerificationAccent"] = Avalonia.Media.Brushes.Coral }; },
            o => ((global::Millwork.Controls.Alert)o).Resources);

        // StyledElement.StyleKey
        yield return new(
            "StyleKey/0", "StyleKey", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.StyleKey;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).StyleKey);

        // StyledElement.Styles
        yield return new(
            "Styles/0", "Styles", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Styles;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).Styles);

        // InputElement.TabIndex
        yield return new(
            "TabIndex/0", "TabIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TabIndex = 0;",
            o => { ((global::Millwork.Controls.Alert)o).TabIndex = 0; },
            o => ((global::Millwork.Controls.Alert)o).TabIndex);

        // Control.Tag
        yield return new(
            "Tag/0", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = \u0022Beta\u0022;",
            o => { ((global::Millwork.Controls.Alert)o).Tag = "Beta"; },
            o => ((global::Millwork.Controls.Alert)o).Tag);

        // Control.Tag
        yield return new(
            "Tag/1", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = null;",
            o => { ((global::Millwork.Controls.Alert)o).Tag = null; },
            o => ((global::Millwork.Controls.Alert)o).Tag);

        // TemplatedControl.Template
        yield return new(
            "Template/0", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)control);",
            o => { ((global::Millwork.Controls.Alert)o).Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)o); },
            o => ((global::Millwork.Controls.Alert)o).Template);

        // TemplatedControl.Template
        yield return new(
            "Template/1", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = null;",
            o => { ((global::Millwork.Controls.Alert)o).Template = null; },
            o => ((global::Millwork.Controls.Alert)o).Template);

        // StyledElement.TemplatedParent
        yield return new(
            "TemplatedParent/0", "TemplatedParent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.TemplatedParent;",
            o => {  },
            o => ((global::Millwork.Controls.Alert)o).TemplatedParent);

        // StyledElement.Theme
        yield return new(
            "Theme/0", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = SampleData.Theme((Avalonia.StyledElement)control);",
            o => { ((global::Millwork.Controls.Alert)o).Theme = SampleData.Theme((Avalonia.StyledElement)o); },
            o => ((global::Millwork.Controls.Alert)o).Theme);

        // StyledElement.Theme
        yield return new(
            "Theme/1", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = null;",
            o => { ((global::Millwork.Controls.Alert)o).Theme = null; },
            o => ((global::Millwork.Controls.Alert)o).Theme);

        // Animatable.Transitions
        yield return new(
            "Transitions/0", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } };",
            o => { ((global::Millwork.Controls.Alert)o).Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } }; },
            o => ((global::Millwork.Controls.Alert)o).Transitions);

        // Animatable.Transitions
        yield return new(
            "Transitions/1", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = null;",
            o => { ((global::Millwork.Controls.Alert)o).Transitions = null; },
            o => ((global::Millwork.Controls.Alert)o).Transitions);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/0", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = true;",
            o => { ((global::Millwork.Controls.Alert)o).UseLayoutRounding = true; },
            o => ((global::Millwork.Controls.Alert)o).UseLayoutRounding);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/1", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = false;",
            o => { ((global::Millwork.Controls.Alert)o).UseLayoutRounding = false; },
            o => ((global::Millwork.Controls.Alert)o).UseLayoutRounding);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/0", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch;",
            o => { ((global::Millwork.Controls.Alert)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch; },
            o => ((global::Millwork.Controls.Alert)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/1", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top;",
            o => { ((global::Millwork.Controls.Alert)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top; },
            o => ((global::Millwork.Controls.Alert)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/2", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center;",
            o => { ((global::Millwork.Controls.Alert)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center; },
            o => ((global::Millwork.Controls.Alert)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/3", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom;",
            o => { ((global::Millwork.Controls.Alert)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom; },
            o => ((global::Millwork.Controls.Alert)o).VerticalAlignment);

        // ContentControl.VerticalContentAlignment
        yield return new(
            "VerticalContentAlignment/0", "VerticalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch;",
            o => { ((global::Millwork.Controls.Alert)o).VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch; },
            o => ((global::Millwork.Controls.Alert)o).VerticalContentAlignment);

        // ContentControl.VerticalContentAlignment
        yield return new(
            "VerticalContentAlignment/1", "VerticalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Top;",
            o => { ((global::Millwork.Controls.Alert)o).VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Top; },
            o => ((global::Millwork.Controls.Alert)o).VerticalContentAlignment);

        // ContentControl.VerticalContentAlignment
        yield return new(
            "VerticalContentAlignment/2", "VerticalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Center;",
            o => { ((global::Millwork.Controls.Alert)o).VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Center; },
            o => ((global::Millwork.Controls.Alert)o).VerticalContentAlignment);

        // ContentControl.VerticalContentAlignment
        yield return new(
            "VerticalContentAlignment/3", "VerticalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom;",
            o => { ((global::Millwork.Controls.Alert)o).VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom; },
            o => ((global::Millwork.Controls.Alert)o).VerticalContentAlignment);

        // Layoutable.Width
        yield return new(
            "Width/0", "Width", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Width = 280d;",
            o => { ((global::Millwork.Controls.Alert)o).Width = 280d; },
            o => ((global::Millwork.Controls.Alert)o).Width);

        // Visual.ZIndex
        yield return new(
            "ZIndex/0", "ZIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ZIndex = 0;",
            o => { ((global::Millwork.Controls.Alert)o).ZIndex = 0; },
            o => ((global::Millwork.Controls.Alert)o).ZIndex);
    }
    public static void WireEvents(object instance, Action<string> log)
    {
        var control = (global::Millwork.Controls.Alert)instance;
        control.ActionInvoked += (arg0, arg1) => log("ActionInvoked");
        control.Opening += (arg0, arg1) => log("Opening");
        control.Opened += (arg0, arg1) => log("Opened");
        control.Closing += (arg0, arg1) => log("Closing");
        control.Closed += (arg0, arg1) => log("Closed");
        control.GotFocus += (arg0, arg1) => log("GotFocus");
        control.LostFocus += (arg0, arg1) => log("LostFocus");
    }
}
