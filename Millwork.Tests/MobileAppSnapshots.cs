using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Millwork.Playground.ViewModels.Docs;
using Millwork.Playground.Views.Docs;
using Xunit;

namespace Millwork.Tests;

public class MobileAppSnapshots
{
    [AvaloniaTheory]
    [InlineData(MobileAppExample.NavigationStack, "navigation-stack", "Light")]
    [InlineData(MobileAppExample.NavigationStack, "navigation-stack", "Dark")]
    [InlineData(MobileAppExample.NavigationDrawer, "navigation-drawer", "Light")]
    [InlineData(MobileAppExample.NavigationDrawer, "navigation-drawer", "Dark")]
    [InlineData(MobileAppExample.Tabs, "tabs", "Light")]
    [InlineData(MobileAppExample.Tabs, "tabs", "Dark")]
    [InlineData(MobileAppExample.Carousel, "carousel", "Light")]
    [InlineData(MobileAppExample.Carousel, "carousel", "Dark")]
    [InlineData(MobileAppExample.ActionSheet, "action-sheet", "Light")]
    [InlineData(MobileAppExample.ActionSheet, "action-sheet", "Dark")]
    [InlineData(MobileAppExample.SectionedList, "sectioned-list", "Light")]
    [InlineData(MobileAppExample.SectionedList, "sectioned-list", "Dark")]
    [InlineData(MobileAppExample.ToastHost, "toast-host", "Light")]
    [InlineData(MobileAppExample.ToastHost, "toast-host", "Dark")]
    [InlineData(MobileAppExample.Chip, "chip", "Light")]
    [InlineData(MobileAppExample.Chip, "chip", "Dark")]
    [InlineData(MobileAppExample.SegmentedControl, "segmented-control", "Light")]
    [InlineData(MobileAppExample.SegmentedControl, "segmented-control", "Dark")]
    [InlineData(MobileAppExample.SlideToConfirm, "slide-to-confirm", "Light")]
    [InlineData(MobileAppExample.SlideToConfirm, "slide-to-confirm", "Dark")]
    [InlineData(MobileAppExample.NumericStepper, "numeric-field-stepper", "Light")]
    [InlineData(MobileAppExample.NumericStepper, "numeric-field-stepper", "Dark")]
    [InlineData(MobileAppExample.OtpField, "otp-field", "Light")]
    [InlineData(MobileAppExample.OtpField, "otp-field", "Dark")]
    [InlineData(MobileAppExample.DateTimeField, "date-time-field", "Light")]
    [InlineData(MobileAppExample.DateTimeField, "date-time-field", "Dark")]
    [InlineData(MobileAppExample.TimeField, "time-field", "Light")]
    [InlineData(MobileAppExample.TimeField, "time-field", "Dark")]
    public void Focused_mobile_millwork_control(MobileAppExample example, string name, string theme)
    {
        var viewModel = new MobileAppPageViewModel(example);
        var view = new MobileAppPageView { DataContext = viewModel };

        // A plain element between the 2x layout transform and the UserControl: without it the
        // effective viewport comes out short and anything virtualized or scrolled is cut off.
        var host = new Panel { Children = { view } };

        SnapshotHarness.Capture($"{name}-{theme.ToLowerInvariant()}", theme, 390, 580, host, after: () =>
        {
            // Each figure shows its control doing the thing it is for, not waiting to be pressed.
            switch (example)
            {
                case MobileAppExample.ActionSheet:
                    viewModel.IsActionSheetOpen = true;
                    break;
                case MobileAppExample.ToastHost:
                    view.ShowSampleToasts();
                    break;
            }

            Dispatcher.UIThread.RunJobs();

            // Long enough for the sheet's rise to finish, then enough frames to draw it settled.
            Thread.Sleep(320);

            for (var pass = 0; pass < 3; pass++)
            {
                AvaloniaHeadlessPlatform.ForceRenderTimerTick();
                Dispatcher.UIThread.RunJobs();
            }
        });
    }
}
