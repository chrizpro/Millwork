using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Millwork.Controls;
using Xunit;

namespace Millwork.Tests.Usage;

/// <summary>Messages that come, wait their turn, and go again.</summary>
public class MessageTests
{
    private static string[] Texts(Person person) => person.All<TextBlock>().Select(x => x.Text ?? "").Where(x => x.StartsWith("Message")).Distinct().ToArray();

    [AvaloniaFact]
    public void Toasts_wait_their_turn_and_leave_by_themselves()
    {
        var host = new ToastHost { MaxVisible = 2, Duration = TimeSpan.FromMilliseconds(150) };
        var gone = new List<ToastDismissReason>();
        host.ToastDismissed += (_, e) => gone.Add(e.Reason);
        using var person = new Person(new Panel { Children = { host } });
        for (var i = 1; i <= 3; i++) host.Show($"Message {i}");
        Person.Settle();
        Assert.Equal(2, Texts(person).Length);
        Person.Wait(250);
        Assert.Contains("Message 3", Texts(person));
        Person.Wait(500);
        Assert.Empty(Texts(person));
        Assert.Equal(3, gone.Count);
        Assert.All(gone, x => Assert.Equal(ToastDismissReason.TimedOut, x));
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void The_action_of_a_toast_runs_once_and_closes_it(bool finger)
    {
        var host = new ToastHost();
        var undone = 0;
        using var person = new Person(new Panel { Children = { host } }, finger: finger);
        host.Show("Message deleted", AlertSeverity.Error, actionText: "Undo", action: () => undone++);
        Person.Wait(50);
        person.Press("Undo");
        Person.Wait(100);
        Assert.Equal(1, undone);
        Assert.Empty(Texts(person));
    }

    [AvaloniaFact]
    public void A_toast_can_stay_change_and_be_dismissed()
    {
        var host = new ToastHost { Duration = TimeSpan.FromMilliseconds(50) };
        using var person = new Person(new Panel { Children = { host } });
        var toast = host.Show("Message: uploading", duration: TimeSpan.Zero);
        Person.Wait(200);
        Assert.Equal(["Message: uploading"], Texts(person));
        Assert.True(host.Update(toast, "Message: uploaded", AlertSeverity.Success));
        Person.Settle();
        Assert.Equal(["Message: uploaded"], Texts(person));
        Assert.True(host.Dismiss(toast));
        Assert.False(host.Dismiss(toast));
        Person.Settle();
        Assert.Empty(Texts(person));

        host.Show("Message a", duration: TimeSpan.Zero);
        host.Show("Message b", duration: TimeSpan.Zero);
        host.Clear();
        Person.Settle();
        Assert.Empty(Texts(person));
    }

    [AvaloniaFact]
    public void Pressing_the_page_works_beside_a_toast()
    {
        var host = new ToastHost();
        var command = new Counter();
        using var person = new Person(new Panel { Children = { new Millwork.Controls.Button { Content = "Save", Command = command, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center }, host } });
        host.Show("Message", duration: TimeSpan.Zero);
        Person.Settle();
        person.Press("Save");
        Assert.Single(command.Runs);
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void An_alert_closes_once_and_opens_again(bool finger)
    {
        var alert = new Alert { Title = "Message", IsClosable = true, Width = 300 };
        int closing = 0, closed = 0;
        alert.Closing += (_, _) => closing++;
        alert.Closed += (_, _) => closed++;
        using var person = new Person(new StackPanel { Children = { alert } }, finger: finger);
        person.Press(alert.GetTemplateButton(person));
        Person.Wait(300);
        Assert.False(alert.IsOpen);
        Assert.Equal((1, 1), (closing, closed));
        Assert.Equal(AlertCloseReason.CloseButton, alert.LastCloseReason);
        Assert.Empty(Texts(person));
        Assert.True(alert.Open());
        Person.Wait(300);
        Assert.Equal(["Message"], Texts(person));
    }

    [AvaloniaFact]
    public void A_snackbar_closes_by_itself_and_can_be_shown_again()
    {
        var undo = new Counter();
        var bar = new Alert { Presentation = AlertPresentation.Snackbar, IsOpen = false, Content = "Message archived", AutoHideDuration = TimeSpan.FromMilliseconds(600), ActionText = "Undo", ActionCommand = undo, ActionCommandParameter = 3 };
        using var person = new Person(new Panel { Children = { bar } });
        Assert.Empty(Texts(person));
        bar.IsOpen = true;
        Person.Wait(50);
        Assert.Single(Texts(person));
        Person.Wait(900);
        Assert.False(bar.IsOpen);
        Assert.Equal(AlertCloseReason.Timeout, bar.LastCloseReason);

        bar.IsOpen = true;
        Person.Wait(50);
        person.Press("Undo");
        Person.Wait(100);
        Assert.Equal([3], undo.Runs);
        Assert.False(bar.IsOpen);
        Assert.Equal(AlertCloseReason.Action, bar.LastCloseReason);
    }
}
