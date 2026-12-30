using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Millwork.Controls;
using Xunit;
using MillworkButton = Millwork.Controls.Button;

namespace Millwork.Tests;

public partial class DocsFigures
{
    [AvaloniaTheory, InlineData("Light"), InlineData("Dark")]
    public void Dialog_layouts(string theme)
    {
        Figure("dialog-layouts", theme, 820, () => Columns(2,
            Example("Full width with a scrolling body", DialogHost(false)),
            Example("Full screen within the host", DialogHost(true))));
    }

    private static Control DialogHost(bool fullScreen) => new Panel
    {
        Width = 360, Height = 320,
        Children =
        {
            new TextBlock { Text = "Profile settings", Margin = new Avalonia.Thickness(16) },
            new Dialog
            {
                IsOpen = true, Title = "Edit profile", IsFullWidth = true, IsFullScreen = fullScreen,
                SurfaceMaxHeight = 270, CloseOnScrim = false,
                Content = new TextBlock { Text = "Review your settings.\n\nDisplay name: Alex Morgan\n\nNotifications: Mentions and replies\n\nLanguage: English\n\nVisibility: Team members\n\nChanges apply after saving.", TextWrapping = Avalonia.Media.TextWrapping.Wrap },
                Footer = new MillworkButton { Content = "Save changes" },
            },
        },
    };
}
