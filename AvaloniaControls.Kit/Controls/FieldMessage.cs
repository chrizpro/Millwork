using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AvaloniaControls.Kit.Controls;

// The error line of a field that is composed in code and so has no template to style it.
// It is hidden while there is nothing to say, so it takes no room between the parts around it.
internal static class FieldMessage
{
    public static TextBlock Create()
    {
        var text = new TextBlock { TextWrapping = TextWrapping.Wrap, IsVisible = false };
        text.PropertyChanged += (_, e) => { if (e.Property == TextBlock.TextProperty) text.IsVisible = !string.IsNullOrEmpty(text.Text); };
        text.Bind(TextBlock.ForegroundProperty, text.GetResourceObservable("KitBrushDangerText"));
        return text;
    }
}
