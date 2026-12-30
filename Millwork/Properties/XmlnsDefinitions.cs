using Avalonia.Metadata;

// One XAML namespace for the whole library, so consumers write a single prefix:
//   xmlns:mw="urn:millwork"
[assembly: XmlnsDefinition(MillworkXmlns.Uri, "Millwork.Controls")]
[assembly: XmlnsDefinition(MillworkXmlns.Uri, "Millwork.Primitives")]
[assembly: XmlnsDefinition(MillworkXmlns.Uri, "Millwork.Adaptive")]
[assembly: XmlnsDefinition(MillworkXmlns.Uri, "Millwork.Converters")]
[assembly: XmlnsDefinition(MillworkXmlns.Uri, "Millwork.Themes")]
[assembly: XmlnsDefinition(MillworkXmlns.Uri, "Millwork.Validation")]
[assembly: XmlnsPrefix(MillworkXmlns.Uri, "mw")]

/// <summary>The XAML namespace URI exposed by Millwork.</summary>
public static class MillworkXmlns
{
    /// <summary>The XAML namespace URI exposed by Millwork.</summary>
    public const string Uri = "urn:millwork";
}
