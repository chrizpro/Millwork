using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using AvaloniaControls.Kit.Controls;
using Xunit;

namespace AvaloniaControls.Kit.Tests;

public class PullToRefreshTests
{
    [AvaloniaTheory]
    [InlineData(0, true)]
    [InlineData(300, false)]
    public void Only_a_pull_at_the_top_of_a_list_refreshes(double scrolled, bool refreshes)
    {
        var scroller = new ScrollViewer { Content = new Border { Height = 2000, Background = Avalonia.Media.Brushes.White } };
        var refresh = new PullToRefresh { Content = scroller };
        var window = new Window { Width = 300, Height = 400, Content = refresh };
        window.Show();
        scroller.Offset = new Vector(0, scrolled);
        Dispatcher.UIThread.RunJobs();

        window.MouseDown(new Point(150, 100), MouseButton.Left);
        for (var y = 110; y <= 300; y += 10) window.MouseMove(new Point(150, y));
        window.MouseUp(new Point(150, 300), MouseButton.Left);

        Assert.Equal(refreshes, refresh.IsRefreshing);
        window.Close();
    }
}
