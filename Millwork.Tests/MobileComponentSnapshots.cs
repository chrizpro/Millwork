using Avalonia.Headless.XUnit;
using Millwork.Playground.ViewModels.Docs;
using Millwork.Playground.Views.Docs;
using Xunit;

namespace Millwork.Tests;

public class MobileComponentSnapshots
{
    [AvaloniaTheory]
    [InlineData(MobileExample.TopAppBar, "top-app-bar", "Light")]
    [InlineData(MobileExample.TopAppBar, "top-app-bar", "Dark")]
    [InlineData(MobileExample.BottomNavigation, "bottom-navigation", "Light")]
    [InlineData(MobileExample.BottomNavigation, "bottom-navigation", "Dark")]
    [InlineData(MobileExample.FloatingActionButton, "floating-action-button", "Light")]
    [InlineData(MobileExample.FloatingActionButton, "floating-action-button", "Dark")]
    [InlineData(MobileExample.SwipeActionRow, "swipe-action-row", "Light")]
    [InlineData(MobileExample.SwipeActionRow, "swipe-action-row", "Dark")]
    [InlineData(MobileExample.PullToRefresh, "pull-to-refresh", "Light")]
    [InlineData(MobileExample.PullToRefresh, "pull-to-refresh", "Dark")]
    public void Focused_mobile_control(MobileExample example, string name, string theme) => SnapshotHarness.Capture(
        $"{name}-{theme.ToLowerInvariant()}", theme, 900, 620,
        new MobilePageView { DataContext = new MobilePageViewModel(example) });
}
