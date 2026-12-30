using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using AvaloniaControls.Kit.Controls;

namespace MyApp;

#region note
[PseudoClasses(":nearly-full")]
public class NoteField : TextArea
{
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == TextProperty || change.Property == MaxLengthProperty)
            PseudoClasses.Set(":nearly-full", MaxLength > 0 && (Text?.Length ?? 0) >= MaxLength * 0.9);
    }
}
#endregion
