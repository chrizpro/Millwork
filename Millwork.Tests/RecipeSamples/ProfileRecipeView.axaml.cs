using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Millwork.Tests.RecipeSamples;

public partial class ProfileRecipeView : UserControl
{
    public ProfileRecipeView() => AvaloniaXamlLoader.Load(this);

    private void OnEditorClosing(object? sender, Millwork.Controls.DialogClosingEventArgs e)
    {
        if (DataContext is ProfileViewModel { IsSaving: true }) e.Cancel = true;
    }
}
