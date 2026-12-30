using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Millwork.Controls;
using Millwork.Validation;
using Millwork.Playground.ViewModels.Docs;

namespace Millwork.Playground.Views.Docs;

public partial class ValidationPageView : UserControl
{
    public ValidationPageView()
    {
        AvaloniaXamlLoader.Load(this);

        // The asynchronous rule is a function, so it is added from code; the rest are in the XAML.
        Millwork.Validation.Validation.AddRules(
            this.FindControl<TextField>("Username")!,
            new CustomAsyncRule(ValidationPageViewModel.IsUsernameFreeAsync, "{0} is taken."));
    }
}
