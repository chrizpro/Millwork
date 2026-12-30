using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Millwork.Controls;
using Millwork.Validation;
using Xunit;
using Button = Millwork.Controls.Button;
using CheckBox = Millwork.Controls.CheckBox;
using Rules = Millwork.Validation.Validation;

namespace Millwork.Tests.Usage;

/// <summary>Filling in a sign-up form, badly and then well.</summary>
public class FormUseTests
{
    private sealed class SignUp
    {
        public Counter Save { get; } = new();
        public TextField Email { get; } = new() { Label = "Email", Width = 300, Name = "Email" };
        public TextField Password { get; } = new() { Label = "Password", IsPassword = true, Width = 300, Name = "Password" };
        public TextField Again { get; } = new() { Label = "Again", IsPassword = true, Width = 300 };
        public CheckBox Terms { get; } = new() { Content = "I accept" };
        public Button Submit { get; } = new() { Content = "Create account", IsDefault = true };
        public Form Form { get; }

        public SignUp()
        {
            Rules.SetRule(Email, "required|email");
            Rules.SetRule(Password, "required|min:8");
            Rules.SetRule(Again, "required|matches:Password");
            Rules.SetRule(Terms, "required");
            Form = new Form { Command = Save, CommandParameter = "new", Content = new StackPanel { Spacing = 8, Margin = new Thickness(16), Children = { Email, Password, Again, Terms, Submit } } };
            Submit.Command = Form.SubmitCommand;
        }
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void It_saves_once_and_only_when_everything_is_right(bool finger)
    {
        var page = new SignUp();
        IReadOnlyList<ValidationError>? failed = null;
        var submitted = 0;
        page.Form.SubmitFailed += (_, errors) => failed = errors;
        page.Form.Submitted += (_, _) => submitted++;
        using var person = new Person(page.Form, height: 700, finger: finger);
        Assert.False(page.Form.HasErrors); // Nothing is red before anybody has typed.
        Assert.False(page.Form.IsValid);

        person.Press("Create account");
        Person.Wait(50);
        Assert.Empty(page.Save.Runs);
        Assert.Equal(4, failed?.Count);
        Assert.True(page.Email.IsKeyboardFocusWithin); // The first problem.

        person.Type("ada@example.com");
        person.Press(page.Password);
        person.Type("analytical");
        person.Press(page.Again);
        person.Type("analytica");
        person.Press("I accept");
        Assert.Equal(1, page.Form.ErrorCount);
        Assert.False(string.IsNullOrEmpty(page.Again.ErrorText));
        Assert.True(string.IsNullOrEmpty(page.Email.ErrorText));

        person.Press(page.Again);
        person.Key(PhysicalKey.End);
        person.Type("l");
        Assert.Equal(0, page.Form.ErrorCount);
        Assert.True(page.Form.IsValid);
        person.Key(PhysicalKey.Enter);
        Person.Wait(50);
        Assert.Equal(["new"], page.Save.Runs);
        Assert.Equal(1, submitted);
    }

    [AvaloniaFact]
    public void A_field_is_checked_on_leaving_it_and_corrects_itself_while_typing()
    {
        var page = new SignUp();
        using var person = new Person(page.Form, height: 700);
        person.Press(page.Email);
        person.Type("ada");
        Assert.True(string.IsNullOrEmpty(page.Email.ErrorText)); // Not while still typing.
        person.Press(page.Password);
        Assert.False(string.IsNullOrEmpty(page.Email.ErrorText));
        person.Press(page.Email);
        person.Key(PhysicalKey.End);
        person.Type("@example.com");
        Assert.True(string.IsNullOrEmpty(page.Email.ErrorText));
    }

    [AvaloniaFact]
    public void An_answer_from_the_server_shows_and_goes_when_people_edit()
    {
        var page = new SignUp();
        using var person = new Person(page.Form, height: 700);
        Assert.Equal(1, page.Form.SetErrors(new Dictionary<string, string> { ["Email"] = "That address is taken." }));
        Person.Settle();
        Assert.Contains(person.All<TextBlock>(), x => x.Text == "That address is taken.");
        Assert.False(page.Form.IsValid);
        person.Press(page.Email);
        person.Type("a");
        Assert.DoesNotContain(person.All<TextBlock>(), x => x.Text == "That address is taken.");
    }

    [AvaloniaFact]
    public void A_loaded_record_is_not_dirty_until_somebody_changes_it_and_can_be_put_back()
    {
        var page = new SignUp();
        using var person = new Person(page.Form, height: 700);
        page.Form.Reset(new Dictionary<string, object?> { ["Email"] = "ada@example.com" });
        Person.Settle();
        Assert.False(page.Form.IsDirty);
        person.Press(page.Email);
        person.Key(PhysicalKey.End);
        person.Type("x");
        Assert.True(page.Form.IsDirty);
        Assert.Equal("ada@example.comx", page.Form.GetValue("Email"));
        page.Form.Restore();
        Assert.Equal("ada@example.com", page.Email.Text);
        Assert.False(page.Form.IsDirty);
    }

    [AvaloniaFact]
    public void Restoring_keeps_a_binding()
    {
        var model = new Model("ada@example.com");
        var page = new SignUp();
        page.Email.Bind(TextBox.TextProperty, new Binding("Value") { Source = model, Mode = BindingMode.TwoWay });
        using var person = new Person(page.Form, height: 700);
        person.Press(page.Email);
        person.Key(PhysicalKey.End);
        person.Type("x");
        Assert.Equal("ada@example.comx", model.Value);
        page.Form.Restore();
        Assert.Equal("ada@example.com", model.Value);
        model.Value = "grace@example.com";
        Assert.Equal("grace@example.com", page.Email.Text);
    }

    [AvaloniaFact]
    public void Submitting_twice_while_the_server_is_asked_saves_once()
    {
        var page = new SignUp();
        var answer = new TaskCompletionSource<bool>();
        Rules.SetRule(page.Email, null);
        Rules.AddRules(page.Email, new CustomAsyncRule((_, _) => answer.Task, "Taken.") { Debounce = TimeSpan.Zero });
        using var person = new Person(page.Form, height: 700);
        page.Form.SetValue("Email", "ada@example.com");
        page.Password.Text = page.Again.Text = "analytical";
        page.Terms.IsChecked = true;
        person.Press("Create account");
        Assert.True(page.Form.IsSubmitting);
        person.Press("Create account");
        Assert.Empty(page.Save.Runs);
        answer.SetResult(true);
        Person.Wait(100);
        Assert.False(page.Form.IsSubmitting);
        Assert.Single(page.Save.Runs);
    }
}
