using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Millwork.Controls;
using Xunit;

namespace Millwork.Tests.Usage;

/// <summary>
/// Shows every control with a command and a list that live as long as the app does, as they do in a view model, and
/// closes the window. Something that is still subscribed keeps the control, and the page around it, in memory.
/// </summary>
public class LeakTests
{
    private sealed class LongLivedCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }

    private static readonly LongLivedCommand Command = new();
    private static readonly ObservableCollection<string> Items = ["Ghent", "Lyon", "Porto"];

    public static TheoryData<Type> Controls() => new(typeof(Card).Assembly.GetExportedTypes()
        .Where(type => type.Namespace == "Millwork.Controls" && typeof(Control).IsAssignableFrom(type) && !type.IsAbstract && type.GetConstructor([]) is not null));

    [AvaloniaTheory]
    [MemberData(nameof(Controls))]
    public void Closing_the_window_lets_go_of_the_control(Type type)
    {
        var control = Show(type);
        for (var i = 0; i < 20 && control.IsAlive; i++)
        {
            Person.Wait(20);
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }

        Assert.False(control.IsAlive, $"{type.Name} is still in memory.");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference Show(Type type)
    {
        var control = (Control)Activator.CreateInstance(type)!;
        foreach (var property in AvaloniaPropertyRegistry.Instance.GetRegistered(control).Where(property => !property.IsReadOnly))
        {
            if (property.PropertyType == typeof(ICommand)) control.SetValue(property, Command);
            else if (property.Name == "ItemsSource" && property.PropertyType.IsInstanceOfType(Items)) control.SetValue(property, Items);
            else if (property.Name == "IsOpen" && property.PropertyType == typeof(bool)) control.SetValue(property, true);
        }

        var window = new Window { Width = 400, Height = 400, Content = control };
        window.Show();
        Person.Wait(40);
        window.Content = null;
        window.Close();
        Person.Settle();
        return new WeakReference(control);
    }
}
