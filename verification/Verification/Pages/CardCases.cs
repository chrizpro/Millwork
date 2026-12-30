// Editable consumer examples for Millwork.Controls.Card.
// Generated once from the installed NuGet API. Regeneration overwrites this file.
#nullable enable
#pragma warning disable CS0618, CS8625, CS8600, CS8601, CS8602, CS8603, CS8604
using Avalonia;
using Avalonia.Controls;
using Millwork.Verification;
namespace Millwork.Verification.Pages;
public static class CardCases
{
    public static object Create()
    {
        var control = new global::Millwork.Controls.Card();
        SampleSetup.Initialize(control);
        return control;
    }
    public static IEnumerable<VerificationCase> Cases()
    {
        yield return new("Default", "Default", "Scenario", "Interact with the seeded default control. Verify appearance, keyboard focus, and pointer/touch behavior.", "SampleSetup.Initialize(control);", _ => { }, o => o);

        // Card.Actions
        yield return new(
            "Actions/0", "Actions", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Actions = \u0022Beta\u0022;",
            o => { ((global::Millwork.Controls.Card)o).Actions = "Beta"; },
            o => ((global::Millwork.Controls.Card)o).Actions);

        // Card.Actions
        yield return new(
            "Actions/1", "Actions", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Actions = null;",
            o => { ((global::Millwork.Controls.Card)o).Actions = null; },
            o => ((global::Millwork.Controls.Card)o).Actions);

        // Card.ActionsAlignment
        yield return new(
            "ActionsAlignment/0", "ActionsAlignment", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ActionsAlignment = global::Millwork.Controls.CardActionsAlignment.Start;",
            o => { ((global::Millwork.Controls.Card)o).ActionsAlignment = global::Millwork.Controls.CardActionsAlignment.Start; },
            o => ((global::Millwork.Controls.Card)o).ActionsAlignment);

        // Card.ActionsAlignment
        yield return new(
            "ActionsAlignment/1", "ActionsAlignment", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ActionsAlignment = global::Millwork.Controls.CardActionsAlignment.Center;",
            o => { ((global::Millwork.Controls.Card)o).ActionsAlignment = global::Millwork.Controls.CardActionsAlignment.Center; },
            o => ((global::Millwork.Controls.Card)o).ActionsAlignment);

        // Card.ActionsAlignment
        yield return new(
            "ActionsAlignment/2", "ActionsAlignment", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ActionsAlignment = global::Millwork.Controls.CardActionsAlignment.End;",
            o => { ((global::Millwork.Controls.Card)o).ActionsAlignment = global::Millwork.Controls.CardActionsAlignment.End; },
            o => ((global::Millwork.Controls.Card)o).ActionsAlignment);

        // Card.ActionsAlignment
        yield return new(
            "ActionsAlignment/3", "ActionsAlignment", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ActionsAlignment = global::Millwork.Controls.CardActionsAlignment.Stretch;",
            o => { ((global::Millwork.Controls.Card)o).ActionsAlignment = global::Millwork.Controls.CardActionsAlignment.Stretch; },
            o => ((global::Millwork.Controls.Card)o).ActionsAlignment);

        // Card.BusyContent
        yield return new(
            "BusyContent/0", "BusyContent", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BusyContent = \u0022Beta\u0022;",
            o => { ((global::Millwork.Controls.Card)o).BusyContent = "Beta"; },
            o => ((global::Millwork.Controls.Card)o).BusyContent);

        // Card.BusyContent
        yield return new(
            "BusyContent/1", "BusyContent", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BusyContent = null;",
            o => { ((global::Millwork.Controls.Card)o).BusyContent = null; },
            o => ((global::Millwork.Controls.Card)o).BusyContent);

        // Card.Command
        yield return new(
            "Command/0", "Command", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Command = new SampleCommand(\u0022Command\u0022);",
            o => { ((global::Millwork.Controls.Card)o).Command = new SampleCommand("Command"); },
            o => ((global::Millwork.Controls.Card)o).Command);

        // Card.Command
        yield return new(
            "Command/1", "Command", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Command = null;",
            o => { ((global::Millwork.Controls.Card)o).Command = null; },
            o => ((global::Millwork.Controls.Card)o).Command);

        // Card.CommandParameter
        yield return new(
            "CommandParameter/0", "CommandParameter", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CommandParameter = \u0022Beta\u0022;",
            o => { ((global::Millwork.Controls.Card)o).CommandParameter = "Beta"; },
            o => ((global::Millwork.Controls.Card)o).CommandParameter);

        // Card.CommandParameter
        yield return new(
            "CommandParameter/1", "CommandParameter", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CommandParameter = null;",
            o => { ((global::Millwork.Controls.Card)o).CommandParameter = null; },
            o => ((global::Millwork.Controls.Card)o).CommandParameter);

        // Card.Elevation
        yield return new(
            "Elevation/0", "Elevation", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Elevation = 3;",
            o => { ((global::Millwork.Controls.Card)o).Elevation = 3; },
            o => ((global::Millwork.Controls.Card)o).Elevation);

        // Card.EmptyContent
        yield return new(
            "EmptyContent/0", "EmptyContent", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.EmptyContent = \u0022Beta\u0022;",
            o => { ((global::Millwork.Controls.Card)o).EmptyContent = "Beta"; },
            o => ((global::Millwork.Controls.Card)o).EmptyContent);

        // Card.EmptyContent
        yield return new(
            "EmptyContent/1", "EmptyContent", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.EmptyContent = null;",
            o => { ((global::Millwork.Controls.Card)o).EmptyContent = null; },
            o => ((global::Millwork.Controls.Card)o).EmptyContent);

        // Card.ExpandedContent
        yield return new(
            "ExpandedContent/0", "ExpandedContent", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ExpandedContent = \u0022Beta\u0022;",
            o => { ((global::Millwork.Controls.Card)o).ExpandedContent = "Beta"; },
            o => ((global::Millwork.Controls.Card)o).ExpandedContent);

        // Card.ExpandedContent
        yield return new(
            "ExpandedContent/1", "ExpandedContent", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ExpandedContent = null;",
            o => { ((global::Millwork.Controls.Card)o).ExpandedContent = null; },
            o => ((global::Millwork.Controls.Card)o).ExpandedContent);

        // Card.ExpandedContentTemplate
        yield return new(
            "ExpandedContentTemplate/0", "ExpandedContentTemplate", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ExpandedContentTemplate = SampleData.ItemTemplate();",
            o => { ((global::Millwork.Controls.Card)o).ExpandedContentTemplate = SampleData.ItemTemplate(); },
            o => ((global::Millwork.Controls.Card)o).ExpandedContentTemplate);

        // Card.ExpandedContentTemplate
        yield return new(
            "ExpandedContentTemplate/1", "ExpandedContentTemplate", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ExpandedContentTemplate = null;",
            o => { ((global::Millwork.Controls.Card)o).ExpandedContentTemplate = null; },
            o => ((global::Millwork.Controls.Card)o).ExpandedContentTemplate);

        // Card.Footer
        yield return new(
            "Footer/0", "Footer", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Footer = \u0022Beta\u0022;",
            o => { ((global::Millwork.Controls.Card)o).Footer = "Beta"; },
            o => ((global::Millwork.Controls.Card)o).Footer);

        // Card.Footer
        yield return new(
            "Footer/1", "Footer", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Footer = null;",
            o => { ((global::Millwork.Controls.Card)o).Footer = null; },
            o => ((global::Millwork.Controls.Card)o).Footer);

        // Card.FooterTemplate
        yield return new(
            "FooterTemplate/0", "FooterTemplate", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FooterTemplate = SampleData.ItemTemplate();",
            o => { ((global::Millwork.Controls.Card)o).FooterTemplate = SampleData.ItemTemplate(); },
            o => ((global::Millwork.Controls.Card)o).FooterTemplate);

        // Card.FooterTemplate
        yield return new(
            "FooterTemplate/1", "FooterTemplate", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FooterTemplate = null;",
            o => { ((global::Millwork.Controls.Card)o).FooterTemplate = null; },
            o => ((global::Millwork.Controls.Card)o).FooterTemplate);

        // Card.Header
        yield return new(
            "Header/0", "Header", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Header = \u0022Beta\u0022;",
            o => { ((global::Millwork.Controls.Card)o).Header = "Beta"; },
            o => ((global::Millwork.Controls.Card)o).Header);

        // Card.Header
        yield return new(
            "Header/1", "Header", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Header = null;",
            o => { ((global::Millwork.Controls.Card)o).Header = null; },
            o => ((global::Millwork.Controls.Card)o).Header);

        // Card.HeaderTemplate
        yield return new(
            "HeaderTemplate/0", "HeaderTemplate", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HeaderTemplate = SampleData.ItemTemplate();",
            o => { ((global::Millwork.Controls.Card)o).HeaderTemplate = SampleData.ItemTemplate(); },
            o => ((global::Millwork.Controls.Card)o).HeaderTemplate);

        // Card.HeaderTemplate
        yield return new(
            "HeaderTemplate/1", "HeaderTemplate", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HeaderTemplate = null;",
            o => { ((global::Millwork.Controls.Card)o).HeaderTemplate = null; },
            o => ((global::Millwork.Controls.Card)o).HeaderTemplate);

        // Card.Icon
        yield return new(
            "Icon/0", "Icon", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Icon = SampleData.Icon();",
            o => { ((global::Millwork.Controls.Card)o).Icon = SampleData.Icon(); },
            o => ((global::Millwork.Controls.Card)o).Icon);

        // Card.Icon
        yield return new(
            "Icon/1", "Icon", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Icon = null;",
            o => { ((global::Millwork.Controls.Card)o).Icon = null; },
            o => ((global::Millwork.Controls.Card)o).Icon);

        // Card.IconTemplate
        yield return new(
            "IconTemplate/0", "IconTemplate", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IconTemplate = SampleData.ItemTemplate();",
            o => { ((global::Millwork.Controls.Card)o).IconTemplate = SampleData.ItemTemplate(); },
            o => ((global::Millwork.Controls.Card)o).IconTemplate);

        // Card.IconTemplate
        yield return new(
            "IconTemplate/1", "IconTemplate", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IconTemplate = null;",
            o => { ((global::Millwork.Controls.Card)o).IconTemplate = null; },
            o => ((global::Millwork.Controls.Card)o).IconTemplate);

        // Card.IsBusy
        yield return new(
            "IsBusy/0", "IsBusy", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsBusy = true;",
            o => { ((global::Millwork.Controls.Card)o).IsBusy = true; },
            o => ((global::Millwork.Controls.Card)o).IsBusy);

        // Card.IsBusy
        yield return new(
            "IsBusy/1", "IsBusy", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsBusy = false;",
            o => { ((global::Millwork.Controls.Card)o).IsBusy = false; },
            o => ((global::Millwork.Controls.Card)o).IsBusy);

        // Card.IsClickable
        yield return new(
            "IsClickable/0", "IsClickable", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsClickable = true;",
            o => { ((global::Millwork.Controls.Card)o).IsClickable = true; },
            o => ((global::Millwork.Controls.Card)o).IsClickable);

        // Card.IsClickable
        yield return new(
            "IsClickable/1", "IsClickable", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsClickable = false;",
            o => { ((global::Millwork.Controls.Card)o).IsClickable = false; },
            o => ((global::Millwork.Controls.Card)o).IsClickable);

        // Card.IsExpandable
        yield return new(
            "IsExpandable/0", "IsExpandable", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsExpandable = true;",
            o => { ((global::Millwork.Controls.Card)o).IsExpandable = true; },
            o => ((global::Millwork.Controls.Card)o).IsExpandable);

        // Card.IsExpandable
        yield return new(
            "IsExpandable/1", "IsExpandable", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsExpandable = false;",
            o => { ((global::Millwork.Controls.Card)o).IsExpandable = false; },
            o => ((global::Millwork.Controls.Card)o).IsExpandable);

        // Card.IsExpanded
        yield return new(
            "IsExpanded/0", "IsExpanded", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsExpanded = true;",
            o => { ((global::Millwork.Controls.Card)o).IsExpanded = true; },
            o => ((global::Millwork.Controls.Card)o).IsExpanded);

        // Card.IsExpanded
        yield return new(
            "IsExpanded/1", "IsExpanded", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsExpanded = false;",
            o => { ((global::Millwork.Controls.Card)o).IsExpanded = false; },
            o => ((global::Millwork.Controls.Card)o).IsExpanded);

        // Card.IsLoading
        yield return new(
            "IsLoading/0", "IsLoading", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsLoading = true;",
            o => { ((global::Millwork.Controls.Card)o).IsLoading = true; },
            o => ((global::Millwork.Controls.Card)o).IsLoading);

        // Card.IsLoading
        yield return new(
            "IsLoading/1", "IsLoading", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsLoading = false;",
            o => { ((global::Millwork.Controls.Card)o).IsLoading = false; },
            o => ((global::Millwork.Controls.Card)o).IsLoading);

        // Card.IsSelectable
        yield return new(
            "IsSelectable/0", "IsSelectable", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsSelectable = true;",
            o => { ((global::Millwork.Controls.Card)o).IsSelectable = true; },
            o => ((global::Millwork.Controls.Card)o).IsSelectable);

        // Card.IsSelectable
        yield return new(
            "IsSelectable/1", "IsSelectable", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsSelectable = false;",
            o => { ((global::Millwork.Controls.Card)o).IsSelectable = false; },
            o => ((global::Millwork.Controls.Card)o).IsSelectable);

        // Card.IsSelected
        yield return new(
            "IsSelected/0", "IsSelected", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsSelected = true;",
            o => { ((global::Millwork.Controls.Card)o).IsSelected = true; },
            o => ((global::Millwork.Controls.Card)o).IsSelected);

        // Card.IsSelected
        yield return new(
            "IsSelected/1", "IsSelected", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsSelected = false;",
            o => { ((global::Millwork.Controls.Card)o).IsSelected = false; },
            o => ((global::Millwork.Controls.Card)o).IsSelected);

        // Card.Media
        yield return new(
            "Media/0", "Media", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Media = \u0022Beta\u0022;",
            o => { ((global::Millwork.Controls.Card)o).Media = "Beta"; },
            o => ((global::Millwork.Controls.Card)o).Media);

        // Card.Media
        yield return new(
            "Media/1", "Media", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Media = null;",
            o => { ((global::Millwork.Controls.Card)o).Media = null; },
            o => ((global::Millwork.Controls.Card)o).Media);

        // Card.MediaPlacement
        yield return new(
            "MediaPlacement/0", "MediaPlacement", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MediaPlacement = global::Millwork.Controls.CardMediaPlacement.Top;",
            o => { ((global::Millwork.Controls.Card)o).MediaPlacement = global::Millwork.Controls.CardMediaPlacement.Top; },
            o => ((global::Millwork.Controls.Card)o).MediaPlacement);

        // Card.MediaPlacement
        yield return new(
            "MediaPlacement/1", "MediaPlacement", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MediaPlacement = global::Millwork.Controls.CardMediaPlacement.Left;",
            o => { ((global::Millwork.Controls.Card)o).MediaPlacement = global::Millwork.Controls.CardMediaPlacement.Left; },
            o => ((global::Millwork.Controls.Card)o).MediaPlacement);

        // Card.MediaPlacement
        yield return new(
            "MediaPlacement/2", "MediaPlacement", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MediaPlacement = global::Millwork.Controls.CardMediaPlacement.Right;",
            o => { ((global::Millwork.Controls.Card)o).MediaPlacement = global::Millwork.Controls.CardMediaPlacement.Right; },
            o => ((global::Millwork.Controls.Card)o).MediaPlacement);

        // Card.MediaPlacement
        yield return new(
            "MediaPlacement/3", "MediaPlacement", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MediaPlacement = global::Millwork.Controls.CardMediaPlacement.Bottom;",
            o => { ((global::Millwork.Controls.Card)o).MediaPlacement = global::Millwork.Controls.CardMediaPlacement.Bottom; },
            o => ((global::Millwork.Controls.Card)o).MediaPlacement);

        // Card.MediaSize
        yield return new(
            "MediaSize/0", "MediaSize", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MediaSize = 4d;",
            o => { ((global::Millwork.Controls.Card)o).MediaSize = 4d; },
            o => ((global::Millwork.Controls.Card)o).MediaSize);

        // Card.MediaTemplate
        yield return new(
            "MediaTemplate/0", "MediaTemplate", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MediaTemplate = SampleData.ItemTemplate();",
            o => { ((global::Millwork.Controls.Card)o).MediaTemplate = SampleData.ItemTemplate(); },
            o => ((global::Millwork.Controls.Card)o).MediaTemplate);

        // Card.MediaTemplate
        yield return new(
            "MediaTemplate/1", "MediaTemplate", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MediaTemplate = null;",
            o => { ((global::Millwork.Controls.Card)o).MediaTemplate = null; },
            o => ((global::Millwork.Controls.Card)o).MediaTemplate);

        // Card.Size
        yield return new(
            "Size/0", "Size", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Size = global::Millwork.Controls.ControlSize.Small;",
            o => { ((global::Millwork.Controls.Card)o).Size = global::Millwork.Controls.ControlSize.Small; },
            o => ((global::Millwork.Controls.Card)o).Size);

        // Card.Size
        yield return new(
            "Size/1", "Size", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Size = global::Millwork.Controls.ControlSize.Medium;",
            o => { ((global::Millwork.Controls.Card)o).Size = global::Millwork.Controls.ControlSize.Medium; },
            o => ((global::Millwork.Controls.Card)o).Size);

        // Card.Size
        yield return new(
            "Size/2", "Size", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Size = global::Millwork.Controls.ControlSize.Large;",
            o => { ((global::Millwork.Controls.Card)o).Size = global::Millwork.Controls.ControlSize.Large; },
            o => ((global::Millwork.Controls.Card)o).Size);

        // Card.Subtitle
        yield return new(
            "Subtitle/0", "Subtitle", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Subtitle = \u0022Subtitle sample\u0022;",
            o => { ((global::Millwork.Controls.Card)o).Subtitle = "Subtitle sample"; },
            o => ((global::Millwork.Controls.Card)o).Subtitle);

        // Card.Subtitle
        yield return new(
            "Subtitle/1", "Subtitle", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Subtitle = \u0022\u0022;",
            o => { ((global::Millwork.Controls.Card)o).Subtitle = ""; },
            o => ((global::Millwork.Controls.Card)o).Subtitle);

        // Card.Subtitle
        yield return new(
            "Subtitle/2", "Subtitle", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Subtitle = null;",
            o => { ((global::Millwork.Controls.Card)o).Subtitle = null; },
            o => ((global::Millwork.Controls.Card)o).Subtitle);

        // Card.Title
        yield return new(
            "Title/0", "Title", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Title = \u0022Title sample\u0022;",
            o => { ((global::Millwork.Controls.Card)o).Title = "Title sample"; },
            o => ((global::Millwork.Controls.Card)o).Title);

        // Card.Title
        yield return new(
            "Title/1", "Title", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Title = \u0022\u0022;",
            o => { ((global::Millwork.Controls.Card)o).Title = ""; },
            o => ((global::Millwork.Controls.Card)o).Title);

        // Card.Title
        yield return new(
            "Title/2", "Title", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Title = null;",
            o => { ((global::Millwork.Controls.Card)o).Title = null; },
            o => ((global::Millwork.Controls.Card)o).Title);

        // Card.Variant
        yield return new(
            "Variant/0", "Variant", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Variant = global::Millwork.Controls.CardVariant.Elevated;",
            o => { ((global::Millwork.Controls.Card)o).Variant = global::Millwork.Controls.CardVariant.Elevated; },
            o => ((global::Millwork.Controls.Card)o).Variant);

        // Card.Variant
        yield return new(
            "Variant/1", "Variant", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Variant = global::Millwork.Controls.CardVariant.Outlined;",
            o => { ((global::Millwork.Controls.Card)o).Variant = global::Millwork.Controls.CardVariant.Outlined; },
            o => ((global::Millwork.Controls.Card)o).Variant);

        // Card.Variant
        yield return new(
            "Variant/2", "Variant", "Millwork Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Variant = global::Millwork.Controls.CardVariant.Filled;",
            o => { ((global::Millwork.Controls.Card)o).Variant = global::Millwork.Controls.CardVariant.Filled; },
            o => ((global::Millwork.Controls.Card)o).Variant);

        // StyledElement.ActualThemeVariant
        yield return new(
            "ActualThemeVariant/0", "ActualThemeVariant", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ActualThemeVariant;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).ActualThemeVariant);

        // TemplatedControl.Background
        yield return new(
            "Background/0", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = Avalonia.Media.Brushes.Coral;",
            o => { ((global::Millwork.Controls.Card)o).Background = Avalonia.Media.Brushes.Coral; },
            o => ((global::Millwork.Controls.Card)o).Background);

        // TemplatedControl.Background
        yield return new(
            "Background/1", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = null;",
            o => { ((global::Millwork.Controls.Card)o).Background = null; },
            o => ((global::Millwork.Controls.Card)o).Background);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/0", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge;",
            o => { ((global::Millwork.Controls.Card)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge; },
            o => ((global::Millwork.Controls.Card)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/1", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge;",
            o => { ((global::Millwork.Controls.Card)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge; },
            o => ((global::Millwork.Controls.Card)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/2", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder;",
            o => { ((global::Millwork.Controls.Card)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder; },
            o => ((global::Millwork.Controls.Card)o).BackgroundSizing);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/0", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = Avalonia.Media.Brushes.Coral;",
            o => { ((global::Millwork.Controls.Card)o).BorderBrush = Avalonia.Media.Brushes.Coral; },
            o => ((global::Millwork.Controls.Card)o).BorderBrush);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/1", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = null;",
            o => { ((global::Millwork.Controls.Card)o).BorderBrush = null; },
            o => ((global::Millwork.Controls.Card)o).BorderBrush);

        // TemplatedControl.BorderThickness
        yield return new(
            "BorderThickness/0", "BorderThickness", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderThickness = new Thickness(12);",
            o => { ((global::Millwork.Controls.Card)o).BorderThickness = new Thickness(12); },
            o => ((global::Millwork.Controls.Card)o).BorderThickness);

        // Visual.Bounds
        yield return new(
            "Bounds/0", "Bounds", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Bounds;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).Bounds);

        // StyledElement.Classes
        yield return new(
            "Classes/0", "Classes", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Classes;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).Classes);

        // Visual.Clip
        yield return new(
            "Clip/0", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = Avalonia.Media.Geometry.Parse(\u0022M 0,0 L 24,0 L 12,24 Z\u0022);",
            o => { ((global::Millwork.Controls.Card)o).Clip = Avalonia.Media.Geometry.Parse("M 0,0 L 24,0 L 12,24 Z"); },
            o => ((global::Millwork.Controls.Card)o).Clip);

        // Visual.Clip
        yield return new(
            "Clip/1", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = null;",
            o => { ((global::Millwork.Controls.Card)o).Clip = null; },
            o => ((global::Millwork.Controls.Card)o).Clip);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/0", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = true;",
            o => { ((global::Millwork.Controls.Card)o).ClipToBounds = true; },
            o => ((global::Millwork.Controls.Card)o).ClipToBounds);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/1", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = false;",
            o => { ((global::Millwork.Controls.Card)o).ClipToBounds = false; },
            o => ((global::Millwork.Controls.Card)o).ClipToBounds);

        // ContentControl.Content
        yield return new(
            "Content/0", "Content", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Content = \u0022Beta\u0022;",
            o => { ((global::Millwork.Controls.Card)o).Content = "Beta"; },
            o => ((global::Millwork.Controls.Card)o).Content);

        // ContentControl.Content
        yield return new(
            "Content/1", "Content", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Content = null;",
            o => { ((global::Millwork.Controls.Card)o).Content = null; },
            o => ((global::Millwork.Controls.Card)o).Content);

        // ContentControl.ContentTemplate
        yield return new(
            "ContentTemplate/0", "ContentTemplate", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContentTemplate = SampleData.ItemTemplate();",
            o => { ((global::Millwork.Controls.Card)o).ContentTemplate = SampleData.ItemTemplate(); },
            o => ((global::Millwork.Controls.Card)o).ContentTemplate);

        // ContentControl.ContentTemplate
        yield return new(
            "ContentTemplate/1", "ContentTemplate", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContentTemplate = null;",
            o => { ((global::Millwork.Controls.Card)o).ContentTemplate = null; },
            o => ((global::Millwork.Controls.Card)o).ContentTemplate);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/0", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = \u0022Flyout content\u0022 } };",
            o => { ((global::Millwork.Controls.Card)o).ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = "Flyout content" } }; },
            o => ((global::Millwork.Controls.Card)o).ContextFlyout);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/1", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = null;",
            o => { ((global::Millwork.Controls.Card)o).ContextFlyout = null; },
            o => ((global::Millwork.Controls.Card)o).ContextFlyout);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/0", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = \u0022Context action\u0022 } } };",
            o => { ((global::Millwork.Controls.Card)o).ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = "Context action" } } }; },
            o => ((global::Millwork.Controls.Card)o).ContextMenu);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/1", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = null;",
            o => { ((global::Millwork.Controls.Card)o).ContextMenu = null; },
            o => ((global::Millwork.Controls.Card)o).ContextMenu);

        // TemplatedControl.CornerRadius
        yield return new(
            "CornerRadius/0", "CornerRadius", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CornerRadius = new Avalonia.CornerRadius(16);",
            o => { ((global::Millwork.Controls.Card)o).CornerRadius = new Avalonia.CornerRadius(16); },
            o => ((global::Millwork.Controls.Card)o).CornerRadius);

        // InputElement.Cursor
        yield return new(
            "Cursor/0", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand);",
            o => { ((global::Millwork.Controls.Card)o).Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand); },
            o => ((global::Millwork.Controls.Card)o).Cursor);

        // InputElement.Cursor
        yield return new(
            "Cursor/1", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = null;",
            o => { ((global::Millwork.Controls.Card)o).Cursor = null; },
            o => ((global::Millwork.Controls.Card)o).Cursor);

        // StyledElement.DataContext
        yield return new(
            "DataContext/0", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = new SampleRow(\u0022Beta\u0022, 42, \u0022Group B\u0022);",
            o => { ((global::Millwork.Controls.Card)o).DataContext = new SampleRow("Beta", 42, "Group B"); },
            o => ((global::Millwork.Controls.Card)o).DataContext);

        // StyledElement.DataContext
        yield return new(
            "DataContext/1", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = null;",
            o => { ((global::Millwork.Controls.Card)o).DataContext = null; },
            o => ((global::Millwork.Controls.Card)o).DataContext);

        // Control.DataTemplates
        yield return new(
            "DataTemplates/0", "DataTemplates", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DataTemplates;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).DataTemplates);

        // Layoutable.DesiredSize
        yield return new(
            "DesiredSize/0", "DesiredSize", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DesiredSize;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).DesiredSize);

        // Visual.Effect
        yield return new(
            "Effect/0", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = new Avalonia.Media.BlurEffect { Radius = 2 };",
            o => { ((global::Millwork.Controls.Card)o).Effect = new Avalonia.Media.BlurEffect { Radius = 2 }; },
            o => ((global::Millwork.Controls.Card)o).Effect);

        // Visual.Effect
        yield return new(
            "Effect/1", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = null;",
            o => { ((global::Millwork.Controls.Card)o).Effect = null; },
            o => ((global::Millwork.Controls.Card)o).Effect);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/0", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight;",
            o => { ((global::Millwork.Controls.Card)o).FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight; },
            o => ((global::Millwork.Controls.Card)o).FlowDirection);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/1", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft;",
            o => { ((global::Millwork.Controls.Card)o).FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft; },
            o => ((global::Millwork.Controls.Card)o).FlowDirection);

        // InputElement.Focusable
        yield return new(
            "Focusable/0", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = true;",
            o => { ((global::Millwork.Controls.Card)o).Focusable = true; },
            o => ((global::Millwork.Controls.Card)o).Focusable);

        // InputElement.Focusable
        yield return new(
            "Focusable/1", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = false;",
            o => { ((global::Millwork.Controls.Card)o).Focusable = false; },
            o => ((global::Millwork.Controls.Card)o).Focusable);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/0", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate\u003CAvalonia.Controls.Control\u003E(() =\u003E new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) });",
            o => { ((global::Millwork.Controls.Card)o).FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate<Avalonia.Controls.Control>(() => new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) }); },
            o => ((global::Millwork.Controls.Card)o).FocusAdorner);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/1", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = null;",
            o => { ((global::Millwork.Controls.Card)o).FocusAdorner = null; },
            o => ((global::Millwork.Controls.Card)o).FocusAdorner);

        // TemplatedControl.FontFamily
        yield return new(
            "FontFamily/0", "FontFamily", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFamily = new Avalonia.Media.FontFamily(\u0022monospace\u0022);",
            o => { ((global::Millwork.Controls.Card)o).FontFamily = new Avalonia.Media.FontFamily("monospace"); },
            o => ((global::Millwork.Controls.Card)o).FontFamily);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/0", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse(\u0022tnum\u0022) };",
            o => { ((global::Millwork.Controls.Card)o).FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse("tnum") }; },
            o => ((global::Millwork.Controls.Card)o).FontFeatures);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/1", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = null;",
            o => { ((global::Millwork.Controls.Card)o).FontFeatures = null; },
            o => ((global::Millwork.Controls.Card)o).FontFeatures);

        // TemplatedControl.FontSize
        yield return new(
            "FontSize/0", "FontSize", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontSize = 22d;",
            o => { ((global::Millwork.Controls.Card)o).FontSize = 22d; },
            o => ((global::Millwork.Controls.Card)o).FontSize);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/0", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed;",
            o => { ((global::Millwork.Controls.Card)o).FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed; },
            o => ((global::Millwork.Controls.Card)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/1", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed;",
            o => { ((global::Millwork.Controls.Card)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed; },
            o => ((global::Millwork.Controls.Card)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/2", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Condensed;",
            o => { ((global::Millwork.Controls.Card)o).FontStretch = global::Avalonia.Media.FontStretch.Condensed; },
            o => ((global::Millwork.Controls.Card)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/3", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed;",
            o => { ((global::Millwork.Controls.Card)o).FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed; },
            o => ((global::Millwork.Controls.Card)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/4", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Normal;",
            o => { ((global::Millwork.Controls.Card)o).FontStretch = global::Avalonia.Media.FontStretch.Normal; },
            o => ((global::Millwork.Controls.Card)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/5", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded;",
            o => { ((global::Millwork.Controls.Card)o).FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded; },
            o => ((global::Millwork.Controls.Card)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/6", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Expanded;",
            o => { ((global::Millwork.Controls.Card)o).FontStretch = global::Avalonia.Media.FontStretch.Expanded; },
            o => ((global::Millwork.Controls.Card)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/7", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded;",
            o => { ((global::Millwork.Controls.Card)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded; },
            o => ((global::Millwork.Controls.Card)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/8", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded;",
            o => { ((global::Millwork.Controls.Card)o).FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded; },
            o => ((global::Millwork.Controls.Card)o).FontStretch);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/0", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Normal;",
            o => { ((global::Millwork.Controls.Card)o).FontStyle = global::Avalonia.Media.FontStyle.Normal; },
            o => ((global::Millwork.Controls.Card)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/1", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Italic;",
            o => { ((global::Millwork.Controls.Card)o).FontStyle = global::Avalonia.Media.FontStyle.Italic; },
            o => ((global::Millwork.Controls.Card)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/2", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Oblique;",
            o => { ((global::Millwork.Controls.Card)o).FontStyle = global::Avalonia.Media.FontStyle.Oblique; },
            o => ((global::Millwork.Controls.Card)o).FontStyle);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/0", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Thin;",
            o => { ((global::Millwork.Controls.Card)o).FontWeight = global::Avalonia.Media.FontWeight.Thin; },
            o => ((global::Millwork.Controls.Card)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/1", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraLight;",
            o => { ((global::Millwork.Controls.Card)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraLight; },
            o => ((global::Millwork.Controls.Card)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/2", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraLight;",
            o => { ((global::Millwork.Controls.Card)o).FontWeight = global::Avalonia.Media.FontWeight.UltraLight; },
            o => ((global::Millwork.Controls.Card)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/3", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Light;",
            o => { ((global::Millwork.Controls.Card)o).FontWeight = global::Avalonia.Media.FontWeight.Light; },
            o => ((global::Millwork.Controls.Card)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/4", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiLight;",
            o => { ((global::Millwork.Controls.Card)o).FontWeight = global::Avalonia.Media.FontWeight.SemiLight; },
            o => ((global::Millwork.Controls.Card)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/5", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Normal;",
            o => { ((global::Millwork.Controls.Card)o).FontWeight = global::Avalonia.Media.FontWeight.Normal; },
            o => ((global::Millwork.Controls.Card)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/6", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Regular;",
            o => { ((global::Millwork.Controls.Card)o).FontWeight = global::Avalonia.Media.FontWeight.Regular; },
            o => ((global::Millwork.Controls.Card)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/7", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Medium;",
            o => { ((global::Millwork.Controls.Card)o).FontWeight = global::Avalonia.Media.FontWeight.Medium; },
            o => ((global::Millwork.Controls.Card)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/8", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.DemiBold;",
            o => { ((global::Millwork.Controls.Card)o).FontWeight = global::Avalonia.Media.FontWeight.DemiBold; },
            o => ((global::Millwork.Controls.Card)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/9", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiBold;",
            o => { ((global::Millwork.Controls.Card)o).FontWeight = global::Avalonia.Media.FontWeight.SemiBold; },
            o => ((global::Millwork.Controls.Card)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/10", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Bold;",
            o => { ((global::Millwork.Controls.Card)o).FontWeight = global::Avalonia.Media.FontWeight.Bold; },
            o => ((global::Millwork.Controls.Card)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/11", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBold;",
            o => { ((global::Millwork.Controls.Card)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBold; },
            o => ((global::Millwork.Controls.Card)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/12", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBold;",
            o => { ((global::Millwork.Controls.Card)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBold; },
            o => ((global::Millwork.Controls.Card)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/13", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Black;",
            o => { ((global::Millwork.Controls.Card)o).FontWeight = global::Avalonia.Media.FontWeight.Black; },
            o => ((global::Millwork.Controls.Card)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/14", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Heavy;",
            o => { ((global::Millwork.Controls.Card)o).FontWeight = global::Avalonia.Media.FontWeight.Heavy; },
            o => ((global::Millwork.Controls.Card)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/15", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Solid;",
            o => { ((global::Millwork.Controls.Card)o).FontWeight = global::Avalonia.Media.FontWeight.Solid; },
            o => ((global::Millwork.Controls.Card)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/16", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack;",
            o => { ((global::Millwork.Controls.Card)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack; },
            o => ((global::Millwork.Controls.Card)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/17", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBlack;",
            o => { ((global::Millwork.Controls.Card)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBlack; },
            o => ((global::Millwork.Controls.Card)o).FontWeight);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/0", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = Avalonia.Media.Brushes.Coral;",
            o => { ((global::Millwork.Controls.Card)o).Foreground = Avalonia.Media.Brushes.Coral; },
            o => ((global::Millwork.Controls.Card)o).Foreground);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/1", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = null;",
            o => { ((global::Millwork.Controls.Card)o).Foreground = null; },
            o => ((global::Millwork.Controls.Card)o).Foreground);

        // InputElement.GestureRecognizers
        yield return new(
            "GestureRecognizers/0", "GestureRecognizers", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.GestureRecognizers;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).GestureRecognizers);

        // Visual.HasMirrorTransform
        yield return new(
            "HasMirrorTransform/0", "HasMirrorTransform", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.HasMirrorTransform;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).HasMirrorTransform);

        // Layoutable.Height
        yield return new(
            "Height/0", "Height", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Height = 160d;",
            o => { ((global::Millwork.Controls.Card)o).Height = 160d; },
            o => ((global::Millwork.Controls.Card)o).Height);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/0", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch;",
            o => { ((global::Millwork.Controls.Card)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch; },
            o => ((global::Millwork.Controls.Card)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/1", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left;",
            o => { ((global::Millwork.Controls.Card)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left; },
            o => ((global::Millwork.Controls.Card)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/2", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center;",
            o => { ((global::Millwork.Controls.Card)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center; },
            o => ((global::Millwork.Controls.Card)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/3", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right;",
            o => { ((global::Millwork.Controls.Card)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right; },
            o => ((global::Millwork.Controls.Card)o).HorizontalAlignment);

        // ContentControl.HorizontalContentAlignment
        yield return new(
            "HorizontalContentAlignment/0", "HorizontalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch;",
            o => { ((global::Millwork.Controls.Card)o).HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch; },
            o => ((global::Millwork.Controls.Card)o).HorizontalContentAlignment);

        // ContentControl.HorizontalContentAlignment
        yield return new(
            "HorizontalContentAlignment/1", "HorizontalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Left;",
            o => { ((global::Millwork.Controls.Card)o).HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Left; },
            o => ((global::Millwork.Controls.Card)o).HorizontalContentAlignment);

        // ContentControl.HorizontalContentAlignment
        yield return new(
            "HorizontalContentAlignment/2", "HorizontalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Center;",
            o => { ((global::Millwork.Controls.Card)o).HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Center; },
            o => ((global::Millwork.Controls.Card)o).HorizontalContentAlignment);

        // ContentControl.HorizontalContentAlignment
        yield return new(
            "HorizontalContentAlignment/3", "HorizontalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Right;",
            o => { ((global::Millwork.Controls.Card)o).HorizontalContentAlignment = global::Avalonia.Layout.HorizontalAlignment.Right; },
            o => ((global::Millwork.Controls.Card)o).HorizontalContentAlignment);

        // Layoutable.IsArrangeValid
        yield return new(
            "IsArrangeValid/0", "IsArrangeValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsArrangeValid;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).IsArrangeValid);

        // InputElement.IsEffectivelyEnabled
        yield return new(
            "IsEffectivelyEnabled/0", "IsEffectivelyEnabled", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyEnabled;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).IsEffectivelyEnabled);

        // Visual.IsEffectivelyVisible
        yield return new(
            "IsEffectivelyVisible/0", "IsEffectivelyVisible", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyVisible;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).IsEffectivelyVisible);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/0", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = true;",
            o => { ((global::Millwork.Controls.Card)o).IsEnabled = true; },
            o => ((global::Millwork.Controls.Card)o).IsEnabled);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/1", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = false;",
            o => { ((global::Millwork.Controls.Card)o).IsEnabled = false; },
            o => ((global::Millwork.Controls.Card)o).IsEnabled);

        // InputElement.IsFocused
        yield return new(
            "IsFocused/0", "IsFocused", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsFocused;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).IsFocused);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/0", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = true;",
            o => { ((global::Millwork.Controls.Card)o).IsHitTestVisible = true; },
            o => ((global::Millwork.Controls.Card)o).IsHitTestVisible);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/1", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = false;",
            o => { ((global::Millwork.Controls.Card)o).IsHitTestVisible = false; },
            o => ((global::Millwork.Controls.Card)o).IsHitTestVisible);

        // StyledElement.IsInitialized
        yield return new(
            "IsInitialized/0", "IsInitialized", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsInitialized;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).IsInitialized);

        // InputElement.IsKeyboardFocusWithin
        yield return new(
            "IsKeyboardFocusWithin/0", "IsKeyboardFocusWithin", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsKeyboardFocusWithin;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).IsKeyboardFocusWithin);

        // Control.IsLoaded
        yield return new(
            "IsLoaded/0", "IsLoaded", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsLoaded;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).IsLoaded);

        // Layoutable.IsMeasureValid
        yield return new(
            "IsMeasureValid/0", "IsMeasureValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsMeasureValid;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).IsMeasureValid);

        // InputElement.IsPointerOver
        yield return new(
            "IsPointerOver/0", "IsPointerOver", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsPointerOver;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).IsPointerOver);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/0", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = true;",
            o => { ((global::Millwork.Controls.Card)o).IsTabStop = true; },
            o => ((global::Millwork.Controls.Card)o).IsTabStop);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/1", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = false;",
            o => { ((global::Millwork.Controls.Card)o).IsTabStop = false; },
            o => ((global::Millwork.Controls.Card)o).IsTabStop);

        // Visual.IsVisible
        yield return new(
            "IsVisible/0", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = true;",
            o => { ((global::Millwork.Controls.Card)o).IsVisible = true; },
            o => ((global::Millwork.Controls.Card)o).IsVisible);

        // Visual.IsVisible
        yield return new(
            "IsVisible/1", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = false;",
            o => { ((global::Millwork.Controls.Card)o).IsVisible = false; },
            o => ((global::Millwork.Controls.Card)o).IsVisible);

        // InputElement.KeyBindings
        yield return new(
            "KeyBindings/0", "KeyBindings", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.KeyBindings;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).KeyBindings);

        // Layoutable.Margin
        yield return new(
            "Margin/0", "Margin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Margin = new Thickness(12);",
            o => { ((global::Millwork.Controls.Card)o).Margin = new Thickness(12); },
            o => ((global::Millwork.Controls.Card)o).Margin);

        // Layoutable.MaxHeight
        yield return new(
            "MaxHeight/0", "MaxHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxHeight = 800d;",
            o => { ((global::Millwork.Controls.Card)o).MaxHeight = 800d; },
            o => ((global::Millwork.Controls.Card)o).MaxHeight);

        // Layoutable.MaxWidth
        yield return new(
            "MaxWidth/0", "MaxWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxWidth = 800d;",
            o => { ((global::Millwork.Controls.Card)o).MaxWidth = 800d; },
            o => ((global::Millwork.Controls.Card)o).MaxWidth);

        // Layoutable.MinHeight
        yield return new(
            "MinHeight/0", "MinHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinHeight = 0d;",
            o => { ((global::Millwork.Controls.Card)o).MinHeight = 0d; },
            o => ((global::Millwork.Controls.Card)o).MinHeight);

        // Layoutable.MinWidth
        yield return new(
            "MinWidth/0", "MinWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinWidth = 0d;",
            o => { ((global::Millwork.Controls.Card)o).MinWidth = 0d; },
            o => ((global::Millwork.Controls.Card)o).MinWidth);

        // StyledElement.Name
        yield return new(
            "Name/0", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new Card { Name = \u0022Name sample\u0022 };",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).Name, () => SampleSetup.Prepared(new global::Millwork.Controls.Card { Name = "Name sample" }));

        // StyledElement.Name
        yield return new(
            "Name/1", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new Card { Name = \u0022\u0022 };",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).Name, () => SampleSetup.Prepared(new global::Millwork.Controls.Card { Name = "" }));

        // StyledElement.Name
        yield return new(
            "Name/2", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new Card { Name = null };",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).Name, () => SampleSetup.Prepared(new global::Millwork.Controls.Card { Name = null }));

        // Visual.Opacity
        yield return new(
            "Opacity/0", "Opacity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Opacity = 0.45d;",
            o => { ((global::Millwork.Controls.Card)o).Opacity = 0.45d; },
            o => ((global::Millwork.Controls.Card)o).Opacity);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/0", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = Avalonia.Media.Brushes.Coral;",
            o => { ((global::Millwork.Controls.Card)o).OpacityMask = Avalonia.Media.Brushes.Coral; },
            o => ((global::Millwork.Controls.Card)o).OpacityMask);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/1", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = null;",
            o => { ((global::Millwork.Controls.Card)o).OpacityMask = null; },
            o => ((global::Millwork.Controls.Card)o).OpacityMask);

        // TemplatedControl.Padding
        yield return new(
            "Padding/0", "Padding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Padding = new Thickness(12);",
            o => { ((global::Millwork.Controls.Card)o).Padding = new Thickness(12); },
            o => ((global::Millwork.Controls.Card)o).Padding);

        // StyledElement.Parent
        yield return new(
            "Parent/0", "Parent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Parent;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).Parent);

        // ContentControl.Presenter
        yield return new(
            "Presenter/0", "Presenter", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Presenter;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).Presenter);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/0", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = new Avalonia.Media.RotateTransform(12);",
            o => { ((global::Millwork.Controls.Card)o).RenderTransform = new Avalonia.Media.RotateTransform(12); },
            o => ((global::Millwork.Controls.Card)o).RenderTransform);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/1", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = null;",
            o => { ((global::Millwork.Controls.Card)o).RenderTransform = null; },
            o => ((global::Millwork.Controls.Card)o).RenderTransform);

        // Visual.RenderTransformOrigin
        yield return new(
            "RenderTransformOrigin/0", "RenderTransformOrigin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative);",
            o => { ((global::Millwork.Controls.Card)o).RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative); },
            o => ((global::Millwork.Controls.Card)o).RenderTransformOrigin);

        // StyledElement.Resources
        yield return new(
            "Resources/0", "Resources", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Resources = new Avalonia.Controls.ResourceDictionary { [\u0022VerificationAccent\u0022] = Avalonia.Media.Brushes.Coral };",
            o => { ((global::Millwork.Controls.Card)o).Resources = new Avalonia.Controls.ResourceDictionary { ["VerificationAccent"] = Avalonia.Media.Brushes.Coral }; },
            o => ((global::Millwork.Controls.Card)o).Resources);

        // StyledElement.StyleKey
        yield return new(
            "StyleKey/0", "StyleKey", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.StyleKey;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).StyleKey);

        // StyledElement.Styles
        yield return new(
            "Styles/0", "Styles", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Styles;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).Styles);

        // InputElement.TabIndex
        yield return new(
            "TabIndex/0", "TabIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TabIndex = 0;",
            o => { ((global::Millwork.Controls.Card)o).TabIndex = 0; },
            o => ((global::Millwork.Controls.Card)o).TabIndex);

        // Control.Tag
        yield return new(
            "Tag/0", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = \u0022Beta\u0022;",
            o => { ((global::Millwork.Controls.Card)o).Tag = "Beta"; },
            o => ((global::Millwork.Controls.Card)o).Tag);

        // Control.Tag
        yield return new(
            "Tag/1", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = null;",
            o => { ((global::Millwork.Controls.Card)o).Tag = null; },
            o => ((global::Millwork.Controls.Card)o).Tag);

        // TemplatedControl.Template
        yield return new(
            "Template/0", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)control);",
            o => { ((global::Millwork.Controls.Card)o).Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)o); },
            o => ((global::Millwork.Controls.Card)o).Template);

        // TemplatedControl.Template
        yield return new(
            "Template/1", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = null;",
            o => { ((global::Millwork.Controls.Card)o).Template = null; },
            o => ((global::Millwork.Controls.Card)o).Template);

        // StyledElement.TemplatedParent
        yield return new(
            "TemplatedParent/0", "TemplatedParent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.TemplatedParent;",
            o => {  },
            o => ((global::Millwork.Controls.Card)o).TemplatedParent);

        // StyledElement.Theme
        yield return new(
            "Theme/0", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = SampleData.Theme((Avalonia.StyledElement)control);",
            o => { ((global::Millwork.Controls.Card)o).Theme = SampleData.Theme((Avalonia.StyledElement)o); },
            o => ((global::Millwork.Controls.Card)o).Theme);

        // StyledElement.Theme
        yield return new(
            "Theme/1", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = null;",
            o => { ((global::Millwork.Controls.Card)o).Theme = null; },
            o => ((global::Millwork.Controls.Card)o).Theme);

        // Animatable.Transitions
        yield return new(
            "Transitions/0", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } };",
            o => { ((global::Millwork.Controls.Card)o).Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } }; },
            o => ((global::Millwork.Controls.Card)o).Transitions);

        // Animatable.Transitions
        yield return new(
            "Transitions/1", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = null;",
            o => { ((global::Millwork.Controls.Card)o).Transitions = null; },
            o => ((global::Millwork.Controls.Card)o).Transitions);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/0", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = true;",
            o => { ((global::Millwork.Controls.Card)o).UseLayoutRounding = true; },
            o => ((global::Millwork.Controls.Card)o).UseLayoutRounding);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/1", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = false;",
            o => { ((global::Millwork.Controls.Card)o).UseLayoutRounding = false; },
            o => ((global::Millwork.Controls.Card)o).UseLayoutRounding);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/0", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch;",
            o => { ((global::Millwork.Controls.Card)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch; },
            o => ((global::Millwork.Controls.Card)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/1", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top;",
            o => { ((global::Millwork.Controls.Card)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top; },
            o => ((global::Millwork.Controls.Card)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/2", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center;",
            o => { ((global::Millwork.Controls.Card)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center; },
            o => ((global::Millwork.Controls.Card)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/3", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom;",
            o => { ((global::Millwork.Controls.Card)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom; },
            o => ((global::Millwork.Controls.Card)o).VerticalAlignment);

        // ContentControl.VerticalContentAlignment
        yield return new(
            "VerticalContentAlignment/0", "VerticalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch;",
            o => { ((global::Millwork.Controls.Card)o).VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch; },
            o => ((global::Millwork.Controls.Card)o).VerticalContentAlignment);

        // ContentControl.VerticalContentAlignment
        yield return new(
            "VerticalContentAlignment/1", "VerticalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Top;",
            o => { ((global::Millwork.Controls.Card)o).VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Top; },
            o => ((global::Millwork.Controls.Card)o).VerticalContentAlignment);

        // ContentControl.VerticalContentAlignment
        yield return new(
            "VerticalContentAlignment/2", "VerticalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Center;",
            o => { ((global::Millwork.Controls.Card)o).VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Center; },
            o => ((global::Millwork.Controls.Card)o).VerticalContentAlignment);

        // ContentControl.VerticalContentAlignment
        yield return new(
            "VerticalContentAlignment/3", "VerticalContentAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom;",
            o => { ((global::Millwork.Controls.Card)o).VerticalContentAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom; },
            o => ((global::Millwork.Controls.Card)o).VerticalContentAlignment);

        // Layoutable.Width
        yield return new(
            "Width/0", "Width", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Width = 280d;",
            o => { ((global::Millwork.Controls.Card)o).Width = 280d; },
            o => ((global::Millwork.Controls.Card)o).Width);

        // Visual.ZIndex
        yield return new(
            "ZIndex/0", "ZIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ZIndex = 0;",
            o => { ((global::Millwork.Controls.Card)o).ZIndex = 0; },
            o => ((global::Millwork.Controls.Card)o).ZIndex);
    }
    public static void WireEvents(object instance, Action<string> log)
    {
        var control = (global::Millwork.Controls.Card)instance;
        control.Click += (arg0, arg1) => log("Click");
        control.Expanded += (arg0, arg1) => log("Expanded");
        control.Collapsed += (arg0, arg1) => log("Collapsed");
        control.Expanding += (arg0, arg1) => log("Expanding");
        control.Collapsing += (arg0, arg1) => log("Collapsing");
        control.GotFocus += (arg0, arg1) => log("GotFocus");
        control.LostFocus += (arg0, arg1) => log("LostFocus");
    }
}
