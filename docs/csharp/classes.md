# All namespaces

Every public type in `Millwork`, by namespace.

| Namespace | Description |
| --- | --- |
| [Millwork.Controls](/csharp/namespaces/controls) | Contains the Millwork controls, their item containers, and the enumerations, event data, and data types they use. |
| [Millwork.Primitives](/csharp/namespaces/primitives) | Contains building blocks that other controls are made from, such as the skeleton placeholder and the ripple. |
| [Millwork.Adaptive](/csharp/namespaces/adaptive) | Contains the types that classify the window by width and the input device by touch or pointer. |
| [Millwork.Validation](/csharp/namespaces/validation) | Contains the validation rules, the interaction modes, and the attached properties that apply them to controls. |
| [Millwork.Text](/csharp/namespaces/text) | Contains helpers for editing Markdown text and rendering a lightweight preview of it. |
| [Millwork.Themes](/csharp/namespaces/themes) | Contains the Millwork theme, which you add to the application styles. |
| [Millwork.Converters](/csharp/namespaces/converters) | Contains value converters used by the control themes. |

## In XAML

One XML namespace covers all of them:

```xml
xmlns:mw="urn:millwork"
```

## In C#

Add a `using` for each namespace you use. Millwork has controls with the same name as an Avalonia one, such as `Button`,
`CheckBox`, `Slider` and `MenuItem`. In a file that uses both namespaces, give one of them an alias:

```csharp
using MillworkButton = Millwork.Controls.Button;
```

The XML namespace is also available in code, as `MillworkXmlns.Uri`. That class is in the global namespace.
