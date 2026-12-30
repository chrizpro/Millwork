# All namespaces

Every public type in `AvaloniaControls.Kit`, by namespace.

| Namespace | Description |
| --- | --- |
| [AvaloniaControls.Kit.Controls](/csharp/namespaces/controls) | Contains the Kit controls, their item containers, and the enumerations, event data, and data types they use. |
| [AvaloniaControls.Kit.Primitives](/csharp/namespaces/primitives) | Contains building blocks that other controls are made from, such as the skeleton placeholder and the ripple. |
| [AvaloniaControls.Kit.Adaptive](/csharp/namespaces/adaptive) | Contains the types that classify the window by width and the input device by touch or pointer. |
| [AvaloniaControls.Kit.Validation](/csharp/namespaces/validation) | Contains the validation rules, the interaction modes, and the attached properties that apply them to controls. |
| [AvaloniaControls.Kit.Text](/csharp/namespaces/text) | Contains helpers for editing Markdown text and rendering a lightweight preview of it. |
| [AvaloniaControls.Kit.Themes](/csharp/namespaces/themes) | Contains the Kit theme, which you add to the application styles. |
| [AvaloniaControls.Kit.Converters](/csharp/namespaces/converters) | Contains value converters used by the control themes. |

## In XAML

One XML namespace covers all of them:

```xml
xmlns:kit="https://schemas.avaloniacontrols.dev/kit"
```

## In C#

Add a `using` for each namespace you use. The Kit has controls with the same name as an Avalonia one, such as `Button`,
`CheckBox`, `Slider` and `MenuItem`. In a file that uses both namespaces, give one of them an alias:

```csharp
using KitButton = AvaloniaControls.Kit.Controls.Button;
```

The XML namespace is also available in code, as `KitXmlns.Uri`. That class is in the global namespace.
