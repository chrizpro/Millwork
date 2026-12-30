using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Millwork.Controls;
using Millwork.Validation;

namespace Millwork.Verification.Effects;

public static partial class Proofs
{
    private static IEnumerable<Proof> Forms() =>
    [
        P<Form>("Command", c => c.Command = new Notes(), Valid, s => { _ = s.Control.SubmitAsync(); s.Wait(40); }, s => Calls(s.Control.Command)),
        P<Form>("CommandParameter", c => c.CommandParameter = "me", c => { Valid(c); c.Command = new Notes(); }, s => { _ = s.Control.SubmitAsync(); s.Wait(40); }, s => Calls(s.Control.Command)),
        P<Form>("FocusFirstInvalid", c => c.FocusFirstInvalid = !c.FocusFirstInvalid, when: Submit, see: s => s.Focused()),
        R<Form>("DirtyFields", c => c.DirtyFields.Count, s => EmailOf(s.Control).Text = "other"),
        R<Form>("ErrorCount", c => c.ErrorCount, Submit),
        R<Form>("Errors", c => c.Errors.Count, Submit),
        R<Form>("Fields", c => c.Fields.Count, s => { ((StackPanel)s.Control.Content!).Children.Add(Ruled()); s.Settle(); }),
        R<Form>("HasErrors", c => c.HasErrors, Submit),
        R<Form>("HasSubmitted", c => c.HasSubmitted, Submit),
        R<Form>("IsDirty", c => c.IsDirty, s => EmailOf(s.Control).Text = "other"),
        R<Form>("IsValid", c => c.IsValid, s => { Valid(s.Control); s.Settle(); }),
        R<Form>("IsSubmitting", c => c.IsSubmitting, s => { _ = s.Control.SubmitAsync(); s.Wait(20); }, c =>
        {
            Valid(c);
            Millwork.Validation.Validation.SetRules(EmailOf(c), [new CustomAsyncRule { Predicate = async (_, t) => { await Task.Delay(3000, t); return true; } }]);
        }),
        R<Form>("Problems", c => c.Problems.Count, s => { Valid(s.Control); s.Settle(); }),
        R<Form>("TouchedFields", c => c.TouchedFields.Count, s => { s.Focus(EmailOf(s.Control)); s.Focus(s.All<Avalonia.Controls.Button>().First()); }),
        R<Form>("ResetCommand", c => c.ErrorCount, s => s.Control.ResetCommand.Execute(null), c => c.AttachedToVisualTree += (_, _) => c.Validate()),
        R<Form>("SubmitCommand", c => c.HasSubmitted, s => { s.Control.SubmitCommand.Execute(null); s.Wait(40); }),

        P<ValidationMessage>("For", c => c.For = Partner(c), make: Messages, when: s => ((Form)Root(s.Control)).Validate(), see: s => s.Text()),
        R<ValidationMessage>("Text", c => c.Text, s => ((Form)Root(s.Control)).Validate(), c => c.For = Partner(c), Messages),
        P<ValidationSummary>("Form", c => c.Form = (Form)((StackPanel)c.Parent!).Children[1], make: Detached, when: s => { _ = s.Control.Parent is StackPanel p && ((Form)p.Children[1]).SubmitAsync().IsCompleted; s.Wait(40); }, see: s => s.Control.Errors.Count),
        P<ValidationSummary>("ShowBeforeSubmit", c => c.ShowBeforeSubmit = true, make: Summed, when: s => ((Form)Root(s.Control)).Validate("Email"), see: s => s.Shows("PART_Root")),
        R<ValidationSummary>("Errors", c => c.Errors.Count, s => { _ = ((Form)Root(s.Control)).SubmitAsync(); s.Wait(40); }, make: Summed),
        R<ValidationSummary>("Title", c => c.Title, s => { _ = ((Form)Root(s.Control)).SubmitAsync(); s.Wait(40); }, make: Summed),

        P<RecordEditor>("EditorTemplate", c => c.EditorTemplate = Marked(), c => c.Session = new EditSession<string>("draft", s => s), see: s => s.Text()),
        P<RecordEditor>("Session", c => c.Session = new EditSession<string>("draft", s => s), c => c.EditorTemplate = Marked(), see: s => s.Text()),
    ];

    private static TextField EmailOf(Form form) => (TextField)((StackPanel)form.Content!).Children[0];
    private static void Valid(Form form) => EmailOf(form).Text = "person@example.com";
    private static void Submit(Scene<Form> scene) { _ = scene.Control.SubmitAsync(); scene.Wait(40); scene.Settle(); }
    private static Control Root(Control control) { var c = control; while (c is not Form) c = (Control)c.Parent!; return c; }
    private static Form FormWith(Control extra)
    {
        var field = new TextField { Name = "Email", Label = "Email", Text = "invalid" };
        Millwork.Validation.Validation.SetRule(field, "required|email");
        return new Form { Content = new StackPanel { Children = { field, extra } } };
    }
    private static TextField Ruled() { var field = new TextField { Name = "More" }; Millwork.Validation.Validation.SetRule(field, "required"); return field; }
    private static Control Partner(Control message) => ((StackPanel)message.Parent!).Children[0];
    private static ValidationMessage Messages() { var message = new ValidationMessage(); FormWith(message); return message; }
    private static ValidationSummary Summed() { var summary = new ValidationSummary(); FormWith(summary); return summary; }
    private static ValidationSummary Detached() { var summary = new ValidationSummary(); _ = new StackPanel { Children = { summary, FormWith(new TextBlock()) } }; return summary; }
}
