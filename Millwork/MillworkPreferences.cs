using Avalonia;

namespace Millwork;

/// <summary>Localized default action labels. Set MillworkPreferences.Strings on the application root.</summary>
/// <param name="Apply">The button that accepts a draft.</param>
/// <param name="Cancel">The button that abandons a draft.</param>
/// <param name="Retry">The button that tries a failed load again.</param>
/// <param name="Loading">Shown while something is loading.</param>
/// <param name="NoResults">Shown when a search finds nothing.</param>
/// <param name="Remove">What a screen reader calls the button that removes a chosen value.</param>
/// <param name="ExpandPath">What a screen reader calls the button that shows the collapsed part of a breadcrumb.</param>
/// <param name="Optional">The note under a step that can be left out.</param>
/// <param name="Skipped">The note under a step that was skipped.</param>
/// <param name="Completed">What a screen reader says about a finished step.</param>
/// <param name="TypeExample">The hint in a date or time field that can be typed in. {0} is replaced by an example in the right format.</param>
public sealed record MillworkStrings(string Apply = "Apply", string Cancel = "Cancel", string Retry = "Retry", string Loading = "Loading…", string NoResults = "No results", string Remove = "Remove", string ExpandPath = "Show full path", string Optional = "Optional", string Skipped = "Skipped", string Completed = "Completed", string TypeExample = "Type it, such as {0}");

/// <summary>Inherited application preferences shared by control subtrees.</summary>
public static class MillworkPreferences
{
    /// <summary>Defines a subtree's reduced motion preference. Applications can forward their platform setting here.</summary>
    public static readonly AttachedProperty<bool> ReduceMotionProperty = AvaloniaProperty.RegisterAttached<StyledElement, bool>("ReduceMotion", typeof(MillworkPreferences), inherits: true);
    /// <summary>Defines localized default action labels for a subtree.</summary>
    public static readonly AttachedProperty<MillworkStrings> StringsProperty = AvaloniaProperty.RegisterAttached<StyledElement, MillworkStrings>("Strings", typeof(MillworkPreferences), new(), inherits: true);
    /// <summary>Gets the reduced motion preference.</summary>
    public static bool GetReduceMotion(StyledElement element) => element.GetValue(ReduceMotionProperty);
    /// <summary>Overrides the reduced motion preference for a subtree.</summary>
    public static void SetReduceMotion(StyledElement element, bool value) => element.SetValue(ReduceMotionProperty, value);
    /// <summary>Gets the localized default labels.</summary>
    public static MillworkStrings GetStrings(StyledElement element) => element.GetValue(StringsProperty);
    /// <summary>Sets localized default labels for a subtree.</summary>
    public static void SetStrings(StyledElement element, MillworkStrings value) => element.SetValue(StringsProperty, value);
}
